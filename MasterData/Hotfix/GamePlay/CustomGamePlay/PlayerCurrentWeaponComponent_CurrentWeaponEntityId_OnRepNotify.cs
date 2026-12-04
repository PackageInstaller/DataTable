using CSnap.Core;

namespace CustomGamePlay;

public class PlayerCurrentWeaponComponent_CurrentWeaponEntityId_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurrentWeaponEntityId_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_CurrentWeaponEntityId_WillModify CurrentWeaponEntityIdModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurrentWeaponEntityId_WillModify listener)
	{
		CurrentWeaponEntityIdModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurrentWeaponEntityId_WillModify listener)
	{
		CurrentWeaponEntityIdModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurrentWeaponEntityIdModifyEvent != null)
		{
			CurrentWeaponEntityIdModifyEvent(OldValue, NewValue);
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
		CurrentWeaponEntityIdModifyEvent = null;
	}
}
