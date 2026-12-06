using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;

[Serializable]
public class ActionEvent_selfFrameJump : ActionEvent
{
	public List<VecStr2> Conditions = new List<VecStr2>();

	public EnumFrameJumpCheckType CheckType;

	public List<bool> ConsumeStamina = new List<bool>();

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_selfFrameJump>()?.Invoke(in_data, CheckType, Conditions, ConsumeStamina);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (in_src == null)
		{
			return;
		}
		ActionEvent_selfFrameJump actionEvent_selfFrameJump = in_src as ActionEvent_selfFrameJump;
		if (actionEvent_selfFrameJump != null)
		{
			CheckType = actionEvent_selfFrameJump.CheckType;
			Conditions.Clear();
			for (int i = 0; i < actionEvent_selfFrameJump.Conditions.Count; i++)
			{
				Conditions.Add(new VecStr2(actionEvent_selfFrameJump.Conditions.get_Item(i).x, actionEvent_selfFrameJump.Conditions.get_Item(i).y));
			}
			ConsumeStamina.Clear();
			for (int j = 0; j < actionEvent_selfFrameJump.ConsumeStamina.Count; j++)
			{
				ConsumeStamina.Add(actionEvent_selfFrameJump.ConsumeStamina.get_Item(j));
			}
		}
	}
}
