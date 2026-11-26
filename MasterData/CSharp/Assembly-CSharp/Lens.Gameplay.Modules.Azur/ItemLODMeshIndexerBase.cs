using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class ItemLODMeshIndexerBase : MonoBehaviour
{
	public abstract string GetGameObjectName();

	public abstract void Init();

	public abstract int GetMeshPathIndex(int lodLevel);

	public abstract string GetMeshPath(int lodLevel, int worldItemId);

	public abstract void SetMesh(Mesh mesh);
}
