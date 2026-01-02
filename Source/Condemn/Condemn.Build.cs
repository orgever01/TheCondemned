// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Condemn : ModuleRules
{
	public Condemn(ReadOnlyTargetRules Target) : base(Target)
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
			"Condemn",
			"Condemn/Variant_Platforming",
			"Condemn/Variant_Platforming/Animation",
			"Condemn/Variant_Combat",
			"Condemn/Variant_Combat/AI",
			"Condemn/Variant_Combat/Animation",
			"Condemn/Variant_Combat/Gameplay",
			"Condemn/Variant_Combat/Interfaces",
			"Condemn/Variant_Combat/UI",
			"Condemn/Variant_SideScrolling",
			"Condemn/Variant_SideScrolling/AI",
			"Condemn/Variant_SideScrolling/Gameplay",
			"Condemn/Variant_SideScrolling/Interfaces",
			"Condemn/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
