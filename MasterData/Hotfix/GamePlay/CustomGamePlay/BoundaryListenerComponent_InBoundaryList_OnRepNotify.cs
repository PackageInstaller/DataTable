using CSnap.Core;

namespace CustomGamePlay;

public class BoundaryListenerComponent_InBoundaryList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_InBoundaryList_WillModify(VersionList<uint> oldValue, VersionList<uint> newValue);

	public VersionList<uint> OldValue;

	public VersionList<uint> NewValue;

	public event ComponentFiled_InBoundaryList_WillModify InBoundaryListModifyEvent;

	public BoundaryListenerComponent_InBoundaryList_OnRepNotify()
	{
		OldValue = new VersionList<uint>();
	}

	public void AddOnRepListener(ComponentFiled_InBoundaryList_WillModify listener)
	{
		InBoundaryListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_InBoundaryList_WillModify listener)
	{
		InBoundaryListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (InBoundaryListModifyEvent != null)
		{
			InBoundaryListModifyEvent(OldValue, NewValue);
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
		InBoundaryListModifyEvent = null;
	}
}
