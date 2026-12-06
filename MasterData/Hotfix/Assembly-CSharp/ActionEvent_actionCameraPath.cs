using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_actionCameraPath : ActionEvent
{
	public string AssetName = "";

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_playActionCameraPath>()?.Invoke(in_data, AssetName);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_actionCameraPath actionEvent_actionCameraPath = in_src as ActionEvent_actionCameraPath;
			if (actionEvent_actionCameraPath != null)
			{
				AssetName = actionEvent_actionCameraPath.AssetName;
			}
		}
	}
}
