using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_matModifier : ActionEvent
{
	public static readonly string MM_SRC_PATH = "";

	public string MMString = string.Empty;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_matModifier>()?.Invoke(in_data, MMString);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_matModifier actionEvent_matModifier = in_src as ActionEvent_matModifier;
			if (actionEvent_matModifier != null)
			{
				MMString = actionEvent_matModifier.MMString;
			}
		}
	}
}
