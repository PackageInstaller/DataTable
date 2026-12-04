using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class VisibleInfoComponent : BaseComponent
{
	public uint CommandFrame;

	public bool Visible;

	public override void OnReset()
	{
		CommandFrame = 0u;
		Visible = true;
	}
}
