using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public interface IProjectileGenerator
{
	Entity GenerateProjectileEntity(World world, Entity ownerEntity, float3 pos, float3 rot);

	Entity[] GenerateProjectileEntities();
}
