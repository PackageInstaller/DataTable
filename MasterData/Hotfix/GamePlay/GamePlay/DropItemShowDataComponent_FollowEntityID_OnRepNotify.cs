using CSnap.Core;

namespace GamePlay;

public class DropItemShowDataComponent_FollowEntityID_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_FollowEntityID_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_FollowEntityID_WillModify FollowEntityIDModifyEvent;

	public void AddOnRepListener(ComponentFiled_FollowEntityID_WillModify listener)
	{
		FollowEntityIDModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_FollowEntityID_WillModify listener)
	{
		FollowEntityIDModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (FollowEntityIDModifyEvent != null)
		{
			FollowEntityIDModifyEvent(OldValue, NewValue);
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
		FollowEntityIDModifyEvent = null;
	}
}
