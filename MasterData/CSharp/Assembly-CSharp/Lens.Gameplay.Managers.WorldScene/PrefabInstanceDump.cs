using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class PrefabInstanceDump
{
	public PrefabInfo prefabInfo;

	public string instancePath;

	public Vector2Int tileCoord;

	public Vector2Int tileCoordExtent;

	public float xzMagnitude;

	public float effectCullingDistance = -1f;

	public string effectFixedLevel;

	public bool isEffectPrefab;

	public bool visible;

	public int homeLevel;

	public int homeTreeLevel;
}
