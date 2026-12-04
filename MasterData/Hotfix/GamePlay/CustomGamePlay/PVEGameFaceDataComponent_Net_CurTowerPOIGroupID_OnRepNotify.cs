using CSnap.Core;

namespace CustomGamePlay;

public class PVEGameFaceDataComponent_Net_CurTowerPOIGroupID_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_Net_CurTowerPOIGroupID_WillModify(int oldValue, int newValue);

	public int OldValue;

	public int NewValue;

	public event ComponentFiled_Net_CurTowerPOIGroupID_WillModify Net_CurTowerPOIGroupIDModifyEvent;

	public void AddOnRepListener(ComponentFiled_Net_CurTowerPOIGroupID_WillModify listener)
	{
		Net_CurTowerPOIGroupIDModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_Net_CurTowerPOIGroupID_WillModify listener)
	{
		Net_CurTowerPOIGroupIDModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (Net_CurTowerPOIGroupIDModifyEvent != null)
		{
			Net_CurTowerPOIGroupIDModifyEvent(OldValue, NewValue);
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
		Net_CurTowerPOIGroupIDModifyEvent = null;
	}
}
