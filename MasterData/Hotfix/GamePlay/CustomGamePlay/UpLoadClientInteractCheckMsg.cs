using CSnap.Core;

namespace CustomGamePlay;

public class UpLoadClientInteractCheckMsg : BaseReliableMsg
{
	public uint InteractId;

	public uint TargetId;

	public bool IsEnter = true;

	public override void OnReset()
	{
		InteractId = 0u;
		TargetId = 0u;
		IsEnter = true;
	}
}
