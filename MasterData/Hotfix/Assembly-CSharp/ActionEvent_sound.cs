using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_sound : ActionEvent
{
	public static readonly string SRC_PATH = "Prefab/SkillSound/";

	public bool UnlockLimit;

	public string UnlockLimitString = "";

	public string SoundName = "";

	public string AliasName = "";

	public EnumEffectBindPoint BindPoint;

	public EnumEffectEndCondition EndCondition;

	public bool InScene;

	public bool Follow;

	public override bool Exec(ActionData in_data)
	{
		string in_unlockLimit = string.Empty;
		if (UnlockLimit)
		{
			in_unlockLimit = UnlockLimitString;
		}
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_playEffect>()?.Invoke(in_data, SRC_PATH + SoundName, AliasName, BindPoint, EndCondition, !InScene, Follow, in_unlockLimit, in_actionEndStopFollow: false, in_onlyPlayerCanPlay: false, in_supporterSetLayer: false);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_sound actionEvent_sound = in_src as ActionEvent_sound;
			if (actionEvent_sound != null)
			{
				UnlockLimit = actionEvent_sound.UnlockLimit;
				UnlockLimitString = actionEvent_sound.UnlockLimitString;
				SoundName = actionEvent_sound.SoundName;
				BindPoint = actionEvent_sound.BindPoint;
				EndCondition = actionEvent_sound.EndCondition;
				InScene = actionEvent_sound.InScene;
				Follow = actionEvent_sound.Follow;
				AliasName = actionEvent_sound.AliasName;
			}
		}
	}
}
