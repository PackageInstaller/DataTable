using System;
using UnityEngine;

namespace WorldPartition;

[Serializable]
public struct DebugVisualEntry
{
	public string DataLayerName;

	public Mesh VisualMesh;

	public Material VisualMaterial;
}
