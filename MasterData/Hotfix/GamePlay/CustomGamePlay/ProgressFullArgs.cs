namespace CustomGamePlay;

public class ProgressFullArgs : PassiveCommandArgs
{
	public EnergyProgressBase? EnergyProgressBase;

	public ProgressFullArgs()
	{
		OwnerCommandID = CommandID.EProgressFull;
	}

	public void Init(EnergyProgressBase energyProgressBase)
	{
		EnergyProgressBase = energyProgressBase;
	}

	public override void OnReset()
	{
		EnergyProgressBase = null;
	}
}
