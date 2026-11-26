using System.Collections.Generic;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class MaterialMapUpdatedMessage : AvatarMessage
{
	public Dictionary<PartAsset.PartType, List<CustomBase>> map;

	public Dictionary<int, List<CustomBase>> eyeMap;

	public override void OnReset()
	{
		map = null;
		eyeMap = null;
	}
}
