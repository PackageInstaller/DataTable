using UnityEngine;

namespace AzurEngine.Streamix.Render;

public interface IDrawBackend
{
	void Initialize();

	void Clear();

	void Dispose();

	void BeginFrame();

	void SubmitDrawGroup(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int instanceCount, MaterialPropertyBlock properties);

	void EndFrame();
}
