using CSnap.Core;

namespace CustomGamePlay;

public class LevelMissionComponent_LevelMissionConditionNotifyDataList_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_LevelMissionConditionNotifyDataList_WillModify(VersionList<LevelMissionConditionNotifyData> oldValue, VersionList<LevelMissionConditionNotifyData> newValue);

	public VersionList<LevelMissionConditionNotifyData> OldValue;

	public VersionList<LevelMissionConditionNotifyData> NewValue;

	public event ComponentFiled_LevelMissionConditionNotifyDataList_WillModify LevelMissionConditionNotifyDataListModifyEvent;

	public LevelMissionComponent_LevelMissionConditionNotifyDataList_OnRepNotify()
	{
		OldValue = new VersionList<LevelMissionConditionNotifyData>();
	}

	public void AddOnRepListener(ComponentFiled_LevelMissionConditionNotifyDataList_WillModify listener)
	{
		LevelMissionConditionNotifyDataListModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_LevelMissionConditionNotifyDataList_WillModify listener)
	{
		LevelMissionConditionNotifyDataListModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (LevelMissionConditionNotifyDataListModifyEvent != null)
		{
			LevelMissionConditionNotifyDataListModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<LevelMissionConditionNotifyData> oldValue)
	{
		OldValue.Clear();
		foreach (LevelMissionConditionNotifyData item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<LevelMissionConditionNotifyData> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<LevelMissionConditionNotifyData> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		LevelMissionConditionNotifyDataListModifyEvent = null;
	}
}
