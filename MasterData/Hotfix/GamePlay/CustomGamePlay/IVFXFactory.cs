using CSnap.Core;

namespace CustomGamePlay;

public interface IVFXFactory
{
	long SpawnVFX(World world, VFXBaseSpawnParam vfxSpawnParam);

	void DeSpawnVFX(World world, long vfxIndex);

	void Update(float deltaime);

	void Execute();

	void ShutDown();
}
