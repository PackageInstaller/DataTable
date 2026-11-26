using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioQuestRewardEventArgs : BaseModuleEventArgs
{
	public int id;

	public override void OnReset()
	{
		id = 0;
	}
}
