using CSnap.Core;

namespace CustomGamePlay;

public class AISpecialNavigationComponent_SpecialPathType_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_SpecialPathType_WillModify(ENavigationSpecialPathType oldValue, ENavigationSpecialPathType newValue);

	public ENavigationSpecialPathType OldValue;

	public ENavigationSpecialPathType NewValue;

	public event ComponentFiled_SpecialPathType_WillModify SpecialPathTypeModifyEvent;

	public void AddOnRepListener(ComponentFiled_SpecialPathType_WillModify listener)
	{
		SpecialPathTypeModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_SpecialPathType_WillModify listener)
	{
		SpecialPathTypeModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (SpecialPathTypeModifyEvent != null)
		{
			SpecialPathTypeModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(ENavigationSpecialPathType oldValue)
	{
		OldValue = oldValue;
	}

	public ENavigationSpecialPathType GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(ENavigationSpecialPathType newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		SpecialPathTypeModifyEvent = null;
	}
}
