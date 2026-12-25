using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPower : ActorCompPropertiesProvider, ICommonActorCompInnerPower, ICommonActorInnerPower, ICommonActorComp, IBufProvider
{
	private readonly ICommonActorInnerPowerDataContainer _0024zJ;

	private CharacterInnerPowerPropertiesProvider _0024ZJ;

	private CharacterInnerForcePropertiesProvider _0024ak;

	private ConfigDataInnerPowerInfo _0024Ak;

	private ICommonActorCompWeapon _0024bk;

	private Action _0024Bk;

	private Action _0024ck;

	public CommonActorCompInnerPower(ICommonActorCompOwner p1, ICommonActorInnerPowerDataContainer p2)
		: base(p1)
	{
		_0024zJ = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		int p = _0024TpC();
		_0024Ak = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p);
		_0024bk = m_owner._0024uHd();
		_0024ZJ = new CharacterInnerPowerPropertiesProvider(p);
		_0024ZJ._0024dBb(_0024zJ._0024nSC());
		_0024QV(_0024ZJ);
		_0024ak = new CharacterInnerForcePropertiesProvider();
		_0024ak._0024BBb(_0024zJ._0024NSC());
		_0024QV(_0024ak);
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024CgC()._0024upC(this);
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public void _0024PpC(InnerPowerBranch p1, int p2)
	{
		_0024ZJ._0024DBb(_0024zJ._0024nSC());
		if (_0024Bk != null)
		{
			_0024Bk();
		}
	}

	public int _0024tKC()
	{
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_InnerPowerInitialLevelUpperLimit;
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
		foreach (ConfigDataInnerPowerUnitInfo item in _0024yv(InnerPowerUnitType.InnerPowerUnitType_WeaponLevel))
		{
			num = Math.Max(num, item.WeaponLevel);
		}
		return num;
	}

	public List<int> _0024TKC()
	{
		List<int> list = null;
		foreach (ConfigDataInnerPowerUnitInfo item in _0024UKC())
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

	public bool _0024uKC()
	{
		foreach (ConfigDataInnerPowerUnitInfo item in _0024UKC())
		{
			if (item.BattleAssistId > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024UKC()
	{
		List<ConfigDataInnerPowerUnitInfo> list = new List<ConfigDataInnerPowerUnitInfo>();
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in _0024Ak.Branch2Units)
		{
			int num = _0024zJ._0024nSC().get_Item(branch2Unit.Key);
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

	public IEnumerable<int> _0024qpC(bool p1, bool p2 = false)
	{
		List<int> list = new List<int>(20);
		List<int> list2 = new List<int>(20);
		Dictionary<InnerPowerBranch, int> dictionary = _0024zJ._0024nSC();
		foreach (InnerPowerSkillInfo skill in _0024Ak.Skills)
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
		for (int num = _0024bk._0024NjC(); num >= 0; num--)
		{
			bool flag = false;
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _0024bk._0024OjC(num);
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
		list.AddRange(_0024Yv(p1: true, p2));
		list2.AddRange(_0024Yv(p1: false, p2));
		if (!p1)
		{
			return list2;
		}
		return list;
	}

	public void _0024QpC(Dictionary<PropertiesId, int> p1)
	{
		_0024ak._0024CBb(p1);
		if (_0024ck != null)
		{
			_0024ck();
		}
	}

	public bool _0024vKC()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		return _0024zJ._0024OSC() >= configDataConfigableConstInt;
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024VKC(int p1)
	{
		int p2 = _0024TpC();
		return ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p2, p1);
	}

	public bool _0024wKC()
	{
		int p = _0024TpC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p);
		if (configDataInnerForceCharacterInfo == null)
		{
			return false;
		}
		return configDataInnerForceCharacterInfo.ArcaneSkills.Count > 0;
	}

	public void _0024rpC(Action p1)
	{
		_0024Bk = (Action)Delegate.Combine(_0024Bk, p1);
	}

	public void _0024RpC(Action p1)
	{
		_0024ck = (Action)Delegate.Combine(_0024ck, p1);
	}

	public IEnumerable<int> GetInnerForceArcaneSkills(bool p1)
	{
		return _0024zJ._0024oSC(p1);
	}

	public Dictionary<InnerPowerBranch, int> GetBranch2Level()
	{
		return _0024zJ._0024nSC();
	}

	public int _0024tpC()
	{
		return _0024zJ._0024OSC();
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024yv(InnerPowerUnitType p1)
	{
		List<ConfigDataInnerPowerUnitInfo> list = new List<ConfigDataInnerPowerUnitInfo>();
		if (_0024Ak == null)
		{
			return list;
		}
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in _0024Ak.Branch2Units)
		{
			int num = _0024zJ._0024nSC().get_Item(branch2Unit.Key);
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.UnitType == p1 && item.NeedCharLevel <= num)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.InnerPower;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<ConfigDataInnerPowerUnitInfo> list = _0024yv(InnerPowerUnitType.InnerPowerUnitType_Buff);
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

	protected virtual int _0024TpC()
	{
		return m_owner._0024UHd()._0024IJC();
	}

	private IEnumerable<int> _0024Yv(bool p1, bool p2 = false)
	{
		List<int> list = new List<int>(_0024zJ._0024oSC(p1));
		if (p2)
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
