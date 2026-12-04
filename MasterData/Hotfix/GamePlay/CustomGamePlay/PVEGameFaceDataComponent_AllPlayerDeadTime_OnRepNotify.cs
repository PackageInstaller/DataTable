using CSnap.Core;

namespace CustomGamePlay;

public class PVEGameFaceDataComponent_AllPlayerDeadTime_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_AllPlayerDeadTime_WillModify(float oldValue, float newValue);

	public float OldValue;

	public float NewValue;

	public event ComponentFiled_AllPlayerDeadTime_WillModify AllPlayerDeadTimeModifyEvent;

	public void AddOnRepListener(ComponentFiled_AllPlayerDeadTime_WillModify listener)
	{
		AllPlayerDeadTimeModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_AllPlayerDeadTime_WillModify listener)
	{
		AllPlayerDeadTimeModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (AllPlayerDeadTimeModifyEvent != null)
		{
			AllPlayerDeadTimeModifyEvent(OldValue, NewValue);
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
		AllPlayerDeadTimeModifyEvent = null;
	}
}
