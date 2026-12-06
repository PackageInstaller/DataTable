using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_colliderControl : ActionEvent
{
	public string ColliderName = "";

	public bool Enable;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_colliderControl>()?.Invoke(in_data, ColliderName, Enable);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_colliderControl actionEvent_colliderControl = in_src as ActionEvent_colliderControl;
			if (actionEvent_colliderControl != null)
			{
				ColliderName = actionEvent_colliderControl.ColliderName;
				Enable = actionEvent_colliderControl.Enable;
			}
		}
	}
}
