using CSnap.Core;

namespace CustomGamePlay;

public class AIReplicationStateComponent_SpecialState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_SpecialState_WillModify(EAISpecialState oldValue, EAISpecialState newValue);

	public EAISpecialState OldValue;

	public EAISpecialState NewValue;

	public event ComponentFiled_SpecialState_WillModify SpecialStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_SpecialState_WillModify listener)
	{
		SpecialStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_SpecialState_WillModify listener)
	{
		SpecialStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (SpecialStateModifyEvent != null)
		{
			SpecialStateModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(EAISpecialState oldValue)
	{
		OldValue = oldValue;
	}

	public EAISpecialState GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(EAISpecialState newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		SpecialStateModifyEvent = null;
	}
}
