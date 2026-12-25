using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompInnerPower : StaticActorCompBase, IStaticActorCompInnerPower, ICommonActorComp, IStaticActorInnerPower
{
	private ICommonActorCompBasic _0024MZA;

	private ICommonActorCompInnerPower _0024nZA;

	private ICommonActorCompWeapon _0024NZA;

	private IStaticActorCompSkill _0024oZA;

	private IStaticActorInnerPowerDataContainer _0024OZA;

	protected ConfigDataInnerPowerInfo m_innerPowerConfig;

	private ConfigDataInnerForceCharacterInfo _0024a => ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_0024MZA._0024IJC());

	public StaticActorCompInnerPower(IStaticActorCompOwner p1, IStaticActorInnerPowerDataContainer p2)
		: base(p1)
	{
		_0024OZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024MZA = m_owner._0024UHd();
		_0024nZA = m_owner._0024agC();
		_0024oZA = m_owner._0024TOd();
		_0024NZA = m_owner._0024uHd();
		int p = _0024MZA._0024IJC();
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p);
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = _0024dnd();
		if (innerForceRefinedInfo != null && innerForceRefinedInfo._0024kJb())
		{
			_0024OZA._0024Iod(null);
		}
		return true;
	}

	public int _0024xMd(InnerPowerBranch p1)
	{
		return _0024OZA._0024Eod(p1);
	}

	public int _0024XMd(InnerPowerBranch p1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024MZA._0024IJC());
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p1))
		{
			return 0;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(p1);
		int num = _0024xMd(p1);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).NeedCharLevel == num)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public ConfigDataInnerPowerUnitInfo _0024yMd(InnerPowerBranch p1)
	{
		return _0024OZA._0024fod(p1);
	}

	public bool _0024YMd(InnerPowerBranch p1, out int p2, int p3 = -1)
	{
		int p4 = _0024MZA._0024IJC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p4);
		if (!configDataInnerPowerInfo.Branch2Units.ContainsKey(p1))
		{
			_0024fsb("五内分支错误：" + p1);
			p2 = 3226;
			return false;
		}
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = _0024OZA._0024fod(p1);
		if (configDataInnerPowerUnitInfo == null)
		{
			p2 = 3213;
			return false;
		}
		if (p3 != -1)
		{
			configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(p3);
		}
		if (configDataInnerPowerUnitInfo == null)
		{
			p2 = 3235;
			return false;
		}
		if (configDataInnerPowerUnitInfo.DependencyUnitId > 0)
		{
			InnerPowerBranch p5 = _0024lRb(configDataInnerPowerUnitInfo.DependencyUnitId);
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(configDataInnerPowerUnitInfo.DependencyUnitId);
			if (configDataInnerPowerUnitInfo2 != null && _0024OZA._0024Eod(p5) < configDataInnerPowerUnitInfo2.NeedCharLevel)
			{
				p2 = 3232;
				return false;
			}
		}
		if (configDataInnerPowerUnitInfo == configDataInnerPowerInfo.AwakenUnit && (_0024OZA._0024fod(InnerPowerBranch.InnerPowerBranch_Support1) != null || _0024OZA._0024fod(InnerPowerBranch.InnerPowerBranch_Support2) != null))
		{
			p2 = 3229;
			return false;
		}
		int num = _0024MZA._0024WgC();
		if (configDataInnerPowerUnitInfo.NeedCharLevel > num)
		{
			p2 = 3212;
			return false;
		}
		p2 = 0;
		return true;
	}

	public InnerPowerBranch _0024lRb(int p1)
	{
		int num = _0024MZA._0024IJC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		if (configDataInnerPowerInfo == null)
		{
			_0024fsb("找不到英灵{0}的五内配置信息", num);
			return InnerPowerBranch.InnerPowerBranch_Unknow;
		}
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in configDataInnerPowerInfo.Branch2Units)
		{
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.ID == p1)
				{
					return branch2Unit.Key;
				}
			}
		}
		return InnerPowerBranch.InnerPowerBranch_Unknow;
	}

	public bool _0024zMd(InnerPowerBranch p1, out int p2)
	{
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = _0024OZA._0024fod(p1);
		int num = _0024And();
		if (num < configDataInnerPowerUnitInfo.CostPointCount)
		{
			_0024OZA._0024God(configDataInnerPowerUnitInfo.CostPointCount - num);
		}
		_0024LRb(p1);
		p2 = 0;
		return true;
	}

	private void _0024LRb(InnerPowerBranch p1)
	{
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = _0024OZA._0024fod(p1);
		if (configDataInnerPowerUnitInfo != null)
		{
			_0024OZA._0024Fod(p1, configDataInnerPowerUnitInfo.NeedCharLevel);
			_0024nZA._0024PpC(p1, configDataInnerPowerUnitInfo.NeedCharLevel);
			int p2 = _0024MZA._0024IJC();
			int p3 = _0024MZA._0024WgC();
			int p4 = _0024MZA._0024xgC();
			int p5 = _0024OZA._0024Eod(p1);
			GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.CharacterInnerPowerGradeUp, p2, (int)p1, configDataInnerPowerUnitInfo.NeedCharLevel, p3, p4, p5);
			m_env._0024HOd(p6);
			InnerPowerSkillInfo innerPowerSkillInfo = _0024nRb(configDataInnerPowerUnitInfo, p1);
			if (innerPowerSkillInfo != null)
			{
				KeyValuePair<bool, int> keyValuePair = _0024mRb(innerPowerSkillInfo.IsActive, innerPowerSkillInfo.Id);
				_0024MRb(keyValuePair.Value, keyValuePair.Key);
			}
		}
	}

	private KeyValuePair<bool, int> _0024mRb(bool p1, int p2)
	{
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024NZA._0024ojC();
		if (configDataWeaponGradeInfo.BeReplaceIsActive == p1 && configDataWeaponGradeInfo.BeReplaceSkillId == p2)
		{
			return new KeyValuePair<bool, int>(configDataWeaponGradeInfo.ReplaceIsActive, configDataWeaponGradeInfo.ReplaceSkillId);
		}
		return new KeyValuePair<bool, int>(p1, p2);
	}

	private void _0024MRb(int p1, bool p2)
	{
		int p3 = _0024MZA._0024IJC();
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterLearnSkill, p3, p1, p2 ? 1 : 2);
		m_env._0024HOd(p4);
		if (_0024oZA._0024Ond(p2, p1, out var p5))
		{
			_0024oZA._0024pnd(p2, p1, out p5);
		}
	}

	private InnerPowerSkillInfo _0024nRb(ConfigDataInnerPowerUnitInfo p1, InnerPowerBranch p2)
	{
		int p3 = _0024MZA._0024IJC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p3);
		Dictionary<InnerPowerBranch, int> dictionary = _0024OZA._0024nSC();
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			switch (p2)
			{
			case InnerPowerBranch.InnerPowerBranch_Main:
				if (p1.NeedCharLevel == skill.Main && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support1) >= skill.S1 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support2) >= skill.S2)
				{
					return skill;
				}
				break;
			case InnerPowerBranch.InnerPowerBranch_Support1:
				if (p1.NeedCharLevel == skill.S1 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Main) >= skill.Main && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support2) >= skill.S2)
				{
					return skill;
				}
				break;
			case InnerPowerBranch.InnerPowerBranch_Support2:
				if (p1.NeedCharLevel == skill.S2 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support1) >= skill.S1 && dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Main) >= skill.Main)
				{
					return skill;
				}
				break;
			}
		}
		return null;
	}

	public IEnumerable<ItemInfo> _0024ZMd(InnerPowerBranch p1, int p2 = -1)
	{
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ((p2 == -1) ? _0024OZA._0024fod(p1) : ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(p2));
		if (configDataInnerPowerUnitInfo == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		int key = _0024MZA._0024IJC();
		Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> charId2Infos = ConfigDataInnerPowerLearnNeedItemInfo.CharId2Infos;
		if (!charId2Infos.ContainsKey(key) || !charId2Infos.get_Item(key).ContainsKey(configDataInnerPowerUnitInfo.NeedCharLevel))
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		ConfigDataInnerPowerLearnNeedItemInfo configDataInnerPowerLearnNeedItemInfo = charId2Infos.get_Item(key).get_Item(configDataInnerPowerUnitInfo.NeedCharLevel);
		return p1 switch
		{
			InnerPowerBranch.InnerPowerBranch_Main => (IEnumerable<ItemInfo>)configDataInnerPowerLearnNeedItemInfo.MainNeedItems, 
			InnerPowerBranch.InnerPowerBranch_Support1 => configDataInnerPowerLearnNeedItemInfo.Support1NeedItems, 
			InnerPowerBranch.InnerPowerBranch_Support2 => configDataInnerPowerLearnNeedItemInfo.Support2NeedItems, 
			_ => EnumerableEmptyRefs.EmptyItemInfos, 
		};
	}

	public int _0024and(InnerPowerBranch p1)
	{
		return _0024OZA._0024fod(p1)?.CostPointCount ?? 0;
	}

	public int _0024And()
	{
		int num = _0024OZA._0024god();
		int num2 = _0024NRb();
		int p = _0024MZA._0024WgC();
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(p).InnerPowerPoint + num - num2;
	}

	private int _0024NRb()
	{
		int num = 0;
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in m_innerPowerConfig.Branch2Units)
		{
			int num2 = _0024OZA._0024nSC().get_Item(branch2Unit.Key);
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

	public bool _0024bnd()
	{
		int num = _0024OZA._0024Eod(InnerPowerBranch.InnerPowerBranch_Main);
		return m_innerPowerConfig.AwakenUnit.NeedCharLevel <= num;
	}

	public int _0024Bnd(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(p1)?.CostPointCount ?? 0;
	}

	public List<int> _0024cnd(InnerPowerBranch p1, int p2)
	{
		List<int> emptyListInts = EnumerableEmptyRefs.EmptyListInts;
		if (p1 == InnerPowerBranch.InnerPowerBranch_Unknow)
		{
			return emptyListInts;
		}
		if (p2 < 0)
		{
			return emptyListInts;
		}
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(p2);
		if (configDataInnerPowerUnitInfo == null)
		{
			return emptyListInts;
		}
		if (configDataInnerPowerUnitInfo.NeedCharLevel <= _0024xMd(p1))
		{
			return emptyListInts;
		}
		int fromPointConfId = _0024yMd(p1).ID;
		List<int> list = (from configDataInnerPowerUnitInfo2 in m_innerPowerConfig.Branch2Units.get_Item(p1)
			select configDataInnerPowerUnitInfo2.ID).ToList();
		int num = list.FindIndex((int num3) => num3 == fromPointConfId);
		int num2 = list.FindIndex((int num3) => num3 == p2);
		if (num2 == -1)
		{
			return emptyListInts;
		}
		return list.GetRange(num, num2 - num + 1);
	}

	public void _0024Mnd(ConfigDataShenlinjindanInfo p1)
	{
		while (_0024XMd(InnerPowerBranch.InnerPowerBranch_Main) < p1.InnerPowerMainLevel && _0024yMd(InnerPowerBranch.InnerPowerBranch_Main) != null)
		{
			_0024LRb(InnerPowerBranch.InnerPowerBranch_Main);
			_0024esb("UseShenlinjindan, InnerPowerLevelUp, level={0}", _0024XMd(InnerPowerBranch.InnerPowerBranch_Main));
		}
	}

	public CharacterInnerForceInfo _0024Cnd()
	{
		return _0024OZA._0024hod();
	}

	public InnerForceRefinedInfo _0024dnd()
	{
		return _0024OZA._0024hod().RefinedInfo;
	}

	public bool _0024Dnd(out int p1)
	{
		if (_0024a == null)
		{
			p1 = 11118;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId) == null)
		{
			p1 = 11118;
			return false;
		}
		if (_0024MZA._0024WgC() < _0024a.NeedCharLevel)
		{
			p1 = 3212;
			return false;
		}
		if (_0024OZA._0024fod(InnerPowerBranch.InnerPowerBranch_Main) != null)
		{
			p1 = 11101;
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = _0024dnd();
		if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024kJb())
		{
			p1 = 11100;
			return false;
		}
		if (_0024oRb())
		{
			p1 = 11102;
			return false;
		}
		p1 = 0;
		return true;
	}

	public void _0024end(InnerForceRefinedInfo p1)
	{
		_0024OZA._0024Iod(p1);
		if (p1 != null)
		{
			_0024esb("SetInnerForceRefinedInfo insId={0} tempConfId={1} totalCount={2}", p1.InstanceId, p1.TempStageConfId, p1.TotalCount);
		}
	}

	public bool _0024End(int p1, out int p2)
	{
		InnerForceRefinedInfo innerForceRefinedInfo = _0024dnd();
		if (innerForceRefinedInfo == null)
		{
			p2 = 11103;
			return false;
		}
		if (p1 < 0 || p1 >= innerForceRefinedInfo.UnitInfos.Count)
		{
			p2 = 11104;
			return false;
		}
		if (innerForceRefinedInfo._0024kJb())
		{
			p2 = 11108;
			return false;
		}
		if (innerForceRefinedInfo.UnitInfos.get_Item(p1).IsLight)
		{
			p2 = 11105;
			return false;
		}
		if (!_0024QRb(p1, innerForceRefinedInfo, out p2))
		{
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024fnd(int p1, bool p2)
	{
		InnerForceRefinedInfo innerForceRefinedInfo = _0024dnd();
		InnerForceRefinedUnitInfo innerForceRefinedUnitInfo = innerForceRefinedInfo.UnitInfos.get_Item(p1);
		_0024OZA._0024jod(innerForceRefinedInfo.CurrCount - 1);
		if (!p2)
		{
			_0024OZA._0024kod(p1, innerForceRefinedUnitInfo.Config.FailAddPercentage);
			return;
		}
		_0024OZA._0024Jod(p1, p2: true);
		_0024ORb(innerForceRefinedUnitInfo);
		_0024pRb(innerForceRefinedUnitInfo);
		if (innerForceRefinedInfo._0024kJb())
		{
			GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.CharacterInnerForceRefineOne, _0024MZA._0024IJC(), 1);
			m_env._0024HOd(p3);
		}
	}

	public int _0024Fnd()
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
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
		if (configDataConfigableConstInt <= 0)
		{
			return 0;
		}
		int num = 0;
		CharacterInnerForceInfo characterInnerForceInfo = _0024OZA._0024hod();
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

	public bool _0024gnd(int p1, out int p2)
	{
		if (_0024a == null)
		{
			p2 = 11118;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId) == null)
		{
			p2 = 11118;
			return false;
		}
		if (_0024MZA._0024WgC() < _0024a.NeedCharLevel)
		{
			p2 = 3212;
			return false;
		}
		if (_0024OZA._0024fod(InnerPowerBranch.InnerPowerBranch_Main) != null)
		{
			p2 = 11101;
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = _0024dnd();
		if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024kJb())
		{
			p2 = 11100;
			return false;
		}
		int num = _0024Fnd();
		if (0 >= p1 || p1 > num)
		{
			p2 = 11119;
			return false;
		}
		p2 = 0;
		return true;
	}

	public List<ItemInfo> _0024Gnd(int p1)
	{
		if (p1 <= 0)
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
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		double num = (double)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2) * 1.0 / 10000.0 * 100.0;
		int num2 = 2;
		int num3 = _0024OZA._0024OSC();
		double num4 = _0024jnd() * 100.0;
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = 0; i < p1; i++)
		{
			ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = CharacterExtend._0024pGb(configDataInnerForceRefinedTemplateInfo, num3, num4);
			list.AddRange(configDataInnerForceRefinedTemplateStageInfo.Materials);
			num3 += num2;
			num4 += num;
		}
		return BagItemHelper._0024XmB(list);
	}

	public void _0024hnd(int p1)
	{
		int num = 6;
		int num2 = _0024OZA._0024OSC();
		if (num2 < num)
		{
			num2 += 2 * p1;
			if (num2 > num)
			{
				num2 = num;
			}
			if (_0024OZA._0024Hod(num2))
			{
				GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.CharacterInnerPointChange, _0024MZA._0024IJC(), num2);
				m_env._0024HOd(p2);
			}
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		CharacterInnerForceInfo characterInnerForceInfo = _0024OZA._0024hod();
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			int num3 = (int)Math.Ceiling((double)totalProperty.Value * 1.0 * (double)p1 * (double)configDataConfigableConstInt / 10000.0);
			characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value);
			int num4 = Math.Min(value + num3, totalProperty.Value);
			if (value != num4)
			{
				_0024OZA._0024iod(totalProperty.Id, num4);
			}
		}
		_0024nZA._0024QpC(_0024OZA._0024NSC());
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterInnerForceRefineOne, _0024MZA._0024IJC(), p1);
		m_env._0024HOd(p4);
	}

	public void _0024Hnd(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		ConfigableConstId p4 = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
		CharacterInnerForceInfo characterInnerForceInfo = _0024OZA._0024hod();
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			int num = (int)Math.Ceiling((double)totalProperty.Value * 1.0 * (double)p1 * (double)configDataConfigableConstInt / 10000.0);
			characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value);
			int num2 = Math.Min(value + num, totalProperty.Value);
			p2 += num2;
			p3 += totalProperty.Value;
		}
	}

	public bool _0024ind(int p1, out int p2)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p1))
		{
			p2 = 11109;
			return false;
		}
		if (_0024nZA._0024VKC(p1) == null)
		{
			p2 = 11110;
			return false;
		}
		if (!_0024Knd(p1, out p2))
		{
			return false;
		}
		CharacterInnerForceInfo characterInnerForceInfo = _0024OZA._0024hod();
		if (!_0024knd(p1, out var p3))
		{
			p2 = int.MinValue;
			return false;
		}
		if ((p3 ? characterInnerForceInfo.ActiveArcaneSkillIds : characterInnerForceInfo.PassiveArcaneSkillIds).Contains(p1))
		{
			p2 = 11111;
			return false;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p1);
		if (!_0024knd(innerForceArcaneSkillPreSkill, out var p4))
		{
			p2 = int.MinValue;
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			if (!(p4 ? characterInnerForceInfo.ActiveArcaneSkillIds : characterInnerForceInfo.PassiveArcaneSkillIds).Contains(innerForceArcaneSkillPreSkill))
			{
				p2 = 11112;
				return false;
			}
		}
		else if (!_0024nZA._0024qpC(p4).Contains(innerForceArcaneSkillPreSkill))
		{
			p2 = 11112;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024Ind(int p1)
	{
		_0024knd(p1, out var p2);
		_0024OZA._0024Kod(p1, p2);
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.CharacterLearnSkill, _0024MZA._0024IJC(), p1, p2 ? 1 : 2);
		m_env._0024HOd(p3);
		_0024PRb(p1);
		if (_0024oZA._0024Ond(p2, p1, out var p4))
		{
			_0024oZA._0024pnd(p2, p1, out p4);
		}
	}

	public double _0024jnd()
	{
		if (_0024a == null || _0024a.RefinedTemplateId == 0)
		{
			return 0.0;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		CharacterInnerForceInfo characterInnerForceInfo = _0024Cnd();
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

	public ConfigDataInnerForceRefinedTemplateStageInfo _0024Jnd()
	{
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId);
		int count = configDataInnerForceRefinedTemplateInfo.StageConfs.Count;
		double num = _0024jnd() * 100.0;
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = configDataInnerForceRefinedTemplateInfo.StageConfs.get_Item(num2);
			if (_0024Cnd().Point >= configDataInnerForceRefinedTemplateStageInfo.NeedInnerForcePoint && !(num < (double)configDataInnerForceRefinedTemplateStageInfo.TotalPropertiesProgress))
			{
				return configDataInnerForceRefinedTemplateStageInfo;
			}
		}
		return configDataInnerForceRefinedTemplateInfo.StageConfs.get_Item(0);
	}

	public bool _0024knd(int p1, out bool p2)
	{
		p2 = true;
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = _0024nZA._0024VKC(p1);
		if (configDataInnerForceArcaneSkillInfo == null)
		{
			return false;
		}
		if (p1 == configDataInnerForceArcaneSkillInfo.OriginalSkillId)
		{
			p2 = configDataInnerForceArcaneSkillInfo.IsActive;
			return true;
		}
		if (p1 == configDataInnerForceArcaneSkillInfo.Skill1)
		{
			p2 = configDataInnerForceArcaneSkillInfo.IsActive1;
			return true;
		}
		if (p1 == configDataInnerForceArcaneSkillInfo.Skill2)
		{
			p2 = configDataInnerForceArcaneSkillInfo.IsActive2;
			return true;
		}
		return false;
	}

	public bool _0024Knd(int p1, out int p2)
	{
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = _0024nZA._0024VKC(p1);
		if (configDataInnerForceArcaneSkillInfo == null || p1 == configDataInnerForceArcaneSkillInfo.OriginalSkillId)
		{
			p2 = 11109;
			return false;
		}
		CharacterInnerForceInfo characterInnerForceInfo = _0024OZA._0024hod();
		if (p1 == configDataInnerForceArcaneSkillInfo.Skill1 && characterInnerForceInfo.Point < configDataInnerForceArcaneSkillInfo.NeedInnerForcePoint1)
		{
			p2 = 11113;
			return false;
		}
		foreach (CommonPropertyInfo item in (configDataInnerForceArcaneSkillInfo.Skill1 == p1) ? configDataInnerForceArcaneSkillInfo.NeedProperties1 : configDataInnerForceArcaneSkillInfo.NeedProperties2)
		{
			if (!characterInnerForceInfo.TotalProperties.TryGetValue(item.Id, out var value) || value < item.Value)
			{
				p2 = 11117;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	private bool _0024oRb()
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024OZA._0024hod();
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

	private void _0024ORb(InnerForceRefinedUnitInfo p1)
	{
		if (p1.Config.InnerForcePoint != 0)
		{
			CharacterInnerForceInfo characterInnerForceInfo = _0024OZA._0024hod();
			if (_0024OZA._0024Hod(characterInnerForceInfo.Point + p1.Config.InnerForcePoint))
			{
				GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.CharacterInnerPointChange, _0024MZA._0024IJC(), _0024OZA._0024OSC());
				m_env._0024HOd(p2);
			}
		}
	}

	private void _0024pRb(InnerForceRefinedUnitInfo p1)
	{
		if (p1.Config.Properties.Count == 0)
		{
			return;
		}
		bool flag = false;
		Dictionary<PropertiesId, int> dictionary = _0024OZA._0024NSC();
		foreach (CommonPropertyInfo property in p1.Config.Properties)
		{
			int value = 0;
			dictionary.TryGetValue(property.Id, out value);
			int val = _0024rRb(property.Id);
			int num = Math.Min(value + property.Value, val);
			if (num != value)
			{
				flag = true;
				_0024OZA._0024iod(property.Id, num);
			}
		}
		if (flag)
		{
			_0024nZA._0024QpC(_0024OZA._0024NSC());
		}
	}

	private void _0024PRb(int p1)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p1))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p1);
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			_0024knd(innerForceArcaneSkillPreSkill, out var p2);
			if (_0024oZA._0024qnd(p2, innerForceArcaneSkillPreSkill, out var p3))
			{
				_0024oZA._0024Qnd(p2, innerForceArcaneSkillPreSkill, out p3);
			}
			_0024knd(p1, out var p4);
			if (_0024oZA._0024Ond(p4, p1, out p3))
			{
				_0024oZA._0024pnd(p4, p1, out p3);
			}
		}
	}

	private bool _0024QRb(int p1, InnerForceRefinedInfo p2, out int p3)
	{
		p3 = 0;
		ConfigDataInnerForceRefinedSlotInfo configDataInnerForceRefinedSlotInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedSlotInfo(p1);
		if (configDataInnerForceRefinedSlotInfo.PreSlotId.Count == 0)
		{
			return true;
		}
		int num = -1;
		foreach (int item in configDataInnerForceRefinedSlotInfo.PreSlotId)
		{
			if (p2.UnitInfos.get_Item(item).IsLight)
			{
				num = item;
				break;
			}
		}
		if (num == -1)
		{
			p3 = 11106;
			return false;
		}
		List<int> innerForceRefinedNextSlots = ConfigDataLoader.Instance.GetInnerForceRefinedNextSlots(num);
		if (innerForceRefinedNextSlots.Count == 0)
		{
			p3 = int.MinValue;
			return false;
		}
		foreach (int item2 in innerForceRefinedNextSlots)
		{
			if (p2.UnitInfos.get_Item(item2).IsLight)
			{
				p3 = 11107;
				return false;
			}
		}
		return true;
	}

	private int _0024rRb(PropertiesId p1)
	{
		foreach (CommonPropertyInfo totalProperty in ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(_0024a.RefinedTemplateId).TotalProperties)
		{
			if (totalProperty.Id == p1)
			{
				return totalProperty.Value;
			}
		}
		return 0;
	}

	public void _0024lnd(bool p1)
	{
		if (_0024a == null)
		{
			return;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		configDataConfigableConstInt = (p1 ? configDataConfigableConstInt : 0);
		int p2 = (p1 ? 99999 : 0);
		_0024Lnd(configDataConfigableConstInt, -1, p2);
		int p3 = _0024MZA._0024IJC();
		foreach (int arcaneSkill in _0024a.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p3, arcaneSkill);
			_0024mnd(p1, configDataInnerForceArcaneSkillInfo.Skill1);
			_0024mnd(p1, configDataInnerForceArcaneSkillInfo.Skill2);
		}
		_0024OZA._0024Iod(null);
	}

	public void _0024Lnd(int p1, int p2, int p3)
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
		if (_0024OZA._0024Hod(p1))
		{
			GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterInnerPointChange, _0024MZA._0024IJC(), p1);
			m_env._0024HOd(p4);
		}
		if (p2 == -1)
		{
			foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
			{
				_0024OZA._0024iod(totalProperty.Id, Math.Min(p3, totalProperty.Value));
			}
			return;
		}
		if (p2 > 0 && p2 <= configDataInnerForceRefinedTemplateInfo.TotalProperties.Count)
		{
			CommonPropertyInfo commonPropertyInfo = configDataInnerForceRefinedTemplateInfo.TotalProperties.get_Item(p2 - 1);
			_0024OZA._0024iod(commonPropertyInfo.Id, Math.Min(p3, commonPropertyInfo.Value));
		}
	}

	public void _0024mnd(bool p1, int p2)
	{
		if (_0024a == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (p2 == 0)
		{
			int p3 = _0024MZA._0024IJC();
			foreach (int arcaneSkill in _0024a.ArcaneSkills)
			{
				ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p3, arcaneSkill);
				list.Add(configDataInnerForceArcaneSkillInfo.Skill1);
				list.Add(configDataInnerForceArcaneSkillInfo.Skill2);
			}
		}
		else
		{
			list.Add(p2);
		}
		foreach (int item in list)
		{
			if (_0024knd(item, out var p4))
			{
				if (p1)
				{
					_0024OZA._0024Kod(item, p4);
				}
				else
				{
					_0024OZA._0024lod(item, p4);
				}
			}
		}
	}
}
