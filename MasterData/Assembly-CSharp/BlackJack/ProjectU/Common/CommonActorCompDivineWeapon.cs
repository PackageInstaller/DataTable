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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024JJ = new ActorCompDivineWeaponPropertiesProvider(m_owner, m_dc._0024GnC());
		m_owner._0024Ocd()._0024zJC(_0024JJ);
		m_owner._0024lAC()._0024zJC(_0024JJ);
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public void _0024gJC(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Config.UnitType != DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				_0024JJ._0024aw(_1);
			}
			_0024Pv();
		}
	}

	public int _0024FJC()
	{
		return m_dc._0024hnC();
	}

	public int _0024GJC()
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = _0024pv();
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return 0;
		}
		int num = _0024FJC();
		if (num <= 0 || num > configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
		{
			DebugUtility._0024Pdb("CommonActorCompDivineWeapon.GetDivineWeaponBattlePower error. skillLevel:{0} confMaxLevel:{1}", num, configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count);
			return 0;
		}
		return configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num - 1).BattlePower;
	}

	public void _0024hJC(Action _1)
	{
		_0024kJ = (Action)Delegate.Combine(_0024kJ, _1);
	}

	public void _0024HJC(Action _1)
	{
		_0024KJ = (Action)Delegate.Combine(_0024KJ, _1);
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.DivineWeapon;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<int> list = new List<int>();
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = _0024pv();
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return list;
		}
		int num = _0024FJC();
		if (num > 0 && num <= configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
		{
			list.AddRange(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num - 1).SkillBufIds);
		}
		return list;
	}

	public ConfigDataDivineWeaponEnhanceUnitInfo _0024pv()
	{
		foreach (CharacterDivineWeaponEnhanceUnitInfo item in m_dc._0024GnC())
		{
			if (item.Config.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				return item.Config;
			}
		}
		return null;
	}

	protected void _0024Pv()
	{
		if (_0024kJ != null)
		{
			_0024kJ();
		}
	}

	public void _0024iJC()
	{
		if (_0024KJ != null)
		{
			_0024KJ();
		}
	}
}
