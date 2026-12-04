using CSnap.Core;

namespace CustomGamePlay;

public class AIBattleFsmComponent_CurrentState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurrentState_WillModify(byte oldValue, byte newValue);

	public byte OldValue;

	public byte NewValue;

	public event ComponentFiled_CurrentState_WillModify CurrentStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurrentState_WillModify listener)
	{
		CurrentStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurrentState_WillModify listener)
	{
		CurrentStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurrentStateModifyEvent != null)
		{
			CurrentStateModifyEvent(OldValue, NewValue);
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
		CurrentStateModifyEvent = null;
	}
}
