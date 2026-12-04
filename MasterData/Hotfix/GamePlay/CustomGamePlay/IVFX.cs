using CSnap.Core;

namespace CustomGamePlay;

public interface IVFX
{
	bool VFXIsActive { get; }

	void InitVFXParam(World world, VFXBaseSpawnParam param, long vfxIndex);

	void ReplayVFX(bool stop = false);

	void PauseVFX();

	void StopVFX();

	void SetTrailRenderer(bool emitting);

	void SetEmissionParam(float rateOverDistanceMultiplier = -1f);

	void SetManualVisible(bool state);

	string GetDebugInfoStr();

	long GetVFXIndex();
}
