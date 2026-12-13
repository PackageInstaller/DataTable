using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPower : ActorCompPropertiesProvider, ICommonActorCompInnerPower, ICommonActorInnerPower, ICommonActorComp, IBufProvider
{
	private readonly ICommonActorInnerPowerDataContainer _0024YJ;

	private CharacterInnerPowerPropertiesProvider _0024zJ;

	private CharacterInnerForcePropertiesProvider _0024ZJ;

	private ConfigDataInnerPowerInfo _0024ak;

	private ICommonActorCompWeapon _0024Ak;

	private Action _0024bk;

	private Action _0024Bk;

	public CommonActorCompInnerPower(ICommonActorCompOwner _1, ICommonActorInnerPowerDataContainer _1)
		: base(_1)
	{
		_0024YJ = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		int num = _0024voC();
		_0024ak = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		_0024Ak = m_owner._0024sGd();
		_0024zJ = new CharacterInnerPowerPropertiesProvider(num);
		_0024zJ._0024yAb(_0024YJ._0024ORC());
		_0024pV(_0024zJ);
		_0024ZJ = new CharacterInnerForcePropertiesProvider();
		_0024ZJ._0024WAb(_0024YJ._0024pRC());
		_0024pV(_0024ZJ);
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024hfC()._0024VoC(this);
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public void _0024roC(InnerPowerBranch _1, int _1)
	{
		_0024zJ._0024YAb(_0024YJ._0024ORC());
		if (_0024bk != null)
		{
			_0024bk();
		}
	}

	public int _0024VJC()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_InnerPowerInitialLevelUpperLimit;
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		foreach (ConfigDataInnerPowerUnitInfo item in _0024Wv(InnerPowerUnitType.InnerPowerUnitType_WeaponLevel))
		{
			num = Math.Max(num, item.WeaponLevel);
		}
		return num;
	}

	public List<int> _0024wJC()
	{
		List<int> list = null;
		foreach (ConfigDataInnerPowerUnitInfo item in _0024xJC())
		{
			int battleAssistId = item.BattleAssistId;
			if (battleAssistId > 0)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(battleAssistId);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBattleAssistList;
		}
		return list;
	}

	public bool _0024WJC()
	{
		foreach (ConfigDataInnerPowerUnitInfo item in _0024xJC())
		{
			if (item.BattleAssistId > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024xJC()
	{
		List<ConfigDataInnerPowerUnitInfo> list = new List<ConfigDataInnerPowerUnitInfo>();
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in _0024ak.Branch2Units)
		{
			int num = _0024YJ._0024ORC().get_Item(branch2Unit.Key);
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.NeedCharLevel <= num)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public IEnumerable<int> _0024RoC(bool _1, bool _1 = false)
	{
		List<int> list = new List<int>(20);
		List<int> list2 = new List<int>(20);
		Dictionary<InnerPowerBranch, int> dictionary = _0024YJ._0024ORC();
		foreach (InnerPowerSkillInfo skill in _0024ak.Skills)
		{
			if (skill.Main <= dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Main) && skill.S1 <= dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support1) && skill.S2 <= dictionary.get_Item(InnerPowerBranch.InnerPowerBranch_Support2))
			{
				if (skill.IsActive)
				{
					list.Add(skill.Id);
				}
				else
				{
					list2.Add(skill.Id);
				}
			}
		}
		for (int num = _0024Ak._0024RiC(); num >= 0; num--)
		{
			bool flag = false;
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024Ak._0024SiC(num);
			if (configDataWeaponGradeInfo != null)
			{
				if (configDataWeaponGradeInfo.BeReplaceIsActive && list.Contains(configDataWeaponGradeInfo.BeReplaceSkillId))
				{
					list.Remove(configDataWeaponGradeInfo.BeReplaceSkillId);
					flag = true;
				}
				if (!configDataWeaponGradeInfo.BeReplaceIsActive && list2.Contains(configDataWeaponGradeInfo.BeReplaceSkillId))
				{
					list2.Remove(configDataWeaponGradeInfo.BeReplaceSkillId);
					flag = true;
				}
				if (flag)
				{
					if (configDataWeaponGradeInfo.ReplaceIsActive)
					{
						list.Add(configDataWeaponGradeInfo.ReplaceSkillId);
					}
					else
					{
						list2.Add(configDataWeaponGradeInfo.ReplaceSkillId);
					}
				}
			}
		}
		list.AddRange(_0024xv(_1: true, _1));
		list2.AddRange(_0024xv(_1: false, _1));
		if (!_1)
		{
			return list2;
		}
		return list;
	}

	public void _0024soC(Dictionary<PropertiesId, int> _1)
	{
		_0024ZJ._0024XAb(_1);
		if (_0024Bk != null)
		{
			_0024Bk();
		}
	}

	public bool _0024XJC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		return _0024YJ._0024qRC() >= configDataConfigableConstInt;
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024yJC(int _1)
	{
		int num = _0024voC();
		return ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(num, _1);
	}

	public bool _0024YJC()
	{
		int num = _0024voC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
		if (configDataInnerForceCharacterInfo == null)
		{
			return false;
		}
		return configDataInnerForceCharacterInfo.ArcaneSkills.Count > 0;
	}

	public void _0024SoC(Action _1)
	{
		_0024bk = (Action)Delegate.Combine(_0024bk, _1);
	}

	public void _0024toC(Action _1)
	{
		_0024Bk = (Action)Delegate.Combine(_0024Bk, _1);
	}

	public IEnumerable<int> _0024ToC(bool _1)
	{
		return _0024YJ._0024PRC(_1);
	}

	public Dictionary<InnerPowerBranch, int> _0024uoC()
	{
		return _0024YJ._0024ORC();
	}

	public int _0024UoC()
	{
		return _0024YJ._0024qRC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024Wv(InnerPowerUnitType _1)
	{
		List<ConfigDataInnerPowerUnitInfo> list = new List<ConfigDataInnerPowerUnitInfo>();
		if (_0024ak == null)
		{
			return list;
		}
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in _0024ak.Branch2Units)
		{
			int num = _0024YJ._0024ORC().get_Item(branch2Unit.Key);
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.UnitType == _1 && item.NeedCharLevel <= num)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.InnerPower;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<ConfigDataInnerPowerUnitInfo> list = _0024Wv(InnerPowerUnitType.InnerPowerUnitType_Buff);
		if (list.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list2 = new List<int>();
		foreach (ConfigDataInnerPowerUnitInfo item in list)
		{
			list2.Add(item.BuffId);
		}
		return list2;
	}

	protected virtual int _0024voC()
	{
		return m_owner._0024SGd()._0024MIC();
	}

	private IEnumerable<int> _0024xv(bool _1, bool _1 = false)
	{
		List<int> list = new List<int>(_0024YJ._0024PRC(_1));
		if (_1)
		{
			return list;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(list.get_Item(num));
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill) && list.Contains(innerForceArcaneSkillPreSkill))
			{
				list.Remove(innerForceArcaneSkillPreSkill);
			}
		}
		return list;
	}
}
