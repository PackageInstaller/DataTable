namespace Lens.Gameplay.UI;

public class HarvestBoxIdle : HarvestBoxState
{
	public override void OnEnter()
	{
		object blackboardValue = machine.GetBlackboardValue("hasRewards");
		bool value = blackboardValue is bool && (bool)blackboardValue;
		animator.SetBool(HarvestBoxState.st_key_harvest, value);
	}
}
