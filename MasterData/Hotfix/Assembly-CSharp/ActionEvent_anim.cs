using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_anim : ActionEvent
{
	public string AnimName = "";

	public bool FaceLastHitDir;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_playAnim>()?.Invoke(in_data, AnimName, FaceLastHitDir);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_anim actionEvent_anim = in_src as ActionEvent_anim;
			if (actionEvent_anim != null)
			{
				AnimName = actionEvent_anim.AnimName;
				FaceLastHitDir = actionEvent_anim.FaceLastHitDir;
			}
		}
	}
}
