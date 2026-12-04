using CSnap.Core;

namespace CustomGamePlay;

public class InteractSelectItemReliableMsg : BaseReliableMsg
{
	public uint HandlingCollectorId;

	public uint InteractEntityId;

	public int HandleStateId;

	public int ItemId;

	public int Num;

	public override void OnReset()
	{
		HandlingCollectorId = 0u;
		InteractEntityId = 0u;
		HandleStateId = 0;
		ItemId = -1;
		Num = 0;
	}
}
