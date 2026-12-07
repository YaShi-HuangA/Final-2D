# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One technical problem I had was getting my player to stop falling through the ground. I checked the Rigidbody2D and Collider2D components on my player and ground and tried adjusting the collision settings in Unity. I also checked my Tilemap Collider 2D. I tried different settings to figure out what was causing the problem. This taught me to check both the components in Unity and my code when debugging.

### Milestone 2
One technical problem I encountered was that the game-over screen did not display correctly in my itch.io build, even though it worked in the Unity Editor. I checked the `GameOverUI` component in my `Main` scene and found that the score text objects needed to be assigned correctly in the Inspector. I then checked the `Activate` method to make sure it updated the common, uncommon, rare, and total score text when the game ended.

After correcting the UI references, I reopened the project in Unity and confirmed that there were no errors in the Editor. This helped me understand that a game can behave differently in a WebGL build than it does in the Editor, so I need to check both the Inspector references and the final build when debugging UI problems.

## Playtesting Reports
### Milestone 1
#### Report 1
https://tra1026.itch.io/final2d-milestone1
I played this game and everything worked really well. The movement and gameplay were smooth, and the objectives were easy to understand. I also liked how the game was put together because it made the experience enjoyable. I didn't notice any major problems while playing.

#### Report 2
https://demippp.itch.io/demis-final-milestone-1
I enjoyed the colorful room and clear HUD; the timer ran down to zero and the end screen appeared with a reload button. I found two issues: the kick action did not show a kick animation, and the cat overlapped the tall cabinet while moving right. I didn’t test item scoring or sound effects in this playthrough.

### Milestone 2
#### Report 1
https://tra1026.itch.io/final2d-milestone2
I really liked the scene design. The environment looked great and made the game enjoyable to play. The overall experience felt polished, and I did not run into any major problems.

#### Report 2
https://lapizz.itch.io/final-2d-milestone-2
I really liked the UI. It looked cute and fit the game’s style well. The layout was clear and made the game enjoyable to play.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)