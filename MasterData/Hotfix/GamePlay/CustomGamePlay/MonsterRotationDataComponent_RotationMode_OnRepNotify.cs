using CSnap.Core;

namespace CustomGamePlay;

public class MonsterRotationDataComponent_RotationMode_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_RotationMode_WillModify(AIRotationMode oldValue, AIRotationMode newValue);

	public AIRotationMode OldValue;

	public AIRotationMode NewValue;

	public event ComponentFiled_RotationMode_WillModify RotationModeModifyEvent;

	public void AddOnRepListener(ComponentFiled_RotationMode_WillModify listener)
	{
		RotationModeModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_RotationMode_WillModify listener)
	{
		RotationModeModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (RotationModeModifyEvent != null)
		{
			RotationModeModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(AIRotationMode oldValue)
	{
		OldValue = oldValue;
	}

	public AIRotationMode GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(AIRotationMode newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		RotationModeModifyEvent = null;
	}
}
