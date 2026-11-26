using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class PrefabDump
{
	public string prefabName;

	public string assignedLevel;

	public bool isEffectPrefab;

	public int count;

	public List<PrefabInstanceDump> instances = new List<PrefabInstanceDump>();
}
