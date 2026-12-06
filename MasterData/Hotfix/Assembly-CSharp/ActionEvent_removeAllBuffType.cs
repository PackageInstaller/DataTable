using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_removeAllBuffType : ActionEvent
{
	public int BuffType = -1;

	public string BuffAlias;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_removeAllBuff>()?.Invoke(in_data, BuffType, BuffAlias);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_removeAllBuffType actionEvent_removeAllBuffType = in_src as ActionEvent_removeAllBuffType;
			if (actionEvent_removeAllBuffType != null)
			{
				BuffType = actionEvent_removeAllBuffType.BuffType;
				BuffAlias = actionEvent_removeAllBuffType.BuffAlias;
			}
		}
	}
}
