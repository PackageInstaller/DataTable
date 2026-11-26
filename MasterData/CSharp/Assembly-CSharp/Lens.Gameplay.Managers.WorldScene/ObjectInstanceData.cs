using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ObjectInstanceData : ScriptableObject
{
	[NonReorderable]
	public List<string> prefabNames;

	public string settingsPrefab;

	[NonReorderable]
	public List<PrefabInfo> prefabInfos;
}
