namespace CustomGamePlay;

public class OnAbilityTriggerCommandArgs : PassiveCommandArgs
{
	public AbilityBase? Ability;

	public OnAbilityTriggerCommandArgs()
	{
		OwnerCommandID = CommandID.EOnAbilityTrigger;
	}

	public void Init(AbilityBase ability)
	{
		Ability = ability;
	}

	public override void OnReset()
	{
		base.OnReset();
		Ability = null;
	}
}
