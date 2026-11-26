using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public interface IGameObjectPool
{
	GameObject MallocGameObject(PlantGroupData groupData, UnitSturct unit, Matrix4x4 localToWorld);

	void FreeGameObject(GameObject go);
}
