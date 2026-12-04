using CSnap.Core;

namespace CustomGamePlay;

public class GameFaceDataComponent_Net_MapGroupID_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_Net_MapGroupID_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_Net_MapGroupID_WillModify Net_MapGroupIDModifyEvent;

	public void AddOnRepListener(ComponentFiled_Net_MapGroupID_WillModify listener)
	{
		Net_MapGroupIDModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_Net_MapGroupID_WillModify listener)
	{
		Net_MapGroupIDModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (Net_MapGroupIDModifyEvent != null)
		{
			Net_MapGroupIDModifyEvent(OldValue, NewValue);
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
		Net_MapGroupIDModifyEvent = null;
	}
}
