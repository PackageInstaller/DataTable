using CSnap.Core;

namespace CustomGamePlay;

public class ChangeMoveStateReliableMsg : BaseReliableMsg
{
	public BaseMoveStateInfo MoveStateInfo;

	public override void OnReset()
	{
		MoveStateInfo.Reset();
	}
}
