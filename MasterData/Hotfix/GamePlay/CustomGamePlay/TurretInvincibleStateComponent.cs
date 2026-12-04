using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class TurretInvincibleStateComponent : BaseComponent
{
	public uint CheckAtLogicFrame;

	public override void OnReset()
	{
		CheckAtLogicFrame = 0u;
	}
}
