using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompFaBaoEquip : BattleActorCompBase, IBattleActorCompFaBaoEquip, IBattleActorComp, ICommonActorComp, IBattleActorFaBaoEquip, IBattleActorEquipByEnv
{
	private Dictionary<PropertiesId, PropertiesId> _0024nk = new Dictionary<PropertiesId, PropertiesId>(EqualityComparer.m_propertiesIdComparer);

	private Dictionary<BattleActorFaBao, ConfigDataFaBaoCarryInfo> _0024Nk = new Dictionary<BattleActorFaBao, ConfigDataFaBaoCarryInfo>();

	private ConfigDataFaBaoCarry _0024ok;

	protected IBattleActorCompPropertiesCalc m_limitedpropertiesCalculater;

	public BattleActorCompFaBaoEquip(IBattleActorCompOwner _1)
		: base(_1)
	{
		m_limitedpropertiesCalculater = _1._0024UNC();
		_0024jV();
	}

	private void _0024jV()
	{
		_0024nk.Add(PropertiesId.PropertiesId_HpAdditional_D, PropertiesId.PropertiesId_HpMax_F);
		_0024nk.Add(PropertiesId.PropertiesId_AttackAdditional_D, PropertiesId.PropertiesId_Attack_F);
		_0024nk.Add(PropertiesId.PropertiesId_PhysicDefendAdditional_D, PropertiesId.PropertiesId_PhysicDefend_F);
		_0024nk.Add(PropertiesId.PropertiesId_SpiritAdditional_D, PropertiesId.PropertiesId_Spirit_F);
		_0024nk.Add(PropertiesId.PropertiesId_MagicDefendAdditional_D, PropertiesId.PropertiesId_MagicDefend_F);
		_0024nk.Add(PropertiesId.PropertiesId_CriticalRateAdditional_D, PropertiesId.PropertiesId_CriticalRate_F);
	}

	protected bool _0024JV(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024nk.ContainsKey(_1))
		{
			return false;
		}
		ConfigDataFaBaoAttachEnergyInfo configDataFaBaoAttachEnergyInfo = null;
		BattleTeamBase battleTeamBase = m_owner._0024uNC()._0024KbC();
		if (battleTeamBase != null)
		{
			configDataFaBaoAttachEnergyInfo = battleTeamBase.FabaoAttachEnergeConf;
		}
		foreach (KeyValuePair<BattleActorFaBao, ConfigDataFaBaoCarryInfo> item in _0024Nk)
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
			PropertiesId propertiesId = _0024nk.get_Item(_1);
			Fix64 fix2 = key._0024ubC(propertiesId);
			fix2 *= fix / Formula.Fix64_10000;
			_1 += fix2;
		}
		return true;
	}

	public void _0024okC(int _1, IEnumerable<BattleActorFaBao> _1)
	{
		if (_1 == 0)
		{
			return;
		}
		BattleTeamBase battleTeamBase = m_owner._0024uNC()._0024KbC();
		if (battleTeamBase == null)
		{
			return;
		}
		_0024ok = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(_1);
		foreach (BattleActorFaBao item in _1)
		{
			int num = battleTeamBase._0024tiA(item._0024Hj());
			ConfigDataFaBaoCarryInfo slotInfoOfCarry = _0024ok.GetSlotInfoOfCarry(num);
			_0024Nk.Add(item, slotInfoOfCarry);
		}
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		foreach (PropertiesId key in _0024nk.Keys)
		{
			if (_0024JV(key, out var _2))
			{
				int num2 = (int)(long)_2;
				list.Add(new CommonPropertyInfo(key, num2));
			}
		}
		SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(list);
		m_limitedpropertiesCalculater._0024zJC(simplePropertiesProvider);
	}
}
