using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace ProjectU.LogicBase.Utility;

public static class PropertyUtil
{
	public static Fix64 _0024nf(BattleActorChar p1)
	{
		return Formula._0024AF(p1._0024pIC(PropertiesId.PropertiesId_AttackBase), p1._0024pIC(PropertiesId.PropertiesId_AttackGrowth), p1._0024pIC(PropertiesId.PropertiesId_Level), p1._0024pIC(PropertiesId.PropertiesId_AttackWeaponBase_S), p1._0024pIC(PropertiesId.PropertiesId_AttackWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_AddParamWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_AttackBaseMult_S), p1._0024pIC(PropertiesId.PropertiesId_AttackAdditional_S), p1._0024pIC(PropertiesId.PropertiesId_AttackMult_S));
	}

	public static Fix64 _0024Nf(BattleActorChar p1)
	{
		return Formula._0024BF(p1._0024pIC(PropertiesId.PropertiesId_SpiritBase), p1._0024pIC(PropertiesId.PropertiesId_SpiritGrowth), p1._0024pIC(PropertiesId.PropertiesId_Level), p1._0024pIC(PropertiesId.PropertiesId_SpiritWeaponBase_S), p1._0024pIC(PropertiesId.PropertiesId_SpiritWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_AddParamWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_SpiritBaseMult_S), p1._0024pIC(PropertiesId.PropertiesId_SpiritAdditional_S), p1._0024pIC(PropertiesId.PropertiesId_SpiritMult_S));
	}

	public static Fix64 _0024of(BattleActorChar p1)
	{
		return Formula._0024Yf(p1._0024pIC(PropertiesId.PropertiesId_PhysicDefendBase), p1._0024pIC(PropertiesId.PropertiesId_PhysicDefendGrowth), p1._0024pIC(PropertiesId.PropertiesId_Level), p1._0024pIC(PropertiesId.PropertiesId_PhysicDefendWeaponBase_S), p1._0024pIC(PropertiesId.PropertiesId_PhysicDefendWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_AddParamWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_PhysicDefendBaseMult_S), p1._0024pIC(PropertiesId.PropertiesId_PhysicDefendAdditional_S), p1._0024pIC(PropertiesId.PropertiesId_PhysicDefendMult_S));
	}

	public static Fix64 _0024Of(BattleActorChar p1)
	{
		return Formula._0024Zf(p1._0024pIC(PropertiesId.PropertiesId_MagicDefendBase), p1._0024pIC(PropertiesId.PropertiesId_MagicDefendGrowth), p1._0024pIC(PropertiesId.PropertiesId_Level), p1._0024pIC(PropertiesId.PropertiesId_MagicDefendWeaponBase_S), p1._0024pIC(PropertiesId.PropertiesId_MagicDefendWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_AddParamWeapon_S), p1._0024pIC(PropertiesId.PropertiesId_MagicDefendBaseMult_S), p1._0024pIC(PropertiesId.PropertiesId_MagicDefendAdditional_S), p1._0024pIC(PropertiesId.PropertiesId_MagicDefendMult_S));
	}

	public static Fix64 _0024pf(BattleActorChar p1)
	{
		return Formula._0024LF(p1._0024pIC(PropertiesId.PropertiesId_CriticalRateBase_S), p1._0024pIC(PropertiesId.PropertiesId_CriticalRateWeaponBase_S), p1._0024pIC(PropertiesId.PropertiesId_CriticalRateGrowth_S), p1._0024pIC(PropertiesId.PropertiesId_Level), p1._0024pIC(PropertiesId.PropertiesId_CriticalRateBaseMult_S), p1._0024pIC(PropertiesId.PropertiesId_CriticalRateAdditional_S), p1._0024pIC(PropertiesId.PropertiesId_CriticalRateMult_S));
	}

