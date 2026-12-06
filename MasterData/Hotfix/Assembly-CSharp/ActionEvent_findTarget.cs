using System;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_findTarget : ActionEvent
{
	public EnumFindTarget TargetType;

	public string Alias;

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_findTarget>()?.Invoke(in_data, getEnumInt(), Alias);
		return true;
	}

	private int getEnumInt()
	{
		if (TargetType == EnumFindTarget.Hostile)
		{
			return 0;
		}
		if (TargetType == EnumFindTarget.None)
		{
			return 1;
		}
		if (TargetType == EnumFindTarget.Ally)
		{
			return 2;
		}
		if (TargetType == EnumFindTarget.Self)
		{
			return 3;
		}
		if (TargetType == EnumFindTarget.Specific)
		{
			return 6;
		}
		if (TargetType == EnumFindTarget.Aide)
		{
			return 7;
		}
		if (TargetType == EnumFindTarget.Lord)
		{
			return 8;
		}
		return -1;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_findTarget actionEvent_findTarget = in_src as ActionEvent_findTarget;
			if (actionEvent_findTarget != null)
			{
				TargetType = actionEvent_findTarget.TargetType;
				Alias = actionEvent_findTarget.Alias;
			}
		}
	}
}
