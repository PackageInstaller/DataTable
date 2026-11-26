using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class PrefabStreamingConfig : ScriptableObject
{
	public const int CurrentVersion = 1;

	public const int CullingCenterBiasVersion = 1;

	public int version;

	[NonReorderable]
	public List<string> prefabNames;

	public string settingsPrefab;

	public string tileDataPath;

	[NonReorderable]
	public List<PrefabInfo> prefabInfos;
}
