using CSnap.Core;

namespace CustomGamePlay;

public class PlayerBDDataRepComponent_CurBossBdSelectableList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurBossBdSelectableList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_CurBossBdSelectableList_WillModify CurBossBdSelectableListModifyEvent;

	public PlayerBDDataRepComponent_CurBossBdSelectableList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_CurBossBdSelectableList_WillModify listener)
	{
		CurBossBdSelectableListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurBossBdSelectableList_WillModify listener)
	{
		CurBossBdSelectableListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurBossBdSelectableListModifyEvent != null)
		{
			CurBossBdSelectableListModifyEvent(OldValue, NewValue);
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
		CurBossBdSelectableListModifyEvent = null;
	}
}
