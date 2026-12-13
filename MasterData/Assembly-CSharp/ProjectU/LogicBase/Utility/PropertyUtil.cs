using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace ProjectU.LogicBase.Utility;

public static class PropertyUtil
{
	public static Fix64 _0024Mf(BattleActorChar _1)
	{
		return Formula._0024aF(_1._0024XdC(PropertiesId.PropertiesId_AttackBase), _1._0024XdC(PropertiesId.PropertiesId_AttackGrowth), _1._0024XdC(PropertiesId.PropertiesId_Level), _1._0024XdC(PropertiesId.PropertiesId_AttackWeaponBase_S), _1._0024XdC(PropertiesId.PropertiesId_AttackWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_AttackBaseMult_S), _1._0024XdC(PropertiesId.PropertiesId_AttackAdditional_S), _1._0024XdC(PropertiesId.PropertiesId_AttackMult_S));
	}

	public static Fix64 _0024nf(BattleActorChar _1)
	{
		return Formula._0024bF(_1._0024XdC(PropertiesId.PropertiesId_SpiritBase), _1._0024XdC(PropertiesId.PropertiesId_SpiritGrowth), _1._0024XdC(PropertiesId.PropertiesId_Level), _1._0024XdC(PropertiesId.PropertiesId_SpiritWeaponBase_S), _1._0024XdC(PropertiesId.PropertiesId_SpiritWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_SpiritBaseMult_S), _1._0024XdC(PropertiesId.PropertiesId_SpiritAdditional_S), _1._0024XdC(PropertiesId.PropertiesId_SpiritMult_S));
	}

	public static Fix64 _0024Nf(BattleActorChar _1)
	{
		return Formula._0024yf(_1._0024XdC(PropertiesId.PropertiesId_PhysicDefendBase), _1._0024XdC(PropertiesId.PropertiesId_PhysicDefendGrowth), _1._0024XdC(PropertiesId.PropertiesId_Level), _1._0024XdC(PropertiesId.PropertiesId_PhysicDefendWeaponBase_S), _1._0024XdC(PropertiesId.PropertiesId_PhysicDefendWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_PhysicDefendBaseMult_S), _1._0024XdC(PropertiesId.PropertiesId_PhysicDefendAdditional_S), _1._0024XdC(PropertiesId.PropertiesId_PhysicDefendMult_S));
	}

