# GitHub Copilot Instructions for Industrial Age - Objects and Furniture (Continued)

Welcome to the GitHub Copilot Instructions for the "Industrial Age - Objects and Furniture (Continued)" mod for RimWorld. This mod adds new furniture and appliances to your game from the time period of the late 1800s and early 1900s, themed after the industrial era. This document will guide you through the mod's overview, key features, coding patterns, XML integration, Harmony patching, and suggestions for using Copilot effectively.

## Mod Overview and Purpose

### Purpose
The purpose of the "Industrial Age - Objects and Furniture (Continued)" mod is to enhance the game by adding a variety of period-appropriate objects and furniture that transport players back to the industrial era. The mod includes a range of appliances and decor items that were popular during the late 1800s and early 1900s.

### Key Features and Systems
- **New Objects**: The mod introduces several new objects such as refrigerators, telegraphs, gramophones, wood stoves, and various types of lamps (candelabra, chandeliers, gas lamps, etc.).
- **Wax Resource**: A new resource called "Wax" is introduced, which can be obtained from meat during cooking.
- **Harmony Patches**: The mod uses Harmony patching to modify existing game behaviors, such as making the royal chandelier suitable for thronerooms.
- **XML Integration**: The mod extensively uses XML files to define new game elements and integrate them with the existing RimWorld framework.

## Coding Patterns and Conventions

### C# Coding Patterns
The mod follows standard RimWorld coding patterns and conventions, with a focus on modularity and maintainability. Key conventions include:
- **Class Organization**: Each object or building is typically represented by a separate class, such as `Building_Radio.cs` or `Building_Refrigerator.cs`.
- **Lifecycle Methods**: Classes implement lifecycle methods like `SpawnSetup`, `Tick`, and `TickRare` to manage object behavior.
- **Member Variables**: Member variables are used to store state and configuration for each object, such as power status or temperature settings.

### XML Integration
The mod integrates with RimWorld's XML framework to define new game elements. Key XML files and their purposes include:
- **ThingDefs**: Define new objects and their properties, such as appearance, functionality, and crafting requirements.
- **JobDefs**: Define new jobs that can be performed by colonists using the mod's objects.
- **RecipeDefs**: Define recipes for crafting new items using the mod's resources.
- **ResearchProjectDefs**: Define research projects that unlock new objects and features in the mod.

### Harmony Patching
Harmony patching is used to modify existing game behavior without directly altering the original codebase. Key Harmony patches in the mod include:
- **Royal Chandelier Patch**: Modifies the `RoyalChandelier` class to make it suitable for thronerooms.
- **Wax Patch**: Adds a new wax resource and integrates it with the cooking system.

## Suggestions for Copilot

### General Guidelines
- **Use Descriptive Comments**: When requesting code generation or assistance, provide detailed comments about what you need. For example, if you need a new building, specify its functionality and appearance.
- **Review and Test**: Always review and test the generated code to ensure it meets your requirements and integrates correctly with the mod.
- **Documentation**: Refer to the RimWorld modding documentation and the mod's source code for guidance on best practices and existing patterns.

### Specific Use Cases
- **Adding a New Building**:
  1. Create a new C# file for the building (e.g., `Building_NewBuilding.cs`).
  2. Implement the required lifecycle methods and member variables.
  3. Create an XML file to define the building's properties (e.g., `ThingDefs_NewBuilding.xml`).
  4. Use Harmony patches if necessary to modify existing game behavior.

- **Modifying Existing Behavior**:
  1. Identify the existing code that needs modification.
  2. Create a new Harmony patch file (e.g., `Patches_NewBehavior.cs`).
  3. Implement the patch to modify the desired behavior.
  4. Test the patch to ensure it works as expected.

- **Integrating New Resources**:
  1. Create a new XML file to define the resource (e.g., `ResourceDefs_NewResource.xml`).
  2. Implement any necessary logic to obtain and use the resource in the game.
  3. Test the resource integration to ensure it behaves correctly.

## Conclusion

The "Industrial Age - Objects and Furniture (Continued)" mod is an extensive addition to the RimWorld modding community, providing a rich array of period-appropriate objects and furniture. By following the coding patterns and conventions outlined in this guide, and leveraging Copilot effectively, you can contribute to the mod's development or create your own industrial-themed mods. Happy modding!

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

