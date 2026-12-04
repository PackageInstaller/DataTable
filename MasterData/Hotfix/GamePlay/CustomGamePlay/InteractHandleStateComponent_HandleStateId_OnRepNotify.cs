using CSnap.Core;

namespace CustomGamePlay;

public class InteractHandleStateComponent_HandleStateId_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_HandleStateId_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_HandleStateId_WillModify HandleStateIdModifyEvent;

	public void AddOnRepListener(ComponentFiled_HandleStateId_WillModify listener)
	{
		HandleStateIdModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_HandleStateId_WillModify listener)
	{
		HandleStateIdModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (HandleStateIdModifyEvent != null)
		{
			HandleStateIdModifyEvent(OldValue, NewValue);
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
		HandleStateIdModifyEvent = null;
	}
}
