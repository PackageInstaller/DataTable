using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BoneShakeTransmitArgs : BaseTransmitArgs
{
	public EBodyPart bodyPart;

	public Vector3 dir;

	public float shakeTime;

	public float shakeRange;
}
