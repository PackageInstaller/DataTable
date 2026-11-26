using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public abstract class BaseLerp
{
	public float maxExtrapolationTime = 0.1f;

	public float minPositionErrorSqr = 0.0001f;

	public float maxPositionErrorSqr = 25f;

	internal static bool showDebugPath;

	public Action<Vector3, Vector2, bool> onMoveParamChanged;

	public abstract void Reset();

	public abstract void Sync(Transform transform, in Vector3 position, in Quaternion rotation, in Vector3 velocity, ulong timestamped, in (Vector3, Vector2, bool) moveParam);

	public abstract void Update(AliveEntity entity);
}
