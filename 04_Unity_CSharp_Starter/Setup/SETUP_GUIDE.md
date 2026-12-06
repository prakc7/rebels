# Unity Starter Code Setup

1. Open the existing Unity project and make a backup/branch.
2. Check Unity version and render pipeline.
3. Copy scripts into `Assets/REBELS/Scripts/`.
4. Add `CharacterController` and `RebelsDesktopController` to the player root.
5. Assign `cameraPivot` to the camera pivot (not the camera if your rig uses a separate pivot).
6. Configure Animator parameters: `Speed` (float), `Grounded` (bool), `Crouched` (bool), `Sprinting` (bool), `Sliding` (bool), `Jump` (trigger), `Lean` (float).
7. Tune `standingHeight`, `crouchHeight`, `jumpHeight`, gravity and speeds to the robot rig. Ensure the CharacterController bottom aligns with the feet at standing and crouch.
8. Add `RebelsHealth` to each damageable robot root.
9. Create separate child colliders for Head, Chest, Abdomen, LeftArm, RightArm, LeftLeg, RightLeg. Add `RebelsDamageHitbox`, set region and owner, set collider `isTrigger = true`, and parent each to the appropriate skeleton bone. Fit colliders visually.
10. Keep the movement CharacterController separate from damage hitboxes.
11. Add `RebelsWeaponSocket` to weapon prefabs and assign hand/muzzle/magazine/optic transforms.
12. Add `RebelsFootstepEmitter` to the character and call `PlayFootstep("Concrete")`, etc. from animation events at foot contact.
13. Add `RebelsDesktopSettings` to a persistent settings object and assign sources/camera. Bind UI sliders to its public setters.
14. Compile and test each feature in Play Mode. These scripts are starter scaffolding, not a complete game.

## Important controller caveats

- This controller uses legacy `Input.GetAxis` and `Input.GetKey`. If Active Input Handling is set to Input System Package (New) only, either enable Both in Player Settings or ask Unity Spark to migrate input calls to the Input System.
- Camera lean is a visual camera roll only; add upper-body lean animation/IK separately. Do not shift the movement capsule through cover.
- Slide starts from the sprint condition; tune key mapping and state logic to match the existing controls.
- The Animator must contain matching parameters or remove/rename them in the script.
- The damage script is a prototype example. For production, use a damage interface and per-segment armour integrity rather than shared left/right arm integrity if independent arm armour is required.
