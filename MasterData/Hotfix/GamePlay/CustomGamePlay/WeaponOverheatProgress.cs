using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[EnergyProgressType(EnergyProgressType.WeaponOverheatProgress)]
public class WeaponOverheatProgress : EnergyProgressBase
{
	private PropertyRegisterHandler? _registerHandler;

	private WeaponAdditionOverheatConfigData _configData;

	public override void Init(World world, uint carrier, uint caster, EnergyProgressConfig? energyProgressConfig)
	{
		base.Init(world, carrier, caster, energyProgressConfig);
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			_registerHandler = PropertyUtils.RegisterOnValueChangeEvent(world, carrier, EPropertyEnum.OverheatTotalRate, RefreshMaxValue);
		}
	}

	public override void RefreshMaxValue(PropertyChangeInfo _)
	{
		float num = PropertyUtils.ApplyPropertyModifier(CacheWorld, EPropertyEnum.OverheatTotalRate, BaseMaxVal, Carrier);
		if (!CurrentValue.MaxFloat.Equals(num))
		{
			CurrentValue.MaxFloat = num;
		}
		if (CurrentValue.Value > CurrentValue.MaxFloat)
		{
			CurrentValue.Value = math.clamp(CurrentValue.Value, MinValue, CurrentValue.MaxFloat);
		}
	}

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
			return _configData.OverheatPointsTotalAmount;
		}
		return base.GetFinalTriggerValue();
	}

	private void GetOverheatConfig()
	{
		Entity entity = CacheWorld.GetEntity(Carrier);
		if (entity != null)
		{
			uint weaponId = WeaponUtil.GetWeaponId(PawnUtil.GetCurrentWeaponEntity(entity, CacheWorld));
			_configData = WeaponConfigManager.Manager.GetAdditionOverheatConfigData(CacheWorld, weaponId, FireMode.First);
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
