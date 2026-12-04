using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[EnergyProgressType(EnergyProgressType.WeaponEnergyBuffProgress)]
public class WeaponEnergyBuffProgress : EnergyProgressBase
{
	private PropertyRegisterHandler? _registerHandler;

	public override void Init(World world, uint carrier, uint caster, EnergyProgressConfig? energyProgressConfig)
	{
		base.Init(world, carrier, caster, energyProgressConfig);
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			_registerHandler = PropertyUtils.RegisterOnValueChangeEvent(world, carrier, EPropertyEnum.WeaponEnergyBuffProgressMaxModify, RefreshMaxValue);
		}
	}

	public override void OnReset()
	{
		if (CacheWorld.IsRunningDedicatedServer() || CacheWorld.IsStandalone)
		{
			if (_registerHandler.HasValue)
			{
				PropertyUtils.UnRegisterOnValueChangeEvent(CacheWorld, Carrier, _registerHandler);
			}
			_registerHandler = null;
		}
		base.OnReset();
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

	public override void RefreshMaxValue(PropertyChangeInfo _)
	{
		float num = PropertyUtils.ApplyPropertyModifier(CacheWorld, EPropertyEnum.WeaponEnergyBuffProgressMaxModify, BaseMaxVal, Carrier);
		if (!CurrentValue.MaxFloat.Equals(num))
		{
			CurrentValue.MaxFloat = num;
		}
		if (CurrentValue.Value > CurrentValue.MaxFloat)
		{
			CurrentValue.Value = math.clamp(CurrentValue.Value, MinValue, CurrentValue.MaxFloat);
		}
	}
}
