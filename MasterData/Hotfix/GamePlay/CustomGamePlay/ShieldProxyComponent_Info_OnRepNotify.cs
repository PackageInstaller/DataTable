using CSnap.Core;

namespace CustomGamePlay;

public class ShieldProxyComponent_Info_OnRepNotify : IComponentFieldModifyNotify
{
	public delegate void ComponentFiled_Info_WillModify(FShieldInfo oldValue, FShieldInfo newValue);

	public FShieldInfo OldValue;

	public FShieldInfo NewValue;

	public event ComponentFiled_Info_WillModify InfoModifyEvent;

	public void AddOnRepListener(ComponentFiled_Info_WillModify listener)
	{
		InfoModifyEvent += listener;
	}

	public void RemoveOnRepListener(ComponentFiled_Info_WillModify listener)
	{
		InfoModifyEvent -= listener;
	}

	public void TriggerOnRepModifyListener()
	{
		if (InfoModifyEvent != null)
		{
			InfoModifyEvent(OldValue, NewValue);
		}
	}

	public void SaveOldValueParam(FShieldInfo oldValue)
	{
		OldValue = oldValue;
	}

	public FShieldInfo GetOldValueParam()
	{
		return OldValue;
	}

	public void SaveNewValueParam(FShieldInfo newValue)
	{
		NewValue = newValue;
	}

	public void Reset()
	{
		InfoModifyEvent = null;
	}
}
