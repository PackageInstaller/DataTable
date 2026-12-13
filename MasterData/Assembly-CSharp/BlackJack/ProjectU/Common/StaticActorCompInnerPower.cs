using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompInnerPower : StaticActorCompBase, IStaticActorCompInnerPower, ICommonActorComp, IStaticActorInnerPower
{
	private ICommonActorCompBasic _0024pzA;

	private ICommonActorCompInnerPower _0024PzA;

	private ICommonActorCompWeapon _0024qzA;

	private IStaticActorCompSkill _0024QzA;

	private IStaticActorInnerPowerDataContainer _0024rzA;

	protected ConfigDataInnerPowerInfo m_innerPowerConfig;

	private ConfigDataInnerForceCharacterInfo _0024a => ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_0024pzA._0024MIC());

	public StaticActorCompInnerPower(IStaticActorCompOwner _1, IStaticActorInnerPowerDataContainer _1)
		: base(_1)
	{
		_0024rzA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024pzA = m_owner._0024SGd();
		_0024PzA = m_owner._0024EfC();
		_0024QzA = m_owner._0024RNd();
		_0024qzA = m_owner._0024sGd();
		int num = _0024pzA._0024MIC();
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = _0024bmd();
		if (innerForceRefinedInfo != null && innerForceRefinedInfo._0024ejb())
		{
			_0024rzA._0024Gnd(null);
		}
		return true;
	}

	public int _0024vLd(InnerPowerBranch _1)
	{
		return _0024rzA._0024Cnd(_1);
	}

	public int _0024VLd(InnerPowerBranch _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024pzA._0024MIC());
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return 0;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(_1);
		int num = _0024vLd(_1);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).NeedCharLevel == num)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public ConfigDataInnerPowerUnitInfo _0024wLd(InnerPowerBranch _1)
	{
		return _0024rzA._0024dnd(_1);
	}

	public bool _0024WLd(InnerPowerBranch _1, out int _1, int _1 = -1)
	{
		int num = _0024pzA._0024MIC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		if (!configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			_0024Xrb("五内分支错误：" + _1);
			_1 = 3226;
			return false;
		}
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = _0024rzA._0024dnd(_1);
		if (configDataInnerPowerUnitInfo == null)
		{
			_1 = 3213;
			return false;
		}
		if (_1 != -1)
		{
			configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(_1);
		}
		if (configDataInnerPowerUnitInfo == null)
		{
			_1 = 3235;
			return false;
		}
		if (configDataInnerPowerUnitInfo.DependencyUnitId > 0)
		{
			InnerPowerBranch innerPowerBranch = _0024Drb(configDataInnerPowerUnitInfo.DependencyUnitId);
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(configDataInnerPowerUnitInfo.DependencyUnitId);
			if (configDataInnerPowerUnitInfo2 != null && _0024rzA._0024Cnd(innerPowerBranch) < configDataInnerPowerUnitInfo2.NeedCharLevel)
			{
				_1 = 3232;
				return false;
			}
		}
		if (configDataInnerPowerUnitInfo == configDataInnerPowerInfo.AwakenUnit && (_0024rzA._0024dnd(InnerPowerBranch.InnerPowerBranch_Support1) != null || _0024rzA._0024dnd(InnerPowerBranch.InnerPowerBranch_Support2) != null))
		{
			_1 = 3229;
			return false;
		}
		int num2 = _0024pzA._0024bFC();
		if (configDataInnerPowerUnitInfo.NeedCharLevel > num2)
		{
			_1 = 3212;
			return false;
		}
		_1 = 0;
		return true;
	}

	public InnerPowerBranch _0024Drb(int _1)
	{
		int num = _0024pzA._0024MIC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		if (configDataInnerPowerInfo == null)
		{
			_0024Xrb("找不到英灵{0}的五内配置信息", num);
			return InnerPowerBranch.InnerPowerBranch_Unknow;
		}
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in configDataInnerPowerInfo.Branch2Units)
		{
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.ID == _1)
				{
					return branch2Unit.Key;
				}
			}
		}
		return InnerPowerBranch.InnerPowerBranch_Unknow;
	}

	public bool _0024xLd(InnerPowerBranch _1, out int _1)
	{
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = _0024rzA._0024dnd(_1);
		int num = _0024YLd();
		if (num < configDataInnerPowerUnitInfo.CostPointCount)
		{
			_0024rzA._0024End(configDataInnerPowerUnitInfo.CostPointCount - num);
		}
		_0024erb(_1);
		_1 = 0;
		return true;
	}

	private void _0024erb(InnerPowerBranch _1)
	{
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = _0024rzA._0024dnd(_1);
		if (configDataInnerPowerUnitInfo != null)
		{
			_0024rzA._0024Dnd(_1, configDataInnerPowerUnitInfo.NeedCharLevel);
			_0024PzA._0024roC(_1, configDataInnerPowerUnitInfo.NeedCharLevel);
			int num = _0024pzA._0024MIC();
			int num2 = _0024pzA._0024bFC();
			int num3 = _0024pzA._0024BFC();
			int num4 = _0024rzA._0024Cnd(_1);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterInnerPowerGradeUp, num, (int)_1, configDataInnerPowerUnitInfo.NeedCharLevel, num2, num3, num4);
			m_env._0024FNd(gameEventDefault);
			InnerPowerSkillInfo innerPowerSkillInfo = _0024Frb(configDataInnerPowerUnitInfo, _1);
			if (innerPowerSkillInfo != null)
			{
				KeyValuePair<bool, int> keyValuePair = _0024Erb(innerPowerSkillInfo.IsActive, innerPowerSkillInfo.Id);
				_0024frb(keyValuePair.Value, keyValuePair.Key);
			}
		}
	}

	private KeyValuePair<bool, int> _0024Erb(bool _1, int _1)
	{
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024qzA._0024siC();
		if (configDataWeaponGradeInfo.BeReplaceIsActive == _1 && configDataWeaponGradeInfo.BeReplaceSkillId == _1)
		{
			return new KeyValuePair<bool, int>(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId);
		}
		return new KeyValuePair<bool, int>(_1, _1);
	}

	private void _0024frb(int _1, bool _1)
	{
		int num = _0024pzA._0024MIC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLearnSkill, num, _1, _1 ? 1 : 2);
		m_env._0024FNd(gameEventDefault);
		if (_0024QzA._0024Mmd(_1, _1, out var _2))
		{
			_0024QzA._0024nmd(_1, _1, out _2);
		}
	}

	private InnerPowerSkillInfo _0024Frb(ConfigDataInnerPowerUnitInfo _1, InnerPowerBranch _1)
	{
		int num = _0024pzA._0024MIC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		Dictionary<InnerPowerBranch, int> dictionary = _0024rzA._0024ORC();
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			switch (_1)
			{
			case InnerPowerBranch.InnerPowerBranch_Main:
				if (_1.NeedCharLevel == skill.Main && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support1) >= skill.S1 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support2) >= skill.S2)
				{
					return skill;
				}
				break;
			case InnerPowerBranch.InnerPowerBranch_Support1:
				if (_1.NeedCharLevel == skill.S1 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Main) >= skill.Main && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support2) >= skill.S2)
				{
					return skill;
				}
				break;
			case InnerPowerBranch.InnerPowerBranch_Support2:
				if (_1.NeedCharLevel == skill.S2 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support1) >= skill.S1 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Main) >= skill.Main)
				{
					return skill;
				}
				break;
			}
		}
		return null;
	}

	public IEnumerable<ItemInfo> _0024XLd(InnerPowerBranch _1, int _1 = -1)
	{
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ((_1 == -1) ? _0024rzA._0024dnd(_1) : ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(_1));
		if (configDataInnerPowerUnitInfo == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		int key = _0024pzA._0024MIC();
		Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> charId2Infos = ConfigDataInnerPowerLearnNeedItemInfo.CharId2Infos;
		if (!charId2Infos.ContainsKey(key) || !charId2Infos.get_Item(key).ContainsKey(configDataInnerPowerUnitInfo.NeedCharLevel))
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		ConfigDataInnerPowerLearnNeedItemInfo configDataInnerPowerLearnNeedItemInfo = charId2Infos.get_Item(key).get_Item(configDataInnerPowerUnitInfo.NeedCharLevel);
		return _1 switch
		{
			InnerPowerBranch.InnerPowerBranch_Main => (IEnumerable<ItemInfo>)configDataInnerPowerLearnNeedItemInfo.MainNeedItems, 
			InnerPowerBranch.InnerPowerBranch_Support1 => configDataInnerPowerLearnNeedItemInfo.Support1NeedItems, 
			InnerPowerBranch.InnerPowerBranch_Support2 => configDataInnerPowerLearnNeedItemInfo.Support2NeedItems, 
			_ => EnumerableEmptyRefs.EmptyItemInfos, 
		};
	}

	public int _0024yLd(InnerPowerBranch _1)
	{
		return _0024rzA._0024dnd(_1)?.CostPointCount ?? 0;
	}

	public int _0024YLd()
	{
		int num = _0024rzA._0024end();
		int num2 = _0024grb();
		int num3 = _0024pzA._0024bFC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num3).InnerPowerPoint + num - num2;
	}

	private int _0024grb()
	{
		int num = 0;
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in m_innerPowerConfig.Branch2Units)
		{
			int num2 = _0024rzA._0024ORC().get_Item(branch2Unit.Key);
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.NeedCharLevel <= num2)
				{
					num += item.CostPointCount;
				}
			}
		}
		return num;
	}

	public bool _0024zLd()
	{
		int num = _0024rzA._0024Cnd(InnerPowerBranch.InnerPowerBranch_Main);
		return m_innerPowerConfig.AwakenUnit.NeedCharLevel <= num;
	}

	public int _0024ZLd(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(_1)?.CostPointCount ?? 0;
	}

	public List<int> _0024amd(InnerPowerBranch _1, int _1)
	{
		List<int> emptyListInts = EnumerableEmptyRefs.EmptyListInts;
		if (_1 == InnerPowerBranch.InnerPowerBranch_Unknow)
		{
			return emptyListInts;
		}
		if (_1 < 0)
		{
			return emptyListInts;
		}
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(_1);
		if (configDataInnerPowerUnitInfo == null)
		{
			return emptyListInts;
		}
		if (configDataInnerPowerUnitInfo.NeedCharLevel <= _0024vLd(_1))
		{
			return emptyListInts;
		}
		int fromPointConfId = _0024wLd(_1).ID;
		List<int> list = (from configDataInnerPowerUnitInfo2 in m_innerPowerConfig.Branch2Units.get_Item(_1)
			select configDataInnerPowerUnitInfo2.ID).ToList();
		int num = list.FindIndex((int num3) => num3 == fromPointConfId);
		int num2 = list.FindIndex((int num3) => num3 == _1);
		if (num2 == -1)
		{
			return emptyListInts;
		}
		return list.GetRange(num, num2 - num + 1);
	}

	public void _0024Kmd(ConfigDataShenlinjindanInfo _1)
	{
		while (_0024VLd(InnerPowerBranch.InnerPowerBranch_Main) < _1.InnerPowerMainLevel && _0024wLd(InnerPowerBranch.InnerPowerBranch_Main) != null)
		{
			_0024erb(InnerPowerBranch.InnerPowerBranch_Main);
			_0024Wrb("UseShenlinjindan, InnerPowerLevelUp, level={0}", _0024VLd(InnerPowerBranch.InnerPowerBranch_Main));
		}
	}

	public CharacterInnerForceInfo _0024Amd()
	{
		return _0024rzA._0024fnd();
	}

	public InnerForceRefinedInfo _0024bmd()
	{
		return _0024rzA._0024fnd().RefinedInfo;
	}

	public bool _0024Bmd(out int _1)
	{
		if (_0024a == null)
		{
			_1 = 11118;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId) == null)
		{
			_1 = 11118;
			return false;
		}
		if (_0024pzA._0024bFC() < _0024a.NeedCharLevel)
		{
			_1 = 3212;
			return false;
		}
		if (_0024rzA._0024dnd(InnerPowerBranch.InnerPowerBranch_Main) != null)
		{
			_1 = 11101;
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = _0024bmd();
		if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024ejb())
		{
			_1 = 11100;
			return false;
		}
		if (_0024Grb())
		{
			_1 = 11102;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024cmd(InnerForceRefinedInfo _1)
	{
		_0024rzA._0024Gnd(_1);
		if (_1 != null)
		{
			_0024Wrb("SetInnerForceRefinedInfo insId={0} tempConfId={1} totalCount={2}", _1.InstanceId, _1.TempStageConfId, _1.TotalCount);
		}
	}

	public bool _0024Cmd(int _1, out int _1)
	{
		InnerForceRefinedInfo innerForceRefinedInfo = _0024bmd();
		if (innerForceRefinedInfo == null)
		{
			_1 = 11103;
			return false;
		}
		if (_1 < 0 || _1 >= innerForceRefinedInfo.UnitInfos.Count)
		{
			_1 = 11104;
			return false;
		}
		if (innerForceRefinedInfo._0024ejb())
		{
			_1 = 11108;
			return false;
		}
		if (innerForceRefinedInfo.UnitInfos.get_Item(_1).IsLight)
		{
			_1 = 11105;
			return false;
		}
		if (!_0024jrb(_1, innerForceRefinedInfo, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024dmd(int _1, bool _1)
	{
		InnerForceRefinedInfo innerForceRefinedInfo = _0024bmd();
		InnerForceRefinedUnitInfo innerForceRefinedUnitInfo = innerForceRefinedInfo.UnitInfos.get_Item(_1);
		_0024rzA._0024hnd(innerForceRefinedInfo.CurrCount - 1);
		if (!_1)
		{
			_0024rzA._0024ind(_1, innerForceRefinedUnitInfo.Config.FailAddPercentage);
			return;
		}
		_0024rzA._0024Hnd(_1, _1: true);
		_0024hrb(innerForceRefinedUnitInfo);
		_0024Hrb(innerForceRefinedUnitInfo);
		if (innerForceRefinedInfo._0024ejb())
		{
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterInnerForceRefineOne, _0024pzA._0024MIC(), 1);
			m_env._0024FNd(gameEventDefault);
		}
	}

	public int _0024Dmd()
	{
		if (_0024a == null)
		{
			return 0;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return 0;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (configDataConfigableConstInt <= 0)
		{
			return 0;
		}
		int num = 0;
		CharacterInnerForceInfo characterInnerForceInfo = _0024rzA._0024fnd();
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value);
			if (value >= totalProperty.Value)
			{
				continue;
			}
			int num2 = (int)Math.Ceiling((double)totalProperty.Value * 1.0 * (double)configDataConfigableConstInt / 10000.0);
			if (num2 > 0)
			{
				int num3 = (int)Math.Ceiling((double)(totalProperty.Value - value) * 1.0 / (double)num2);
				if (num3 > num)
				{
					num = num3;
				}
			}
		}
		return num;
	}

	public bool _0024emd(int _1, out int _1)
	{
		if (_0024a == null)
		{
			_1 = 11118;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId) == null)
		{
			_1 = 11118;
			return false;
		}
		if (_0024pzA._0024bFC() < _0024a.NeedCharLevel)
		{
			_1 = 3212;
			return false;
		}
		if (_0024rzA._0024dnd(InnerPowerBranch.InnerPowerBranch_Main) != null)
		{
			_1 = 11101;
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = _0024bmd();
		if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024ejb())
		{
			_1 = 11100;
			return false;
		}
		int num = _0024Dmd();
		if (0 >= _1 || _1 > num)
		{
			_1 = 11119;
			return false;
		}
		_1 = 0;
		return true;
	}

	public List<ItemInfo> _0024Emd(int _1)
	{
		if (_1 <= 0)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		if (_0024a == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		double num = (double)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId) * 1.0 / 10000.0 * 100.0;
		int num2 = 2;
		int num3 = _0024rzA._0024qRC();
		double num4 = _0024hmd() * 100.0;
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = 0; i < _1; i++)
		{
			ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = CharacterExtend._0024jgb(configDataInnerForceRefinedTemplateInfo, num3, num4);
			list.AddRange(configDataInnerForceRefinedTemplateStageInfo.Materials);
			num3 += num2;
			num4 += num;
		}
		return BagItemHelper._0024pLB(list);
	}

	public void _0024fmd(int _1)
	{
		int num = 6;
		int num2 = _0024rzA._0024qRC();
		if (num2 < num)
		{
			num2 += 2 * _1;
			if (num2 > num)
			{
				num2 = num;
			}
			if (_0024rzA._0024Fnd(num2))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterInnerPointChange, _0024pzA._0024MIC(), num2);
				m_env._0024FNd(gameEventDefault);
			}
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		CharacterInnerForceInfo characterInnerForceInfo = _0024rzA._0024fnd();
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			int num3 = (int)Math.Ceiling((double)totalProperty.Value * 1.0 * (double)_1 * (double)configDataConfigableConstInt / 10000.0);
			characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value);
			int num4 = Math.Min(value + num3, totalProperty.Value);
			if (value != num4)
			{
				_0024rzA._0024gnd(totalProperty.Id, num4);
			}
		}
		_0024PzA._0024soC(_0024rzA._0024pRC());
		GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.CharacterInnerForceRefineOne, _0024pzA._0024MIC(), _1);
		m_env._0024FNd(gameEventDefault2);
	}

	public void _0024Fmd(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		CharacterInnerForceInfo characterInnerForceInfo = _0024rzA._0024fnd();
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			int num = (int)Math.Ceiling((double)totalProperty.Value * 1.0 * (double)_1 * (double)configDataConfigableConstInt / 10000.0);
			characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value);
			int num2 = Math.Min(value + num, totalProperty.Value);
			_1 += num2;
			_1 += totalProperty.Value;
		}
	}

	public bool _0024gmd(int _1, out int _1)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			_1 = 11109;
			return false;
		}
		if (_0024PzA._0024yJC(_1) == null)
		{
			_1 = 11110;
			return false;
		}
		if (!_0024Imd(_1, out _1))
		{
			return false;
		}
		CharacterInnerForceInfo characterInnerForceInfo = _0024rzA._0024fnd();
		if (!_0024imd(_1, out var _2))
		{
			_1 = int.MinValue;
			return false;
		}
		if ((_2 ? characterInnerForceInfo.ActiveArcaneSkillIds : characterInnerForceInfo.PassiveArcaneSkillIds).Contains(_1))
		{
			_1 = 11111;
			return false;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (!_0024imd(innerForceArcaneSkillPreSkill, out var _3))
		{
			_1 = int.MinValue;
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			if (!(_3 ? characterInnerForceInfo.ActiveArcaneSkillIds : characterInnerForceInfo.PassiveArcaneSkillIds).Contains(innerForceArcaneSkillPreSkill))
			{
				_1 = 11112;
				return false;
			}
		}
		else if (!_0024PzA._0024RoC(_3).Contains(innerForceArcaneSkillPreSkill))
		{
			_1 = 11112;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024Gmd(int _1)
	{
		_0024imd(_1, out var _2);
		_0024rzA._0024Ind(_1, _2);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLearnSkill, _0024pzA._0024MIC(), _1, _2 ? 1 : 2);
		m_env._0024FNd(gameEventDefault);
		_0024irb(_1);
		if (_0024QzA._0024Mmd(_2, _1, out var _3))
		{
			_0024QzA._0024nmd(_2, _1, out _3);
		}
	}

	public double _0024hmd()
	{
		if (_0024a == null || _0024a.RefinedTemplateId == 0)
		{
			return 0.0;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		CharacterInnerForceInfo characterInnerForceInfo = _0024Amd();
		double num = 0.0;
		int count = configDataInnerForceRefinedTemplateInfo.TotalProperties.Count;
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			if (characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value))
			{
				num += (double)value / (double)totalProperty.Value;
			}
		}
		return num / (double)count;
	}

	public ConfigDataInnerForceRefinedTemplateStageInfo _0024Hmd()
	{
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		int count = configDataInnerForceRefinedTemplateInfo.StageConfs.Count;
		double num = _0024hmd() * 100.0;
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = configDataInnerForceRefinedTemplateInfo.StageConfs.get_Item(num2);
			if (_0024Amd().Point >= configDataInnerForceRefinedTemplateStageInfo.NeedInnerForcePoint && !(num < (double)configDataInnerForceRefinedTemplateStageInfo.TotalPropertiesProgress))
			{
				return configDataInnerForceRefinedTemplateStageInfo;
			}
		}
		return configDataInnerForceRefinedTemplateInfo.StageConfs.get_Item(0);
	}

	public bool _0024imd(int _1, out bool _1)
	{
		_1 = true;
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = _0024PzA._0024yJC(_1);
		if (configDataInnerForceArcaneSkillInfo == null)
		{
			return false;
		}
		if (_1 == configDataInnerForceArcaneSkillInfo.OriginalSkillId)
		{
			_1 = configDataInnerForceArcaneSkillInfo.IsActive;
			return true;
		}
		if (_1 == configDataInnerForceArcaneSkillInfo.Skill1)
		{
			_1 = configDataInnerForceArcaneSkillInfo.IsActive1;
			return true;
		}
		if (_1 == configDataInnerForceArcaneSkillInfo.Skill2)
		{
			_1 = configDataInnerForceArcaneSkillInfo.IsActive2;
			return true;
		}
		return false;
	}

	public bool _0024Imd(int _1, out int _1)
	{
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = _0024PzA._0024yJC(_1);
		if (configDataInnerForceArcaneSkillInfo == null || _1 == configDataInnerForceArcaneSkillInfo.OriginalSkillId)
		{
			_1 = 11109;
			return false;
		}
		CharacterInnerForceInfo characterInnerForceInfo = _0024rzA._0024fnd();
		if (_1 == configDataInnerForceArcaneSkillInfo.Skill1 && characterInnerForceInfo.Point < configDataInnerForceArcaneSkillInfo.NeedInnerForcePoint1)
		{
			_1 = 11113;
			return false;
		}
		foreach (CommonPropertyInfo item in (configDataInnerForceArcaneSkillInfo.Skill1 == _1) ? configDataInnerForceArcaneSkillInfo.NeedProperties1 : configDataInnerForceArcaneSkillInfo.NeedProperties2)
		{
			if (!characterInnerForceInfo.TotalProperties.TryGetValue(item.Id, out var value) || value < item.Value)
			{
				_1 = 11117;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024Grb()
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024rzA._0024fnd();
		foreach (CommonPropertyInfo totalProperty in ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId).TotalProperties)
		{
			if (characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value))
			{
				if (value < totalProperty.Value)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	private void _0024hrb(InnerForceRefinedUnitInfo _1)
	{
		if (_1.Config.InnerForcePoint != 0)
		{
			CharacterInnerForceInfo characterInnerForceInfo = _0024rzA._0024fnd();
			if (_0024rzA._0024Fnd(characterInnerForceInfo.Point + _1.Config.InnerForcePoint))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterInnerPointChange, _0024pzA._0024MIC(), _0024rzA._0024qRC());
				m_env._0024FNd(gameEventDefault);
			}
		}
	}

	private void _0024Hrb(InnerForceRefinedUnitInfo _1)
	{
		if (_1.Config.Properties.Count == 0)
		{
			return;
		}
		bool flag = false;
		Dictionary<PropertiesId, int> dictionary = _0024rzA._0024pRC();
		foreach (CommonPropertyInfo property in _1.Config.Properties)
		{
			int value = 0;
			dictionary.TryGetValue(property.Id, out value);
			int val = _0024Jrb(property.Id);
			int num = Math.Min(value + property.Value, val);
			if (num != value)
			{
				flag = true;
				_0024rzA._0024gnd(property.Id, num);
			}
		}
		if (flag)
		{
			_0024PzA._0024soC(_0024rzA._0024pRC());
		}
	}

	private void _0024irb(int _1)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			_0024imd(innerForceArcaneSkillPreSkill, out var _2);
			if (_0024QzA._0024omd(_2, innerForceArcaneSkillPreSkill, out var _3))
			{
				_0024QzA._0024Omd(_2, innerForceArcaneSkillPreSkill, out _3);
			}
			_0024imd(_1, out var _4);
			if (_0024QzA._0024Mmd(_4, _1, out _3))
			{
				_0024QzA._0024nmd(_4, _1, out _3);
			}
		}
	}

	private bool _0024jrb(int _1, InnerForceRefinedInfo _1, out int _1)
	{
		_1 = 0;
		ConfigDataInnerForceRefinedSlotInfo configDataInnerForceRefinedSlotInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedSlotInfo(_1);
		if (configDataInnerForceRefinedSlotInfo.PreSlotId.Count == 0)
		{
			return true;
		}
		int num = -1;
		foreach (int item in configDataInnerForceRefinedSlotInfo.PreSlotId)
		{
			if (_1.UnitInfos.get_Item(item).IsLight)
			{
				num = item;
				break;
			}
		}
		if (num == -1)
		{
			_1 = 11106;
			return false;
		}
		List<int> innerForceRefinedNextSlots = ConfigDataLoader.Instance.GetInnerForceRefinedNextSlots(num);
		if (innerForceRefinedNextSlots.Count == 0)
		{
			_1 = int.MinValue;
			return false;
		}
		foreach (int item2 in innerForceRefinedNextSlots)
		{
			if (_1.UnitInfos.get_Item(item2).IsLight)
			{
				_1 = 11107;
				return false;
			}
		}
		return true;
	}

	private int _0024Jrb(PropertiesId _1)
	{
		foreach (CommonPropertyInfo totalProperty in ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId).TotalProperties)
		{
			if (totalProperty.Id == _1)
			{
				return totalProperty.Value;
			}
		}
		return 0;
	}

	public void _0024jmd(bool _1)
	{
		if (_0024a == null)
		{
			return;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		configDataConfigableConstInt = (_1 ? configDataConfigableConstInt : 0);
		int num = (_1 ? 99999 : 0);
		_0024Jmd(configDataConfigableConstInt, -1, num);
		int num2 = _0024pzA._0024MIC();
		foreach (int arcaneSkill in _0024a.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num2, arcaneSkill);
			_0024kmd(_1, configDataInnerForceArcaneSkillInfo.Skill1);
			_0024kmd(_1, configDataInnerForceArcaneSkillInfo.Skill2);
		}
		_0024rzA._0024Gnd(null);
	}

	public void _0024Jmd(int _1, int _1, int _1)
	{
		if (_0024a == null)
		{
			return;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		if (_0024rzA._0024Fnd(_1))
		{
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterInnerPointChange, _0024pzA._0024MIC(), _1);
			m_env._0024FNd(gameEventDefault);
		}
		if (_1 == -1)
		{
			foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
			{
				_0024rzA._0024gnd(totalProperty.Id, Math.Min(_1, totalProperty.Value));
			}
			return;
		}
		if (_1 > 0 && _1 <= configDataInnerForceRefinedTemplateInfo.TotalProperties.Count)
		{
			CommonPropertyInfo commonPropertyInfo = configDataInnerForceRefinedTemplateInfo.TotalProperties.get_Item(_1 - 1);
			_0024rzA._0024gnd(commonPropertyInfo.Id, Math.Min(_1, commonPropertyInfo.Value));
		}
	}

	public void _0024kmd(bool _1, int _1)
	{
		if (_0024a == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (_1 == 0)
		{
			int num = _0024pzA._0024MIC();
			foreach (int arcaneSkill in _0024a.ArcaneSkills)
			{
				ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num, arcaneSkill);
				list.Add(configDataInnerForceArcaneSkillInfo.Skill1);
				list.Add(configDataInnerForceArcaneSkillInfo.Skill2);
			}
		}
		else
		{
			list.Add(_1);
		}
		foreach (int item in list)
		{
			if (_0024imd(item, out var _2))
			{
				if (_1)
				{
					_0024rzA._0024Ind(item, _2);
				}
				else
				{
					_0024rzA._0024jnd(item, _2);
				}
			}
		}
	}
}
