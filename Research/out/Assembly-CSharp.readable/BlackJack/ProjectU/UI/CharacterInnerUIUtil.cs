using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class CharacterInnerUIUtil
{
	private static string[] s_typeStrs = null;

	public static readonly string selfPointPath = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/Wunei-Yunhun1Rubao.png@Wunei-Yunhun1Rubao";

	public static readonly string commonPointPath = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/Wunei-Yunhun2Rubao.png@Wunei-Yunhun2Rubao";

	public static readonly string metalPath = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroWuNeiImage_ABS/Wunei-Metal.png@Wunei-Metal";

	public static readonly string weaponBreakPath = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroWuNeiImage_ABS/Wunei-WeaponBreak.png@Wunei-WeaponBreak";

	public static readonly string attributePath = "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroWuNeiImage_ABS/Wunei-WAtttack.png@Wunei-WAtttack";

	public static int InnerPointItemId = 400000004;

	public static int CommonInnerPointItemId = 400000003;

	public static readonly List<ConfigDataInnerPowerUnitInfo> EmptyInnerPowerUnits = new List<ConfigDataInnerPowerUnitInfo>();

	public static readonly string[] TypeStateNames = new string[5] { "Shen", "Mo", "Xun", "Lie", "Hun" };

	public static List<Image> ImageList = new List<Image>();

	public static readonly Color32[] TypeColors = new Color32[5]
	{
		new Color32(254, 242, 142, byte.MaxValue),
		new Color32(162, 241, 250, byte.MaxValue),
		new Color32(222, 218, 206, byte.MaxValue),
		new Color32(251, 151, 120, byte.MaxValue),
		new Color32(142, 254, 198, byte.MaxValue)
	};

	public static readonly Color32[] TypeGrowColors = new Color32[5]
	{
		new Color32(199, 177, 1, 150),
		new Color32(0, 149, byte.MaxValue, 150),
		new Color32(159, 159, 159, 150),
		new Color32(167, 19, 9, 150),
		new Color32(9, 167, 75, 150)
	};

	public static readonly Color32 TextActiveColor = new Color32(120, 84, 66, byte.MaxValue);

	public static readonly Color32 TextNoActiveColor = new Color32(197, 182, 140, byte.MaxValue);

	public static readonly Color32 LineNoActiveColor = new Color32(149, 149, 149, byte.MaxValue);

	private static readonly List<ConfigDataInnerPowerUnitInfo> InnerPowerUnits = new List<ConfigDataInnerPowerUnitInfo>();

	private static readonly List<InnerPowerSkillInfo> InnerDSkillList = new List<InnerPowerSkillInfo>();

	private static readonly List<InnerDSkillInfo> InnerDSkillInfoList = new List<InnerDSkillInfo>();

	private static ItemInfo m_innerPointItemInfo = null;

	private static ItemInfo m_commoninnerPointItemInfo = null;

	public static string[] TypeStrs
	{
		get
		{
			if (s_typeStrs == null)
			{
				s_typeStrs = new string[5];
				s_typeStrs[0] = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerTypeShen);
				s_typeStrs[1] = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerTypeMo);
				s_typeStrs[2] = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerTypeXun);
				s_typeStrs[3] = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerTypeLie);
				s_typeStrs[4] = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerTypeHun);
			}
			return s_typeStrs;
		}
	}

	public static List<ConfigDataInnerPowerUnitInfo> GetInnerPowerUnitInfos(int p1, InnerPowerBranch p2 = InnerPowerBranch.InnerPowerBranch_Unknow, bool p3 = false)
	{
		List<ConfigDataInnerPowerUnitInfo> emptyInnerPowerUnits = EmptyInnerPowerUnits;
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null)
		{
			return emptyInnerPowerUnits;
		}
		if (p2 != InnerPowerBranch.InnerPowerBranch_Unknow && !configDataInnerPowerInfo.Branch2Units.ContainsKey(p2))
		{
			return emptyInnerPowerUnits;
		}
		emptyInnerPowerUnits = (p3 ? new List<ConfigDataInnerPowerUnitInfo>() : InnerPowerUnits);
		emptyInnerPowerUnits.Clear();
		if (configDataInnerPowerInfo.Branch2Units.ContainsKey(p2))
		{
			emptyInnerPowerUnits.AddRange(configDataInnerPowerInfo.Branch2Units.get_Item(p2));
		}
		else
		{
			foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in configDataInnerPowerInfo.Branch2Units)
			{
				emptyInnerPowerUnits.AddRange(branch2Unit.Value);
			}
		}
		return emptyInnerPowerUnits;
	}

	public static ConfigDataInnerPowerUnitInfo GetInnerPowerUnitInfoByWeaponLevel(int p1, int p2, InnerPowerBranch p3 = InnerPowerBranch.InnerPowerBranch_Main)
	{
		List<ConfigDataInnerPowerUnitInfo> innerPowerUnitInfos = GetInnerPowerUnitInfos(p1, p3);
		innerPowerUnitInfos.Sort((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo, ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo2) =>
		{
			if (configDataInnerPowerUnitInfo == configDataInnerPowerUnitInfo2)
			{
				return 0;
			}
			return (configDataInnerPowerUnitInfo.WeaponLevel == configDataInnerPowerUnitInfo2.WeaponLevel) ? (configDataInnerPowerUnitInfo.NeedCharLevel - configDataInnerPowerUnitInfo2.NeedCharLevel) : (configDataInnerPowerUnitInfo.WeaponLevel - configDataInnerPowerUnitInfo2.WeaponLevel);
		});
		for (int num = 0; num < innerPowerUnitInfos.Count; num++)
		{
			if (innerPowerUnitInfos.get_Item(num).UnitType == InnerPowerUnitType.InnerPowerUnitType_WeaponLevel && innerPowerUnitInfos.get_Item(num).WeaponLevel >= p2)
			{
				return innerPowerUnitInfos.get_Item(num);
			}
		}
		return null;
	}

	public static int GetCurInnerLevel(int p1, InnerPowerBranch p2)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p2))
		{
			return 0;
		}
		if (staticActor == null)
		{
			return configDataInnerPowerInfo.Branch2Units.get_Item(p2).Count;
		}
		int curLevel = staticActor._0024xMd(p2);
		return configDataInnerPowerInfo.Branch2Units.get_Item(p2).FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.NeedCharLevel == curLevel) + 1;
	}

	public static int GetInnerLevel(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(p1, p2);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch))
		{
			return 0;
		}
		return configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch).FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.ID == p2.ID) + 1;
	}

	public static int GetInnerLevel(int p1, InnerPowerBranch p2, int p3)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p2))
		{
			return 0;
		}
		return configDataInnerPowerInfo.Branch2Units.get_Item(p2).FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.NeedCharLevel == p3) + 1;
	}

	public static bool IsNextInnerUnit(int p1, InnerPowerBranch p2, ConfigDataInnerPowerUnitInfo p3)
	{
		if (GetInnerPowerBranch(p1, p3) != p2)
		{
			return false;
		}
		return GetCurInnerLevel(p1, p2) + 1 == GetInnerLevel(p1, p3);
	}

	public static bool IsInnerUnitLock(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(p1, p2);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch))
		{
			return false;
		}
		return GetCurInnerLevel(p1, innerPowerBranch) < GetInnerLevel(p1, p2);
	}

	public static ConfigDataInnerPowerUnitInfo GetPrevUnit(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(p1, p2);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch))
		{
			return null;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch);
		int num = list.FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.ID == p2.ID);
		if (num <= 0)
		{
			return null;
		}
		return list.get_Item(num - 1);
	}

	public static ConfigDataInnerPowerUnitInfo GetMainLastUnit(int p1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(InnerPowerBranch.InnerPowerBranch_Main))
		{
			return null;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Main);
		return list.get_Item(list.Count - 1);
	}

	public static ConfigDataInnerPowerUnitInfo GetFirstUnactivedUnit(int p1, InnerPowerBranch p2)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p2))
		{
			return null;
		}
		if (staticActor == null)
		{
			return null;
		}
		int num = staticActor._0024xMd(p2);
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(p2);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).NeedCharLevel > num)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public static InnerPowerType GetInnerPowerType(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null)
		{
			return InnerPowerType.InnerPowerType_Unknow;
		}
		return GetInnerPowerBranch(p1, p2) switch
		{
			InnerPowerBranch.InnerPowerBranch_Main => configDataInnerPowerInfo.Main, 
			InnerPowerBranch.InnerPowerBranch_Support1 => configDataInnerPowerInfo.Support1, 
			InnerPowerBranch.InnerPowerBranch_Support2 => configDataInnerPowerInfo.Support2, 
			_ => InnerPowerType.InnerPowerType_Unknow, 
		};
	}

	public static InnerPowerType GetInnerPowerType(int p1, InnerPowerBranch p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null)
		{
			return InnerPowerType.InnerPowerType_Unknow;
		}
		return p2 switch
		{
			InnerPowerBranch.InnerPowerBranch_Main => configDataInnerPowerInfo.Main, 
			InnerPowerBranch.InnerPowerBranch_Support1 => configDataInnerPowerInfo.Support1, 
			InnerPowerBranch.InnerPowerBranch_Support2 => configDataInnerPowerInfo.Support2, 
			_ => InnerPowerType.InnerPowerType_Unknow, 
		};
	}

	public static InnerPowerBranch GetInnerPowerBranch(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || p2 == null)
		{
			return InnerPowerBranch.InnerPowerBranch_Unknow;
		}
		if (p2 == configDataInnerPowerInfo.AwakenUnit)
		{
			return InnerPowerBranch.InnerPowerBranch_Main;
		}
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in configDataInnerPowerInfo.Branch2Units)
		{
			if (branch2Unit.Value.Contains(p2))
			{
				return branch2Unit.Key;
			}
		}
		return InnerPowerBranch.InnerPowerBranch_Unknow;
	}

	public static bool IsInnerBranchLock(int p1, InnerPowerBranch p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		if (configDataInnerPowerInfo == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p2))
		{
			return true;
		}
		if (staticActor == null)
		{
			return false;
		}
		int num = staticActor._0024xMd(p2);
		int p3 = 0;
		if (num < configDataInnerPowerInfo.Branch2Units.get_Item(p2).get_Item(0).NeedCharLevel)
		{
			return !staticActor._0024YMd(p2, out p3);
		}
		return false;
	}

	public static InnerPowerUnitTypeWrap GetInnerTypeWrap(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		if (p2 == null)
		{
			return InnerPowerUnitTypeWrap.Error;
		}
		if (GetInnerSkill(p1, p2) != null)
		{
			return InnerPowerUnitTypeWrap.SSKILL;
		}
		if (p2.UnitType == InnerPowerUnitType.InnerPowerUnitType_Buff)
		{
			return InnerPowerUnitTypeWrap.Buff;
		}
		if (p2.UnitType == InnerPowerUnitType.InnerPowerUnitType_BattleAssist)
		{
			return InnerPowerUnitTypeWrap.BattleAssit;
		}
		if (p2.UnitType == InnerPowerUnitType.InnerPowerUnitType_PropertyExt)
		{
			return InnerPowerUnitTypeWrap.PropertyExt;
		}
		if (p2.UnitType == InnerPowerUnitType.InnerPowerUnitType_WeaponLevel)
		{
			return InnerPowerUnitTypeWrap.WeaponLevel;
		}
		return InnerPowerUnitTypeWrap.Property;
	}

	public static InnerPowerSkillInfo GetInnerSkill(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(p1, p2);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Unknow || configDataInnerPowerInfo.Skills == null)
		{
			return null;
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Main && skill.Main == p2.NeedCharLevel && skill.S1 == 0 && skill.S2 == 0)
			{
				return skill;
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support1 && skill.S1 == p2.NeedCharLevel && skill.Main == 0 && skill.S2 == 0)
			{
				return skill;
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support2 && skill.S2 == p2.NeedCharLevel && skill.Main == 0 && skill.S1 == 0)
			{
				return skill;
			}
		}
		return null;
	}

	public static InnerPowerSkillInfo GetInnerSkill(int p1, int p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null)
		{
			return null;
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (skill.Id == p2)
			{
				return skill;
			}
		}
		return null;
	}

	public static bool HaveLearnedInnerSkill(int p1, int p2)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		if (staticActor == null)
		{
			return true;
		}
		InnerPowerSkillInfo innerSkill = GetInnerSkill(p1, p2);
		if (innerSkill == null)
		{
			return false;
		}
		if ((innerSkill.Main > 0 && staticActor._0024xMd(InnerPowerBranch.InnerPowerBranch_Main) < innerSkill.Main) || (innerSkill.S1 > 0 && staticActor._0024xMd(InnerPowerBranch.InnerPowerBranch_Support1) < innerSkill.S1) || (innerSkill.S2 > 0 && staticActor._0024xMd(InnerPowerBranch.InnerPowerBranch_Support2) < innerSkill.S2))
		{
			return false;
		}
		return true;
	}

	public static void GetInnerDSkill(int p1, ConfigDataInnerPowerUnitInfo p2, List<InnerPowerSkillInfo> p3)
	{
		p3?.Clear();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(p1, p2);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Unknow || configDataInnerPowerInfo.Skills == null)
		{
			return;
		}
		if (p3 == null)
		{
			p3 = new List<InnerPowerSkillInfo>();
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Main && skill.Main == p2.NeedCharLevel && (skill.S1 > 0 || skill.S2 > 0))
			{
				p3.Add(skill);
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support1 && skill.S1 == p2.NeedCharLevel && (skill.Main > 0 || skill.S2 > 0))
			{
				p3.Add(skill);
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support2 && skill.S2 == p2.NeedCharLevel && (skill.Main > 0 || skill.S1 > 0))
			{
				p3.Add(skill);
			}
		}
	}

	public static InnerPowerSkillInfo GetInnerDSkill(int p1, InnerPowerBranch p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || p2 == InnerPowerBranch.InnerPowerBranch_Unknow || configDataInnerPowerInfo.Skills == null)
		{
			return null;
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (p2 == InnerPowerBranch.InnerPowerBranch_Main && skill.Main > 0 && (skill.S1 > 0 || skill.S2 > 0))
			{
				return skill;
			}
			if (p2 == InnerPowerBranch.InnerPowerBranch_Support1 && skill.S1 > 0 && (skill.Main > 0 || skill.S2 > 0))
			{
				return skill;
			}
			if (p2 == InnerPowerBranch.InnerPowerBranch_Support2 && skill.S2 > 0 && (skill.Main > 0 || skill.S1 > 0))
			{
				return skill;
			}
		}
		return null;
	}

	public static List<InnerDSkillInfo> GetInnerDSkillInfos(int p1, InnerPowerSkillInfo p2, bool p3 = false)
	{
		List<InnerDSkillInfo> list = (p3 ? new List<InnerDSkillInfo>() : InnerDSkillInfoList);
		list.Clear();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (p2 != null && configDataInnerPowerInfo != null)
		{
			if (p2.Main > 0)
			{
				list.Add(new InnerDSkillInfo(p1, p2.Main, configDataInnerPowerInfo.Main, InnerPowerBranch.InnerPowerBranch_Main));
			}
			if (p2.S1 > 0)
			{
				list.Add(new InnerDSkillInfo(p1, p2.S1, configDataInnerPowerInfo.Support1, InnerPowerBranch.InnerPowerBranch_Support1));
			}
			if (p2.S2 > 0)
			{
				list.Add(new InnerDSkillInfo(p1, p2.S2, configDataInnerPowerInfo.Support2, InnerPowerBranch.InnerPowerBranch_Support2));
			}
		}
		return list;
	}

	public static void GetInnerDSkillServerInfo(int p1, InnerPowerSkillInfo p2, out bool p3, out bool p4)
	{
		p3 = false;
		p4 = false;
		List<InnerDSkillInfo> innerDSkillInfos = GetInnerDSkillInfos(p1, p2);
		if (innerDSkillInfos.Count < 1)
		{
			return;
		}
		p3 = true;
		p4 = true;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		bool flag = true;
		bool flag2 = true;
		foreach (InnerDSkillInfo item in innerDSkillInfos)
		{
			flag = staticActor == null || item.InnerInfo == null || staticActor._0024xMd(item.InnerBranch) >= item.InnerInfo.NeedCharLevel;
			flag2 = staticActor == null || (staticActor._0024YMd(item.InnerBranch, out var _) && IsNextInnerUnit(p1, item.InnerBranch, item.InnerInfo));
			flag2 = flag | flag2;
			p3 &= flag;
			p4 &= flag2;
		}
	}

	public static bool NeedUseCommonPoint(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		if (staticActor == null || p2 == null)
		{
			return false;
		}
		return staticActor._0024And() < p2.CostPointCount;
	}

	public static string InnerLevel2Str(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		InnerPowerType innerPowerType = GetInnerPowerType(p1, p2);
		return ((innerPowerType != InnerPowerType.InnerPowerType_Unknow) ? TypeStrs[(int)(innerPowerType - 1)] : string.Empty) + GetInnerLevel(p1, p2);
	}

	public static void UpdateBuffTool(int p1, Text p2, Text p3)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1);
		string text = ((configDataActorBufInfo != null) ? ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey) : string.Empty);
		text = (string.IsNullOrEmpty(text) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNoConfig) : text);
		string text2 = ((configDataActorBufInfo != null) ? ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey) : string.Empty);
		text2 = (string.IsNullOrEmpty(text2) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNoConfig) : text2);
		if (null != p2)
		{
			p2.text = text;
		}
		if (null != p3)
		{
			p3.text = text2;
		}
	}

	public static void UpdateBattleAssitTool(int p1, Text p2, Text p3)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		string text = ((configDataBattleAssistInfo != null) ? ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey) : string.Empty);
		text = (string.IsNullOrEmpty(text) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNoConfig) : text);
		string text2 = ((configDataBattleAssistInfo != null) ? ConfigDataUtils._0024Shb(configDataBattleAssistInfo.SceneNameStrKey) : string.Empty);
		text2 = (string.IsNullOrEmpty(text2) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNoConfig) : text2);
		if (null != p2)
		{
			p2.text = text;
		}
		if (null != p3)
		{
			p3.text = text2;
		}
	}

	public static void SetLineColor(Transform p1, string p2, InnerPowerType p3, bool p4)
	{
		if (null == p1)
		{
			return;
		}
		Transform transform = p1.parent.parent.Find(p1.parent.name + "Line/" + p2);
		if (null != transform)
		{
			transform.GetComponentsInChildren(ImageList);
			foreach (Image image in ImageList)
			{
				if (p4)
				{
					image.SetColorSafely(TypeColors[(int)(p3 - 1)]);
				}
				else
				{
					image.SetColorSafely(LineNoActiveColor);
				}
			}
		}
		Transform transform2 = p1.Find("PatternImage");
		if (!(null != transform2))
		{
			return;
		}
		transform2.GetComponentsInChildren(ImageList);
		foreach (Image image2 in ImageList)
		{
			if (p4)
			{
				image2.SetColorSafely(TypeColors[(int)(p3 - 1)]);
			}
			else
			{
				image2.SetColorSafely(LineNoActiveColor);
			}
		}
	}

	public static void SetLineActive(Transform p1, string p2, bool p3, bool p4, bool p5 = true)
	{
		if (!(null == p1))
		{
			p1.parent.parent.Find(p1.parent.name + "Line/" + p2).SetActiveSafely(p3);
		}
	}

	public static ItemInfo GetInnerPointItemInfo()
	{
		if (m_innerPointItemInfo == null)
		{
			m_innerPointItemInfo = new ItemInfo();
			m_innerPointItemInfo.ItemId = InnerPointItemId;
			m_innerPointItemInfo.ItemType = ItemType.ItemType_Item;
		}
		return m_innerPointItemInfo;
	}

	public static ItemInfo GetCommonInnerPointItemInfo()
	{
		if (m_commoninnerPointItemInfo == null)
		{
			m_commoninnerPointItemInfo = new ItemInfo();
			m_commoninnerPointItemInfo.ItemId = CommonInnerPointItemId;
			m_commoninnerPointItemInfo.ItemType = ItemType.ItemType_Item;
		}
		return m_commoninnerPointItemInfo;
	}

	public static bool CanOneKeyUpgradePowerUnit(int p1, ConfigDataInnerPowerUnitInfo p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterInnerPowerOneClickUpgrade, out var _))
		{
			return false;
		}
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (staticActor == null || p2 == null || configDataInnerPowerInfo == null)
		{
			return false;
		}
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(p1, p2);
		if (p2.NeedCharLevel > staticActor._0024WgC())
		{
			return false;
		}
		if (!IsInnerUnitLock(p1, p2) || IsNextInnerUnit(p1, innerPowerBranch, p2))
		{
			return false;
		}
		foreach (ConfigDataInnerPowerUnitInfo item in configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch))
		{
			if (item.DependencyUnitId > 0 && item.NeedCharLevel <= p2.NeedCharLevel)
			{
				ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(item.DependencyUnitId);
				if (IsInnerUnitLock(p1, configDataInnerPowerUnitInfo))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool HaveLearnedArcaneSkillId(int p1, int p2)
	{
		return HaveLearnedArcaneSkillIdByActor(InnerFakeStaticActorHelper.GetStaticActor(p1), p2);
	}

	public static bool HaveLearnedArcaneSkillIdByActor(IStaticActor p1, int p2)
	{
		CharacterInnerForceInfo characterInnerForceInfo = p1?._0024Cnd();
		if (p1 == null || characterInnerForceInfo == null)
		{
			return true;
		}
		if (!characterInnerForceInfo.ActiveArcaneSkillIds.Contains(p2))
		{
			return characterInnerForceInfo.PassiveArcaneSkillIds.Contains(p2);
		}
		return true;
	}

	public static void ShowInnerPropertiesInEditor(int p1)
	{
	}

	public static InnerForceRefinedUnitInfo GetInnerForceUnitInfoBySlotId(int p1, int p2)
	{
		InnerForceRefinedInfo innerForceRefinedInfo = InnerFakeStaticActorHelper.GetStaticActor(p1)?._0024dnd();
		if (innerForceRefinedInfo == null)
		{
			return null;
		}
		List<InnerForceRefinedUnitInfo> list = innerForceRefinedInfo?.UnitInfos;
		if (list != null)
		{
			foreach (InnerForceRefinedUnitInfo item in list)
			{
				if (item.SlotId == p2)
				{
					return item;
				}
			}
		}
		return null;
	}

	public static bool IsInnerForcePropertyMax(int p1, PropertiesId p2)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ((configDataInnerForceCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId) : null);
		CharacterInnerForceInfo characterInnerForceInfo = InnerFakeStaticActorHelper.GetStaticActor(p1)?._0024Cnd();
		if (configDataInnerForceRefinedTemplateInfo == null || characterInnerForceInfo == null)
		{
			return true;
		}
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			if (totalProperty.Id == p2)
			{
				int value = totalProperty.Value;
				return (characterInnerForceInfo.TotalProperties.ContainsKey(p2) ? characterInnerForceInfo.TotalProperties.get_Item(p2) : 0) >= value;
			}
		}
		return true;
	}
}
