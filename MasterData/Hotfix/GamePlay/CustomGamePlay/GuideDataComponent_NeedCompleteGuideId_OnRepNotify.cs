using CSnap.Core;

namespace CustomGamePlay;

public class GuideDataComponent_NeedCompleteGuideId_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_NeedCompleteGuideId_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_NeedCompleteGuideId_WillModify NeedCompleteGuideIdModifyEvent;

	public void AddOnRepListener(ComponentFiled_NeedCompleteGuideId_WillModify listener)
	{
		NeedCompleteGuideIdModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_NeedCompleteGuideId_WillModify listener)
	{
		NeedCompleteGuideIdModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (NeedCompleteGuideIdModifyEvent != null)
		{
			NeedCompleteGuideIdModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(int oldValue)
	{
		OldValue = oldValue;
	}

	public int GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(int newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		NeedCompleteGuideIdModifyEvent = null;
	}
}
