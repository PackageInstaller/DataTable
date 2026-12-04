using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class SummonedMeshLoader : BaseMeshLoader
{
	public SummonedMeshLoader(Entity entity, World world, string roleAvatarAsset, Transform parentTs, bool asyncLoad)
		: base(entity, world, roleAvatarAsset, parentTs, asyncLoad)
	{
	}
}
