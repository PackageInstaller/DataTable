using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

internal interface IMoveVehicleExecutorContext
{
	Action<int, Vector3> OnMoveReachTarget { get; }

	Action<int, Vector3> OnReachPathPoint { get; }

	Action OnDriftEnd { get; }

	Vector3 HandoffVelocity { get; set; }

	WorldEntity GetWorldEntity();

	AliveEntity GetAliveEntity();

	IReadOnlyList<Vector3> GetPathPoints();

	IReadOnlyList<float> GetPathPointAngles();

	int GetCurrentStep();

	void SetCurrentStep(int step);

	bool GetWaitingForCallback();

	void SetWaitingForCallback(bool value);

	bool RequestMoveToNextStep(out Vector3 targetPos);

	bool TryGetCurrentTargetPathRotation(out Quaternion rotation);

	void RequestStopMove();

	bool TryGetCurrentTargetPathPoint(out Vector3 worldPos);

	bool TryGetNextTargetPathPoint(out Vector3 worldPos);

	bool TryGetNextTargetPathRotation(out Quaternion rotation);

	bool TryGetCurrentTargetSTPId(out int stpId);

	void OnTargetReached(int reachedStep);

	void NotifyPathPointReached(int reachedStep, Vector3 point);

	void SetAirshipWingsDeployState(bool isDeploy);
}
