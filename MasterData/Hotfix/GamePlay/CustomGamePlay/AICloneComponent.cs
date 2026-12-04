using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AICloneComponent : BaseComponent
{
	public uint OwnerId;

	public override void OnReset()
	{
		OwnerId = 0u;
	}
}
