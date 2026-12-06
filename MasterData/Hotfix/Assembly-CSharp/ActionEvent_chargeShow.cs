using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_chargeShow : ActionEvent
{
	public int Period;

	public float Duration;

	public bool IsLast;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_chargeShow>()?.Invoke(in_data, Period, Duration, IsLast);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_chargeShow actionEvent_chargeShow = in_src as ActionEvent_chargeShow;
			Period = actionEvent_chargeShow.Period;
			Duration = actionEvent_chargeShow.Duration;
			IsLast = actionEvent_chargeShow.IsLast;
		}
	}
}
