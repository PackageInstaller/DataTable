using CSnap.Core;

namespace CustomGamePlay;

public class LevelMissionComponent_LevelMissionNotifyDataList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_LevelMissionNotifyDataList_WillModify(VersionList<LevelMissionNotifyData> oldValue, VersionList<LevelMissionNotifyData> newValue);

	public VersionList<LevelMissionNotifyData> OldValue;

	public VersionList<LevelMissionNotifyData> NewValue;

	public event ComponentFiled_LevelMissionNotifyDataList_WillModify LevelMissionNotifyDataListModifyEvent;

	public LevelMissionComponent_LevelMissionNotifyDataList_OnRepNotify()
	{
		OldValue = new VersionList<LevelMissionNotifyData>();
	}

	public void AddOnRepListener(ComponentFiled_LevelMissionNotifyDataList_WillModify listener)
	{
		LevelMissionNotifyDataListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_LevelMissionNotifyDataList_WillModify listener)
	{
		LevelMissionNotifyDataListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (LevelMissionNotifyDataListModifyEvent != null)
		{
			LevelMissionNotifyDataListModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<LevelMissionNotifyData> oldValue)
	{
		OldValue.Clear();
		foreach (LevelMissionNotifyData item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<LevelMissionNotifyData> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<LevelMissionNotifyData> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		LevelMissionNotifyDataListModifyEvent = null;
	}
}
