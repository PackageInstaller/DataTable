using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class LevelDump
{
	public string levelName;

	public int levelTileSize;

	public int retileRange;

	public int loadingDistance;

	public int prefabCount;

	public int instanceCount;

	public List<PrefabDump> prefabs = new List<PrefabDump>();
}
