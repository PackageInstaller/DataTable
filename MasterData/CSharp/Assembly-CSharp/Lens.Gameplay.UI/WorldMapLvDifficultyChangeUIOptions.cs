using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class WorldMapLvDifficultyChangeUIOptions : UIOptions
{
	public int mapId;

	public int fromDifficultLv;

	public int toDifficultLv;

	public override void OnReset()
	{
		base.OnReset();
		mapId = 0;
		fromDifficultLv = 0;
		toDifficultLv = 0;
	}
}
