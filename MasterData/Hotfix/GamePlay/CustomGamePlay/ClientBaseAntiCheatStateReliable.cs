using CSnap.Core;

namespace CustomGamePlay;

public class ClientBaseAntiCheatStateReliable : BaseReliableMsg
{
	public uint PlayerEntityID;

	public uint CurRoleEntityID;

	public uint ANTICHEATEVENTTYPE;

	public override void OnReset()
	{
		PlayerEntityID = 0u;
		CurRoleEntityID = 0u;
		ANTICHEATEVENTTYPE = 0u;
	}
}
