using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_effect : ActionEvent
{
	public static readonly string SRC_PATH = "Prefab/Effect/";

	public bool UnlockLimit;

	public string UnlockLimitString = "";

	public string EffectName = "";

	public string AliasName = "";

	public EnumEffectBindPoint BindPoint;

	public EnumEffectEndCondition EndCondition;

	public bool InScene;

	public bool Follow;

	public bool ActionEndStopFollow;

	public bool OnlyPlayerCanPlay;

	public bool SupporterSetLayer;

	public override bool Exec(ActionData in_data)
	{
		string in_unlockLimit = string.Empty;
		if (UnlockLimit)
		{
			in_unlockLimit = UnlockLimitString;
		}
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_playEffect>()?.Invoke(in_data, SRC_PATH + EffectName, AliasName, BindPoint, EndCondition, !InScene, Follow, in_unlockLimit, ActionEndStopFollow, OnlyPlayerCanPlay, SupporterSetLayer);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_effect actionEvent_effect = in_src as ActionEvent_effect;
			if (actionEvent_effect != null)
			{
				UnlockLimit = actionEvent_effect.UnlockLimit;
				UnlockLimitString = actionEvent_effect.UnlockLimitString;
				EffectName = actionEvent_effect.EffectName;
				BindPoint = actionEvent_effect.BindPoint;
				EndCondition = actionEvent_effect.EndCondition;
				InScene = actionEvent_effect.InScene;
				Follow = actionEvent_effect.Follow;
				AliasName = actionEvent_effect.AliasName;
				ActionEndStopFollow = actionEvent_effect.ActionEndStopFollow;
				OnlyPlayerCanPlay = actionEvent_effect.OnlyPlayerCanPlay;
				SupporterSetLayer = actionEvent_effect.SupporterSetLayer;
			}
		}
	}
}
