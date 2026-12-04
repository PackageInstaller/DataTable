using CSnap.Core;

namespace CustomGamePlay;

[DontSerialize]
[Game]
public class BlipComponent : BaseComponent
{
	public BlipType blipype;

	public override void OnReset()
	{
		blipype = BlipType.None;
	}
}
