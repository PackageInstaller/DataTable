using CSnap.Core;

namespace CustomGamePlay;

public class SingletonMonsDeadNotifyComponent_KillNotifyInfos_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_KillNotifyInfos_WillModify(VersionList<FKillNotifyInfo> oldValue, VersionList<FKillNotifyInfo> newValue);

	public VersionList<FKillNotifyInfo> OldValue;

	public VersionList<FKillNotifyInfo> NewValue;

	public event ComponentFiled_KillNotifyInfos_WillModify KillNotifyInfosModifyEvent;

	public SingletonMonsDeadNotifyComponent_KillNotifyInfos_OnRepNotify()
	{
		OldValue = new VersionList<FKillNotifyInfo>();
	}

	public void AddOnRepListener(ComponentFiled_KillNotifyInfos_WillModify listener)
	{
		KillNotifyInfosModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_KillNotifyInfos_WillModify listener)
	{
		KillNotifyInfosModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (KillNotifyInfosModifyEvent != null)
		{
			KillNotifyInfosModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(VersionList<FKillNotifyInfo> oldValue)
	{
		OldValue.Clear();
		foreach (FKillNotifyInfo item in oldValue)
		{
			OldValue.Add(item);
		}
		OldValue.Version = oldValue.Version;
	}

	public VersionList<FKillNotifyInfo> GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(VersionList<FKillNotifyInfo> newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		KillNotifyInfosModifyEvent = null;
	}
}
