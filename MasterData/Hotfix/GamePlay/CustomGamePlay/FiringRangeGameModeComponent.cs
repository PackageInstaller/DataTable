using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class FiringRangeGameModeComponent : BaseComponent
{
	[DontSerialize]
	public uint SelectRoleId;

	public override void OnReset()
	{
		SelectRoleId = 0u;
	}
}
