using CSnap.Core;

namespace CustomGamePlay;

public interface IVFXService : IService
{
	long SpawnVFX(World world, VFXBaseSpawnParam vfxSpawnParam);

	long SpawnAsyncVFX(World world, VFXBaseSpawnParam vfxSpawnParam);

	void DeSpawnVFX(World world, long vfxIndex);

	IVFX GetVFX(World world, long vfxIndex);

	void PreloadVFX();
}
