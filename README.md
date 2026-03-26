# Stickman Road Strike — Core Gameplay Prototype

A hyper-casual mobile shooter prototype developed as a technical assessment for a Unity Developer position.
The project focuses on **clean architecture, scalability, and responsive gameplay feel**.

---

##  Gameplay Overview

The player controls a turret mounted on a moving vehicle.
Enemies appear ahead and attempt to reach and damage the vehicle.

* **Controls:** Tap/Click and drag to aim
* **Shooting:** Automatic (rate-based)
* **Objective:** Survive the level and reach the finish line with remaining HP

---

##  Features

*  **Raycast-based turret aiming** (screen → world targeting)
*  **Automatic shooting system** with configurable fire rate
*  **Enemy AI with multiple states:**

  * Approach (ambient movement)
  * Chase (targeting player)
  * Attach (stick to vehicle)
  * Attack (damage over time)
*  **Enemy attachment system** (enemies stick to the vehicle and deal damage)
*  **Universal health system** (`IDamageable`)
*  **Event-driven architecture** (Game State, UI updates)
*  **Dynamic enemy spawning system**
*  **Win / Lose conditions with restart flow**

---

##  Tech Stack & Tools

* **Unity Version:** 6000.3.8f1 LTS
* **Input:** New Unity Input System
* **Dependency Injection:** VContainer
* **UI:** TextMeshPro
* **Physics:** Unity built-in physics (colliders & triggers)

---

##  Architecture & Design

The project is designed with maintainability and extensibility in mind.

* **Dependency Injection (DI)**
  VContainer is used to manage object lifetimes and reduce coupling between systems.

* **Observer Pattern**
  C# events are used for communication between systems (UI, Game State, etc.).

* **Interface-based Design**
  `IDamageable` allows flexible interaction between bullets, enemies, and player.

* **Separation of Concerns**

  * `EnemyController` — decision making (state machine)
  * `EnemyMovement` — movement logic
  * `EnemyAttack` — attack/attach behavior

---

##  Optimization

* **Object Pooling**
  Used for projectiles (and easily extendable to enemies) to avoid frequent instantiation and reduce GC spikes.

---

##  Project Structure

```
_Project/
├── Scripts/
│   ├── Core        # GameManager, DI scopes, global systems
│   ├── Player      # Player movement and health
│   ├── Enemy       # AI, movement, attack logic
│   ├── Shooting    # Gun, bullets
│   └── UI          # UI logic and state
├── Prefabs
├── Scenes
```

---

## Gameplay Demo

 [Watch Gameplay Video]https://drive.google.com/file/d/1attYieHwgn3yoH3NML3Q2q-yOz-aKrIp/view?usp=sharing

---

## How to Run

1. Open the project in **Unity 6000.3.8f1**
2. Open scene: `GameScene`
3. Press **Play**

---

##  Development Time

* **Total Time:** ~13 hours
* **Focus Areas:**

  * Clean architecture
  * DI integration
  * Gameplay responsiveness

---

##  Challenges & Solutions

* **Handling multiple enemies on screen**
   Solved using structured spawning and scalable architecture (ready for pooling)

* **Smooth and responsive aiming**
   Implemented raycast-based targeting from screen to world

* **Decoupling gameplay systems**
   Achieved via DI (VContainer) and event-driven communication

---
