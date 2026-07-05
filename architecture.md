# Orbit Sling — Architecture Blueprint

## I. Project Overview

**Game Title:** Orbit Sling.

**Genre:** One-Tap Physics Arcade.

**The Hook:** The game captures a fast-paced magic that is highly addictive because it requires exactly one finger and relies purely on momentum and rhythm.

## II. Core Gameplay Mechanics

**The Player:** The user controls a tiny, glowing comet continuously flying upward through space.

**The Environment:** Static planets are scattered across the screen to act as anchor points.

**The Input (Tethering):** When the player taps and holds the screen, the comet tethers to the nearest planet and begins swinging around it in a rapid orbit.

**The Release (Slingshot):** When the player releases their finger, the tether breaks, and the comet slingshots forward.

**The Fail State:** The goal is to swing from planet to planet to get as high as possible without crashing into floating asteroids or falling off the bottom of the screen.

## III. Unity Technical Architecture & Asset Pipeline

**Engine:** Unity 2D Core.

**Logic:** C# MonoBehaviour scripts.

**Physics:** Native Unity Rigidbody2D and DistanceJoint2D / HingeJoint2D for the tethering mechanics.

**Camera:** Orthographic, continuously moving upward on the Y-axis.

**Asset Strategy (CRITICAL):** The human developer will be downloading high-quality visuals, particle systems, and prefabs from the Unity Asset Store later. Do NOT attempt to over-engineer visual effects or complex animations right now. Build the C# logic to be modular and rely entirely on the basic placeholder sprites provided in Assets/Sprites/. Ensure scripts can easily be attached to new prefabs later.

## IV. Core Scripts to Scaffold

**CometController.cs:** Attached to the player prefab. Handles continuous upward force, tether input detection, and the release trajectory.

**Planet.cs:** Attached to static planet prefabs. Acts as the anchor points for the Joint2D.

**GameManager.cs:** Handles the score, win/loss states, and screen boundary limits.

## V. Level Progression & Hazards

The game features an endless, procedurally generated mode where the environment changes and gets harder the higher you go.

**Level 1: The Calm Cosmos (0 - 1,000 Points):** Standard, medium-sized anchor planets placed with generous spacing.

**Level 2: The Asteroid Belt (1,000 - 3,000 Points):** Introduces moving hazards. Asteroids slowly drift horizontally across the screen.

**Level 3: Crumbling Moons (3,000 - 6,000 Points):** Introduces unstable anchors. When you tether to a Crumbling Moon, a 1.5-second timer starts.

**Level 4: The Event Horizon (6,000+ Points):** Introduces passive gravity wells.
