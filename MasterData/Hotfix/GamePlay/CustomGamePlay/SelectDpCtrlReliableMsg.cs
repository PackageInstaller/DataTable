using CSnap.Core;

namespace CustomGamePlay;

public class SelectDpCtrlReliableMsg : BaseReliableMsg
{
	public uint HandlingCollectorId;

	public uint InteractEntityId;

	public int HandleStateId;

	public int CtrlIndex;

	public int SelfIndex;

	public override void OnReset()
	{
		HandlingCollectorId = 0u;
		InteractEntityId = 0u;
		HandleStateId = 0;
		CtrlIndex = 0;
		SelfIndex = 0;
	}
}
