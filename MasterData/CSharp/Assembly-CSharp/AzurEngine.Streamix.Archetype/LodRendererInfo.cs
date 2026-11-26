using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

public struct LodRendererInfo
{
	public Mesh Mesh;

	public Material[] SharedMaterials;

	public Material[] Templates;

	public Bounds MeshBounds;

	public Matrix4x4 Transform;
}
