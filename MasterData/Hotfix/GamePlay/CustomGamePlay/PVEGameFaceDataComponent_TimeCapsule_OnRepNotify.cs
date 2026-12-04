using CSnap.Core;

namespace CustomGamePlay;

public class PVEGameFaceDataComponent_TimeCapsule_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_TimeCapsule_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_TimeCapsule_WillModify TimeCapsuleModifyEvent;

	public void AddOnRepListener(ComponentFiled_TimeCapsule_WillModify listener)
	{
		TimeCapsuleModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_TimeCapsule_WillModify listener)
	{
		TimeCapsuleModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (TimeCapsuleModifyEvent != null)
		{
			TimeCapsuleModifyEvent(OldValue, NewValue);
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
		TimeCapsuleModifyEvent = null;
	}
}
