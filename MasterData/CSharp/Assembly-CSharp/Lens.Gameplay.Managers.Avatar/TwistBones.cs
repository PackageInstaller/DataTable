using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class TwistBones : MonoBehaviour
{
	public float twistValue;

	public Transform[] twistBone;

	public Transform[] refBone;

	private float[] originalRefRotation;

	public float[] twistRotation;

	private Vector3 rotated;

	private void Start()
	{
		if (twistBone != null && refBone != null && twistBone.Length == refBone.Length)
		{
			twistRotation = new float[twistBone.Length];
			originalRefRotation = new float[twistBone.Length];
			for (int i = 0; i < twistBone.Length; i++)
			{
				rotated = refBone[i].localRotation * Vector3.up;
				originalRefRotation[i] = Mathf.Atan2(rotated.z, rotated.y) * 57.29578f;
			}
		}
	}

	private void LateUpdate()
	{
		for (int i = 0; i < twistBone.Length; i++)
		{
			rotated = refBone[i].localRotation * Vector3.up;
			twistRotation[i] = Mathf.DeltaAngle(originalRefRotation[i], Mathf.Atan2(rotated.z, rotated.y) * 57.29578f);
			twistBone[i].localEulerAngles = Vector3.right * Mathf.Lerp(0f, twistRotation[i], twistValue);
		}
	}
}
