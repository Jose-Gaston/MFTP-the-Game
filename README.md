# MFTP The Game — Arcade Falling-Objects Game (Unity and C#)

Is a small arcade-style game created as a side project for the restaurant *Meatballs for the People* in Stockholm.  
Objects fall from the sky and the player must collect the correct ingredients while avoiding enemies and negative items.  
This project showcases gameplay programming, event systems, ScriptableObjects, UI design, and rapid prototyping in Unity.

---

## 🎮 Overview
Different objects fall from above:
- **Good ingredients** (animals) grant points.
- **Enemies** (flying forks and knives) reduce health.
- **Power-ups** (actual restaurant products) give temporary boosts such as speed or score multipliers.
- **Power-downs** (non-Swedish foods like pizza) slow the player down or invert controls.

The goal is to survive as long as possible and achieve the highest score.

---

## ✨ Features
- Dynamic **spawning system** with increasing difficulty  
- **Collision logic** and scoring system based on object type  
- **Power-ups** with timed effects (speed boost)  
- **Power-downs** with negative effects (slowdown)  
- Clean **UI system**: HUD with score, lives, power-up timer, main menu & game over screen  
- **Tutorial system** using icons and short humorous captions   

---

## 🖼 Screenshots / Demo

https://truesoul.itch.io/mftp-the-game
---

## 🕹 How to Play / How to Run
You can Play it in browse:
https://truesoul.itch.io/mftp-the-game

---

## 📁 Repository Contents
Included:
- `Assets/Scripts/` — All gameplay scripts (Player, Spawner, Items, UI, Powerups, GameManager…)  
- `Assets/Prefabs/` — Prefabs for player, falling objects, UI elements  
- `Assets/Scenes/` — Main, Tutorial, Game Over scenes  
- `ProjectSettings/` and `Packages/` — Required Unity project files  

Not included:
- `Library/`, `Temp/`, `Build/`, `Logs/` (managed via `.gitignore`)

---

## 🧠 What I Learned
- Designing a **flexible event system** to decouple gameplay components  
- Balancing object spawn rates without performance spikes  
- Creating a **tutorial UX** using short, punchy captions + images  
- Structuring reusable data using **ScriptableObjects**  
- Improving frame stability by avoiding unnecessary allocations during gameplay

---

## 🤝 Contributing
This is a portfolio project, but suggestions and pull requests are welcome.

---

## 📄 License
MIT (or your preferred license)

