using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_removeEffect : ActionEvent
{
	public string AliasName = "";

	public bool ClearScene;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_removeEffect>()?.Invoke(in_data, AliasName, ClearScene);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_removeEffect actionEvent_removeEffect = in_src as ActionEvent_removeEffect;
			if (actionEvent_removeEffect != null)
			{
				AliasName = actionEvent_removeEffect.AliasName;
				ClearScene = actionEvent_removeEffect.ClearScene;
			}
		}
	}
}
