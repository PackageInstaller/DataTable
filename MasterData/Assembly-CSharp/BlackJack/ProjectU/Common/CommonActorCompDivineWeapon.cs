using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompDivineWeapon : CommonActorCompBase, ICommonActorCompDivineWeapon, ICommonActorComp, ICommonActorDivineWeapon, IBufProvider
{
	protected ICommonActorDivineWeaponDataContainer m_dc;

	private ActorCompDivineWeaponPropertiesProvider _0024JJ;

	private Action _0024kJ;

	private Action _0024KJ;

	public CommonActorCompDivineWeapon(ICommonActorCompOwner _1, ICommonActorDivineWeaponDataContainer _1)
		: base(_1)
	{
		m_dc = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024JJ = new ActorCompDivineWeaponPropertiesProvider(m_owner, m_dc._0024DRC());
		m_owner._0024QGd()._0024VoC(_0024JJ);
		m_owner._0024hfC()._0024VoC(_0024JJ);
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public void _0024CoC(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Config.UnitType != DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				_0024JJ._0024ZV(_1);
			}
			_0024pv();
		}
	}

	public int _0024coC()
	{
		return m_dc._0024eRC();
	}

	public int _0024doC()
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = _0024Ov();
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return 0;
		}
		int num = _0024coC();
		if (num <= 0 || num > configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
		{
			DebugUtility._0024rdb("CommonActorCompDivineWeapon.GetDivineWeaponBattlePower error. skillLevel:{0} confMaxLevel:{1}", num, configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count);
			return 0;
		}
		return configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num - 1).BattlePower;
	}

	public void _0024DoC(Action _1)
	{
		_0024kJ = (Action)Delegate.Combine(_0024kJ, _1);
	}

	public void _0024eoC(Action _1)
	{
		_0024KJ = (Action)Delegate.Combine(_0024KJ, _1);
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.DivineWeapon;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<int> list = new List<int>();
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = _0024Ov();
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return list;
		}
		int num = _0024coC();
		if (num > 0 && num <= configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
		{
			list.AddRange(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num - 1).SkillBufIds);
		}
		return list;
	}

	public ConfigDataDivineWeaponEnhanceUnitInfo _0024Ov()
	{
		foreach (CharacterDivineWeaponEnhanceUnitInfo item in m_dc._0024DRC())
		{
			if (item.Config.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				return item.Config;
			}
		}
		return null;
	}

	protected void _0024pv()
	{
		if (_0024kJ != null)
		{
			_0024kJ();
		}
	}

	public void _0024EoC()
	{
		if (_0024KJ != null)
		{
			_0024KJ();
		}
	}
}
