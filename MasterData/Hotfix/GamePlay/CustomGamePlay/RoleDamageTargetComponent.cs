using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class RoleDamageTargetComponent : BaseComponent
{
	public uint LastDamageTargetId;

	public override void OnReset()
	{
		LastDamageTargetId = 0u;
	}
}
