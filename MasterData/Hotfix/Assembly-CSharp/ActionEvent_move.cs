using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_move : ActionEvent
{
	public MoveType MoveType;

	public float MoveDistance;

	public float MoveSeconds;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_move>()?.Invoke(in_data, MoveType, MoveDistance, MoveSeconds);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_move actionEvent_move = in_src as ActionEvent_move;
			if (actionEvent_move != null)
			{
				MoveType = actionEvent_move.MoveType;
				MoveDistance = actionEvent_move.MoveDistance;
				MoveSeconds = actionEvent_move.MoveSeconds;
			}
		}
	}
}
