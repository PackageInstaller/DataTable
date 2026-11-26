using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct EarlyWarningTransformContext
{
	public Transform SelfTransform;

	public Transform TargetTransform;

	public Vector3? TargetPointPosition;

	public Vector3? TargetPointForward;
}
