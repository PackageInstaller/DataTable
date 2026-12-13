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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		int num = _0024YJC();
		_0024ak = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		_0024Ak = m_owner._0024qcd();
		_0024zJ = new CharacterInnerPowerPropertiesProvider(num);
		_0024zJ._0024WAb(_0024YJ._0024RnC());
		_0024PV(_0024zJ);
		_0024ZJ = new CharacterInnerForcePropertiesProvider();
		_0024ZJ._0024vAb(_0024YJ._0024snC());
		_0024PV(_0024ZJ);
		m_owner._0024Ocd()._0024zJC(this);
		m_owner._0024lAC()._0024zJC(this);
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public void _0024UJC(InnerPowerBranch _1, int _1)
	{
		_0024zJ._0024xAb(_0024YJ._0024RnC());
		if (_0024bk != null)
		{
			_0024bk();
		}
	}

	public int _0024zfC()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_InnerPowerInitialLevelUpperLimit;
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		foreach (ConfigDataInnerPowerUnitInfo item in _0024xv(InnerPowerUnitType.InnerPowerUnitType_WeaponLevel))
		{
			num = Math.Max(num, item.WeaponLevel);
		}
		return num;
	}

	public List<int> _0024ZfC()
	{
		List<int> list = null;
		foreach (ConfigDataInnerPowerUnitInfo item in _0024AFC())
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

	public bool _0024aFC()
	{
		foreach (ConfigDataInnerPowerUnitInfo item in _0024AFC())
		{
			if (item.BattleAssistId > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024AFC()
	{
		List<ConfigDataInnerPowerUnitInfo> list = new List<ConfigDataInnerPowerUnitInfo>();
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in _0024ak.Branch2Units)
		{
			int num = _0024YJ._0024RnC().get_Item(branch2Unit.Key);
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

	public IEnumerable<int> _0024vJC(bool _1, bool _1 = false)
	{
		List<int> list = new List<int>(20);
		List<int> list2 = new List<int>(20);
		Dictionary<InnerPowerBranch, int> dictionary = _0024YJ._0024RnC();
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
		for (int num = _0024Ak._0024wDC(); num >= 0; num--)
		{
			bool flag = false;
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024Ak._0024xDC(num);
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
		list.AddRange(_0024Xv(_1: true, _1));
		list2.AddRange(_0024Xv(_1: false, _1));
		if (!_1)
		{
			return list2;
		}
		return list;
	}

	public void _0024VJC(Dictionary<PropertiesId, int> _1)
	{
		_0024ZJ._0024wAb(_1);
		if (_0024Bk != null)
		{
			_0024Bk();
		}
	}

	public bool _0024bFC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		return _0024YJ._0024tnC() >= configDataConfigableConstInt;
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024BFC(int _1)
	{
		int num = _0024YJC();
		return ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(num, _1);
	}

	public bool _0024cFC()
	{
		int num = _0024YJC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
		if (configDataInnerForceCharacterInfo == null)
		{
			return false;
		}
		return configDataInnerForceCharacterInfo.ArcaneSkills.Count > 0;
	}

	public void _0024wJC(Action _1)
	{
		_0024bk = (Action)Delegate.Combine(_0024bk, _1);
	}

	public void _0024WJC(Action _1)
	{
		_0024Bk = (Action)Delegate.Combine(_0024Bk, _1);
	}

	public IEnumerable<int> _0024xJC(bool _1)
	{
		return _0024YJ._0024SnC(_1);
	}

	public Dictionary<InnerPowerBranch, int> _0024XJC()
	{
		return _0024YJ._0024RnC();
	}

	public int _0024yJC()
	{
		return _0024YJ._0024tnC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024xv(InnerPowerUnitType _1)
	{
		List<ConfigDataInnerPowerUnitInfo> list = new List<ConfigDataInnerPowerUnitInfo>();
		if (_0024ak == null)
		{
			return list;
		}
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in _0024ak.Branch2Units)
		{
			int num = _0024YJ._0024RnC().get_Item(branch2Unit.Key);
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

	public BufSrcType _0024oIC()
	{
		return BufSrcType.InnerPower;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<ConfigDataInnerPowerUnitInfo> list = _0024xv(InnerPowerUnitType.InnerPowerUnitType_Buff);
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

	protected virtual int _0024YJC()
	{
		return m_owner._0024Qcd()._0024QeC();
	}

	private IEnumerable<int> _0024Xv(bool _1, bool _1 = false)
	{
		List<int> list = new List<int>(_0024YJ._0024SnC(_1));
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
