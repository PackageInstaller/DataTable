using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompFaBaoEquip : BattleActorCompBase, IBattleActorCompFaBaoEquip, IBattleActorComp, ICommonActorComp, IBattleActorFaBaoEquip, IBattleActorEquipByEnv
{
	private Dictionary<PropertiesId, PropertiesId> _0024Nk = new Dictionary<PropertiesId, PropertiesId>(EqualityComparer.m_propertiesIdComparer);

	private Dictionary<BattleActorFaBao, ConfigDataFaBaoCarryInfo> _0024ok = new Dictionary<BattleActorFaBao, ConfigDataFaBaoCarryInfo>();

	private ConfigDataFaBaoCarry _0024Ok;

	protected IBattleActorCompPropertiesCalc m_limitedpropertiesCalculater;

	public BattleActorCompFaBaoEquip(IBattleActorCompOwner p1)
		: base(p1)
	{
		m_limitedpropertiesCalculater = p1._0024qtC();
		_0024kV();
	}

	private void _0024kV()
	{
		_0024Nk.Add(PropertiesId.PropertiesId_HpAdditional_D, PropertiesId.PropertiesId_HpMax_F);
		_0024Nk.Add(PropertiesId.PropertiesId_AttackAdditional_D, PropertiesId.PropertiesId_Attack_F);
		_0024Nk.Add(PropertiesId.PropertiesId_PhysicDefendAdditional_D, PropertiesId.PropertiesId_PhysicDefend_F);
		_0024Nk.Add(PropertiesId.PropertiesId_SpiritAdditional_D, PropertiesId.PropertiesId_Spirit_F);
		_0024Nk.Add(PropertiesId.PropertiesId_MagicDefendAdditional_D, PropertiesId.PropertiesId_MagicDefend_F);
		_0024Nk.Add(PropertiesId.PropertiesId_CriticalRateAdditional_D, PropertiesId.PropertiesId_CriticalRate_F);
	}

	protected bool _0024KV(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.Zero;
		if (!_0024Nk.ContainsKey(p1))
		{
			return false;
		}
		ConfigDataFaBaoAttachEnergyInfo configDataFaBaoAttachEnergyInfo = null;
		BattleTeamBase battleTeamBase = m_owner._0024PtC()._0024cGC();
		if (battleTeamBase != null)
		{
			configDataFaBaoAttachEnergyInfo = battleTeamBase.FabaoAttachEnergeConf;
		}
		foreach (KeyValuePair<BattleActorFaBao, ConfigDataFaBaoCarryInfo> item in _0024ok)
		{
			ConfigDataFaBaoCarryInfo value = item.Value;
			BattleActorFaBao key = item.Key;
			Fix64 fix = Formula.Fix64_10000;
			if (value != null)
			{
				fix = new Fix64(value.SlotRatio);
				if (configDataFaBaoAttachEnergyInfo != null && configDataFaBaoAttachEnergyInfo.HaveRatioOfSlot())
				{
					fix += new Fix64(configDataFaBaoAttachEnergyInfo.GetRatioOfSlotId(value.SlotId));
				}
				if (key._0024ij() > 0)
				{
					fix += new Fix64(key._0024ij());
				}
			}
			PropertiesId p3 = _0024Nk.get_Item(p1);
			Fix64 fix2 = key._0024LGC(p3);
			fix2 *= fix / Formula.Fix64_10000;
			p2 += fix2;
		}
		return true;
	}

	public void _0024jPC(int p1, IEnumerable<BattleActorFaBao> p2)
	{
		if (p1 == 0)
		{
			return;
		}
		BattleTeamBase battleTeamBase = m_owner._0024PtC()._0024cGC();
		if (battleTeamBase == null)
		{
			return;
		}
		_0024Ok = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(p1);
		foreach (BattleActorFaBao item in p2)
		{
			int p3 = battleTeamBase._0024EIA(item._0024Hj());
			ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024Ok.GetSlotInfoOfCarry(p3);
			_0024ok.Add(item, slotInfoOfCarry);
		}
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		foreach (PropertiesId key in _0024Nk.Keys)
		{
			if (_0024KV(key, out var p4))
			{
				int p5 = (int)(long)p4;
				list.Add(new CommonPropertyInfo(key, p5));
			}
		}
		SimplePropertiesProvider p6 = new SimplePropertiesProvider(list);
		m_limitedpropertiesCalculater._0024upC(p6);
	}
}
