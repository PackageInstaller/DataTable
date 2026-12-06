using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_freeHeight : ActionEvent
{
	public bool FreeHeight;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_freeHeight>()?.Invoke(in_data, FreeHeight);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_freeHeight actionEvent_freeHeight = in_src as ActionEvent_freeHeight;
			if (actionEvent_freeHeight != null)
			{
				FreeHeight = actionEvent_freeHeight.FreeHeight;
			}
		}
	}
}
