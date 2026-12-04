using CSnap.Core;

namespace CustomGamePlay;

public class GameFaceDataComponent_CurLevelState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurLevelState_WillModify(LevelState oldValue, LevelState newValue);

	public LevelState OldValue;

	public LevelState NewValue;

	public event ComponentFiled_CurLevelState_WillModify CurLevelStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurLevelState_WillModify listener)
	{
		CurLevelStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurLevelState_WillModify listener)
	{
		CurLevelStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurLevelStateModifyEvent != null)
		{
			CurLevelStateModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(LevelState oldValue)
	{
		OldValue = oldValue;
	}

	public LevelState GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(LevelState newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		CurLevelStateModifyEvent = null;
	}
}
