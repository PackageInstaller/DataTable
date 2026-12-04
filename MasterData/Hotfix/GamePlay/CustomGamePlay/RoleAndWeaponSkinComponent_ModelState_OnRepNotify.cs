using CSnap.Core;

namespace CustomGamePlay;

public class RoleAndWeaponSkinComponent_ModelState_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_ModelState_WillModify(byte oldValue, byte newValue);

	public byte OldValue;

	public byte NewValue;

	public event ComponentFiled_ModelState_WillModify ModelStateModifyEvent;

	public void AddOnRepListener(ComponentFiled_ModelState_WillModify listener)
	{
		ModelStateModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_ModelState_WillModify listener)
	{
		ModelStateModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (ModelStateModifyEvent != null)
		{
			ModelStateModifyEvent(OldValue, NewValue);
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
		ModelStateModifyEvent = null;
	}
}
