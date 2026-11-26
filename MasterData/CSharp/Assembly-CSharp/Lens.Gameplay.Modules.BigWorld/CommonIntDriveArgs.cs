namespace Lens.Gameplay.Modules.BigWorld;

public class CommonIntDriveArgs : BaseDriveArgs
{
	public int intVal;

	public override void OnReset()
	{
		intVal = 0;
	}
}
