using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace GPUSkinInstancing;

[Serializable]
public struct GPUSkinMeshGroup
{
	public string rendererKey;

	public Mesh mesh;

	public Material[] materials;

	public int layer;

	public uint renderLayerMask;

	public ShadowCastingMode shadowCastingMode;
}
