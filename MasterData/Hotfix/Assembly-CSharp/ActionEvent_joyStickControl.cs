using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_joyStickControl : ActionEvent
{
	public bool Enable = true;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_joyStickControl>()?.Invoke(in_data, Enable);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_joyStickControl actionEvent_joyStickControl = in_src as ActionEvent_joyStickControl;
			if (actionEvent_joyStickControl != null)
			{
				Enable = actionEvent_joyStickControl.Enable;
			}
		}
	}
}
