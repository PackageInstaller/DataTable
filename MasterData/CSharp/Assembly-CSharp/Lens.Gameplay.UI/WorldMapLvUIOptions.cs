using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class WorldMapLvUIOptions : UIOptions
{
	public int mapId;

	public PageBigMap pageBigMap;

	public override void OnReset()
	{
		base.OnReset();
		mapId = 0;
		pageBigMap = null;
	}
}
