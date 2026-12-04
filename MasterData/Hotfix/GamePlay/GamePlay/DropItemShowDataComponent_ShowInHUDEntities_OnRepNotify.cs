using CSnap.Core;

namespace GamePlay;

public class DropItemShowDataComponent_ShowInHUDEntities_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_ShowInHUDEntities_WillModify(VersionList<uint> oldValue, VersionList<uint> newValue);

	public VersionList<uint> OldValue;

	public VersionList<uint> NewValue;

	public event ComponentFiled_ShowInHUDEntities_WillModify ShowInHUDEntitiesModifyEvent;

	public DropItemShowDataComponent_ShowInHUDEntities_OnRepNotify()
	{
		OldValue = new VersionList<uint>();
	}

	public void AddOnRepListener(ComponentFiled_ShowInHUDEntities_WillModify listener)
	{
		ShowInHUDEntitiesModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_ShowInHUDEntities_WillModify listener)
	{
		ShowInHUDEntitiesModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (ShowInHUDEntitiesModifyEvent != null)
		{
			ShowInHUDEntitiesModifyEvent(OldValue, NewValue);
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
		ShowInHUDEntitiesModifyEvent = null;
	}
}
