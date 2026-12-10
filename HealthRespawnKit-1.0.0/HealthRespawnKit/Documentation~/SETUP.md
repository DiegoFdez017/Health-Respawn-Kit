# Setup guide

## Player configuration
1. Add `HealthComponent` to the player.
2. Set `Max Health` (example: 100) and optional `Invulnerability Duration` (example: 0.75 seconds).
3. Add `RespawnController` to the same object.
4. Optionally create an empty Transform at the starting spawn location and assign it to `Initial Spawn Point`.
5. Add the `Player` tag to the player if using `RespawnPoint`.

## Enemy or damage zone
Call `TakeDamage(int amount)` from a collision/trigger script. The health component emits events for UI and gameplay.

## HUD binding
Connect `onHealthChanged` in the Inspector to a UI method that accepts two integers, or subscribe in code:
```csharp
private void OnEnable()
{
    health.onHealthChanged.AddListener(UpdateHud);
}
private void OnDisable()
{
    health.onHealthChanged.RemoveListener(UpdateHud);
}
private void UpdateHud(int current, int max)
{
    healthSlider.maxValue = max;
    healthSlider.value = current;
}
```

## Checkpoint workflow
Add a Collider2D trigger and RespawnPoint to a checkpoint. Entering with a tagged player updates the RespawnController's spawn coordinates. At the next death, the player returns to that checkpoint.

## Known limitations (v1.0.0)
- Checkpoint detection is 2D trigger based.
- RespawnController moves the Transform directly; if your player uses Rigidbody/Rigidbody2D, adapt the respawn method to reset its velocity as well.
- Respawn does not automatically manage scene reloads, animations, audio, or UI; use the exposed UnityEvents to connect those systems.