	public static Fix64 _0024of(BattleActorChar _1)
	{
		return Formula._0024zf(_1._0024XdC(PropertiesId.PropertiesId_MagicDefendBase), _1._0024XdC(PropertiesId.PropertiesId_MagicDefendGrowth), _1._0024XdC(PropertiesId.PropertiesId_Level), _1._0024XdC(PropertiesId.PropertiesId_MagicDefendWeaponBase_S), _1._0024XdC(PropertiesId.PropertiesId_MagicDefendWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024XdC(PropertiesId.PropertiesId_MagicDefendBaseMult_S), _1._0024XdC(PropertiesId.PropertiesId_MagicDefendAdditional_S), _1._0024XdC(PropertiesId.PropertiesId_MagicDefendMult_S));
	}

	public static Fix64 _0024Of(BattleActorChar _1)
	{
		return Formula._0024lF(_1._0024XdC(PropertiesId.PropertiesId_CriticalRateBase_S), _1._0024XdC(PropertiesId.PropertiesId_CriticalRateWeaponBase_S), _1._0024XdC(PropertiesId.PropertiesId_CriticalRateGrowth_S), _1._0024XdC(PropertiesId.PropertiesId_Level), _1._0024XdC(PropertiesId.PropertiesId_CriticalRateBaseMult_S), _1._0024XdC(PropertiesId.PropertiesId_CriticalRateAdditional_S), _1._0024XdC(PropertiesId.PropertiesId_CriticalRateMult_S));
	}

	public static Fix64 _0024pf(ConfigDataInheritPropertyGroupInfo _1, int _1, Fix64 _1)
	{
		int num = 0;
		if (_1.InheritPercent.Count > _1)
		{
			num = _1.InheritPercent.get_Item(_1);
		}
		if (num > 0)
		{
			return _1 * (new Fix64(num) / new Fix64(10000));
		}
		return _1;
	}

	private static BattleActorChar _0024Pf(BattleActorChar _1, int _1, BattleActorChar _1)
	{
		if ((_1 == -2 || _1 == -3) && _1 != null)
		{
			return _1;
		}
		return _1;
	}

	private static void _0024qf(Dictionary<PropertiesId, Fix64> _1, BattleActorChar _1)
	{
		_1.Add(PropertiesId.PropertiesId_Level, _1._0024XdC(PropertiesId.PropertiesId_Level));
		_1.Add(PropertiesId.PropertiesId_AttackBase, _0024Mf(_1));
		_1.Add(PropertiesId.PropertiesId_SpiritBase, _0024nf(_1));
		_1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _0024Nf(_1));
		_1.Add(PropertiesId.PropertiesId_MagicDefendBase, _0024of(_1));
		_1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _0024Of(_1));
		_1.Add(PropertiesId.PropertiesId_HpBaseMax, _1._0024pdC());
	}

	private static void _0024Qf(Dictionary<PropertiesId, Fix64> _1, BattleActorChar _1)
	{
		_1.Add(PropertiesId.PropertiesId_Level, _1._0024XdC(PropertiesId.PropertiesId_Level));
		_1.Add(PropertiesId.PropertiesId_AttackBase, _1.GetAttack());
		_1.Add(PropertiesId.PropertiesId_SpiritBase, _1.GetSpirit());
		_1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _1._0024WAC());
		_1.Add(PropertiesId.PropertiesId_MagicDefendBase, _1._0024XAC());
		_1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _1._0024ZAC());
		_1.Add(PropertiesId.PropertiesId_HpBaseMax, new Fix64(_1._0024dBC()));
	}

	public static void _0024rf(out Dictionary<PropertiesId, Fix64> _1, BattleActorChar _1, int _1, BattleActorChar _1 = null)
	{
		_1 = null;
		if (_1 == 0)
		{
			return;
		}
		if (_1 < 0)
		{
			BattleActorChar battleActorChar = _0024Pf(_1, _1, _1);
			_1 = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);
			if (_1 == -3)
			{
				_0024Qf(_1, battleActorChar);
			}
			else
			{
				_0024qf(_1, battleActorChar);
			}
			return;
		}
		ConfigDataInheritPropertyGroupInfo configDataInheritPropertyGroupInfo = ConfigDataLoader.Instance.GetConfigDataInheritPropertyGroupInfo(_1);
		if (configDataInheritPropertyGroupInfo != null)
		{
			_1 = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);
			_1.Add(PropertiesId.PropertiesId_Level, _1._0024XdC(PropertiesId.PropertiesId_Level));
			_1.Add(PropertiesId.PropertiesId_AttackBase, _0024pf(configDataInheritPropertyGroupInfo, 0, _0024Mf(_1)));
			_1.Add(PropertiesId.PropertiesId_SpiritBase, _0024pf(configDataInheritPropertyGroupInfo, 1, _0024nf(_1)));
			_1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _0024pf(configDataInheritPropertyGroupInfo, 2, _0024Nf(_1)));
			_1.Add(PropertiesId.PropertiesId_MagicDefendBase, _0024pf(configDataInheritPropertyGroupInfo, 3, _0024of(_1)));
			_1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _0024pf(configDataInheritPropertyGroupInfo, 4, _0024Of(_1)));
			_1.Add(PropertiesId.PropertiesId_HpBaseMax, _0024pf(configDataInheritPropertyGroupInfo, 5, _1._0024pdC()));
		}
	}
}
