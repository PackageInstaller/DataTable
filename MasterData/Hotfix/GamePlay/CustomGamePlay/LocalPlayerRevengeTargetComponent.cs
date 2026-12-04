using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class LocalPlayerRevengeTargetComponent : BaseComponent
{
	public uint MarkFrame;

	public uint RevengeTargetID;

	public override void OnReset()
	{
		MarkFrame = 0u;
		RevengeTargetID = 0u;
	}
}
