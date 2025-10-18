# Lab Assignment 2 – XR Interaction in UBCO Courtyard

## Overview
This lab demonstrates a fully interactive XR experience built in Unity using the **XR Interaction Toolkit** and tested on **Meta Quest 3**.  
The environment is modeled after the **UBCO Courtyard** and includes three core interaction types:  
1. Movement and Teleportation  
2. Grabbing and Throwing a Ball  
3. Poking or Pressing a 3D UI Button to Trigger a Particle Effect  

### Video link: https://youtube.com/shorts/fttXZCRzfXs?feature=share

The purpose of this assignment is to combine locomotion, physics-based interaction, and in-world UI interaction in a single immersive setup.

---

## Scene Description
The scene was integrated through the provided package that resembles the UBCO courtyard space, with textured ground, building structures, and a few props to give spatial context.  
The user starts at one end of the courtyard and can freely explore by moving or teleporting to different areas.  
A throwable ball is placed near the user, and a world-space button is set up beside it to activate a particle system as visual feedback.

---

## Interaction 1: Movement and Teleportation
**Script Used:** `TeleportationActivator.cs`  
**Purpose:** Enables and disables the teleportation ray only when the user presses the teleport button.

### Implementation Details
- The **XR Ray Interactor** for teleportation is disabled by default in `Start()`.
- When the teleport activation button (e.g., left-hand thumbstick press) is **started**, the ray interactor is turned **on**.
- When the input is **released**, the ray is turned **off** to keep the view clear while not teleporting.
- The locomotion system and teleportation provider handle the final position update.

### Steps Followed
1. Added the `TeleportationActivator` script to the **LeftHand Controller (Action-Based)**.  
2. Assigned:
   - `teleportInteractor` → Left-hand ray interactor.
   - `teleportActivation` → `XRI LeftHand / Teleport Mode Activate`.  
3. Added **Teleportation Area** components to courtyard surfaces (with colliders).  
4. Verified the **Locomotion System** and **Teleportation Provider** are active in the XR Origin.  

### Result
When pressing and holding the left-hand thumbstick, a blue ray appears, allowing teleportation to valid areas of the courtyard. The ray disappears when the button is released, keeping the experience clean.

---

## Interaction 2: Grab and Throw a Ball
**Goal:** Demonstrate physics-based interaction with objects in XR.  

### Setup
- Added a **Sphere GameObject** representing a ball.
- Attached:
  - `Rigidbody` (with gravity and continuous collision).
  - `SphereCollider`.
  - `XR Grab Interactable`.  

### Behavior
- When the user presses the **Grip button**, the hand grabs the ball.
- On release, the ball is thrown with a realistic velocity calculated by the XR Toolkit.
- The motion depends on the user’s hand speed and direction at release, creating natural throw behavior.

### Testing Observation
In the video, the user grabs the ball from the ground, throws it upward, and it bounces slightly before settling — confirming proper physics and interaction setup.

---

## Interaction 3: Poke or Press In-World UI Button
**Goal:** Implemented direct hand interaction through poking a button to trigger a particle effect.

### Setup
- A **3D button** was placed on a pedestal inside the courtyard.
- Components:
  - `XR Poke Interactable` (on the button object).
  - `XR Poke Interactor` (added to the right-hand index finger tip collider).
- A **Particle System** (sparks) was placed beside the button and kept disabled initially.

