using CSnap.Core;

namespace CustomGamePlay;

public class WeaponFSMComponent_CurrentBaseState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurrentBaseState_WillModify(byte oldValue, byte newValue);

	public byte OldValue;

	public byte NewValue;

	public event ComponentFiled_CurrentBaseState_WillModify CurrentBaseStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurrentBaseState_WillModify listener)
	{
		CurrentBaseStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurrentBaseState_WillModify listener)
	{
		CurrentBaseStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurrentBaseStateModifyEvent != null)
		{
			CurrentBaseStateModifyEvent(OldValue, NewValue);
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
		CurrentBaseStateModifyEvent = null;
	}
}
