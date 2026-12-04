using CSnap.Core;

namespace CustomGamePlay;

public class LifeTimingComponent_CreateTime_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CreateTime_WillModify(float oldValue, float newValue);

	public float OldValue;

	public float NewValue;

	public event ComponentFiled_CreateTime_WillModify CreateTimeModifyEvent;

	public void AddOnRepListener(ComponentFiled_CreateTime_WillModify listener)
	{
		CreateTimeModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CreateTime_WillModify listener)
	{
		CreateTimeModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CreateTimeModifyEvent != null)
		{
			CreateTimeModifyEvent(OldValue, NewValue);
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
		CreateTimeModifyEvent = null;
	}
}
