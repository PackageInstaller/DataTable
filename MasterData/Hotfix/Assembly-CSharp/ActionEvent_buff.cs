using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_buff : ActionEvent
{
	public bool UnlockLimit;

	public string UnlockLimitString = "";

	public int BuffId;

	public float BuffLength = 1f;

	public bool AttackStatus;

	public bool WithUpgrade;

	public bool IsBuffGroup;

	public override bool Exec(ActionData in_data)
	{
		string in_unlockLimit = string.Empty;
		if (UnlockLimit)
		{
			in_unlockLimit = UnlockLimitString;
		}
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_activeBuff>()?.Invoke(in_data, BuffId, in_unlockLimit, BuffLength, AttackStatus, WithUpgrade, IsBuffGroup);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_buff actionEvent_buff = in_src as ActionEvent_buff;
			if (actionEvent_buff != null)
			{
				UnlockLimit = actionEvent_buff.UnlockLimit;
				UnlockLimitString = actionEvent_buff.UnlockLimitString;
				BuffId = actionEvent_buff.BuffId;
				BuffLength = actionEvent_buff.BuffLength;
				AttackStatus = actionEvent_buff.AttackStatus;
				WithUpgrade = actionEvent_buff.WithUpgrade;
				IsBuffGroup = actionEvent_buff.IsBuffGroup;
			}
		}
	}
}
