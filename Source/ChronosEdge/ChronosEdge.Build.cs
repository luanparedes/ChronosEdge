// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class ChronosEdge : ModuleRules
{
	public ChronosEdge(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"ChronosEdge",
			"ChronosEdge/Variant_Platforming",
			"ChronosEdge/Variant_Platforming/Animation",
			"ChronosEdge/Variant_Combat",
			"ChronosEdge/Variant_Combat/AI",
			"ChronosEdge/Variant_Combat/Animation",
			"ChronosEdge/Variant_Combat/Gameplay",
			"ChronosEdge/Variant_Combat/Interfaces",
			"ChronosEdge/Variant_Combat/UI",
			"ChronosEdge/Variant_SideScrolling",
			"ChronosEdge/Variant_SideScrolling/AI",
			"ChronosEdge/Variant_SideScrolling/Gameplay",
			"ChronosEdge/Variant_SideScrolling/Interfaces",
			"ChronosEdge/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
