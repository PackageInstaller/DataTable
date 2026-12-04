using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class S2CPayloadHoldingReliableMsg : BaseReliableMsg
{
	public uint OldHoldingGroupId;

	public uint HoldingGroupId;

	public float3 Pos;

	public override void OnReset()
	{
		OldHoldingGroupId = 0u;
		HoldingGroupId = 0u;
	}
}
