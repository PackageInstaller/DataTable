using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SummonedRotationDataComponent_FocalPoint_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_FocalPoint_WillModify(float3 oldValue, float3 newValue);

	public float3 OldValue;

	public float3 NewValue;

	public event ComponentFiled_FocalPoint_WillModify FocalPointModifyEvent;

	public void AddOnRepListener(ComponentFiled_FocalPoint_WillModify listener)
	{
		FocalPointModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_FocalPoint_WillModify listener)
	{
		FocalPointModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (FocalPointModifyEvent != null)
		{
			FocalPointModifyEvent(OldValue, NewValue);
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
		FocalPointModifyEvent = null;
	}
}
