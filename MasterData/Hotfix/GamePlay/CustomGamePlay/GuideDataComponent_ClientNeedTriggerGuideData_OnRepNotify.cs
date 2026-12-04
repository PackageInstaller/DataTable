using CSnap.Core;

namespace CustomGamePlay;

public class GuideDataComponent_ClientNeedTriggerGuideData_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_ClientNeedTriggerGuideData_WillModify(VersionList<int> oldValue, VersionList<int> newValue);

	public VersionList<int> OldValue;

	public VersionList<int> NewValue;

	public event ComponentFiled_ClientNeedTriggerGuideData_WillModify ClientNeedTriggerGuideDataModifyEvent;

	public GuideDataComponent_ClientNeedTriggerGuideData_OnRepNotify()
	{
		OldValue = new VersionList<int>();
	}

	public void AddOnRepListener(ComponentFiled_ClientNeedTriggerGuideData_WillModify listener)
	{
		ClientNeedTriggerGuideDataModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_ClientNeedTriggerGuideData_WillModify listener)
	{
		ClientNeedTriggerGuideDataModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (ClientNeedTriggerGuideDataModifyEvent != null)
		{
			ClientNeedTriggerGuideDataModifyEvent(OldValue, NewValue);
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
		ClientNeedTriggerGuideDataModifyEvent = null;
	}
}
