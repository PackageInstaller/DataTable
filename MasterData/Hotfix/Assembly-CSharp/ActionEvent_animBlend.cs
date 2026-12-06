using System;
using Framework.Helper;
using Framework.Signal;
using UnityEngine;

[Serializable]
public class ActionEvent_animBlend : ActionEvent
{
	public float LastSec = 1f;

	public string AnimFrom = "";

	public string AnimTo = "";

	public AnimationCurve BlendCurve = new AnimationCurve();

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_animBlend>()?.Invoke(in_data, this);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_animBlend actionEvent_animBlend = in_src as ActionEvent_animBlend;
			if (actionEvent_animBlend != null)
			{
				LastSec = actionEvent_animBlend.LastSec;
				AnimFrom = actionEvent_animBlend.AnimFrom;
				AnimTo = actionEvent_animBlend.AnimTo;
				BlendCurve = actionEvent_animBlend.BlendCurve;
			}
		}
	}
}
