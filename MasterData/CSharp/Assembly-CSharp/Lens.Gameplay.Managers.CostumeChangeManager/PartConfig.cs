using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class PartConfig
{
	public PartAsset.PartType partType;

	public string partName;

	public bool isUpdateBone;

	public PartAsset.LodLv practicalLodLv = PartAsset.LodLv.None;

	public PartAsset.LodLv hideLodMin = PartAsset.LodLv.lod3;

	public List<RendererData> renderers = new List<RendererData>();
}
