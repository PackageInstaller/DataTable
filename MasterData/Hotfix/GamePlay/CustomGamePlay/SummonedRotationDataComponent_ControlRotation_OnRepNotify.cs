using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SummonedRotationDataComponent_ControlRotation_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_ControlRotation_WillModify(quaternion oldValue, quaternion newValue);

	public quaternion OldValue;

	public quaternion NewValue;

	public event ComponentFiled_ControlRotation_WillModify ControlRotationModifyEvent;

	public void AddOnRepListener(ComponentFiled_ControlRotation_WillModify listener)
	{
		ControlRotationModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_ControlRotation_WillModify listener)
	{
		ControlRotationModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (ControlRotationModifyEvent != null)
		{
			ControlRotationModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(quaternion oldValue)
	{
		OldValue = oldValue;
	}

	public quaternion GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(quaternion newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		ControlRotationModifyEvent = null;
	}
}
