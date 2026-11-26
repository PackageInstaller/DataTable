namespace Lens.Gameplay.Modules.BigWorld.TriggerCondition;

public class OnReceiveEvent : BaseTriggerCondition, ITransmit
{
	private int id;

	private bool triggered;

	public override bool Validate()
	{
		if (triggered)
		{
			triggered = false;
			return true;
		}
		return false;
	}

	public override void Parse(TriggerConditionParams triggerConditionParams)
	{
		id = triggerConditionParams.customFloat.get_Item(0);
		triggered = false;
	}

	public override void OnReset()
	{
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.BoardCastEvent && ((GenericIntTransmitArgs)(object)args).value == id)
		{
			triggered = true;
		}
	}
}
