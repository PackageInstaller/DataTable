namespace Azur.Gameplay.UI;

public class ControllerRouletteArgs : BaseModuleEventArgs
{
	public int id;

	public override void OnReset()
	{
		id = 0;
	}
}
