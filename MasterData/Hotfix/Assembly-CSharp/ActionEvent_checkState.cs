using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;

[Serializable]
public class ActionEvent_checkState : ActionEvent
{
	public string AnimName = "";

	public List<VecStr2> Conditions = new List<VecStr2>();

	public EnumCheckType CheckType;

	public int PriorityChange;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_checkState>()?.Invoke(in_data, CheckType, Conditions, AnimName, PriorityChange);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (in_src == null)
		{
			return;
		}
		ActionEvent_checkState actionEvent_checkState = in_src as ActionEvent_checkState;
		if (actionEvent_checkState != null)
		{
			AnimName = actionEvent_checkState.AnimName;
			CheckType = actionEvent_checkState.CheckType;
			PriorityChange = actionEvent_checkState.PriorityChange;
			Conditions.Clear();
			for (int i = 0; i < actionEvent_checkState.Conditions.Count; i++)
			{
				Conditions.Add(new VecStr2(actionEvent_checkState.Conditions.get_Item(i).x, actionEvent_checkState.Conditions.get_Item(i).y));
			}
		}
	}
}
