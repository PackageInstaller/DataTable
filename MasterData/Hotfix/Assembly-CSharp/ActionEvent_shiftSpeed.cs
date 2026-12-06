using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_shiftSpeed : ActionEvent
{
	public float ShiftSpeed;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_shiftSpeed>()?.Invoke(in_data, ShiftSpeed);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_shiftSpeed actionEvent_shiftSpeed = in_src as ActionEvent_shiftSpeed;
			if (actionEvent_shiftSpeed != null)
			{
				ShiftSpeed = actionEvent_shiftSpeed.ShiftSpeed;
			}
		}
	}
}
