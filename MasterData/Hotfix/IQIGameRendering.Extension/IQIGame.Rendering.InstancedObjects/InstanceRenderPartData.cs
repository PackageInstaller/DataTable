using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
internal struct InstanceRenderPartData
{
	public Mesh Mesh;

	public Material Material;

	public int SubMeshIndex;

	public int Layer;

	public Matrix4x4 LocalToRoot;

	public ShadowCastingMode ShadowCastingMode;

	public bool ReceiveShadows;
}
