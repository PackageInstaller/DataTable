using CSnap.Core;
using CSnap.Execution;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class MonsterMeshLoader : BaseMeshLoader
{
	public MonsterMeshLoader(Entity entity, World world, string roleAvatarAsset, Transform parentTs, bool asyncLoad)
		: base(entity, world, roleAvatarAsset, parentTs, asyncLoad)
	{
		Priority = TaskPriority.MONSTER;
	}
}
