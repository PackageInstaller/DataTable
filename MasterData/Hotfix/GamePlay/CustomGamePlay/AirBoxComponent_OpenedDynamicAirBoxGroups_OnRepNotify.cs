using CSnap.Core;

namespace CustomGamePlay;

public class AirBoxComponent_OpenedDynamicAirBoxGroups_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_OpenedDynamicAirBoxGroups_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_OpenedDynamicAirBoxGroups_WillModify OpenedDynamicAirBoxGroupsModifyEvent;

	public AirBoxComponent_OpenedDynamicAirBoxGroups_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_OpenedDynamicAirBoxGroups_WillModify listener)
	{
		OpenedDynamicAirBoxGroupsModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_OpenedDynamicAirBoxGroups_WillModify listener)
	{
		OpenedDynamicAirBoxGroupsModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (OpenedDynamicAirBoxGroupsModifyEvent != null)
		{
			OpenedDynamicAirBoxGroupsModifyEvent(OldValue, NewValue);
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
		OpenedDynamicAirBoxGroupsModifyEvent = null;
	}
}
