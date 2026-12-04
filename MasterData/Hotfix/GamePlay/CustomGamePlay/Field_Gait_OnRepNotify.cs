using CSnap.Core;

namespace CustomGamePlay;

public class Field_Gait_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_Gait_WillModify(AIGait oldValue, AIGait newValue);

	public AIGait OldValue;

	public AIGait NewValue;

	public event ComponentFiled_Gait_WillModify GaitModifyEvent;

	public void AddOnRepListener(ComponentFiled_Gait_WillModify listener)
	{
		GaitModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_Gait_WillModify listener)
	{
		GaitModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (GaitModifyEvent != null)
		{
			GaitModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(AIGait oldValue)
	{
		OldValue = oldValue;
	}

	public AIGait GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(AIGait newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		GaitModifyEvent = null;
	}
}
