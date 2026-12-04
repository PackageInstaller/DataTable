using CSnap.Core;

namespace CustomGamePlay;

[GenerateTemplate]
[EnergyProgressType(EnergyProgressType.WeaponSpinUpProgress)]
public class WeaponSpinUpProgress : EnergyProgressBase
{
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
