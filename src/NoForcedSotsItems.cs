using BepInEx;
using EntityStates.FalseSonBoss;
using Logger;
using MiscFixes.Modules;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using RoR2.CharacterAI;
using RoR2.ContentManagement;
using RoR2BepInExPack.GameAssetPathsBetter;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace NoForcedSotsItems;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]

public class FS_AI_Fix : BaseUnityPlugin
{
	public const string PluginGUID = PluginAuthor + "." + PluginName;
	public const string PluginAuthor = "Onyx";
	public const string PluginName = "NoForcedSotsItems";
	public const string PluginVersion = "1.0.0";

	static BasicPickupDropTable dtChest = null;

	public void Awake()
	{
		Log.Init(Logger);
		
		AssetReferenceT<BasicPickupDropTable> droptable = new AssetReferenceT<BasicPickupDropTable>(RoR2_Base_Chest1.dtChest1_asset);
		AssetAsyncReferenceManager<BasicPickupDropTable>.LoadAsset(droptable).Completed += (x) =>
		{
			dtChest = x.Result;
		};

		IL.RoR2.PickupPickerController.GenerateOptionsFromDropTablePlusForcedStorm += GenerateOptionsFromDropTablePlusForcedStorm;
		On.EntityStates.Missions.GeodeSecretMission.GeodeSecretMissionRewardState.DropRewards += DropRewards;
	}

	private void DropRewards(On.EntityStates.Missions.GeodeSecretMission.GeodeSecretMissionRewardState.orig_DropRewards orig, EntityStates.Missions.GeodeSecretMission.GeodeSecretMissionRewardState self)
	{
		self.geodeSecretMissionController.rewardDropTable = dtChest;
		orig(self);
	}

	private void GenerateOptionsFromDropTablePlusForcedStorm(ILContext il)
	{
		ILCursor c = new ILCursor(il);

		if (c.TryGotoNext(MoveType.After,
				x => x.MatchLdcI4(0),
				x => x.MatchStloc(2)
			))
		{
			c.Emit(OpCodes.Ldc_I4, 420);
			c.Emit(OpCodes.Stloc_2);
		}
		else
		{
			Log.Error("IL Hook failed!");
		}
	}
}
