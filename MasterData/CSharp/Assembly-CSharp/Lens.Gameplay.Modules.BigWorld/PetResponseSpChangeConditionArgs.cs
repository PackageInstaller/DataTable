namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseSpChangeConditionArgs : PetResponseConditionArgs
{
	public float baseChangeValue;

	public float changeValue;

	public override void OnReset()
	{
		base.OnReset();
		baseChangeValue = 0f;
		changeValue = 0f;
	}
}
