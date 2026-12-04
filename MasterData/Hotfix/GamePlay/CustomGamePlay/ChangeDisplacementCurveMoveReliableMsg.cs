using CSnap.Core;

namespace CustomGamePlay;

public class ChangeDisplacementCurveMoveReliableMsg : BaseReliableMsg
{
	public BaseMoveStateInfo MoveStateInfo;

	public CustomDisplacementCurveStruct CustomConfig;

	public override void OnReset()
	{
		MoveStateInfo.Reset();
	}
}
