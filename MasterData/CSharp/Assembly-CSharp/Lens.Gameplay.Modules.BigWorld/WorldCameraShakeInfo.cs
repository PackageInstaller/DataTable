using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldCameraShakeInfo
{
	public float startTime;

	public float shakeTime;

	public float shakeRange;

	public EWorldCameraShakeType shakeType;

	public float frequency;

	public Vector3 positionShakeRange;

	public Vector3 positionFrequency;

	public Vector3 rotationShakeRange;

	public Vector3 rotationFrequency;

	public Vector3 offset;

	public float fadeOut;

	public float damping;

	public float battleDecayFactor;
}
