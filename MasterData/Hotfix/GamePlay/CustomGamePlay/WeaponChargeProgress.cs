using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

[GenerateTemplate]
[EnergyProgressType(EnergyProgressType.ChargeDamageMultiplier)]
public class WeaponChargeProgress : EnergyProgressBase
{
	private WeaponFireLogicInstantConfigData _configData;

	public override void AccumulateEnergy(World world, int dataId, float accumulateNum, bool refreshDecreasePreTime, bool forceNetSync, bool syncChangeValue)
	{
		base.AccumulateEnergy(world, dataId, accumulateNum, refreshDecreasePreTime, forceNetSync, syncChangeValue);
		if (world.IsRunningDedicatedServer())
		{
			ProgressAccumulateArgs oneObject = CommonObjectPool.Instance().GetOneObject<ProgressAccumulateArgs>();
			oneObject.Init(this, accumulateNum);
			PassiveSkillUtils.DoCommand(world, Caster, Carrier, CommandID.EProgressAccumulate, oneObject);
		}
	}

	public override float GetFinalTriggerValue()
	{
		if (_configData == null)
		{
			GetOverheatConfig();
		}
		if (_configData != null)
		{
			return _configData.MaxChargeDamageMultiplier;
		}
		return base.GetFinalTriggerValue();
	}

	public override float GetInitMinValue()
	{
		if (_configData == null)
		{
			GetOverheatConfig();
		}
		if (_configData != null)
		{
			return _configData.InitialChargeDamageMultiplier;
		}
		return base.GetFinalTriggerValue();
	}

	private void GetOverheatConfig()
	{
		Entity entity = CacheWorld.GetEntity(Carrier);
		if (entity != null)
		{
			uint weaponId = WeaponUtil.GetWeaponId(PawnUtil.GetCurrentWeaponEntity(entity, CacheWorld));
			_configData = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(CacheWorld, weaponId, FireMode.First);
		}
	}

	protected override bool OnTrigger(World world)
	{
		if (world.IsRunningDedicatedServer())
		{
			ProgressFullArgs oneObject = CommonObjectPool.Instance().GetOneObject<ProgressFullArgs>();
			oneObject.Init(this);
			PassiveSkillUtils.DoCommand(world, Caster, Carrier, CommandID.EProgressFull, oneObject);
		}
		int currentTriggerCount = CurrentTriggerCount + 1;
		CurrentTriggerCount = currentTriggerCount;
		return true;
	}
}
