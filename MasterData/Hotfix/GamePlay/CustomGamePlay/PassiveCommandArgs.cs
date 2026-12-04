using Entitas;

namespace CustomGamePlay;

public class PassiveCommandArgs : IResetable
{
	public CommandID OwnerCommandID;

	public AntiCheatCommandArgs AntiCheatCommandArgs;

	public PassiveCommandArgs()
	{
		OwnerCommandID = CommandID.ENone;
	}

	public void Reset()
	{
		OnReset();
	}

	public virtual void OnReset()
	{
		AntiCheatCommandArgs = null;
	}
}
