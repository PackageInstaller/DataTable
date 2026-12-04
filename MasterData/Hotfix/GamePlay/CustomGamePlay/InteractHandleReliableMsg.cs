using CSnap.Core;

namespace CustomGamePlay;

public class InteractHandleReliableMsg : BaseReliableMsg
{
	public uint HandlingCollectorId;

	public uint InteractEntityId;

	public int HandleStateId;

	public bool IsTrigger;

	public override void OnReset()
	{
		InteractEntityId = 0u;
		InteractEntityId = 0u;
		HandleStateId = 0;
		IsTrigger = false;
	}
}
