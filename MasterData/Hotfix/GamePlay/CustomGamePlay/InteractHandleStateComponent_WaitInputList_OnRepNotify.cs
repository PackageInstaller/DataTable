using CSnap.Core;

namespace CustomGamePlay;

public class InteractHandleStateComponent_WaitInputList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_WaitInputList_WillModify(VersionList<uint> oldValue, VersionList<uint> newValue);

	public VersionList<uint> OldValue;

	public VersionList<uint> NewValue;

	public event ComponentFiled_WaitInputList_WillModify WaitInputListModifyEvent;

	public InteractHandleStateComponent_WaitInputList_OnRepNotify()
	{
		OldValue = new VersionList<uint>();
	}

	public void AddOnRepListener(ComponentFiled_WaitInputList_WillModify listener)
	{
		WaitInputListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_WaitInputList_WillModify listener)
	{
		WaitInputListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (WaitInputListModifyEvent != null)
		{
			WaitInputListModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<uint> oldValue)
	{
		OldValue.Clear();
		foreach (uint item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<uint> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<uint> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		WaitInputListModifyEvent = null;
	}
}
