using CSnap.Core;

namespace CustomGamePlay;

public class InteractLifeCountSingleComponent_LifeCountChangeList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_LifeCountChangeList_WillModify(VersionList<InteractLifeCountData> oldValue, VersionList<InteractLifeCountData> newValue);

	public VersionList<InteractLifeCountData> OldValue;

	public VersionList<InteractLifeCountData> NewValue;

	public event ComponentFiled_LifeCountChangeList_WillModify LifeCountChangeListModifyEvent;

	public InteractLifeCountSingleComponent_LifeCountChangeList_OnRepNotify()
	{
		OldValue = new VersionList<InteractLifeCountData>();
	}

	public void AddOnRepListener(ComponentFiled_LifeCountChangeList_WillModify listener)
	{
		LifeCountChangeListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_LifeCountChangeList_WillModify listener)
	{
		LifeCountChangeListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (LifeCountChangeListModifyEvent != null)
		{
			LifeCountChangeListModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<InteractLifeCountData> oldValue)
	{
		OldValue.Clear();
		foreach (InteractLifeCountData item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<InteractLifeCountData> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<InteractLifeCountData> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		LifeCountChangeListModifyEvent = null;
	}
}
