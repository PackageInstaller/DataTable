using CSnap.Core;

namespace CustomGamePlay;

public class InteractHandleStateComponent_FillItemList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_FillItemList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_FillItemList_WillModify FillItemListModifyEvent;

	public InteractHandleStateComponent_FillItemList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_FillItemList_WillModify listener)
	{
		FillItemListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_FillItemList_WillModify listener)
	{
		FillItemListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (FillItemListModifyEvent != null)
		{
			FillItemListModifyEvent(OldValue, NewValue);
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
		FillItemListModifyEvent = null;
	}
}
