# 2D Combat System — Assignment #02

A 2D action-combat game developed in **Unity 6 (C#)** as part of the Game Engines course at the University of Haifa.

## Overview

Players control a warrior character in a 2D arena, fending off waves of normal and strong enemies using directional movement, melee punch attacks, and timed hitboxes. The project demonstrates 2D physics, state-machine animations, modular health/damage components, and coroutine-driven enemy AI.

## Key Features

- **Player Combat & Movement (`Player.cs`)**
  - Smooth 2D movement with sprite flipping based on facing direction.
  - Melee punch attacks that activate a timed `PunchHitbox` trigger collider to deal damage to enemies.
  - Integrated Animator transitions (`Idle`, `Walk`, `Punch`).
- **Modular Health & Hitbox System (`Health.cs`, `PunchHitbox.cs`)**
  - Reusable health component shared across the player and enemy prefabs, supporting `TakeDamage` calls, hurt reactions, and death handling.
  - Tag-filtered trigger hitboxes (`Enemy` / `Player`) for clean collision detection without self-damage.
- **Enemy AI & Wave Spawning (`Enemy.cs`, `EnemyAttackRange.cs`, `EnemySpawner.cs`)**
  - Autonomous enemy pursuit and attack coroutines with configurable attack cooldowns (`timeBetweenAttacks`) and attack range triggers.
  - Randomized spawning of `Enemy_Normal` and `Enemy_Strong` prefabs with distinct stats and animations (`Idle`, `Walk`, `Punch`, `Hurt`, `Die`).
- **Game State & UI Management (`GameManager.cs`, `UtilityFunctions.cs`)**
  - Centralized win/loss condition tracking with centered UI end screens.

## Project Structure

```text
Assets/
└── _Project/
    ├── Animations/       # Animator controllers and animation clips (Player & Enemy)
    ├── Art/              # Sprites and visual assets
    ├── Prefabs/          # Enemy_Normal and Enemy_Strong prefabs
    ├── Scenes/           # CombatScene.unity
    └── Scripts/
        ├── Combat/       # Health.cs, PunchHitbox.cs
        ├── Enemy/        # Enemy.cs, EnemyAttackRange.cs, EnemySpawner.cs
        ├── Managers/     # GameManager.cs
        ├── Player/       # Player.cs
        └── Utilities/    # UtilityFunctions.cs
