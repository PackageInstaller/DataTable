using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class LayerPrefabGroup
{
	public string layerName;

	public List<string> prefabNames = new List<string>();
}
