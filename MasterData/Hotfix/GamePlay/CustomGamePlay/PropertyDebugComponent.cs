using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class PropertyDebugComponent : BaseComponent
{
	public uint debugEntityId;

	public override void OnReset()
	{
		debugEntityId = 0u;
	}
}
