using CSnap.Core;

namespace CustomGamePlay;

public class ForceBackToSpawnPointC2SReliableMsg : BaseReliableMsg
{
	public uint PlayerEntityId;

	public override void OnReset()
	{
		PlayerEntityId = 0u;
	}
}
