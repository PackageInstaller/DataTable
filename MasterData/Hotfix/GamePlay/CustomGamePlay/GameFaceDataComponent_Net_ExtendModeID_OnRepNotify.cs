using CSnap.Core;

namespace CustomGamePlay;

public class GameFaceDataComponent_Net_ExtendModeID_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_Net_ExtendModeID_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_Net_ExtendModeID_WillModify Net_ExtendModeIDModifyEvent;

	public void AddOnRepListener(ComponentFiled_Net_ExtendModeID_WillModify listener)
	{
		Net_ExtendModeIDModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_Net_ExtendModeID_WillModify listener)
	{
		Net_ExtendModeIDModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (Net_ExtendModeIDModifyEvent != null)
		{
			Net_ExtendModeIDModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(uint oldValue)
	{
		OldValue = oldValue;
	}

	public uint GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(uint newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		Net_ExtendModeIDModifyEvent = null;
	}
}
