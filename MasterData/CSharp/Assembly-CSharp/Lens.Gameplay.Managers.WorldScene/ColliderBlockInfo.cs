using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class ColliderBlockInfo
{
	public int blockId;

	public List<string> prefabNames = new List<string>();

	public List<LayerPrefabGroup> layerPrefabs = new List<LayerPrefabGroup>();
}
