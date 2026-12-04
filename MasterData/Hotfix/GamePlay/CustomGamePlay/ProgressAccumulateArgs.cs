namespace CustomGamePlay;

public class ProgressAccumulateArgs : PassiveCommandArgs
{
	public EnergyProgressBase? EnergyProgressBase;

	public float AccumulateNum;

	public ProgressAccumulateArgs()
	{
		OwnerCommandID = CommandID.EProgressAccumulate;
	}

	public void Init(EnergyProgressBase energyProgressBase, float accumulateNum)
	{
		EnergyProgressBase = energyProgressBase;
		AccumulateNum = accumulateNum;
	}

	public override void OnReset()
	{
		EnergyProgressBase = null;
		AccumulateNum = 0f;
	}
}
