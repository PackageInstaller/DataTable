using UnityEngine;

namespace RootMotion.FinalIK;

public class LookAtController : MonoBehaviour
{
	public LookAtIK ik;

	[Tooltip("The target to look at. Do not use the Target transform that is assigned to LookAtIK. Set to null if you wish to stop looking.")]
	[Header("Target Smoothing")]
	public Transform target;

	[Range(0f, 1f)]
	public float weight = 1f;

	public Vector3 offset;

	[Tooltip("The time it takes to switch targets.")]
	public float targetSwitchSmoothTime = 0.3f;

	[Tooltip("The time it takes to blend in/out of LookAtIK weight.")]
	public float weightSmoothTime = 0.3f;

	[Header("Turning Towards The Target")]
	[Tooltip("Enables smooth turning towards the target according to the parameters under this header.")]
	public bool smoothTurnTowardsTarget = true;

	[Tooltip("Speed of turning towards the target using Vector3.RotateTowards.")]
	public float maxRadiansDelta = 3f;

	[Tooltip("Speed of moving towards the target using Vector3.RotateTowards.")]
	public float maxMagnitudeDelta = 3f;

	[Tooltip("Speed of slerping towards the target.")]
	public float slerpSpeed = 3f;

	[Tooltip("The position of the pivot that the look at target is rotated around relative to the root of the character.")]
	public Vector3 pivotOffsetFromRoot = Vector3.up;

	[Tooltip("Minimum distance of looking from the first bone. Keeps the solver from failing if the target is too close.")]
	public float minDistance = 1f;

	[Header("RootRotation")]
	[Tooltip("Character root will be rotate around the Y axis to keep root forward within this angle from the look direction.")]
	[Range(0f, 180f)]
	public float maxRootAngle = 45f;

	private Transform PGADMHBOFOM;

	private float AEKKKEBEIHK;

	private float COPKLCGMGOL;

	private float DGCBFOBEEIC;

	private Vector3 HOIOOMJHBJL;

	private Vector3 ACCPPFCJFKG;

	private bool EEEEGPABAEC;

	private Vector3 MOMKFFADDKH => ik.transform.position + ik.transform.rotation * pivotOffsetFromRoot;

	private void Start()
	{
		HOIOOMJHBJL = ik.solver.IKPosition;
		ACCPPFCJFKG = ik.solver.IKPosition - MOMKFFADDKH;
	}

	private void GAPHFAKLOKK()
	{
		float num = Mathf.Lerp(180f, maxRootAngle, ik.solver.IKPositionWeight);
		if (num < 180f)
		{
			Vector3 vector = Quaternion.Inverse(ik.transform.rotation) * (ik.solver.IKPosition - MOMKFFADDKH);
			float num2 = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			float angle = 0f;
			if (num2 > num)
			{
				angle = num2 - num;
			}
			if (num2 < 0f - num)
			{
				angle = num2 + num;
			}
			ik.transform.rotation = Quaternion.AngleAxis(angle, ik.transform.up) * ik.transform.rotation;
		}
	}

	private void CGLGIACOCPG()
	{
		Vector3 vector = MOMKFFADDKH;
		Vector3 vector2 = ik.solver.IKPosition - vector;
		vector2 = vector2.normalized * Mathf.Max(vector2.magnitude, minDistance);
		ik.solver.IKPosition = vector + vector2;
	}

	private void LateUpdate()
	{
		if (target != PGADMHBOFOM)
		{
			if (PGADMHBOFOM == null && target != null && ik.solver.IKPositionWeight <= 0f)
			{
				HOIOOMJHBJL = target.position;
				ACCPPFCJFKG = target.position - MOMKFFADDKH;
				ik.solver.IKPosition = target.position + offset;
			}
			else
			{
				HOIOOMJHBJL = ik.solver.IKPosition;
				ACCPPFCJFKG = ik.solver.IKPosition - MOMKFFADDKH;
			}
			AEKKKEBEIHK = 0f;
			PGADMHBOFOM = target;
		}
		float num = ((target != null) ? weight : 0f);
		ik.solver.IKPositionWeight = Mathf.SmoothDamp(ik.solver.IKPositionWeight, num, ref DGCBFOBEEIC, weightSmoothTime);
		if (ik.solver.IKPositionWeight >= 0.999f && num > ik.solver.IKPositionWeight)
		{
			ik.solver.IKPositionWeight = 1f;
		}
		if (ik.solver.IKPositionWeight <= 0.001f && num < ik.solver.IKPositionWeight)
		{
			ik.solver.IKPositionWeight = 0f;
		}
		if (!(ik.solver.IKPositionWeight <= 0f))
		{
			AEKKKEBEIHK = Mathf.SmoothDamp(AEKKKEBEIHK, 1f, ref COPKLCGMGOL, targetSwitchSmoothTime);
			if (AEKKKEBEIHK >= 0.999f)
			{
				AEKKKEBEIHK = 1f;
			}
			if (target != null)
			{
				ik.solver.IKPosition = Vector3.Lerp(HOIOOMJHBJL, target.position + offset, AEKKKEBEIHK);
			}
			if (smoothTurnTowardsTarget != EEEEGPABAEC)
			{
				ACCPPFCJFKG = ik.solver.IKPosition - MOMKFFADDKH;
				EEEEGPABAEC = smoothTurnTowardsTarget;
			}
			if (smoothTurnTowardsTarget)
			{
				Vector3 b = ik.solver.IKPosition - MOMKFFADDKH;
				ACCPPFCJFKG = Vector3.Slerp(ACCPPFCJFKG, b, Time.deltaTime * slerpSpeed);
				ACCPPFCJFKG = Vector3.RotateTowards(ACCPPFCJFKG, b, Time.deltaTime * maxRadiansDelta, maxMagnitudeDelta);
				ik.solver.IKPosition = MOMKFFADDKH + ACCPPFCJFKG;
			}
			CGLGIACOCPG();
			GAPHFAKLOKK();
		}
	}
}
