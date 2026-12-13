using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace ProjectU.LogicBase.Utility;

public static class PropertyUtil
{
	public static Fix64 _0024nf(BattleActorChar _1)
	{
		return Formula._0024AF(_1._0024tHC(PropertiesId.PropertiesId_AttackBase), _1._0024tHC(PropertiesId.PropertiesId_AttackGrowth), _1._0024tHC(PropertiesId.PropertiesId_Level), _1._0024tHC(PropertiesId.PropertiesId_AttackWeaponBase_S), _1._0024tHC(PropertiesId.PropertiesId_AttackWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_AttackBaseMult_S), _1._0024tHC(PropertiesId.PropertiesId_AttackAdditional_S), _1._0024tHC(PropertiesId.PropertiesId_AttackMult_S));
	}

	public static Fix64 _0024Nf(BattleActorChar _1)
	{
		return Formula._0024BF(_1._0024tHC(PropertiesId.PropertiesId_SpiritBase), _1._0024tHC(PropertiesId.PropertiesId_SpiritGrowth), _1._0024tHC(PropertiesId.PropertiesId_Level), _1._0024tHC(PropertiesId.PropertiesId_SpiritWeaponBase_S), _1._0024tHC(PropertiesId.PropertiesId_SpiritWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_SpiritBaseMult_S), _1._0024tHC(PropertiesId.PropertiesId_SpiritAdditional_S), _1._0024tHC(PropertiesId.PropertiesId_SpiritMult_S));
	}

	public static Fix64 _0024of(BattleActorChar _1)
	{
		return Formula._0024Yf(_1._0024tHC(PropertiesId.PropertiesId_PhysicDefendBase), _1._0024tHC(PropertiesId.PropertiesId_PhysicDefendGrowth), _1._0024tHC(PropertiesId.PropertiesId_Level), _1._0024tHC(PropertiesId.PropertiesId_PhysicDefendWeaponBase_S), _1._0024tHC(PropertiesId.PropertiesId_PhysicDefendWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_PhysicDefendBaseMult_S), _1._0024tHC(PropertiesId.PropertiesId_PhysicDefendAdditional_S), _1._0024tHC(PropertiesId.PropertiesId_PhysicDefendMult_S));
	}

	public static Fix64 _0024Of(BattleActorChar _1)
	{
		return Formula._0024Zf(_1._0024tHC(PropertiesId.PropertiesId_MagicDefendBase), _1._0024tHC(PropertiesId.PropertiesId_MagicDefendGrowth), _1._0024tHC(PropertiesId.PropertiesId_Level), _1._0024tHC(PropertiesId.PropertiesId_MagicDefendWeaponBase_S), _1._0024tHC(PropertiesId.PropertiesId_MagicDefendWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_AddParamWeapon_S), _1._0024tHC(PropertiesId.PropertiesId_MagicDefendBaseMult_S), _1._0024tHC(PropertiesId.PropertiesId_MagicDefendAdditional_S), _1._0024tHC(PropertiesId.PropertiesId_MagicDefendMult_S));
	}

	public static Fix64 _0024pf(BattleActorChar _1)
	{
		return Formula._0024LF(_1._0024tHC(PropertiesId.PropertiesId_CriticalRateBase_S), _1._0024tHC(PropertiesId.PropertiesId_CriticalRateWeaponBase_S), _1._0024tHC(PropertiesId.PropertiesId_CriticalRateGrowth_S), _1._0024tHC(PropertiesId.PropertiesId_Level), _1._0024tHC(PropertiesId.PropertiesId_CriticalRateBaseMult_S), _1._0024tHC(PropertiesId.PropertiesId_CriticalRateAdditional_S), _1._0024tHC(PropertiesId.PropertiesId_CriticalRateMult_S));
	}

	public static Fix64 _0024Pf(ConfigDataInheritPropertyGroupInfo _1, int _1, Fix64 _1)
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

	private static BattleActorChar _0024qf(BattleActorChar _1, int _1, BattleActorChar _1)
	{
		if ((_1 == -2 || _1 == -3) && _1 != null)
		{
			return _1;
		}
		return _1;
	}

	private static void _0024Qf(Dictionary<PropertiesId, Fix64> _1, BattleActorChar _1)
	{
		_1.Add(PropertiesId.PropertiesId_Level, _1._0024tHC(PropertiesId.PropertiesId_Level));
		_1.Add(PropertiesId.PropertiesId_AttackBase, _0024nf(_1));
		_1.Add(PropertiesId.PropertiesId_SpiritBase, _0024Nf(_1));
		_1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _0024of(_1));
		_1.Add(PropertiesId.PropertiesId_MagicDefendBase, _0024Of(_1));
		_1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _0024pf(_1));
		_1.Add(PropertiesId.PropertiesId_HpBaseMax, _1._0024KHC());
	}

	private static void _0024rf(Dictionary<PropertiesId, Fix64> _1, BattleActorChar _1)
	{
		_1.Add(PropertiesId.PropertiesId_Level, _1._0024tHC(PropertiesId.PropertiesId_Level));
		_1.Add(PropertiesId.PropertiesId_AttackBase, _1.GetAttack());
		_1.Add(PropertiesId.PropertiesId_SpiritBase, _1.GetSpirit());
		_1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _1._0024SfC());
		_1.Add(PropertiesId.PropertiesId_MagicDefendBase, _1._0024TfC());
		_1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _1._0024VfC());
		_1.Add(PropertiesId.PropertiesId_HpBaseMax, new Fix64(_1._0024zFC()));
	}

	public static void _0024Rf(out Dictionary<PropertiesId, Fix64> _1, BattleActorChar _1, int _1, BattleActorChar _1 = null)
	{
		_1 = null;
		if (_1 == 0)
		{
			return;
		}
		if (_1 < 0)
		{
			BattleActorChar battleActorChar = _0024qf(_1, _1, _1);
			_1 = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);
			if (_1 == -3)
			{
				_0024rf(_1, battleActorChar);
			}
			else
			{
				_0024Qf(_1, battleActorChar);
			}
			return;
		}
		ConfigDataInheritPropertyGroupInfo configDataInheritPropertyGroupInfo = ConfigDataLoader.Instance.GetConfigDataInheritPropertyGroupInfo(_1);
		if (configDataInheritPropertyGroupInfo != null)
		{
			_1 = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);
			_1.Add(PropertiesId.PropertiesId_Level, _1._0024tHC(PropertiesId.PropertiesId_Level));
			_1.Add(PropertiesId.PropertiesId_AttackBase, _0024Pf(configDataInheritPropertyGroupInfo, 0, _0024nf(_1)));
			_1.Add(PropertiesId.PropertiesId_SpiritBase, _0024Pf(configDataInheritPropertyGroupInfo, 1, _0024Nf(_1)));
			_1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _0024Pf(configDataInheritPropertyGroupInfo, 2, _0024of(_1)));
			_1.Add(PropertiesId.PropertiesId_MagicDefendBase, _0024Pf(configDataInheritPropertyGroupInfo, 3, _0024Of(_1)));
			_1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _0024Pf(configDataInheritPropertyGroupInfo, 4, _0024pf(_1)));
			_1.Add(PropertiesId.PropertiesId_HpBaseMax, _0024Pf(configDataInheritPropertyGroupInfo, 5, _1._0024KHC()));
		}
	}
}
