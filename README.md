# Unity-Slot-Game
# 🎰 Unity 2D Slot Machine Prototype

A production-ready, highly optimized 2D slot machine game built with Unity (C#) and TextMeshPro UI. This project demonstrates modular game architecture, precise parallel coroutine management, dynamic mathematical easing, and a functional credit economy system.

## 🌐 Live Demo
Play the game directly in your browser here: **[Play Live on Render](https://your-app-name.onrender.com)** *(Replace with your actual Render URL)*

---

## 🚀 Key Features

* **Parallel Reel Execution:** All reels spin simultaneously but stop sequentially (staggered delay), delivering an authentic casino experience.
* **Casino-Style Visual Easing:** Reels utilize dynamic interpolation (`Mathf.Lerp`) to spin at high velocity initially and naturally decelerate right before locking into the final symbol.
* **Robust Economy System:** Integrated automatic betting loops featuring a starting balance ($100), spin cost ($10), and instant jackpot payouts ($100) with safety guard checks preventing sub-zero betting.
* **Modern UI Workflow:** Built entirely using High-Performance **TextMeshPro (TMPro)** components for pixel-perfect font rendering across any screen resolution.
* **Production Deployment Ready:** WebGL configuration optimized with **Decompression Fallback** enabled to prevent hosting failures on modern web CDNs like Render or GitHub Pages.

---

## 🛠️ Technical Stack & Architecture

* **Game Engine:** Unity 2021 LTS / 2022 LTS
* **Language:** C# (Structured Object-Oriented Design)
* **UI Pipeline:** Unity UI Canvas + TextMeshPro
* **Hosting Platform:** Render (Static Site Distribution Layer)

### 📁 Project Directory Structure
```text
Assets/
├── Animations/       # UI State transitions and visual feedback
├── Prefabs/          # Reusable Reel modules and UI configurations
├── Scenes/           # Main Gameplay and Stage scenes
├── Scripts/
│   ├── GameManager.cs # Core state machine, win evaluation, economy control
│   └── Reel.cs        # Individual reel lifecycle, RNG logic, easing curves
└── Sprites/          # High-quality symbol graphics and backgrounds