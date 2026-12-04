using CSnap.Core;

namespace CustomGamePlay;

public class PlayerCombatComponent_PlayerCombatState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_PlayerCombatState_WillModify(EPlayerCombatState oldValue, EPlayerCombatState newValue);

	public EPlayerCombatState OldValue;

	public EPlayerCombatState NewValue;

	public event ComponentFiled_PlayerCombatState_WillModify PlayerCombatStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_PlayerCombatState_WillModify listener)
	{
		PlayerCombatStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_PlayerCombatState_WillModify listener)
	{
		PlayerCombatStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (PlayerCombatStateModifyEvent != null)
		{
			PlayerCombatStateModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(EPlayerCombatState oldValue)
	{
		OldValue = oldValue;
	}

	public EPlayerCombatState GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(EPlayerCombatState newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		PlayerCombatStateModifyEvent = null;
	}
}
