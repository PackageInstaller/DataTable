namespace Azur.Gameplay.UI;

public class CellRogueDragonBuffInfoOptions : UIModuleOptions
{
	public int dragonId;

	public int index;

	public override void OnReset()
	{
		base.OnReset();
		dragonId = 0;
		index = 0;
	}
}
