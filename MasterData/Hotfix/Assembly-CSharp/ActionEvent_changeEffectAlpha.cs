using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_changeEffectAlpha : ActionEvent
{
	public string Alias = string.Empty;

	public float From;

	public float To;

	public float Time;

	public override bool Exec(ActionData in_data)
	{
		if (Time > 0f)
		{
			Singleton<SignalManager>.Get().Find<Signal_ActionEvent_changeEffectAlpha>()?.Invoke(in_data, Alias, From, To, Time);
		}
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_changeEffectAlpha actionEvent_changeEffectAlpha = in_src as ActionEvent_changeEffectAlpha;
			if (actionEvent_changeEffectAlpha != null)
			{
				Alias = actionEvent_changeEffectAlpha.Alias;
				From = actionEvent_changeEffectAlpha.From;
				To = actionEvent_changeEffectAlpha.To;
				Time = actionEvent_changeEffectAlpha.Time;
			}
		}
	}
}
