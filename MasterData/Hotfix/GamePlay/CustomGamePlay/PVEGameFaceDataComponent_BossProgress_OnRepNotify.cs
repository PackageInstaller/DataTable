using CSnap.Core;

namespace CustomGamePlay;

public class PVEGameFaceDataComponent_BossProgress_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_BossProgress_WillModify(float oldValue, float newValue);

	public float OldValue;

	public float NewValue;

	public event ComponentFiled_BossProgress_WillModify BossProgressModifyEvent;

	public void AddOnRepListener(ComponentFiled_BossProgress_WillModify listener)
	{
		BossProgressModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_BossProgress_WillModify listener)
	{
		BossProgressModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (BossProgressModifyEvent != null)
		{
			BossProgressModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(float oldValue)
	{
		OldValue = oldValue;
	}

	public float GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(float newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		BossProgressModifyEvent = null;
	}
}
