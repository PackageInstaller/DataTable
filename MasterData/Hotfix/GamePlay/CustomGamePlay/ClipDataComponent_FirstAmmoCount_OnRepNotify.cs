using CSnap.Core;

namespace CustomGamePlay;

public class ClipDataComponent_FirstAmmoCount_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_FirstAmmoCount_WillModify(ushort oldValue, ushort newValue);

	public ushort OldValue;

	public ushort NewValue;

	public event ComponentFiled_FirstAmmoCount_WillModify FirstAmmoCountModifyEvent;

	public void AddOnRepListener(ComponentFiled_FirstAmmoCount_WillModify listener)
	{
		FirstAmmoCountModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_FirstAmmoCount_WillModify listener)
	{
		FirstAmmoCountModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (FirstAmmoCountModifyEvent != null)
		{
			FirstAmmoCountModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(ushort oldValue)
	{
		OldValue = oldValue;
	}

	public ushort GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(ushort newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		FirstAmmoCountModifyEvent = null;
	}
}
