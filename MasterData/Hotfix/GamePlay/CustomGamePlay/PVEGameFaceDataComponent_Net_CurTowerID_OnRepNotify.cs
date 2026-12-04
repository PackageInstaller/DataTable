using CSnap.Core;

namespace CustomGamePlay;

public class PVEGameFaceDataComponent_Net_CurTowerID_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_Net_CurTowerID_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_Net_CurTowerID_WillModify Net_CurTowerIDModifyEvent;

	public void AddOnRepListener(ComponentFiled_Net_CurTowerID_WillModify listener)
	{
		Net_CurTowerIDModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_Net_CurTowerID_WillModify listener)
	{
		Net_CurTowerIDModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (Net_CurTowerIDModifyEvent != null)
		{
			Net_CurTowerIDModifyEvent(OldValue, NewValue);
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
		Net_CurTowerIDModifyEvent = null;
	}
}
