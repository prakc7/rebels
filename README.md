# REBELS — Desktop-First Unity Spark Development Kit

A self-contained reference and implementation starter pack for the **REBELS** desktop-first 1v1 prototype.

## What is included

- A full development plan with image references embedded directly in the Markdown.
- All user-provided reference images copied into the repository.
- Unity Spark prompts split into manageable, copy-ready phases.
- Individual asset-generation prompts for five robots, 15 weapons, tactical devices, map views, movement poses, desktop UI, materials and props.
- Starter Unity C# scripts for desktop movement, crouching, jumping, sliding, leaning, anatomical damage regions, health, weapon handling, settings and sound.
- Setup notes, asset manifest, QA checklist and GitHub `.gitignore`.

## Critical distinction

The images in `01_Reference_Images/User_Uploads` are **visual references supplied by the user**. Several are composite screenshots or UI/gameplay references. They are not original REBELS game captures, licensed game assets, finished 3D models, rigged characters or proof that any feature is implemented.

The prompts are designed to generate **one standalone image or asset at a time**. Do not ask an image generator for a collage. A generated concept image is not a functional FBX/GLB model, rig, animation or Unity prefab.

## Project baseline

- First release: offline single-player 1v1, human versus one tactical AI robot.
- Future online 4v4: menu item marked **COMING SOON** only.
- Five robots: PHANTOM, BLAZE, TITAN, SENTINEL, MEDIC.
- Nexus Industrial playable footprint: **150 m × 100 m**.
- Main warehouse clear height: approximately **18–24 m**.
- Desktop PC is the primary target for this development phase.
- Art direction: realistic, modern industrial tactical shooter; correct scale; natural lighting; matte dry concrete; controlled metal reflections; restrained REBELS red accents.
- Do not copy other games' proprietary characters, maps, logos, UI or assets.

## Start here

1. Read `02_Full_Development_Plan/REBELS_Desktop_Full_Development_Plan.md`.
2. Paste `03_Unity_Spark_Prompts/00_Master/00_MASTER_UNITY_SPARK_INSTRUCTION.txt` into Unity Spark.
3. Follow the phase prompts in numerical order, one phase at a time.
4. Add scripts from `04_Unity_CSharp_Starter/Scripts` only after inspecting the existing project and checking compatibility.
5. Compile and test after every phase.

## Unity Spark note

This package targets standard Unity C# and common Unity APIs. It does not assume a special public "Unity Spark API". Use Unity Spark as the coding assistant/editor workflow to inspect, create or modify normal Unity scripts, prefabs and scenes. The exact Unity version, render pipeline and input package must be inspected first. Starter controller uses Unity's legacy `Input` API for broad compatibility; if the project uses the new Input System only, ask Spark to migrate the input layer without changing movement behaviour.

## GitHub upload

Extract the ZIP and upload the complete `REBELS_Desktop_UnitySpark_Complete_Kit` folder to your repository. Preserve relative folders so the Markdown image links work.
