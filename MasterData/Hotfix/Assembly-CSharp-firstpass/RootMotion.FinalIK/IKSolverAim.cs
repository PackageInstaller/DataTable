using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverAim : IKSolverHeuristic
{
	public Transform transform;

	public Vector3 axis = Vector3.forward;

	public Vector3 poleAxis = Vector3.up;

	public Vector3 polePosition;

	[Range(0f, 1f)]
	public float poleWeight;

	public Transform poleTarget;

	[Range(0f, 1f)]
	public float clampWeight = 0.1f;

	[Range(0f, 2f)]
	public int clampSmoothing = 2;

	public CBCHOOEKOCG OnPreIteration;

	private float step;

	private Vector3 clampedIKPosition;

	private RotationLimit transformLimit;

	private Transform lastTransform;

	public Vector3 transformAxis => transform.rotation * axis;

	public Vector3 transformPoleAxis => transform.rotation * poleAxis;

	protected override int minBones => 1;

	protected override Vector3 localDirection => bones[0].transform.InverseTransformDirection(bones[bones.Length - 1].transform.forward);

	private Vector3 EEGPNGFMOCO()
	{
		if (clampWeight <= 0f)
		{
			return IKPosition;
		}
		if (clampWeight >= 1f)
		{
			return transform.position + transformAxis * (IKPosition - transform.position).magnitude;
		}
		float num = Vector3.Angle(transformAxis, IKPosition - transform.position);
		float num2 = 1f - num / 180f;
		float num3 = ((clampWeight > 0f) ? Mathf.Clamp(1f - (clampWeight - num2) / (1f - num2), 0f, 1f) : 1f);
		float num4 = ((clampWeight > 0f) ? Mathf.Clamp(num2 / clampWeight, 0f, 1f) : 1f);
		for (int i = 0; i < clampSmoothing; i++)
		{
			num4 = Mathf.Sin(num4 * (float)Math.PI * 0.5f);
		}
		return transform.position + Vector3.Slerp(transformAxis * 10f, IKPosition - transform.position, num4 * num3);
	}

	private void JBAIHBCCAKG()
	{
		for (int i = 0; i < bones.Length - 1; i++)
		{
			BBJEPIIPKON(clampedIKPosition, bones[i], step * (float)(i + 1) * IKPositionWeight * bones[i].weight);
		}
		BBJEPIIPKON(clampedIKPosition, bones[bones.Length - 1], IKPositionWeight * bones[bones.Length - 1].weight);
	}

	public float NLLPELMBOHJ()
	{
		return Vector3.Angle(transformAxis, IKPosition - transform.position);
	}

	protected override void LKOLLIOIEBI()
	{
		if (axis == Vector3.zero)
		{
			if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				HAJCHPBDPMN("IKSolverAim axis is Vector3.zero.");
			}
			return;
		}
		if (poleAxis == Vector3.zero && poleWeight > 0f)
		{
			if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				HAJCHPBDPMN("IKSolverAim poleAxis is Vector3.zero.");
			}
			return;
		}
		if (target != null)
		{
			IKPosition = target.position;
		}
		if (poleTarget != null)
		{
			polePosition = poleTarget.position;
		}
		if (XY)
		{
			IKPosition.z = bones[0].transform.position.z;
		}
		if (IKPositionWeight <= 0f)
		{
			return;
		}
		IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
		if (transform != lastTransform)
		{
			transformLimit = transform.GetComponent<RotationLimit>();
			if (transformLimit != null)
			{
				transformLimit.enabled = false;
			}
			lastTransform = transform;
		}
		if (transformLimit != null)
		{
			transformLimit.KHHAIAPMDAF();
		}
		if (transform == null)
		{
			if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				HAJCHPBDPMN("Aim Transform unassigned in Aim IK solver. Please Assign a Transform (lineal descendant to the last bone in the spine) that you want to be aimed at IKPosition");
			}
			return;
		}
		clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
		clampedIKPosition = EEGPNGFMOCO();
		Vector3 b = clampedIKPosition - transform.position;
		b = Vector3.Slerp(transformAxis * b.magnitude, b, IKPositionWeight);
		clampedIKPosition = transform.position + b;
		for (int i = 0; i < maxIterations && (i < 1 || !(tolerance > 0f) || !(NLLPELMBOHJ() < tolerance)); i++)
		{
			lastLocalDirection = localDirection;
			if (OnPreIteration != null)
			{
				OnPreIteration(i);
			}
			JBAIHBCCAKG();
		}
		lastLocalDirection = localDirection;
	}

	protected override void DFFODAOPDON()
	{
		if ((firstInitiation || !Application.isPlaying) && transform != null)
		{
			IKPosition = transform.position + transformAxis * 3f;
			polePosition = transform.position + transformPoleAxis * 3f;
		}
		for (int i = 0; i < bones.Length; i++)
		{
			if (bones[i].rotationLimit != null)
			{
				bones[i].rotationLimit.ILLIIPANEOH();
			}
		}
		step = 1f / (float)bones.Length;
		if (Application.isPlaying)
		{
			axis = axis.normalized;
		}
	}

	private void BBJEPIIPKON(Vector3 AIKBEILBMJH, Bone AJLOLMHNIPN, float HKBKMKOIBMD)
	{
		if (XY)
		{
			if (HKBKMKOIBMD >= 0f)
			{
				Vector3 vector = transformAxis;
				Vector3 vector2 = AIKBEILBMJH - transform.position;
				float current = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
				float num = Mathf.Atan2(vector2.x, vector2.y) * 57.29578f;
				AJLOLMHNIPN.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(current, num), Vector3.back) * AJLOLMHNIPN.transform.rotation;
			}
		}
		else
		{
			if (HKBKMKOIBMD >= 0f)
			{
				Quaternion quaternion = Quaternion.FromToRotation(transformAxis, AIKBEILBMJH - transform.position);
				if (HKBKMKOIBMD >= 1f)
				{
					AJLOLMHNIPN.transform.rotation = quaternion * AJLOLMHNIPN.transform.rotation;
				}
				else
				{
					AJLOLMHNIPN.transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, HKBKMKOIBMD) * AJLOLMHNIPN.transform.rotation;
				}
			}
			if (poleWeight > 0f)
			{
				Vector3 tangent = polePosition - transform.position;
				Vector3 normal = transformAxis;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				Quaternion b = Quaternion.FromToRotation(transformPoleAxis, tangent);
				AJLOLMHNIPN.transform.rotation = Quaternion.Lerp(Quaternion.identity, b, HKBKMKOIBMD * poleWeight) * AJLOLMHNIPN.transform.rotation;
			}
		}
		if (useRotationLimits && AJLOLMHNIPN.rotationLimit != null)
		{
			AJLOLMHNIPN.rotationLimit.KHHAIAPMDAF();
		}
	}
}
