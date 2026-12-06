using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_actionCanFinish : ActionEvent
{
	public bool IfMoveCanInterrupt;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_actionCanFinish>()?.Invoke(in_data, IfMoveCanInterrupt);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_actionCanFinish actionEvent_actionCanFinish = in_src as ActionEvent_actionCanFinish;
			if (actionEvent_actionCanFinish != null)
			{
				IfMoveCanInterrupt = actionEvent_actionCanFinish.IfMoveCanInterrupt;
			}
		}
	}
}
