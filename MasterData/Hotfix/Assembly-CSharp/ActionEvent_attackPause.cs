using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_attackPause : ActionEvent
{
	public float Seconds = 1f;

	public float Scale = 1f;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_attackPause>()?.Invoke(in_data, Seconds, Scale);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_attackPause actionEvent_attackPause = in_src as ActionEvent_attackPause;
			if (actionEvent_attackPause != null)
			{
				Seconds = actionEvent_attackPause.Seconds;
				Scale = actionEvent_attackPause.Scale;
			}
		}
	}
}
