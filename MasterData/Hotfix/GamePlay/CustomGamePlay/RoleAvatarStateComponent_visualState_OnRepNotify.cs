using CSnap.Core;

namespace CustomGamePlay;

public class RoleAvatarStateComponent_visualState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_visualState_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_visualState_WillModify visualStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_visualState_WillModify listener)
	{
		visualStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_visualState_WillModify listener)
	{
		visualStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (visualStateModifyEvent != null)
		{
			visualStateModifyEvent(OldValue, NewValue);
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
		visualStateModifyEvent = null;
	}
}
