using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class WorldLevelChangeUIOptions : UIOptions
{
	public int mapId;

	public int difficultLv;

	public string txtLevel;

	public override void OnReset()
	{
		base.OnReset();
		mapId = 0;
		difficultLv = 0;
		txtLevel = null;
	}
}
