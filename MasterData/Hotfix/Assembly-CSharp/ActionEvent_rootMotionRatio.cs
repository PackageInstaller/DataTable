using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_rootMotionRatio : ActionEvent
{
	public EnumRootMotionRatio ChangeType = EnumRootMotionRatio.TimePass;

	public bool NeedTarget;

	public float ChangeRatioX = 1f;

	public float ChangeRatioY = 1f;

	public float ChangeRatioZ = 1f;

	public float ChangeSecond = 1f;

	public float CloseTargetDistance;

	public float MaxDistance = -1f;

	public bool CanMoveFarFromTarget = true;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_rootMotionRatio>()?.Invoke(in_data, ChangeType, NeedTarget, ChangeRatioX, ChangeRatioY, ChangeRatioZ, ChangeSecond, CloseTargetDistance, MaxDistance, CanMoveFarFromTarget);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_rootMotionRatio actionEvent_rootMotionRatio = in_src as ActionEvent_rootMotionRatio;
			if (actionEvent_rootMotionRatio != null)
			{
				ChangeType = actionEvent_rootMotionRatio.ChangeType;
				NeedTarget = actionEvent_rootMotionRatio.NeedTarget;
				CloseTargetDistance = actionEvent_rootMotionRatio.CloseTargetDistance;
				ChangeRatioX = actionEvent_rootMotionRatio.ChangeRatioX;
				ChangeRatioY = actionEvent_rootMotionRatio.ChangeRatioY;
				ChangeRatioZ = actionEvent_rootMotionRatio.ChangeRatioZ;
				ChangeSecond = actionEvent_rootMotionRatio.ChangeSecond;
				MaxDistance = actionEvent_rootMotionRatio.MaxDistance;
				CanMoveFarFromTarget = actionEvent_rootMotionRatio.CanMoveFarFromTarget;
			}
		}
	}
}
