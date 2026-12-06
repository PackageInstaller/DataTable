using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_hitPause : ActionEvent
{
	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_hitPause>()?.Invoke(in_data);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			_ = in_src as ActionEvent_hitPause != null;
		}
	}
}
