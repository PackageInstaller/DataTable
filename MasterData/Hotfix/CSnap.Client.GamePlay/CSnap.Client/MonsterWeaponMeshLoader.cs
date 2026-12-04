using CSnap.Core;
using CSnap.Execution;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class MonsterWeaponMeshLoader : BaseMeshLoader
{
	public int weaponIndex;

	public MonsterWeaponMeshLoader(Entity entity, World world, string roleAvatarAsset, Transform parentTs, bool asyncLoad, int index)
		: base(entity, world, roleAvatarAsset, parentTs, asyncLoad)
	{
		weaponIndex = index;
		Priority = TaskPriority.MONSTER_WEAPON;
	}

	public override void LoadAvatarModel()
	{
		LoadMesh();
	}
}
