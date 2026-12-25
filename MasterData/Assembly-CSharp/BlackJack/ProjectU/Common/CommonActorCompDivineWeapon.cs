using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompDivineWeapon : CommonActorCompBase, ICommonActorCompDivineWeapon, ICommonActorComp, ICommonActorDivineWeapon, IBufProvider
{
	protected ICommonActorDivineWeaponDataContainer m_dc;

	private ActorCompDivineWeaponPropertiesProvider _0024kJ;

	private Action _0024KJ;

	private Action _0024lJ;

	public CommonActorCompDivineWeapon(ICommonActorCompOwner p1, ICommonActorDivineWeaponDataContainer p2)
		: base(p1)
	{
		m_dc = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024kJ = new ActorCompDivineWeaponPropertiesProvider(m_owner, m_dc._0024cSC());
		m_owner._0024SHd()._0024upC(_0024kJ);
		m_owner._0024CgC()._0024upC(_0024kJ);
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public void _0024bpC(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Config.UnitType != DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				_0024kJ._0024bw(p1);
			}
			_0024Qv();
		}
	}

	public int _0024ApC()
	{
		return m_dc._0024CSC();
	}

	public int _0024BpC()
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = _0024qv();
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return 0;
		}
		int num = _0024ApC();
		if (num <= 0 || num > configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
		{
			DebugUtility._0024WDb("CommonActorCompDivineWeapon.GetDivineWeaponBattlePower error. skillLevel:{0} confMaxLevel:{1}", num, configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count);
			return 0;
		}
		return configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num - 1).BattlePower;
	}

	public void _0024cpC(Action p1)
	{
		_0024KJ = (Action)Delegate.Combine(_0024KJ, p1);
	}

	public void _0024CpC(Action p1)
	{
		_0024lJ = (Action)Delegate.Combine(_0024lJ, p1);
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.DivineWeapon;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<int> list = new List<int>();
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = _0024qv();
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return list;
		}
		int num = _0024ApC();
		if (num > 0 && num <= configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
		{
			list.AddRange(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num - 1).SkillBufIds);
		}
		return list;
	}

	public ConfigDataDivineWeaponEnhanceUnitInfo _0024qv()
	{
		foreach (CharacterDivineWeaponEnhanceUnitInfo item in m_dc._0024cSC())
		{
			if (item.Config.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				return item.Config;
			}
		}
		return null;
	}

	protected void _0024Qv()
	{
		if (_0024KJ != null)
		{
			_0024KJ();
		}
	}

	public void _0024dpC()
	{
		if (_0024lJ != null)
		{
			_0024lJ();
		}
	}
}
