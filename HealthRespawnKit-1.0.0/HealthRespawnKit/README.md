# Health & Respawn Kit

[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-black?logo=unity)](https://unity.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**Health & Respawn Kit** is a lightweight, reusable Unity package for player and enemy health systems. It provides health management, damage, healing, optional invulnerability windows, death events, respawn logic, and checkpoint components.

> Version 1.0.0 — Initial public-ready package structure. Please test it in your target project before shipping a game.

## Features

- Maximum/current health with Inspector configuration.
- Damage and healing methods with clamped values.
- Optional invulnerability duration after taking damage.
- UnityEvents for health changed, damage, healing and death.
- Separate respawn component with configurable delay.
- Checkpoint component for 2D trigger colliders.
- Runtime assembly definition; no external dependencies.

## Requirements

- Unity **2022.3 LTS** or newer.
- For checkpoints in 2D, player and checkpoint objects need suitable `Collider2D` components; checkpoint collider must be a trigger.

## Install

### Via Git URL (after publishing this repository)
In Unity: **Window → Package Manager → + → Add package from git URL…** then paste the repository URL.

### Manual
Copy this folder into your Unity project's `Packages/` directory.

## Quick start

1. Add `HealthComponent` to your player or enemy.
2. Configure **Max Health** and **Invulnerability Duration** in the Inspector.
3. Call `TakeDamage(amount)` from your damage source or `Heal(amount)` from a healing item.
4. To enable automatic respawn, add `RespawnController` to the same GameObject and assign the `HealthComponent`.
5. Optionally add a `RespawnPoint` object with a 2D trigger collider and set its **Player Tag** (default: `Player`).

Example:

```csharp
using UnityEngine;
using DiegoFdez.HealthRespawn;

public class SimpleDamageSource : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<HealthComponent>(out var health))
        {
            health.TakeDamage(damage);
        }
    }
}
```

## Events and UI

In the Inspector, connect `HealthComponent` events to UI and gameplay:
- **On Health Changed**: receives current health and maximum health.
- **On Damaged**: receives the damage actually applied.
- **On Healed**: receives the amount healed.
- **On Death**: fires once when health reaches zero.

You can use the health changed event to update a Slider, text, hearts or another HUD representation.

## Checkpoints

Create a checkpoint object:
1. Add a `Collider2D` and enable **Is Trigger**.
2. Add `RespawnPoint`.
3. Ensure the player GameObject has the tag configured in **Player Tag**.
4. When the player enters, its respawn position and rotation are updated.

## API overview

| Component | Method | Description |
|---|---|---|
| `HealthComponent` | `TakeDamage(int amount)` | Apply damage, respecting invulnerability |
| `HealthComponent` | `Heal(int amount)` | Restore health up to maximum |
| `HealthComponent` | `ResetHealth()` | Restore full health and clear dead state |
| `RespawnController` | `SetRespawnPoint(Transform point)` | Set checkpoint position and rotation |
| `RespawnController` | `Respawn()` | Respawn immediately |

## Project layout

```text
Runtime/
  HealthComponent.cs
  RespawnController.cs
  RespawnPoint.cs
  DiegoFdez.HealthRespawn.asmdef
Documentation~/
  SETUP.md
```

## Roadmap

- [ ] Add sample scene with player, damage zones and checkpoint.
- [ ] Add EditMode tests for damage/healing boundaries.
- [ ] Add demo GIF/video and screenshots.
- [ ] Validate compatibility with additional Unity LTS versions.
- [ ] Add localization-ready event examples.

## Contributing

Bug reports and pull requests are welcome. Please include Unity version, steps to reproduce, expected behavior, and actual behavior. See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

The original source code in this package is released under the MIT License. See [LICENSE](LICENSE). Assets or dependencies that users add to their projects may have separate licenses.

## Author

Diego Fernandez — [@DiegoFdez017](https://github.com/DiegoFdez017)
