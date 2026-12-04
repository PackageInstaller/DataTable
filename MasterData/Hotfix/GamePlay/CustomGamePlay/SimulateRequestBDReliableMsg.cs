using CSnap.Core;

namespace CustomGamePlay;

public class SimulateRequestBDReliableMsg : BaseReliableMsg
{
	public uint PlayerEntityId;

	public uint RoleEntityId;

	public int Exp;

	public override void OnReset()
	{
		PlayerEntityId = 0u;
		RoleEntityId = 0u;
		Exp = 0;
	}
}
