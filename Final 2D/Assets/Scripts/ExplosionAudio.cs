using UnityEngine;

public class ExplosionAudio : MonoBehaviour
{
    [SerializeField] private AudioClip _clip;
    [SerializeField, Range(0f, 1f)] private float _volume = 0.75f;

    private void Awake()
    {
        if (_clip == null)
        {
            return;
        }

        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = _volume;
        source.PlayOneShot(_clip);
    }
}
