using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class AnimationDataComponent_velocity_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_velocity_WillModify(float3 oldValue, float3 newValue);

	public float3 OldValue;

	public float3 NewValue;

	public event ComponentFiled_velocity_WillModify velocityModifyEvent;

	public void AddOnRepListener(ComponentFiled_velocity_WillModify listener)
	{
		velocityModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_velocity_WillModify listener)
	{
		velocityModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (velocityModifyEvent != null)
		{
			velocityModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(float3 oldValue)
	{
		OldValue = oldValue;
	}

	public float3 GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(float3 newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		velocityModifyEvent = null;
	}
}
