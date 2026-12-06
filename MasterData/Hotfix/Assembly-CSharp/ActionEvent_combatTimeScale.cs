using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_combatTimeScale : ActionEvent
{
	public float Scale;

	public int Prior;

	public float Seconds;

	public bool EffectSelf;

	public bool EffectScene;

	public bool TimeStop;

	public TimeScaleParamType ParamType;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_combatTimeScale>()?.Invoke(in_data, Scale, Prior, Seconds, EffectSelf, EffectScene, ParamType);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_combatTimeScale actionEvent_combatTimeScale = in_src as ActionEvent_combatTimeScale;
			if (actionEvent_combatTimeScale != null)
			{
				Scale = actionEvent_combatTimeScale.Scale;
				Prior = actionEvent_combatTimeScale.Prior;
				Seconds = actionEvent_combatTimeScale.Seconds;
				EffectSelf = actionEvent_combatTimeScale.EffectSelf;
				EffectScene = actionEvent_combatTimeScale.EffectScene;
				TimeStop = actionEvent_combatTimeScale.TimeStop;
				ParamType = actionEvent_combatTimeScale.ParamType;
			}
		}
	}
}
