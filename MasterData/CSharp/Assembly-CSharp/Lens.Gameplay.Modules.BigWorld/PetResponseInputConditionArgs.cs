namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseInputConditionArgs : PetResponseConditionArgs
{
	public int inputKeyType;

	public override void OnReset()
	{
		base.OnReset();
		inputKeyType = 0;
	}
}
