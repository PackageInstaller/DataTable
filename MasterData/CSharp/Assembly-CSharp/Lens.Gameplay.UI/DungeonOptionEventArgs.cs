using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class DungeonOptionEventArgs : BaseModuleEventArgs
{
	public int dungeonOptionId;

	public int difficulty;

	public int listType;

	public override void OnReset()
	{
		dungeonOptionId = 0;
		difficulty = 0;
		listType = 0;
	}
}
