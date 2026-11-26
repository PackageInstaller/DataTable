using Azur.Gameplay.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

internal interface IMoveVehicleExecutor
{
	bool IsRunning { get; }

	bool IsMovingTowardCurrentTarget { get; }

	bool ShouldAutoContinue { get; }

	void Enter(VarList varList, Rigidbody targetRigidbody);

	void Update();

	void UpdateDeltaTime(float deltaTime);

	void Reset();

	float GetCurrentSpeed(AliveEntity entity);
}
