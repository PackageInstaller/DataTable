using UnityEngine;

namespace Lens.Gameplay.Managers;

public interface IRendererModify : IModify
{
	IMaterialModify materialModify { get; }

	void SetPropertyBlock(MaterialPropertyBlock block, int index = -1, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetSharedMaterial(Material material, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetMaterial(Material material, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetSharedMesh(Mesh mesh, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);
}
