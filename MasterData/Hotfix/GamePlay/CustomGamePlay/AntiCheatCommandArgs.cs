using Entitas;

namespace CustomGamePlay;

public class AntiCheatCommandArgs : IResetable
{
	public CommandID OwnerCommandID;

	public void Reset()
	{
	}
}
