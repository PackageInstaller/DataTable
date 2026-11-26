using UnityEngine;

namespace AzurEngine.Streamix.Render;

public class DrawMeshInstancedBackend : IDrawBackend
{
	public void Initialize()
	{
	}

	public void Dispose()
	{
	}

	public void BeginFrame()
	{
	}

	public void EndFrame()
	{
	}

	public void Clear()
	{
	}

	public void SubmitDrawGroup(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int instanceCount, MaterialPropertyBlock properties)
	{
		Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, instanceCount, properties);
	}
}
