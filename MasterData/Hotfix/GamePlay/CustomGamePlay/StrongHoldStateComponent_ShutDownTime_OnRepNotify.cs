using CSnap.Core;

namespace CustomGamePlay;

public class StrongHoldStateComponent_ShutDownTime_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_ShutDownTime_WillModify(float oldValue, float newValue);

	public float OldValue;

	public float NewValue;

	public event ComponentFiled_ShutDownTime_WillModify ShutDownTimeModifyEvent;

	public void AddOnRepListener(ComponentFiled_ShutDownTime_WillModify listener)
	{
		ShutDownTimeModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_ShutDownTime_WillModify listener)
	{
		ShutDownTimeModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (ShutDownTimeModifyEvent != null)
		{
			ShutDownTimeModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(float oldValue)
	{
		OldValue = oldValue;
	}

	public float GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(float newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		ShutDownTimeModifyEvent = null;
	}
}
