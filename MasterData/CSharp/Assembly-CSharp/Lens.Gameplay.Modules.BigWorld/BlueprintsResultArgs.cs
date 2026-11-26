namespace Lens.Gameplay.Modules.BigWorld;

public class BlueprintsResultArgs : BaseEventArgs
{
	public bool isSuccess;

	public override void OnReset()
	{
		isSuccess = false;
		base.OnReset();
	}
}
