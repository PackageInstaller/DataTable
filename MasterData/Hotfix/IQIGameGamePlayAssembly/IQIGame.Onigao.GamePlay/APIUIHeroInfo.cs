using System.Collections.Generic;
using CfgTable;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIHeroInfo
{
	public static int EvolutionDelayTime = 1000;

	public static List<int> assetBarItems = new List<int> { 1 };

	private static readonly Dictionary<int, int> SoulHeroFormationPositions = new Dictionary<int, int>();

	public static readonly int[] BasicAttributeIds = new int[4] { 2, 3, 4, 5 };

	public static readonly int[] DetailAttributeIds = new int[10] { 2, 3, 4, 5, 6, 8, 10, 11, 12, 13 };

	public static readonly int[] UpLevelShowAttributeIds = new int[3] { 2, 3, 4 };

	public static readonly int NoticeCid_SuccesUpHeroSkill = 20030;

	public static readonly int NoticeCid_SameCidEquip = 20051;

	public static readonly int NoticeCid_WearOtherHeroEquip = 20052;

	public static readonly int NoticeCid_TakeOffAllEquipsAndPets = 20053;

	public static readonly int NoticeCid_TakeOffAllWhenNoWears = 20054;

	public static readonly int NoticeCid_UnlockByHeroLevel = 20055;

	public static readonly int NoticeCid_WearOtherHeroPet = 20056;

	public const float StartLoopTime = 2f;

	public const float EndLoopTime = 3f;

	public const float Duration = 5f;

	public const int FavorNotEnough = 20161;

	public static string ZeroHeroFateTrajectoryName = "0";

	private static string[][] HeroStarImages = new string[9][]
	{
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_01", "Evolution_Star_02_01", "Evolution_Star_02_01", "Evolution_Star_03_01" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_01", "Evolution_Star_02_01", "Evolution_Star_03_01" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_02", "Evolution_Star_02_01", "Evolution_Star_03_01" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_03", "Evolution_Star_02_01", "Evolution_Star_03_01" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_03", "Evolution_Star_02_02", "Evolution_Star_03_01" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_03", "Evolution_Star_02_03", "Evolution_Star_03_01" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_03", "Evolution_Star_02_03", "Evolution_Star_03_02" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_03", "Evolution_Star_02_03", "Evolution_Star_03_03" },
		new string[5] { "Evolution_Star_01_02", "Evolution_Star_01_02", "Evolution_Star_02_03", "Evolution_Star_02_03", "Evolution_Star_03_04" }
	};

	public const int MaxBigStarCount = 5;

	public const float ModelLayoutMoveDuration = 0.5f;

	public static string EvolutionFxPath = "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EvolutionInfo.prefab";

	public static int DefaultSkillCount => 4;

	public static int DefaultUpSkillSlot => 4;

	public static IReadOnlyList<int> UpLvCostItems => TableCenter.global.HeroUpLvCostItems;

	public static IReadOnlyList<int> UpLvCostMoney => TableCenter.global.HeroUpLvCostMoney;

	public static int OneUpHeroLvCostCount => 2;

	public static int MaxHeroEquipColumn => TableCenter.global.MaxHeroEquipColumn;

	public static IReadOnlyList<int> LimitLvUnlockHeroEquipColumns => TableCenter.global.LimitLvUnlockHeroEquipColumns;

	public static int LimitLvUnlockHeroPetColumn => TableCenter.global.LimitLvUnlockHeroPetColumn;

	public static void SortSoulHeroes(List<HeroData> heroes)
	{
		SoulHeroFormationPositions.Clear();
		FormationData defaultFormationData = GameDataCenter.PlayerData.formation.defaultFormationData;
		if (defaultFormationData != null)
		{
			foreach (KeyValuePair<int, FormationHeroData> hero in defaultFormationData.heroes)
			{
				if (hero.Value.cid > 0)
				{
					SoulHeroFormationPositions.set_Item(hero.Value.cid, hero.Key);
				}
			}
		}
		heroes.Sort(CompareSoulHero);
		SoulHeroFormationPositions.Clear();
	}

	private static int CompareSoulHero(HeroData left, HeroData right)
	{
		int num = (SoulHeroFormationPositions.TryGetValue(left.cid, out var value) ? value : int.MaxValue);
		int num2 = (SoulHeroFormationPositions.TryGetValue(right.cid, out var value2) ? value2 : int.MaxValue);
		if (num != num2)
		{
			return num.CompareTo(num2);
		}
		if (left.fightPower != right.fightPower)
		{
			return right.fightPower.CompareTo(left.fightPower);
		}
		return left.cid.CompareTo(right.cid);
	}

	public static string GetEvolutionUnlockEffectPath(int nodeIndex)
	{
		switch (nodeIndex)
		{
		case 1:
		case 3:
		case 5:
		case 8:
			return "Res/03_Prefabs/Effect/UI_Effect/FX_Start_01.prefab";
		case 2:
		case 4:
		case 6:
		case 7:
			return "Res/03_Prefabs/Effect/UI_Effect/FX_Start_02.prefab";
		default:
			return string.Empty;
		}
	}

	public static string ConvertRoman1To5(int num)
	{
		return num switch
		{
			0 => "0", 
			1 => "Ⅰ", 
			2 => "Ⅱ", 
			3 => "Ⅲ", 
			4 => "Ⅳ", 
			5 => "Ⅴ", 
			_ => "", 
		};
	}

	public static string GetAwakenLvImgPath(bool isNight, int num)
	{
		if (isNight)
		{
			return num switch
			{
				1 => "Res/05_Images/Sprite/UIHero/Awake_Num_1_2.png", 
				2 => "Res/05_Images/Sprite/UIHero/Awake_Num_2_2.png", 
				3 => "Res/05_Images/Sprite/UIHero/Awake_Num_3_2.png", 
				4 => "Res/05_Images/Sprite/UIHero/Awake_Num_4_2.png", 
				5 => "Res/05_Images/Sprite/UIHero/Awake_Num_5_2.png", 
				_ => "", 
			};
		}
		return num switch
		{
			1 => "Res/05_Images/Sprite/UIHero/Awake_Num_1_1.png", 
			2 => "Res/05_Images/Sprite/UIHero/Awake_Num_2_1.png", 
			3 => "Res/05_Images/Sprite/UIHero/Awake_Num_3_1.png", 
			4 => "Res/05_Images/Sprite/UIHero/Awake_Num_4_1.png", 
			5 => "Res/05_Images/Sprite/UIHero/Awake_Num_5_1.png", 
			_ => "", 
		};
	}

	public static string GetTabName(int tab)
	{
		return ((UIHeroInfoTabType)tab) switch
		{
			UIHeroInfoTabType.Overview => UIAPI.GetText(1000097), 
			UIHeroInfoTabType.Equip => UIAPI.GetText(1000098), 
			UIHeroInfoTabType.UpLevel => UIAPI.GetText(1000072), 
			UIHeroInfoTabType.UpStar => UIAPI.GetText(1000099), 
			UIHeroInfoTabType.Skill => UIAPI.GetText(1000100), 
			UIHeroInfoTabType.FateTrajectory => UIAPI.GetText(1000101), 
			_ => "", 
		};
	}

	public static string GetTabIconOff(int tab)
	{
		return ((UIHeroInfoTabType)tab) switch
		{
			UIHeroInfoTabType.Overview => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon01.png", 
			UIHeroInfoTabType.Equip => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon03.png", 
			UIHeroInfoTabType.UpLevel => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon05.png", 
			UIHeroInfoTabType.UpStar => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon07.png", 
			UIHeroInfoTabType.Skill => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon09.png", 
			UIHeroInfoTabType.FateTrajectory => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon11.png", 
			_ => "", 
		};
	}

	public static string GetTabIconOn(int tab)
	{
		return ((UIHeroInfoTabType)tab) switch
		{
			UIHeroInfoTabType.Overview => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon02.png", 
			UIHeroInfoTabType.Equip => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon04.png", 
			UIHeroInfoTabType.UpLevel => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon06.png", 
			UIHeroInfoTabType.UpStar => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon08.png", 
			UIHeroInfoTabType.Skill => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon10.png", 
			UIHeroInfoTabType.FateTrajectory => "Res/05_Images/Sprite/UIHero/HeroInfo_Icon12.png", 
			_ => "", 
		};
	}

	public static string GetTabEnName(int tab)
	{
		UIHeroInfoTabType uIHeroInfoTabType = (UIHeroInfoTabType)tab;
		return uIHeroInfoTabType switch
		{
			UIHeroInfoTabType.MaxLength => "", 
			UIHeroInfoTabType.Overview => "OVERVIEW", 
			UIHeroInfoTabType.Equip => "EQUIP", 
			UIHeroInfoTabType.UpLevel => "UPLEVEL", 
			UIHeroInfoTabType.UpStar => "UPSTAR", 
			UIHeroInfoTabType.Skill => "SKILL", 
			UIHeroInfoTabType.FateTrajectory => "FATETRAJECTORY", 
			_ => uIHeroInfoTabType.ToString(), 
		};
	}

	public static string GetTabPrefabAssetPath(int tab)
	{
		return ((UIHeroInfoTabType)tab) switch
		{
			UIHeroInfoTabType.Equip => "Res/03_Prefabs/UI/_HeroInfo/HeroEquip.prefab", 
			UIHeroInfoTabType.UpLevel => "Res/03_Prefabs/UI/_HeroInfo/HeroUpdate.prefab", 
			UIHeroInfoTabType.UpStar => "Res/03_Prefabs/UI/_HeroInfo/HeroEvolution.prefab", 
			UIHeroInfoTabType.Skill => "Res/03_Prefabs/UI/_HeroInfo/HeroSkill.prefab", 
			UIHeroInfoTabType.FateTrajectory => "Res/03_Prefabs/UI/_HeroInfo/HeroFateTrajectory.prefab", 
			_ => string.Empty, 
		};
	}

	public static string GetNextExpStr(int exp, bool isMax)
	{
		isMax = isMax || exp < 0;
		if (isMax)
		{
			return APICommon.GetMaxLabel();
		}
		return $"Next:{exp}";
	}

	public static string GetFeatureUnlockStr(int unlockStar)
	{
		return string.Format(UIAPI.GetText(1000102), unlockStar);
	}

	public static string GetFeatureUnlockedStr()
	{
		return UIAPI.GetText(1000103);
	}

	public static string GetAwakenLevelTitle(int awakenLv)
	{
		return string.Format(UIAPI.GetText(1000104), ConvertRoman1To5(awakenLv));
	}

	public static string GetAwakenUnlockSkin(string skinName)
	{
		return string.Format(UIAPI.GetText(1000105), skinName);
	}

	public static string GetAwakenUnlockSkill(string skinName)
	{
		return string.Format(UIAPI.GetText(1000106), skinName);
	}

	public static string GetStrUpHeroAwakenCondition(int maxHeorLv, bool isFinshedUp)
	{
		if (!isFinshedUp)
		{
			return string.Format(UIAPI.GetText(1000108), maxHeorLv);
		}
		return UIAPI.GetText(1000107);
	}

	public static string GetStrSkillType(int skillType)
	{
		return skillType switch
		{
			1 => UIAPI.GetText(1000109), 
			2 => UIAPI.GetText(1000110), 
			3 => UIAPI.GetText(1000111), 
			4 => UIAPI.GetText(1000112), 
			5 => UIAPI.GetText(1000241), 
			_ => "", 
		};
	}

	public static string GetStrUseSkillCost(int cost)
	{
		if (cost <= 0)
		{
			return UIAPI.GetText(1000040);
		}
		return $"<color=FFFFFF>{cost}</color>";
	}

	public static string GetStrUseSkillCooldown(int cooldown)
	{
		if (cooldown <= 0)
		{
			return UIAPI.GetText(1000040);
		}
		return $"<color=FFFFFF>{cooldown}</color>";
	}

	public static string GetStateStrUnlockSkill(int needHeroLv)
	{
		return string.Format(UIAPI.GetText(1000113), needHeroLv);
	}

	public static string GetStateStrMaxLv()
	{
		return UIAPI.GetText(1000114);
	}

	public static string GetStateStrUpSkill(int needHeroLv)
	{
		return string.Format(UIAPI.GetText(1000115), needHeroLv);
	}

	public static string GetStrSkillLevel(int level, bool isMax)
	{
		if (!isMax)
		{
			if (level <= 1)
			{
				return "0";
			}
			return $"+{level - 1}";
		}
		return APICommon.GetMaxLabel();
	}

	public static string GetSkillLevelStr(int level, bool isMax)
	{
		if (!isMax)
		{
			return $"{level}";
		}
		return APICommon.GetMaxLabel();
	}

	public static string GetHeroEquipColumnUnlockStr(int unlockLv)
	{
		return string.Format(UIAPI.GetText(1000116), unlockLv);
	}

	public static string GetHeroPetColumnUnlockStr(int unlockLv)
	{
		return string.Format(UIAPI.GetText(1000116), unlockLv);
	}

	public static string GetHeroFateTrajectoryStageUnlockStr(int unlockLv)
	{
		return string.Format(UIAPI.GetText(1000116), unlockLv);
	}

	public static string GetHeroTalentValue(int fateTrajectoryStage, int maxFateTrajectoryStage)
	{
		return $"<color=\"#54c5cf\">{fateTrajectoryStage}</color>-{maxFateTrajectoryStage}";
	}

	public static string GetHeroFateTrajectoryStageIcon(int stage)
	{
		switch (stage)
		{
		case 1:
		case 7:
		case 13:
		case 19:
		case 25:
			return "Res/05_Images/Sprite/UIHero/HeroFateTrajectory_Icon02.png";
		case 2:
		case 8:
		case 14:
		case 20:
		case 26:
			return "Res/05_Images/Sprite/UIHero/HeroFateTrajectory_Icon02.png";
		case 3:
		case 9:
		case 15:
		case 21:
		case 27:
			return "Res/05_Images/Sprite/UIHero/HeroFateTrajectory_Icon02.png";
		case 4:
		case 10:
		case 16:
		case 22:
		case 28:
			return "Res/05_Images/Sprite/UIHero/HeroFateTrajectory_Icon02.png";
		case 5:
		case 11:
		case 17:
		case 23:
		case 29:
			return "Res/05_Images/Sprite/UIHero/HeroFateTrajectory_Icon02.png";
		case 6:
		case 12:
		case 18:
		case 24:
		case 30:
			return "Res/05_Images/Sprite/UIHero/HeroFateTrajectory_Icon02.png";
		default:
			return "Res/05_Images/Sprite/UIHero/HeroFateTrajectory_Icon02.png";
		}
	}

	public static string GetHeroFateTrajectoryUpdateName(int stage)
	{
		return UIAPI.GetText(1000072);
	}

	public static string GetHeroFeatureIcon(int star)
	{
		return star switch
		{
			0 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon00.png", 
			1 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon01.png", 
			2 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon01.png", 
			3 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon02.png", 
			4 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon02.png", 
			5 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon03.png", 
			6 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon03.png", 
			7 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon03.png", 
			8 => "Res/05_Images/Sprite/UIHero/UIHeroInfoFeature_Icon04.png", 
			_ => "", 
		};
	}

	public static string GetHeroSkillPreviewTips(int skillLv)
	{
		if (skillLv <= 0)
		{
			return "";
		}
		return string.Format(UIAPI.GetText(1000117), skillLv);
	}

	public static string GetHeroClassTypeIcon(HeroClassType classType)
	{
		return classType switch
		{
			HeroClassType.Tank => "Res/05_Images/Sprite/Icon_Type/FormationIcon_04.png", 
			HeroClassType.DPS => "Res/05_Images/Sprite/Icon_Type/FormationIcon_06.png", 
			HeroClassType.Support => "Res/05_Images/Sprite/Icon_Type/FormationIcon_05.png", 
			_ => "", 
		};
	}

	public static EHeroInfoBGEffectType GetHeroInfoBgType(UIHeroInfoTabType pageType)
	{
		switch (pageType)
		{
		case UIHeroInfoTabType.Overview:
		case UIHeroInfoTabType.UpLevel:
		case UIHeroInfoTabType.Skill:
			return EHeroInfoBGEffectType.Blue;
		case UIHeroInfoTabType.Equip:
		case UIHeroInfoTabType.UpStar:
		case UIHeroInfoTabType.FateTrajectory:
			return EHeroInfoBGEffectType.Red;
		default:
			return EHeroInfoBGEffectType.Red;
		}
	}

	public static string GetHeroFateTrajectoryFavorStr(int curFavor, int targetFavor)
	{
		return $"<color=#FFC1E3>{curFavor}</color><color=#FFFEFE><size=48>/{targetFavor}</size></color>";
	}

	public static string GetHeroFateEffectPath()
	{
		return "Res/03_Prefabs/Effect/UI_Effect/FX_UI_Yuangui_01.prefab";
	}

	public static bool IsShowPointEffect(int stage)
	{
		if (stage % 6 == 1)
		{
			return true;
		}
		return false;
	}

	public static string[] GetHeroStarImages(int star)
	{
		return HeroStarImages[star];
	}

	public static Vector2 GetTabMiniL2DPos(UIHeroInfoTabType tab)
	{
		return tab switch
		{
			UIHeroInfoTabType.Equip => new Vector2(-800f, 0f), 
			UIHeroInfoTabType.Skill => new Vector2(-900f, 0f), 
			UIHeroInfoTabType.FateTrajectory => new Vector2(-450f, 0f), 
			_ => new Vector2(-800f, 0f), 
		};
	}
}
