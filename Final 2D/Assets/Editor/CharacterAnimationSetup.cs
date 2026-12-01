using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectTools.Editor
{
    internal static class CharacterAnimationSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string SpriteSheetPath = "Assets/Sprites/characters/cat_fighter_updated.png";
        private const string OutputFolder = "Assets/Animations/Cat";

        [MenuItem("Tools/Character Animation/Build Player Animator")]
        private static void BuildPlayerAnimator()
        {
            if (SceneManager.GetActiveScene().path != ScenePath)
            {
                EditorUtility.DisplayDialog("Player animation setup", "Open Assets/Scenes/Main.unity before running this tool.", "OK");
                return;
            }

            var player = GameObject.Find("Player");
            var animator = player != null ? player.GetComponent<Animator>() : null;
            if (animator == null)
            {
                EditorUtility.DisplayDialog("Player animation setup", "Could not find an Animator on the Player object in Main.unity.", "OK");
                return;
            }

            var idlePath = OutputFolder + "/Player_Idle.anim";
            var walkPath = OutputFolder + "/Player_Walk.anim";
            var jumpPath = OutputFolder + "/Player_Jump.anim";
            var kickPath = OutputFolder + "/Player_Kick.anim";
            var controllerPath = OutputFolder + "/Player.controller";
            var outputPaths = new[] { idlePath, walkPath, jumpPath, kickPath, controllerPath };
            if (outputPaths.Any(path => AssetDatabase.LoadMainAssetAtPath(path) != null))
            {
                EditorUtility.DisplayDialog("Player animation setup", "One or more Player animation assets already exist. Nothing was changed.", "OK");
                return;
            }

            var sprites = AssetDatabase.LoadAllAssetsAtPath(SpriteSheetPath)
                .OfType<Sprite>()
                .ToDictionary(sprite => sprite.name, StringComparer.Ordinal);

            AnimationClip MakeClip(string path, IEnumerable<string> spriteNames, float framesPerSecond, bool loop)
            {
                var frames = spriteNames.Select(name =>
                {
                    if (!sprites.TryGetValue(name, out var sprite))
                        throw new InvalidOperationException("Missing sprite frame: " + name);
                    return sprite;
                }).ToArray();

                var clip = new AnimationClip { frameRate = framesPerSecond, name = System.IO.Path.GetFileNameWithoutExtension(path) };
                var keys = new List<ObjectReferenceKeyframe>();
                for (var i = 0; i < frames.Length; i++)
                    keys.Add(new ObjectReferenceKeyframe { time = i / framesPerSecond, value = frames[i] });
                keys.Add(new ObjectReferenceKeyframe { time = frames.Length / framesPerSecond, value = frames[frames.Length - 1] });

                var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
                AnimationUtility.SetObjectReferenceCurve(clip, binding, keys.ToArray());
                var settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = loop;
                AnimationUtility.SetAnimationClipSettings(clip, settings);
                AssetDatabase.CreateAsset(clip, path);
                return clip;
            }

            try
            {
                var idle = MakeClip(idlePath, new[] { "cat_fighter_updated_0" }, 12f, true);
                var walk = MakeClip(walkPath, new[] { "cat_walk_1", "cat_walk_2", "cat_walk_3" }, 10f, true);
                var jump = MakeClip(jumpPath, new[] { "cat_jumping" }, 12f, true);
                var kick = MakeClip(kickPath, Enumerable.Range(1, 9).Select(i => "cat_kick_" + i), 12f, false);

                var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                controller.AddParameter("walking", AnimatorControllerParameterType.Bool);
                controller.AddParameter("jumping", AnimatorControllerParameterType.Bool);
                controller.AddParameter("kick", AnimatorControllerParameterType.Trigger);

                var machine = controller.layers[0].stateMachine;
                var idleState = machine.AddState("Idle", new Vector3(250, 80));
                var walkState = machine.AddState("Walk", new Vector3(480, 80));
                var jumpState = machine.AddState("Jump", new Vector3(480, 230));
                var kickState = machine.AddState("Kick", new Vector3(730, 80));
                machine.defaultState = idleState;
                idleState.motion = idle;
                walkState.motion = walk;
                jumpState.motion = jump;
                kickState.motion = kick;

                AddTransition(idleState, walkState, "walking", AnimatorConditionMode.If, 0f);
                AddTransition(walkState, idleState, "walking", AnimatorConditionMode.IfNot, 0f);
                AddTransition(idleState, jumpState, "jumping", AnimatorConditionMode.If, 0f);
                AddTransition(walkState, jumpState, "jumping", AnimatorConditionMode.If, 0f);
                AddTransition(jumpState, walkState, "jumping", AnimatorConditionMode.IfNot, 0f, "walking", AnimatorConditionMode.If);
                AddTransition(jumpState, idleState, "jumping", AnimatorConditionMode.IfNot, 0f, "walking", AnimatorConditionMode.IfNot);

                var kickTransition = machine.AddAnyStateTransition(kickState);
                kickTransition.hasExitTime = false;
                kickTransition.duration = 0f;
                kickTransition.canTransitionToSelf = false;
                kickTransition.AddCondition(AnimatorConditionMode.If, 0f, "kick");
                var kickReturn = kickState.AddTransition(idleState);
                kickReturn.hasExitTime = true;
                kickReturn.exitTime = 1f;
                kickReturn.duration = 0f;

                Undo.RecordObject(animator, "Assign Player animation controller");
                animator.runtimeAnimatorController = controller;
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                AssetDatabase.SaveAssets();
                EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
                Selection.activeObject = controller;
                EditorUtility.DisplayDialog("Player animation setup", "Created and assigned Idle, Walk, Jump, and Kick animations. Main.unity is saved.", "OK");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog("Player animation setup failed", exception.Message, "OK");
            }
        }

        private static void AddTransition(AnimatorState from, AnimatorState to, string parameter, AnimatorConditionMode mode, float threshold,
            string secondParameter = null, AnimatorConditionMode secondMode = AnimatorConditionMode.If)
        {
            var transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = 0f;
            transition.AddCondition(mode, threshold, parameter);
            if (secondParameter != null)
                transition.AddCondition(secondMode, 0f, secondParameter);
        }
    }
}
