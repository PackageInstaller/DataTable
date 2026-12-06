using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_followPath : ActionEvent
{
	public static readonly string SRC_PATH = "Prefab/Effect/";

	public string EffectName;

	public string EffectAlias;

	public EnumEffectBindPoint EffectBindPoint;

	public string EffectPath => SRC_PATH + EffectName;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_followPath>()?.Invoke(in_data, this);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_followPath actionEvent_followPath = in_src as ActionEvent_followPath;
			if (actionEvent_followPath != null)
			{
				EffectName = actionEvent_followPath.EffectName;
				EffectAlias = actionEvent_followPath.EffectAlias;
				EffectBindPoint = actionEvent_followPath.EffectBindPoint;
			}
		}
	}
}
