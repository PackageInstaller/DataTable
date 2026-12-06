using UnityEngine;

namespace RootMotion.FinalIK;

public class BodyTilt : OffsetModifier
{
	[Tooltip("Speed of tilting")]
	public float tiltSpeed = 6f;

	[Tooltip("Sensitivity of tilting")]
	public float tiltSensitivity = 0.07f;

	[Tooltip("The OffsetPose components")]
	public OffsetPose poseLeft;

	[Tooltip("The OffsetPose components")]
	public OffsetPose poseRight;

	private float ECJEIHDLGPN;

	private Vector3 GFFBOJEENAO;

	protected override void KHGICOIJGPG()
	{
		Quaternion quaternion = Quaternion.FromToRotation(GFFBOJEENAO, transform.forward);
		float angle = 0f;
		Vector3 axis = Vector3.zero;
		quaternion.ToAngleAxis(out angle, out axis);
		if (axis.y > 0f)
		{
			angle = 0f - angle;
		}
		angle *= tiltSensitivity * 0.01f;
		angle /= PHLIBECGKMO;
		angle = Mathf.Clamp(angle, -1f, 1f);
		ECJEIHDLGPN = Mathf.Lerp(ECJEIHDLGPN, angle, PHLIBECGKMO * tiltSpeed);
		float hKBKMKOIBMD = Mathf.Abs(ECJEIHDLGPN) / 1f;
		if (ECJEIHDLGPN < 0f)
		{
			poseRight.KHHAIAPMDAF(ik.solver, hKBKMKOIBMD);
		}
		else
		{
			poseLeft.KHHAIAPMDAF(ik.solver, hKBKMKOIBMD);
		}
		GFFBOJEENAO = transform.forward;
	}

	protected override void Start()
	{
		base.Start();
		GFFBOJEENAO = transform.forward;
	}
}
