using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_forceCloseTarget : ActionEvent
{
	public float Second = 1f;

	public float Distance;

	public float MaxDistance = -1f;

	public EnumForceCloseType ForceCloseType;

	public string CloseMarkername = "";

	public bool ConsiderTargetSize;

	public bool CanMoveFarFromTarget = true;

	public bool UseMarkerRotation;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_forceCloseTarget>()?.Invoke(in_data, Second, Distance, MaxDistance, ForceCloseType, CloseMarkername, ConsiderTargetSize, CanMoveFarFromTarget, UseMarkerRotation);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_forceCloseTarget actionEvent_forceCloseTarget = in_src as ActionEvent_forceCloseTarget;
			if (actionEvent_forceCloseTarget != null)
			{
				Distance = actionEvent_forceCloseTarget.Distance;
				MaxDistance = actionEvent_forceCloseTarget.MaxDistance;
				Second = actionEvent_forceCloseTarget.Second;
				ForceCloseType = actionEvent_forceCloseTarget.ForceCloseType;
				CloseMarkername = actionEvent_forceCloseTarget.CloseMarkername;
				ConsiderTargetSize = actionEvent_forceCloseTarget.ConsiderTargetSize;
				CanMoveFarFromTarget = actionEvent_forceCloseTarget.CanMoveFarFromTarget;
				UseMarkerRotation = actionEvent_forceCloseTarget.UseMarkerRotation;
			}
		}
	}
}