	public static Fix64 _0024Pf(ConfigDataInheritPropertyGroupInfo p1, int p2, Fix64 p3)
	{
		int num = 0;
		if (p1.InheritPercent.Count > p2)
		{
			num = p1.InheritPercent.get_Item(p2);
		}
		if (num > 0)
		{
			return p3 * (new Fix64(num) / new Fix64(10000));
		}
		return p3;
	}

	private static BattleActorChar _0024qf(BattleActorChar p1, int p2, BattleActorChar p3)
	{
		if ((p2 == -2 || p2 == -3) && p3 != null)
		{
			return p3;
		}
		return p1;
	}

	private static void _0024Qf(Dictionary<PropertiesId, Fix64> p1, BattleActorChar p2)
	{
		p1.Add(PropertiesId.PropertiesId_Level, p2._0024pIC(PropertiesId.PropertiesId_Level));
		p1.Add(PropertiesId.PropertiesId_AttackBase, _0024nf(p2));
		p1.Add(PropertiesId.PropertiesId_SpiritBase, _0024Nf(p2));
		p1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _0024of(p2));
		p1.Add(PropertiesId.PropertiesId_MagicDefendBase, _0024Of(p2));
		p1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _0024pf(p2));
		p1.Add(PropertiesId.PropertiesId_HpBaseMax, p2._0024GIC());
	}

	private static void _0024rf(Dictionary<PropertiesId, Fix64> p1, BattleActorChar p2)
	{
		p1.Add(PropertiesId.PropertiesId_Level, p2._0024pIC(PropertiesId.PropertiesId_Level));
		p1.Add(PropertiesId.PropertiesId_AttackBase, p2.GetAttack());
		p1.Add(PropertiesId.PropertiesId_SpiritBase, p2.GetSpirit());
		p1.Add(PropertiesId.PropertiesId_PhysicDefendBase, p2._0024ogC());
		p1.Add(PropertiesId.PropertiesId_MagicDefendBase, p2._0024pgC());
		p1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, p2._0024rgC());
		p1.Add(PropertiesId.PropertiesId_HpBaseMax, new Fix64(p2._0024UGC()));
	}

	public static void _0024Rf(out Dictionary<PropertiesId, Fix64> p1, BattleActorChar p2, int p3, BattleActorChar p4 = null)
	{
		p1 = null;
		if (p3 == 0)
		{
			return;
		}
		if (p3 < 0)
		{
			BattleActorChar p5 = _0024qf(p2, p3, p4);
			p1 = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);
			if (p3 == -3)
			{
				_0024rf(p1, p5);
			}
			else
			{
				_0024Qf(p1, p5);
			}
			return;
		}
		ConfigDataInheritPropertyGroupInfo configDataInheritPropertyGroupInfo = ConfigDataLoader.Instance.GetConfigDataInheritPropertyGroupInfo(p3);
		if (configDataInheritPropertyGroupInfo != null)
		{
			p1 = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);
			p1.Add(PropertiesId.PropertiesId_Level, p2._0024pIC(PropertiesId.PropertiesId_Level));
			p1.Add(PropertiesId.PropertiesId_AttackBase, _0024Pf(configDataInheritPropertyGroupInfo, 0, _0024nf(p2)));
			p1.Add(PropertiesId.PropertiesId_SpiritBase, _0024Pf(configDataInheritPropertyGroupInfo, 1, _0024Nf(p2)));
			p1.Add(PropertiesId.PropertiesId_PhysicDefendBase, _0024Pf(configDataInheritPropertyGroupInfo, 2, _0024of(p2)));
			p1.Add(PropertiesId.PropertiesId_MagicDefendBase, _0024Pf(configDataInheritPropertyGroupInfo, 3, _0024Of(p2)));
			p1.Add(PropertiesId.PropertiesId_CriticalRateBase_S, _0024Pf(configDataInheritPropertyGroupInfo, 4, _0024pf(p2)));
			p1.Add(PropertiesId.PropertiesId_HpBaseMax, _0024Pf(configDataInheritPropertyGroupInfo, 5, p2._0024GIC()));
		}
	}
}
