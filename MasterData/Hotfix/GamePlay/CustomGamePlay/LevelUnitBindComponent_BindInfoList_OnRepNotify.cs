using CSnap.Core;

namespace CustomGamePlay;

public class LevelUnitBindComponent_BindInfoList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_BindInfoList_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_BindInfoList_WillModify BindInfoListModifyEvent;

	public LevelUnitBindComponent_BindInfoList_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_BindInfoList_WillModify listener)
	{
		BindInfoListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_BindInfoList_WillModify listener)
	{
		BindInfoListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (BindInfoListModifyEvent != null)
		{
			BindInfoListModifyEvent(OldValue, NewValue);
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
		BindInfoListModifyEvent = null;
	}
}
