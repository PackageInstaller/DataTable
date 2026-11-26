using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager;

public interface IManualUpdateLodTarget
{
	Transform LODAnchor { get; }

	ManualUpdateLodPreset LODPreset { get; }

	Entity LODEntity { get; }

	float LODScreenHalfHeight { get; }

	float LODScreenLodBias { get; }

	int LockMinTier { get; }
}
