using CSnap.Core;

namespace CustomGamePlay;

public class PlayerBDDataComponent_BDGrooveList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_BDGrooveList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_BDGrooveList_WillModify BDGrooveListModifyEvent;

	public PlayerBDDataComponent_BDGrooveList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_BDGrooveList_WillModify listener)
	{
		BDGrooveListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_BDGrooveList_WillModify listener)
	{
		BDGrooveListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (BDGrooveListModifyEvent != null)
		{
			BDGrooveListModifyEvent(OldValue, NewValue);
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
		BDGrooveListModifyEvent = null;
	}
}
