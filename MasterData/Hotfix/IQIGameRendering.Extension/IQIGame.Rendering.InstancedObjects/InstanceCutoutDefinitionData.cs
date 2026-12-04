using System;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
internal struct InstanceCutoutDefinitionData
{
	public int DefinitionId;

	public Texture2D Mask;

	public Vector3 LocalCenter;

	public Vector3 LocalAxisX;

	public Vector3 LocalAxisY;

	public Vector3 LocalNormal;

	public Vector2 Size;

	public float HalfDepth;

	public float MaskThreshold;

	public bool UsesWorldSpaceNormalRange;
}
