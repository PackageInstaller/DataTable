namespace Lens.Gameplay.Modules.BigWorld;

public class PetStayBehaviorArg : FluentBehaviorArgs
{
	public bool lastIsPresent;

	public bool isSucc;

	public override void OnReset()
	{
		base.OnReset();
		isSucc = false;
	}
}
