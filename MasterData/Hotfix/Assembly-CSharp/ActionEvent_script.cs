using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_script : ActionEvent
{
	public string ScriptName;

	public string FuncName;

	public bool OnlyPlayerCanPlay;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_script>()?.Invoke(in_data, ScriptName, FuncName, OnlyPlayerCanPlay);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_script actionEvent_script = in_src as ActionEvent_script;
			if (actionEvent_script != null)
			{
				ScriptName = actionEvent_script.ScriptName;
				FuncName = actionEvent_script.FuncName;
				OnlyPlayerCanPlay = actionEvent_script.OnlyPlayerCanPlay;
			}
		}
	}
}
