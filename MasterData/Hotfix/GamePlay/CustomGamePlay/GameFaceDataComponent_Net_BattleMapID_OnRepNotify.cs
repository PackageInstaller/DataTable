using CSnap.Core;

namespace CustomGamePlay;

public class GameFaceDataComponent_Net_BattleMapID_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_Net_BattleMapID_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_Net_BattleMapID_WillModify Net_BattleMapIDModifyEvent;

	public void AddOnRepListener(ComponentFiled_Net_BattleMapID_WillModify listener)
	{
		Net_BattleMapIDModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_Net_BattleMapID_WillModify listener)
	{
		Net_BattleMapIDModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (Net_BattleMapIDModifyEvent != null)
		{
			Net_BattleMapIDModifyEvent(OldValue, NewValue);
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
		Net_BattleMapIDModifyEvent = null;
	}
}
