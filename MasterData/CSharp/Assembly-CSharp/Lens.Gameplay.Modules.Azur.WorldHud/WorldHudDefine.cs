using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public static class WorldHudDefine
{
	public enum EWorldHudType
	{
		None = 0,
		CommonImage = 1,
		NetuarlAreaBar = 10000,
		NameBar = 20000,
		FunctionType = 20001,
		Level = 20002,
		Emoji = 20003,
		FloatingBar = 20004,
		StaminaChest = 20005,
		Alert = 20006,
		HomeBuildProduct = 20007,
		HomeBuildName = 20008,
		Satiety = 20009,
		Puzzle = 20010,
		TaskTip = 20011,
		SingleImage = 20012,
		MsgBubble = 20013,
		BubbleIcon = 20014,
		HomePet = 20015,
		ScanModule = 20016,
		ScanPetInfo = 20017,
		BubbleIconRestoration = 20020,
		Special = 20018,
		HomeRoleDailyTopic = 20036,
		HomeDorm = 20037,
		KiboCaressFavorUp = 20039,
		RogueTransfer = 20040,
		HeroExp = 21000,
		HeroFavor = 21001,
		HeroOverHurt = 21002,
		EntityBuff = 22000,
		EmotionBubble = 22001,
		WorldTip = 22002,
		DebugRandomEvent = 30000,
		SheldBar = 30001,
		KiboDuel = 20030,
		ArealLevelConter = 20031,
		KiboDuelGroup = 20041,
		KiboDuelPvpCenter = 20051,
		HomePetEat = 20061,
		ItemAlert = 20071,
		CatchSpecial = 22003,
		CatchReject = 22004
	}

	public enum EHudHideReason
	{
		Common,
		HudSysHideAll,
		OutOfAOI,
		AllChildHide,
		EntityInvalid,
		MonsterManagerHide,
		UITraceHide,
		InteractSystem,
		EnterOverHurtState,
		BubbleMsgDuration,
		NotSatisfyCondition,
		SlotHide,
		BuildEditing,
		NoAlert,
		ExpAnimEnd,
		EomtionPlayEnd,
		HatchGetPet,
		DebugMode,
		NestCoopCatch,
		Blueprint,
		SpecialMonsterMeet,
		PetCatch,
		NotSpecialMonster,
		CanCatchMonster,
		TaskDeleteNpc,
		StopRefresh,
		MainScreenSpecialKibo
	}

	public interface IUserTokenData
	{
	}

	public const int INVALID_UUID = -1;

	public const int INVALID_CONFIG_ID = -1;

	public const float HUD_MIN_ALPHA_DISTANCE_SQR = 0.5625f;

	public const float HUD_MIN_HIDE_DISTANCE_SQR = 4.6225004f;

	public const float HUD_LOD1_DISTANCE_SQR = 25f;

	public const float HUD_SHOW_DISTANCE_SQR = 324f;

	public const float HUD_HIDE_DISTANCE_SQR = 400f;

	public const float HUD_FIRST_REGISTER_SQR = 484f;

	public static readonly Dictionary<EWorldHudType, string> ResourcePath = new Dictionary<EWorldHudType, string>
	{
		{
			EWorldHudType.NetuarlAreaBar,
			"Program/World/KiBoDuel/pre_kiboduelNeutralArea_bar.prefab"
		},
		{
			EWorldHudType.CommonImage,
			"Program/World/Common/pre_commonImg.prefab"
		},
		{
			EWorldHudType.NameBar,
			"Program/HudMsg/pre_hudMsgRoot_name.prefab"
		},
		{
			EWorldHudType.Level,
			"Program/HudMsg/pre_hudMsgRoot_level.prefab"
		},
		{
			EWorldHudType.Emoji,
			"Program/HudMsg/pre_hudMsgRoot_emoji.prefab"
		},
		{
			EWorldHudType.StaminaChest,
			"Program/HudMsg/pre_hudMsgRoot_staminaChest.prefab"
		},
		{
			EWorldHudType.RogueTransfer,
			"Program/HudMsg/pre_hudMsgRoot_rogueTransfer.prefab"
		},
		{
			EWorldHudType.Alert,
			"Program/HudMsg/pre_hudMsgRoot_alert.prefab"
		},
		{
			EWorldHudType.FloatingBar,
			"Program/HudMsg/pre_hudMsgRoot_healthbar.prefab"
		},
		{
			EWorldHudType.HomeBuildProduct,
			"Program/HudMsg/pre_hudMsgRoot_homeBuildProduct.prefab"
		},
		{
			EWorldHudType.HomeBuildName,
			"Program/HudMsg/pre_hudMsgRoot_homeBuildName.prefab"
		},
		{
			EWorldHudType.Satiety,
			"Program/HudMsg/pre_hudMsgRoot_satiety.prefab"
		},
		{
			EWorldHudType.Puzzle,
			"Program/HudMsg/pre_hudMsgRoot_puzzle.prefab"
		},
		{
			EWorldHudType.Special,
			"Program/HudMsg/pre_hudMsgRoot_special.prefab"
		},
		{
			EWorldHudType.FunctionType,
			"Program/HudMsg/pre_hudMsgRoot_functionType.prefab"
		},
		{
			EWorldHudType.TaskTip,
			"Program/HudMsg/pre_hudMsgRoot_taskTip.prefab"
		},
		{
			EWorldHudType.SingleImage,
			"Program/World/Common/pre_commonImg.prefab"
		},
		{
			EWorldHudType.MsgBubble,
			"Program/HudMsg/pre_bubbleMsg.prefab"
		},
		{
			EWorldHudType.BubbleIcon,
			"Program/HudMsg/pre_bubbleIcon.prefab"
		},
		{
			EWorldHudType.BubbleIconRestoration,
			"Program/HudMsg/pre_bubbleIconRestoration.prefab"
		},
		{
			EWorldHudType.HomePet,
			"Program/HudMsg/pre_hudMsgRoot_homePet.prefab"
		},
		{
			EWorldHudType.HomePetEat,
			"Program/HudMsg/pre_hudMsgRoot_homePetEat.prefab"
		},
		{
			EWorldHudType.DebugRandomEvent,
			"Program/HudMsg/pre_hudMsgRoot_name.prefab"
		},
		{
			EWorldHudType.ScanModule,
			"Program/HudMsg/pre_hudMsgRoot_scanTip.prefab"
		},
		{
			EWorldHudType.ScanPetInfo,
			"Program/HudMsg/pre_hudMsgRoot_scanPetInfo.prefab"
		},
		{
			EWorldHudType.HeroExp,
			"Program/HudMsg/pre_hudMsgRoot_HeroExp.prefab"
		},
		{
			EWorldHudType.HeroFavor,
			"Program/HudMsg/pre_hudMsgRoot_HeroFavor.prefab"
		},
		{
			EWorldHudType.HeroOverHurt,
			"Program/HudMsg/pre_hudMsgRoot_rescueBar.prefab"
		},
		{
			EWorldHudType.EntityBuff,
			"Program/HudMsg/pre_hudMsgRoot_entityBuff.prefab"
		},
		{
			EWorldHudType.HomeRoleDailyTopic,
			"Program/HudMsg/pre_hudMsgRoot_homeDormRoleDailyTopic.prefab"
		},
		{
			EWorldHudType.HomeDorm,
			"Program/HudMsg/pre_hudMsgRoot_homeDorm.prefab"
		},
		{
			EWorldHudType.KiboCaressFavorUp,
			"Program/HudMsg/pre_hudMsgRoot_kiboCaressFavorUp.prefab"
		},
		{
			EWorldHudType.EmotionBubble,
			"Program/HudMsg/pre_hudMsgRoot_emotion.prefab"
		},
		{
			EWorldHudType.WorldTip,
			"Program/HudMsg/pre_hudMsgRoot_playerAlert.prefab"
		},
		{
			EWorldHudType.KiboDuel,
			"Program/HudMsg/pre_hudMsgRoot_kiboDuel.prefab"
		},
		{
			EWorldHudType.ArealLevelConter,
			"Program/HudMsg/pre_hudMsgRoot_kiboDuelArealLevel.prefab"
		},
		{
			EWorldHudType.KiboDuelGroup,
			"Program/HudMsg/pre_hudMsgRoot_kiboDuelGroup.prefab"
		},
		{
			EWorldHudType.SheldBar,
			"Program/HudMsg/pre_hudMsgRoot_battleBar400011.prefab"
		},
		{
			EWorldHudType.KiboDuelPvpCenter,
			"Program/HudMsg/pre_hudMsgRoot_kiboDuelPvpCenter.prefab"
		},
		{
			EWorldHudType.ItemAlert,
			"Program/HudMsg/pre_hudMsgRoot_itemAlert.prefab"
		},
		{
			EWorldHudType.CatchSpecial,
			"UI/CommonPrefabs/tag_kibo_Special2.prefab"
		},
		{
			EWorldHudType.CatchReject,
			"Program/Battle/3DUI/Catch/pre_battle_catch_reject.prefab"
		}
	};

	public static readonly Dictionary<EWorldHudType, Type> HudDataType = new Dictionary<EWorldHudType, Type>
	{
		{
			EWorldHudType.NetuarlAreaBar,
			typeof(KiboDuelAreaHudData)
		},
		{
			EWorldHudType.CommonImage,
			typeof(CommonImgData)
		},
		{
			EWorldHudType.SingleImage,
			typeof(CommonImgData)
		}
	};

	public static readonly Dictionary<EWorldHudType, Type> HudViewType = new Dictionary<EWorldHudType, Type>
	{
		{
			EWorldHudType.NetuarlAreaBar,
			typeof(KiboDuelAreaHudView)
		},
		{
			EWorldHudType.CommonImage,
			typeof(CommonImgView)
		},
		{
			EWorldHudType.NameBar,
			typeof(HudSysView)
		},
		{
			EWorldHudType.Level,
			typeof(HudSysView)
		},
		{
			EWorldHudType.Emoji,
			typeof(HudSysView)
		},
		{
			EWorldHudType.StaminaChest,
			typeof(HudSysView)
		},
		{
			EWorldHudType.RogueTransfer,
			typeof(RogueTransferView)
		},
		{
			EWorldHudType.Alert,
			typeof(HudSysView)
		},
		{
			EWorldHudType.FloatingBar,
			typeof(HudSysView)
		},
		{
			EWorldHudType.HomeBuildProduct,
			typeof(HudSysView)
		},
		{
			EWorldHudType.HomeBuildName,
			typeof(HudSysView)
		},
		{
			EWorldHudType.Satiety,
			typeof(HudSysView)
		},
		{
			EWorldHudType.Puzzle,
			typeof(HudSysView)
		},
		{
			EWorldHudType.Special,
			typeof(HudSysView)
		},
		{
			EWorldHudType.FunctionType,
			typeof(HudSysView)
		},
		{
			EWorldHudType.TaskTip,
			typeof(HudSysView)
		},
		{
			EWorldHudType.SingleImage,
			typeof(CommonImgView)
		},
		{
			EWorldHudType.MsgBubble,
			typeof(BubbleMsgView)
		},
		{
			EWorldHudType.BubbleIcon,
			typeof(BubbleIcon)
		},
		{
			EWorldHudType.BubbleIconRestoration,
			typeof(BubbleIconRestoration)
		},
		{
			EWorldHudType.HomePet,
			typeof(HudSysView)
		},
		{
			EWorldHudType.HomePetEat,
			typeof(HudSysView)
		},
		{
			EWorldHudType.DebugRandomEvent,
			typeof(HudSysView)
		},
		{
			EWorldHudType.ScanModule,
			typeof(HudSysView)
		},
		{
			EWorldHudType.ScanPetInfo,
			typeof(HudSysView)
		},
		{
			EWorldHudType.HeroExp,
			typeof(HeroExpChangeView)
		},
		{
			EWorldHudType.HeroFavor,
			typeof(HeroFavorChangeView)
		},
		{
			EWorldHudType.HeroOverHurt,
			typeof(HudSysView)
		},
		{
			EWorldHudType.EntityBuff,
			typeof(EntityBuffChangeView)
		},
		{
			EWorldHudType.HomeRoleDailyTopic,
			typeof(HudSysView)
		},
		{
			EWorldHudType.HomeDorm,
			typeof(HomeDormView)
		},
		{
			EWorldHudType.KiboCaressFavorUp,
			typeof(HudSysView)
		},
		{
			EWorldHudType.EmotionBubble,
			typeof(HudSysView)
		},
		{
			EWorldHudType.WorldTip,
			typeof(HudSysView)
		},
		{
			EWorldHudType.KiboDuel,
			typeof(HudSysView)
		},
		{
			EWorldHudType.KiboDuelGroup,
			typeof(HudSysView)
		},
		{
			EWorldHudType.ArealLevelConter,
			typeof(KiboDuelAreaLevelConterView)
		},
		{
			EWorldHudType.SheldBar,
			typeof(HudSysView)
		},
		{
			EWorldHudType.KiboDuelPvpCenter,
			typeof(HudSysView)
		},
		{
			EWorldHudType.ItemAlert,
			typeof(HudSysView)
		},
		{
			EWorldHudType.CatchSpecial,
			typeof(HudSysView)
		},
		{
			EWorldHudType.CatchReject,
			typeof(HudSysView)
		}
	};

	private static readonly Dictionary<EWorldHudType, int> HudSysDefaultConfigMap = new Dictionary<EWorldHudType, int>
	{
		{
			EWorldHudType.NameBar,
			20000
		},
		{
			EWorldHudType.FunctionType,
			20001
		},
		{
			EWorldHudType.Level,
			20002
		},
		{
			EWorldHudType.Emoji,
			20003
		},
		{
			EWorldHudType.FloatingBar,
			20004
		},
		{
			EWorldHudType.StaminaChest,
			20005
		},
		{
			EWorldHudType.Alert,
			20006
		},
		{
			EWorldHudType.HomeBuildProduct,
			20007
		},
		{
			EWorldHudType.HomeBuildName,
			20008
		},
		{
			EWorldHudType.Satiety,
			20009
		},
		{
			EWorldHudType.Puzzle,
			20010
		},
		{
			EWorldHudType.Special,
			20018
		},
		{
			EWorldHudType.TaskTip,
			20011
		},
		{
			EWorldHudType.SingleImage,
			20012
		},
		{
			EWorldHudType.MsgBubble,
			20013
		},
		{
			EWorldHudType.ScanModule,
			20016
		},
		{
			EWorldHudType.ScanPetInfo,
			20017
		},
		{
			EWorldHudType.HeroExp,
			21000
		},
		{
			EWorldHudType.HeroFavor,
			21001
		},
		{
			EWorldHudType.HeroOverHurt,
			21002
		},
		{
			EWorldHudType.HomeRoleDailyTopic,
			20036
		},
		{
			EWorldHudType.HomeDorm,
			20037
		},
		{
			EWorldHudType.KiboCaressFavorUp,
			20039
		},
		{
			EWorldHudType.EmotionBubble,
			22001
		},
		{
			EWorldHudType.WorldTip,
			22002
		},
		{
			EWorldHudType.KiboDuel,
			20030
		},
		{
			EWorldHudType.KiboDuelGroup,
			20041
		},
		{
			EWorldHudType.RogueTransfer,
			20040
		},
		{
			EWorldHudType.ArealLevelConter,
			20031
		},
		{
			EWorldHudType.SheldBar,
			30001
		},
		{
			EWorldHudType.HomePetEat,
			20061
		},
		{
			EWorldHudType.ItemAlert,
			20071
		}
	};

	public static bool GetHudTypeDefaultConfig(EWorldHudType type, out int configId)
	{
		configId = -1;
		if (HudSysDefaultConfigMap.ContainsKey(type))
		{
			configId = HudSysDefaultConfigMap.get_Item(type);
			if (TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId).id != 0)
			{
				return true;
			}
		}
		return false;
	}
}
