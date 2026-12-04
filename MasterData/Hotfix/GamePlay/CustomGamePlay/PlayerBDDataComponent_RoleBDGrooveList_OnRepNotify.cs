using CSnap.Core;

namespace CustomGamePlay;

public class PlayerBDDataComponent_RoleBDGrooveList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_RoleBDGrooveList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_RoleBDGrooveList_WillModify RoleBDGrooveListModifyEvent;

	public PlayerBDDataComponent_RoleBDGrooveList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_RoleBDGrooveList_WillModify listener)
	{
		RoleBDGrooveListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_RoleBDGrooveList_WillModify listener)
	{
		RoleBDGrooveListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (RoleBDGrooveListModifyEvent != null)
		{
			RoleBDGrooveListModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<int> oldValue)
	{
		OldValue.Clear();
		foreach (int item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<int> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<int> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		RoleBDGrooveListModifyEvent = null;
	}
}
