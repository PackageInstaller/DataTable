using CSnap.Core;

namespace CustomGamePlay;

public class RoleAvatarStateComponent_WeaponModelState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_WeaponModelState_WillModify(byte oldValue, byte newValue);

	public byte OldValue;

	public byte NewValue;

	public event ComponentFiled_WeaponModelState_WillModify WeaponModelStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_WeaponModelState_WillModify listener)
	{
		WeaponModelStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_WeaponModelState_WillModify listener)
	{
		WeaponModelStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (WeaponModelStateModifyEvent != null)
		{
			WeaponModelStateModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(byte oldValue)
	{
		OldValue = oldValue;
	}

	public byte GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(byte newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		WeaponModelStateModifyEvent = null;
	}
}
