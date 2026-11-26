using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageRogueArtifactShopParams : UIOptions
{
	public uint[] productIds;

	public uint[] productBuys;

	public ERogueShopType shopType;

	public int worldMapId;

	public int npcId;

	public override void OnReset()
	{
		base.OnReset();
		productIds = null;
		productBuys = null;
		shopType = ERogueShopType.None;
		worldMapId = 0;
		npcId = 0;
	}
}
