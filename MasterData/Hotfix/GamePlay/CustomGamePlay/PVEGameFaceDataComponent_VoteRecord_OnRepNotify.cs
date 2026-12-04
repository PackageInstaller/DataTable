using CSnap.Core;

namespace CustomGamePlay;

public class PVEGameFaceDataComponent_VoteRecord_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_VoteRecord_WillModify(VersionList<long> oldValue, VersionList<long> newValue);

	public VersionList<long> OldValue;

	public VersionList<long> NewValue;

	public event ComponentFiled_VoteRecord_WillModify VoteRecordModifyEvent;

	public PVEGameFaceDataComponent_VoteRecord_OnRepNotify()
	{
		OldValue = new VersionList<long>();
	}

	public void AddOnRepListener(ComponentFiled_VoteRecord_WillModify listener)
	{
		VoteRecordModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_VoteRecord_WillModify listener)
	{
		VoteRecordModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (VoteRecordModifyEvent != null)
		{
			VoteRecordModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<long> oldValue)
	{
		OldValue.Clear();
		foreach (long item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<long> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<long> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		VoteRecordModifyEvent = null;
	}
}
