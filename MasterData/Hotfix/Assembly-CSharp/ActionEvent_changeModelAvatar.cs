using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_changeModelAvatar : ActionEvent
{
	public int ModelAvatarId;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_changeModelAvatarId>()?.Invoke(in_data, ModelAvatarId);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_changeModelAvatar actionEvent_changeModelAvatar = in_src as ActionEvent_changeModelAvatar;
			if (actionEvent_changeModelAvatar != null)
			{
				ModelAvatarId = actionEvent_changeModelAvatar.ModelAvatarId;
			}
		}
	}
}
