using CSnap.Core;

namespace CustomGamePlay;

public class GameFaceDataComponent_LevelStateChangeFrame_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_LevelStateChangeFrame_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_LevelStateChangeFrame_WillModify LevelStateChangeFrameModifyEvent;

	public void AddOnRepListener(ComponentFiled_LevelStateChangeFrame_WillModify listener)
	{
		LevelStateChangeFrameModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_LevelStateChangeFrame_WillModify listener)
	{
		LevelStateChangeFrameModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (LevelStateChangeFrameModifyEvent != null)
		{
			LevelStateChangeFrameModifyEvent(OldValue, NewValue);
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
		LevelStateChangeFrameModifyEvent = null;
	}
}
