using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_timeScale : ActionEvent
{
	public float Seconds = 1f;

	public float Scale = 1f;

	public bool EffectOnlyMe;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_timeScale>()?.Invoke(in_data, Seconds, Scale, EffectOnlyMe);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_timeScale actionEvent_timeScale = in_src as ActionEvent_timeScale;
			if (actionEvent_timeScale != null)
			{
				Seconds = actionEvent_timeScale.Seconds;
				Scale = actionEvent_timeScale.Scale;
				EffectOnlyMe = actionEvent_timeScale.EffectOnlyMe;
			}
		}
	}
}
