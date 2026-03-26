# 🟦 Ordinary – FPS Shooter (Alpha v1.0)

Ordinary is an early-stage First-Person Shooter project built in **Unity**.  
This version includes basic FPS movement, smooth animations, sliding, crouching, sprinting, stamina system, fall damage, and weapon handling (WIP).

This is **Alpha v1.0**, meaning the game is still in active development and many systems will be polished in future updates.

---

## 🚀 Features (Current Version)

### ✔️ Player Movement
- Walk / Run / Sprint
- Crouch + Stand
- Sliding mechanic with momentum
- Jump system with:
  - JumpStart animation
  - JumpLoop (falling)
  - JumpLand animation
- Fall damage

### ✔️ Stamina System
- Drains while sprinting
- Regenerates while idle/walking
- Prevents infinite sprinting

### ✔️ Character Animations
- Idle / Walk / Run blend
- Full jump animation cycle
- Sliding animation support (upcoming)

### ✔️ Basic Player Health
- Damage on high fall speed
- Health system prepared for expansion

---

## 🎮 Controls

| Action        | Key |
|---------------|-----|
| Move          | WASD |
| Jump          | Space |
| Sprint        | Left Shift |
| Crouch/Slide  | Left Ctrl |
| Look Around   | Mouse |

---

## 📁 Project Structure
Assets/
├── Scripts/
│ ├── PlayerMovement.cs
│ ├── PlayerHealth.cs
│ └── (more coming soon)
│
├── Animations/
│ ├── Idle/Walk/Run
│ ├── JumpStart / JumpLoop / JumpLand
│ └── Slide (WIP)
│
├── Models/
├── Prefabs/
└── Scenes/

---

# 🐞 Known Bugs / Issues (Will Be Fixed Soon)

These bugs are expected because the project is still in alpha.  
They **will be fixed in future updates**.

### ⚠️ Current Bugs
- ❗ Sometimes landing animation doesn’t play when falling from small height  
- ❗ Sliding may not cancel correctly on slopes  
- ❗ Crouch collider occasionally clips through low ceilings  
- ❗ Stamina bar can visually desync when lag spikes happen  
- ❗ JumpLoop may not transition on very tiny jumps  
- ❗ Animation transitions are not fully polished yet

If you find a bug, feel free to open an Issue in GitHub.

---

# 📌 Roadmap (Upcoming Features)

### 🔜 Next Update (Alpha 1.1)
- Fix jump/landing detection bugs  
- Improve sliding physics  
- Smoother animation transitions  
- Better stamina regeneration curve  

### 🔜 Future Major Features
- ✔️ Weapons + Shooting  
- ✔️ Enemy AI  
- ✔️ Hit reactions + death animations  
- ✔️ Gun recoil + sway system  
- ✔️ UI Overhaul  
- ✔️ Full sound & VFX package  
- ✔️ Optimization pass  

---

# 🧑‍💻 Developer

**Devan “DARKDC000”**  
Learning Unity, C#, 3D game development and building this FPS piece by piece.

---

# 📜 License
This project is currently **private-use only** until further updates.  
You may clone, study, or modify it for learning.

---

If you want, I can also create:

✅ A clean project icon  
✅ Screenshots for your GitHub page  
✅ A professional GitHub description  
✅ A dev-log template for future updates

Just tell me bro!
