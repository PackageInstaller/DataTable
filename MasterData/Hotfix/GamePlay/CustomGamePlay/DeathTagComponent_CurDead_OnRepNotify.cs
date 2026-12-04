using CSnap.Core;

namespace CustomGamePlay;

public class DeathTagComponent_CurDead_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurDead_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_CurDead_WillModify CurDeadModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurDead_WillModify listener)
	{
		CurDeadModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurDead_WillModify listener)
	{
		CurDeadModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurDeadModifyEvent != null)
		{
			CurDeadModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(int oldValue)
	{
		OldValue = oldValue;
	}

	public int GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(int newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		CurDeadModifyEvent = null;
	}
}
