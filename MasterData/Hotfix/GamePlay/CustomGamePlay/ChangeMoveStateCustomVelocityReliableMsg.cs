using CSnap.Core;

namespace CustomGamePlay;

public class ChangeMoveStateCustomVelocityReliableMsg : BaseReliableMsg
{
	public uint TargetEntityId;

	public BaseMoveStateInfo MoveStateInfo;

	public CustomVelocityConfig CustomConfig;

	public override void OnReset()
	{
		MoveStateInfo.Reset();
		TargetEntityId = 0u;
	}
}
