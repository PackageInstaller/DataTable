namespace Azur.Gameplay.UI;

public class CellDragonSimpleOptions : UIModuleOptions
{
	public int dragonId;

	public override void OnReset()
	{
		base.OnReset();
		dragonId = 0;
	}
}
