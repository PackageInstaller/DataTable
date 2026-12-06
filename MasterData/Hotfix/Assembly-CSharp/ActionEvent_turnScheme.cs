using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_turnScheme : ActionEvent
{
	public EnumTurnScheme TurnScheme;

	public bool Reverse;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_turnScheme>()?.Invoke(in_data, (int)TurnScheme, Reverse);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_turnScheme actionEvent_turnScheme = in_src as ActionEvent_turnScheme;
			if (actionEvent_turnScheme != null)
			{
				TurnScheme = actionEvent_turnScheme.TurnScheme;
				Reverse = actionEvent_turnScheme.Reverse;
			}
		}
	}
}
