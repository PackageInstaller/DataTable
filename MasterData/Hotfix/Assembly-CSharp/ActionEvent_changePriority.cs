using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_changePriority : ActionEvent
{
	public int Offset;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_changePriority>()?.Invoke(in_data, Offset);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_changePriority actionEvent_changePriority = in_src as ActionEvent_changePriority;
			if (actionEvent_changePriority != null)
			{
				Offset = actionEvent_changePriority.Offset;
			}
		}
	}
}
