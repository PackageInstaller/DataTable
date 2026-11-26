using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

[Serializable]
public class PatchGroup
{
	public GameObject prefab;

	public List<PatchObject> objects;

	[NonSerialized]
	public bool dirty;

	public bool usingOffset;

	public Vector3 offset;

	[NonSerialized]
	public Dictionary<Vector2Int, List<float>> densityCells;

	[NonSerialized]
	public float densityStep;

	[NonSerialized]
	public int densityCount;
}
