using CSnap.Core;

namespace CustomGamePlay;

public class StrongHoldStateComponent_CurState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurState_WillModify(EStrongHoldStateEnum oldValue, EStrongHoldStateEnum newValue);

	public EStrongHoldStateEnum OldValue;

	public EStrongHoldStateEnum NewValue;

	public event ComponentFiled_CurState_WillModify CurStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurState_WillModify listener)
	{
		CurStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurState_WillModify listener)
	{
		CurStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurStateModifyEvent != null)
		{
			CurStateModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(EStrongHoldStateEnum oldValue)
	{
		OldValue = oldValue;
	}

	public EStrongHoldStateEnum GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(EStrongHoldStateEnum newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		CurStateModifyEvent = null;
	}
}
