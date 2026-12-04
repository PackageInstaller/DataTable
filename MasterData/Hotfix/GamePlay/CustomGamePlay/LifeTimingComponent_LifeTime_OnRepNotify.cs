using CSnap.Core;

namespace CustomGamePlay;

public class LifeTimingComponent_LifeTime_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_LifeTime_WillModify(float oldValue, float newValue);

	public float OldValue;

	public float NewValue;

	public event ComponentFiled_LifeTime_WillModify LifeTimeModifyEvent;

	public void AddOnRepListener(ComponentFiled_LifeTime_WillModify listener)
	{
		LifeTimeModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_LifeTime_WillModify listener)
	{
		LifeTimeModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (LifeTimeModifyEvent != null)
		{
			LifeTimeModifyEvent(OldValue, NewValue);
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
		LifeTimeModifyEvent = null;
	}
}
