using CSnap.Core;

namespace CustomGamePlay;

public class GameFaceDataComponent_CurActionState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurActionState_WillModify(EGameResultPendState oldValue, EGameResultPendState newValue);

	public EGameResultPendState OldValue;

	public EGameResultPendState NewValue;

	public event ComponentFiled_CurActionState_WillModify CurActionStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurActionState_WillModify listener)
	{
		CurActionStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurActionState_WillModify listener)
	{
		CurActionStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurActionStateModifyEvent != null)
		{
			CurActionStateModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(EGameResultPendState oldValue)
	{
		OldValue = oldValue;
	}

	public EGameResultPendState GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(EGameResultPendState newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		CurActionStateModifyEvent = null;
	}
}
