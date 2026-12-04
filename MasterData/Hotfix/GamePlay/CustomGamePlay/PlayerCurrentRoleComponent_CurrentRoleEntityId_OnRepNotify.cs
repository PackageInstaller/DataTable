using CSnap.Core;

namespace CustomGamePlay;

public class PlayerCurrentRoleComponent_CurrentRoleEntityId_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_CurrentRoleEntityId_WillModify(uint oldValue, uint newValue);

	public uint OldValue;

	public uint NewValue;

	public event ComponentFiled_CurrentRoleEntityId_WillModify CurrentRoleEntityIdModifyEvent;

	public void AddOnRepListener(ComponentFiled_CurrentRoleEntityId_WillModify listener)
	{
		CurrentRoleEntityIdModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_CurrentRoleEntityId_WillModify listener)
	{
		CurrentRoleEntityIdModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (CurrentRoleEntityIdModifyEvent != null)
		{
			CurrentRoleEntityIdModifyEvent(OldValue, NewValue);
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
		CurrentRoleEntityIdModifyEvent = null;
	}
}
