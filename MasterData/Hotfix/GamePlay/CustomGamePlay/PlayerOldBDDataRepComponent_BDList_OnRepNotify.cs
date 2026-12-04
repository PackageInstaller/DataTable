using CSnap.Core;

namespace CustomGamePlay;

public class PlayerOldBDDataRepComponent_BDList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_BDList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_BDList_WillModify BDListModifyEvent;

	public PlayerOldBDDataRepComponent_BDList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_BDList_WillModify listener)
	{
		BDListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_BDList_WillModify listener)
	{
		BDListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (BDListModifyEvent != null)
		{
			BDListModifyEvent(OldValue, NewValue);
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
		BDListModifyEvent = null;
	}
}
