using CSnap.Core;

namespace CustomGamePlay;

public class WeaponFSMComponent_CurrentUpperAdditiveState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurrentUpperAdditiveState_WillModify(byte oldValue, byte newValue);

	public byte OldValue;

	public byte NewValue;

	public event ComponentFiled_CurrentUpperAdditiveState_WillModify CurrentUpperAdditiveStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurrentUpperAdditiveState_WillModify listener)
	{
		CurrentUpperAdditiveStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurrentUpperAdditiveState_WillModify listener)
	{
		CurrentUpperAdditiveStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurrentUpperAdditiveStateModifyEvent != null)
		{
			CurrentUpperAdditiveStateModifyEvent(OldValue, NewValue);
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
		CurrentUpperAdditiveStateModifyEvent = null;
	}
}
