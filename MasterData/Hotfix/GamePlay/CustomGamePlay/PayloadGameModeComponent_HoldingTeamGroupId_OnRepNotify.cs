using CSnap.Core;

namespace CustomGamePlay;

public class PayloadGameModeComponent_HoldingTeamGroupId_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_HoldingTeamGroupId_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_HoldingTeamGroupId_WillModify HoldingTeamGroupIdModifyEvent;

	public void AddOnRepListener(ComponentFiled_HoldingTeamGroupId_WillModify listener)
	{
		HoldingTeamGroupIdModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_HoldingTeamGroupId_WillModify listener)
	{
		HoldingTeamGroupIdModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (HoldingTeamGroupIdModifyEvent != null)
		{
			HoldingTeamGroupIdModifyEvent(OldValue, NewValue);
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
		HoldingTeamGroupIdModifyEvent = null;
	}
}
