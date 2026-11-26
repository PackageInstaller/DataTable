using System;
using Unity.Mathematics;
using UnityEngine;

namespace AzurEngine.Streamix.Bake;

[Serializable]
public class PrefabData
{
	public string prefabName;

	public string prefabPath;

	public string prefabHash;

	public Bounds localBounds;

	public float3x2 lodSrths;

	public LodData[] lodDatas;
}
