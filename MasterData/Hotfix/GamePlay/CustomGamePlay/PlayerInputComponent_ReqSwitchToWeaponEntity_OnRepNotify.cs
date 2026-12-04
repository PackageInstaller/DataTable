using CSnap.Core;

namespace CustomGamePlay;

public class PlayerInputComponent_ReqSwitchToWeaponEntity_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_ReqSwitchToWeaponEntity_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_ReqSwitchToWeaponEntity_WillModify ReqSwitchToWeaponEntityModifyEvent;

	public void AddOnRepListener(ComponentFiled_ReqSwitchToWeaponEntity_WillModify listener)
	{
		ReqSwitchToWeaponEntityModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_ReqSwitchToWeaponEntity_WillModify listener)
	{
		ReqSwitchToWeaponEntityModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (ReqSwitchToWeaponEntityModifyEvent != null)
		{
			ReqSwitchToWeaponEntityModifyEvent(OldValue, NewValue);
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
		ReqSwitchToWeaponEntityModifyEvent = null;
	}
}
