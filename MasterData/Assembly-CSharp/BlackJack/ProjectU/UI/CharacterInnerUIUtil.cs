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
				s_typeStrs[0] = ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerTypeShen);
				s_typeStrs[1] = ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerTypeMo);
				s_typeStrs[2] = ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerTypeXun);
				s_typeStrs[3] = ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerTypeLie);
				s_typeStrs[4] = ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerTypeHun);
			}
			return s_typeStrs;
		}
	}

	public static List<ConfigDataInnerPowerUnitInfo> GetInnerPowerUnitInfos(int _1, InnerPowerBranch _1 = InnerPowerBranch.InnerPowerBranch_Unknow, bool _1 = false)
	{
		List<ConfigDataInnerPowerUnitInfo> emptyInnerPowerUnits = EmptyInnerPowerUnits;
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null)
		{
			return emptyInnerPowerUnits;
		}
		if (_1 != InnerPowerBranch.InnerPowerBranch_Unknow && !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return emptyInnerPowerUnits;
		}
		emptyInnerPowerUnits = (_1 ? new List<ConfigDataInnerPowerUnitInfo>() : InnerPowerUnits);
		emptyInnerPowerUnits.Clear();
		if (configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			emptyInnerPowerUnits.AddRange(configDataInnerPowerInfo.Branch2Units.get_Item(_1));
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

	public static ConfigDataInnerPowerUnitInfo GetInnerPowerUnitInfoByWeaponLevel(int _1, int _1, InnerPowerBranch _1 = InnerPowerBranch.InnerPowerBranch_Main)
	{
		List<ConfigDataInnerPowerUnitInfo> innerPowerUnitInfos = GetInnerPowerUnitInfos(_1, _1);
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
			if (innerPowerUnitInfos.get_Item(num).UnitType == InnerPowerUnitType.InnerPowerUnitType_WeaponLevel && innerPowerUnitInfos.get_Item(num).WeaponLevel >= _1)
			{
				return innerPowerUnitInfos.get_Item(num);
			}
		}
		return null;
	}

	public static int GetCurInnerLevel(int _1, InnerPowerBranch _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return 0;
		}
		if (staticActor == null)
		{
			return configDataInnerPowerInfo.Branch2Units.get_Item(_1).Count;
		}
		int curLevel = staticActor._0024vLd(_1);
		return configDataInnerPowerInfo.Branch2Units.get_Item(_1).FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.NeedCharLevel == curLevel) + 1;
	}

	public static int GetInnerLevel(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(_1, _1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch))
		{
			return 0;
		}
		return configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch).FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.ID == _1.ID) + 1;
	}

	public static int GetInnerLevel(int _1, InnerPowerBranch _1, int _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return 0;
		}
		return configDataInnerPowerInfo.Branch2Units.get_Item(_1).FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.NeedCharLevel == _1) + 1;
	}

	public static bool IsNextInnerUnit(int _1, InnerPowerBranch _1, ConfigDataInnerPowerUnitInfo _1)
	{
		if (GetInnerPowerBranch(_1, _1) != _1)
		{
			return false;
		}
		return GetCurInnerLevel(_1, _1) + 1 == GetInnerLevel(_1, _1);
	}

	public static bool IsInnerUnitLock(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(_1, _1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch))
		{
			return false;
		}
		return GetCurInnerLevel(_1, innerPowerBranch) < GetInnerLevel(_1, _1);
	}

	public static ConfigDataInnerPowerUnitInfo GetPrevUnit(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(_1, _1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch))
		{
			return null;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch);
		int num = list.FindIndex((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) => configDataInnerPowerUnitInfo.ID == _1.ID);
		if (num <= 0)
		{
			return null;
		}
		return list.get_Item(num - 1);
	}

	public static ConfigDataInnerPowerUnitInfo GetMainLastUnit(int _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(InnerPowerBranch.InnerPowerBranch_Main))
		{
			return null;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Main);
		return list.get_Item(list.Count - 1);
	}

	public static ConfigDataInnerPowerUnitInfo GetFirstUnactivedUnit(int _1, InnerPowerBranch _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return null;
		}
		if (staticActor == null)
		{
			return null;
		}
		int num = staticActor._0024vLd(_1);
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(_1);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).NeedCharLevel > num)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public static InnerPowerType GetInnerPowerType(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null)
		{
			return InnerPowerType.InnerPowerType_Unknow;
		}
		return GetInnerPowerBranch(_1, _1) switch
		{
			InnerPowerBranch.InnerPowerBranch_Main => configDataInnerPowerInfo.Main, 
			InnerPowerBranch.InnerPowerBranch_Support1 => configDataInnerPowerInfo.Support1, 
			InnerPowerBranch.InnerPowerBranch_Support2 => configDataInnerPowerInfo.Support2, 
			_ => InnerPowerType.InnerPowerType_Unknow, 
		};
	}

	public static InnerPowerType GetInnerPowerType(int _1, InnerPowerBranch _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null)
		{
			return InnerPowerType.InnerPowerType_Unknow;
		}
		return _1 switch
		{
			InnerPowerBranch.InnerPowerBranch_Main => configDataInnerPowerInfo.Main, 
			InnerPowerBranch.InnerPowerBranch_Support1 => configDataInnerPowerInfo.Support1, 
			InnerPowerBranch.InnerPowerBranch_Support2 => configDataInnerPowerInfo.Support2, 
			_ => InnerPowerType.InnerPowerType_Unknow, 
		};
	}

	public static InnerPowerBranch GetInnerPowerBranch(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || _1 == null)
		{
			return InnerPowerBranch.InnerPowerBranch_Unknow;
		}
		if (_1 == configDataInnerPowerInfo.AwakenUnit)
		{
			return InnerPowerBranch.InnerPowerBranch_Main;
		}
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in configDataInnerPowerInfo.Branch2Units)
		{
			if (branch2Unit.Value.Contains(_1))
			{
				return branch2Unit.Key;
			}
		}
		return InnerPowerBranch.InnerPowerBranch_Unknow;
	}

	public static bool IsInnerBranchLock(int _1, InnerPowerBranch _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		if (configDataInnerPowerInfo == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return true;
		}
		if (staticActor == null)
		{
			return false;
		}
		int num = staticActor._0024vLd(_1);
		int _2 = 0;
		if (num < configDataInnerPowerInfo.Branch2Units.get_Item(_1).get_Item(0).NeedCharLevel)
		{
			return !staticActor._0024WLd(_1, out _2);
		}
		return false;
	}

	public static InnerPowerUnitTypeWrap GetInnerTypeWrap(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		if (_1 == null)
		{
			return InnerPowerUnitTypeWrap.Error;
		}
		if (GetInnerSkill(_1, _1) != null)
		{
			return InnerPowerUnitTypeWrap.SSKILL;
		}
		if (_1.UnitType == InnerPowerUnitType.InnerPowerUnitType_Buff)
		{
			return InnerPowerUnitTypeWrap.Buff;
		}
		if (_1.UnitType == InnerPowerUnitType.InnerPowerUnitType_BattleAssist)
		{
			return InnerPowerUnitTypeWrap.BattleAssit;
		}
		if (_1.UnitType == InnerPowerUnitType.InnerPowerUnitType_PropertyExt)
		{
			return InnerPowerUnitTypeWrap.PropertyExt;
		}
		if (_1.UnitType == InnerPowerUnitType.InnerPowerUnitType_WeaponLevel)
		{
			return InnerPowerUnitTypeWrap.WeaponLevel;
		}
		return InnerPowerUnitTypeWrap.Property;
	}

	public static InnerPowerSkillInfo GetInnerSkill(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(_1, _1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Unknow || configDataInnerPowerInfo.Skills == null)
		{
			return null;
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Main && skill.Main == _1.NeedCharLevel && skill.S1 == 0 && skill.S2 == 0)
			{
				return skill;
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support1 && skill.S1 == _1.NeedCharLevel && skill.Main == 0 && skill.S2 == 0)
			{
				return skill;
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support2 && skill.S2 == _1.NeedCharLevel && skill.Main == 0 && skill.S1 == 0)
			{
				return skill;
			}
		}
		return null;
	}

	public static InnerPowerSkillInfo GetInnerSkill(int _1, int _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null)
		{
			return null;
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (skill.Id == _1)
			{
				return skill;
			}
		}
		return null;
	}

	public static bool HaveLearnedInnerSkill(int _1, int _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		if (staticActor == null)
		{
			return true;
		}
		InnerPowerSkillInfo innerSkill = GetInnerSkill(_1, _1);
		if (innerSkill == null)
		{
			return false;
		}
		if ((innerSkill.Main > 0 && staticActor._0024vLd(InnerPowerBranch.InnerPowerBranch_Main) < innerSkill.Main) || (innerSkill.S1 > 0 && staticActor._0024vLd(InnerPowerBranch.InnerPowerBranch_Support1) < innerSkill.S1) || (innerSkill.S2 > 0 && staticActor._0024vLd(InnerPowerBranch.InnerPowerBranch_Support2) < innerSkill.S2))
		{
			return false;
		}
		return true;
	}

	public static void GetInnerDSkill(int _1, ConfigDataInnerPowerUnitInfo _1, List<InnerPowerSkillInfo> _1)
	{
		_1?.Clear();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(_1, _1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Unknow || configDataInnerPowerInfo.Skills == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<InnerPowerSkillInfo>();
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Main && skill.Main == _1.NeedCharLevel && (skill.S1 > 0 || skill.S2 > 0))
			{
				_1.Add(skill);
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support1 && skill.S1 == _1.NeedCharLevel && (skill.Main > 0 || skill.S2 > 0))
			{
				_1.Add(skill);
			}
			if (innerPowerBranch == InnerPowerBranch.InnerPowerBranch_Support2 && skill.S2 == _1.NeedCharLevel && (skill.Main > 0 || skill.S1 > 0))
			{
				_1.Add(skill);
			}
		}
	}

	public static InnerPowerSkillInfo GetInnerDSkill(int _1, InnerPowerBranch _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || _1 == InnerPowerBranch.InnerPowerBranch_Unknow || configDataInnerPowerInfo.Skills == null)
		{
			return null;
		}
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (_1 == InnerPowerBranch.InnerPowerBranch_Main && skill.Main > 0 && (skill.S1 > 0 || skill.S2 > 0))
			{
				return skill;
			}
			if (_1 == InnerPowerBranch.InnerPowerBranch_Support1 && skill.S1 > 0 && (skill.Main > 0 || skill.S2 > 0))
			{
				return skill;
			}
			if (_1 == InnerPowerBranch.InnerPowerBranch_Support2 && skill.S2 > 0 && (skill.Main > 0 || skill.S1 > 0))
			{
				return skill;
			}
		}
		return null;
	}

	public static List<InnerDSkillInfo> GetInnerDSkillInfos(int _1, InnerPowerSkillInfo _1, bool _1 = false)
	{
		List<InnerDSkillInfo> list = (_1 ? new List<InnerDSkillInfo>() : InnerDSkillInfoList);
		list.Clear();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (_1 != null && configDataInnerPowerInfo != null)
		{
			if (_1.Main > 0)
			{
				list.Add(new InnerDSkillInfo(_1, _1.Main, configDataInnerPowerInfo.Main, InnerPowerBranch.InnerPowerBranch_Main));
			}
			if (_1.S1 > 0)
			{
				list.Add(new InnerDSkillInfo(_1, _1.S1, configDataInnerPowerInfo.Support1, InnerPowerBranch.InnerPowerBranch_Support1));
			}
			if (_1.S2 > 0)
			{
				list.Add(new InnerDSkillInfo(_1, _1.S2, configDataInnerPowerInfo.Support2, InnerPowerBranch.InnerPowerBranch_Support2));
			}
		}
		return list;
	}

	public static void GetInnerDSkillServerInfo(int _1, InnerPowerSkillInfo _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		List<InnerDSkillInfo> innerDSkillInfos = GetInnerDSkillInfos(_1, _1);
		if (innerDSkillInfos.Count < 1)
		{
			return;
		}
		_1 = true;
		_1 = true;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		bool flag = true;
		bool flag2 = true;
		foreach (InnerDSkillInfo item in innerDSkillInfos)
		{
			flag = staticActor == null || item.InnerInfo == null || staticActor._0024vLd(item.InnerBranch) >= item.InnerInfo.NeedCharLevel;
			flag2 = staticActor == null || (staticActor._0024WLd(item.InnerBranch, out var _) && IsNextInnerUnit(_1, item.InnerBranch, item.InnerInfo));
			flag2 = flag | flag2;
			_1 &= flag;
			_1 &= flag2;
		}
	}

	public static bool NeedUseCommonPoint(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		if (staticActor == null || _1 == null)
		{
			return false;
		}
		return staticActor._0024YLd() < _1.CostPointCount;
	}

	public static string InnerLevel2Str(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		InnerPowerType innerPowerType = GetInnerPowerType(_1, _1);
		return ((innerPowerType != InnerPowerType.InnerPowerType_Unknow) ? TypeStrs[(int)(innerPowerType - 1)] : string.Empty) + GetInnerLevel(_1, _1);
	}

	public static void UpdateBuffTool(int _1, Text _1, Text _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		string text = ((configDataActorBufInfo != null) ? ConfigDataUtils._0024MGb(configDataActorBufInfo.BuffDescStrKey) : string.Empty);
		text = (string.IsNullOrEmpty(text) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNoConfig) : text);
		string text2 = ((configDataActorBufInfo != null) ? ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey) : string.Empty);
		text2 = (string.IsNullOrEmpty(text2) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNoConfig) : text2);
		if (null != _1)
		{
			_1.text = text;
		}
		if (null != _1)
		{
			_1.text = text2;
		}
	}

	public static void UpdateBattleAssitTool(int _1, Text _1, Text _1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		string text = ((configDataBattleAssistInfo != null) ? ConfigDataUtils._0024MGb(configDataBattleAssistInfo.AssistDescStrKey) : string.Empty);
		text = (string.IsNullOrEmpty(text) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNoConfig) : text);
		string text2 = ((configDataBattleAssistInfo != null) ? ConfigDataUtils._0024MGb(configDataBattleAssistInfo.SceneNameStrKey) : string.Empty);
		text2 = (string.IsNullOrEmpty(text2) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNoConfig) : text2);
		if (null != _1)
		{
			_1.text = text;
		}
		if (null != _1)
		{
			_1.text = text2;
		}
	}

	public static void SetLineColor(Transform _1, string _1, InnerPowerType _1, bool _1)
	{
		if (null == _1)
		{
			return;
		}
		Transform transform = _1.parent.parent.Find(_1.parent.name + "Line/" + _1);
		if (null != transform)
		{
			transform.GetComponentsInChildren(ImageList);
			foreach (Image image in ImageList)
			{
				if (_1)
				{
					image.SetColorSafely(TypeColors[(int)(_1 - 1)]);
				}
				else
				{
					image.SetColorSafely(LineNoActiveColor);
				}
			}
		}
		Transform transform2 = _1.Find("PatternImage");
		if (!(null != transform2))
		{
			return;
		}
		transform2.GetComponentsInChildren(ImageList);
		foreach (Image image2 in ImageList)
		{
			if (_1)
			{
				image2.SetColorSafely(TypeColors[(int)(_1 - 1)]);
			}
			else
			{
				image2.SetColorSafely(LineNoActiveColor);
			}
		}
	}

	public static void SetLineActive(Transform _1, string _1, bool _1, bool _1, bool _1 = true)
	{
		if (!(null == _1))
		{
			_1.parent.parent.Find(_1.parent.name + "Line/" + _1).SetActiveSafely(_1);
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

	public static bool CanOneKeyUpgradePowerUnit(int _1, ConfigDataInnerPowerUnitInfo _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterInnerPowerOneClickUpgrade, out var _))
		{
			return false;
		}
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (staticActor == null || _1 == null || configDataInnerPowerInfo == null)
		{
			return false;
		}
		InnerPowerBranch innerPowerBranch = GetInnerPowerBranch(_1, _1);
		if (_1.NeedCharLevel > staticActor._0024bFC())
		{
			return false;
		}
		if (!IsInnerUnitLock(_1, _1) || IsNextInnerUnit(_1, innerPowerBranch, _1))
		{
			return false;
		}
		foreach (ConfigDataInnerPowerUnitInfo item in configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch))
		{
			if (item.DependencyUnitId > 0 && item.NeedCharLevel <= _1.NeedCharLevel)
			{
				ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(item.DependencyUnitId);
				if (IsInnerUnitLock(_1, configDataInnerPowerUnitInfo))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool HaveLearnedArcaneSkillId(int _1, int _1)
	{
		return HaveLearnedArcaneSkillIdByActor(InnerFakeStaticActorHelper.GetStaticActor(_1), _1);
	}

	public static bool HaveLearnedArcaneSkillIdByActor(IStaticActor _1, int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _1?._0024Amd();
		if (_1 == null || characterInnerForceInfo == null)
		{
			return true;
		}
		if (!characterInnerForceInfo.ActiveArcaneSkillIds.Contains(_1))
		{
			return characterInnerForceInfo.PassiveArcaneSkillIds.Contains(_1);
		}
		return true;
	}

	public static void ShowInnerPropertiesInEditor(int _1)
	{
	}

	public static InnerForceRefinedUnitInfo GetInnerForceUnitInfoBySlotId(int _1, int _1)
	{
		InnerForceRefinedInfo innerForceRefinedInfo = InnerFakeStaticActorHelper.GetStaticActor(_1)?._0024bmd();
		if (innerForceRefinedInfo == null)
		{
			return null;
		}
		List<InnerForceRefinedUnitInfo> list = innerForceRefinedInfo?.UnitInfos;
		if (list != null)
		{
			foreach (InnerForceRefinedUnitInfo item in list)
			{
				if (item.SlotId == _1)
				{
					return item;
				}
			}
		}
		return null;
	}

	public static bool IsInnerForcePropertyMax(int _1, PropertiesId _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ((configDataInnerForceCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId) : null);
		CharacterInnerForceInfo characterInnerForceInfo = InnerFakeStaticActorHelper.GetStaticActor(_1)?._0024Amd();
		if (configDataInnerForceRefinedTemplateInfo == null || characterInnerForceInfo == null)
		{
			return true;
		}
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			if (totalProperty.Id == _1)
			{
				int value = totalProperty.Value;
				return (characterInnerForceInfo.TotalProperties.ContainsKey(_1) ? characterInnerForceInfo.TotalProperties.get_Item(_1) : 0) >= value;
			}
		}
		return true;
	}
}
