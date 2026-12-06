using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverHeuristic : IKSolver
{
	public Transform target;

	public float tolerance;

	public int maxIterations = 4;

	public bool useRotationLimits = true;

	public bool XY;

	public Bone[] bones = new Bone[0];

	protected Vector3 lastLocalDirection;

	protected float chainLength;

	protected virtual int minBones => 2;

	protected virtual bool boneLengthCanBeZero => true;

	protected virtual bool allowCommonParent => false;

	protected virtual Vector3 localDirection => bones[0].transform.InverseTransformDirection(bones[bones.Length - 1].transform.position - bones[0].transform.position);

	protected float positionOffset => Vector3.SqrMagnitude(localDirection - lastLocalDirection);

	protected override void DFFODAOPDON()
	{
	}

	protected override void LKOLLIOIEBI()
	{
	}

	protected void OJFPGNEBPIB()
	{
		chainLength = 0f;
		for (int i = 0; i < bones.Length; i++)
		{
			if (i < bones.Length - 1)
			{
				bones[i].length = (bones[i].transform.position - bones[i + 1].transform.position).magnitude;
				chainLength += bones[i].length;
				Vector3 position = bones[i + 1].transform.position;
				bones[i].axis = Quaternion.Inverse(bones[i].transform.rotation) * (position - bones[i].transform.position);
				if (bones[i].rotationLimit != null)
				{
					if (XY && !(bones[i].rotationLimit is RotationLimitHinge))
					{
						FBGGNGGLJNB.CMHFCBLMKEL("Only Hinge Rotation Limits should be used on 2D IK solvers.", bones[i].transform);
					}
					bones[i].rotationLimit.ILLIIPANEOH();
				}
			}
			else
			{
				bones[i].axis = Quaternion.Inverse(bones[i].transform.rotation) * (bones[bones.Length - 1].transform.position - bones[0].transform.position);
			}
		}
	}

	public override Point[] EGIGNBIDGBN()
	{
		return bones;
	}

	protected Vector3 CBMJCPGPBPI()
	{
		if (!PGFOMKPPIMB())
		{
			return Vector3.zero;
		}
		Vector3 normalized = (IKPosition - bones[0].transform.position).normalized;
		Vector3 rhs = new Vector3(normalized.y, normalized.z, normalized.x);
		if (useRotationLimits && bones[bones.Length - 2].rotationLimit != null && bones[bones.Length - 2].rotationLimit is RotationLimitHinge)
		{
			rhs = bones[bones.Length - 2].transform.rotation * bones[bones.Length - 2].rotationLimit.axis;
		}
		return Vector3.Cross(normalized, rhs) * bones[bones.Length - 2].length * 0.5f;
	}

	public bool JJGGDAHJEMD(Transform[] EONHFFKGMHO, Transform IIHMKDNGOAA)
	{
		if (bones == null || bones.Length != EONHFFKGMHO.Length)
		{
			bones = new Bone[EONHFFKGMHO.Length];
		}
		for (int i = 0; i < EONHFFKGMHO.Length; i++)
		{
			if (bones[i] == null)
			{
				bones[i] = new Bone();
			}
			bones[i].transform = EONHFFKGMHO[i];
		}
		DIJEBFFMCGA(IIHMKDNGOAA);
		return initiated;
	}

	public override void KGADBPEOJDC()
	{
		if (initiated && !(IKPositionWeight <= 0f))
		{
			for (int i = 0; i < bones.Length; i++)
			{
				bones[i].KLCJMLOLBAG();
			}
		}
	}

	private bool PGFOMKPPIMB()
	{
		if (!initiated)
		{
			return false;
		}
		Vector3 vector = bones[bones.Length - 1].transform.position - bones[0].transform.position;
		Vector3 vector2 = IKPosition - bones[0].transform.position;
		float magnitude = vector.magnitude;
		float magnitude2 = vector2.magnitude;
		if (magnitude < magnitude2)
		{
			return false;
		}
		if (magnitude < chainLength - bones[bones.Length - 2].length * 0.1f)
		{
			return false;
		}
		if (magnitude == 0f)
		{
			return false;
		}
		if (magnitude2 == 0f)
		{
			return false;
		}
		if (magnitude2 > magnitude)
		{
			return false;
		}
		if (Vector3.Dot(vector / magnitude, vector2 / magnitude2) < 0.999f)
		{
			return false;
		}
		return true;
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		for (int i = 0; i < bones.Length; i++)
		{
			if (bones[i].transform == PPJGFEAOAKE)
			{
				return bones[i];
			}
		}
		return null;
	}

	public void ECKINLEFFPH(Transform AJLOLMHNIPN)
	{
		Transform[] array = new Transform[bones.Length + 1];
		for (int i = 0; i < bones.Length; i++)
		{
			array[i] = bones[i].transform;
		}
		array[array.Length - 1] = AJLOLMHNIPN;
		JJGGDAHJEMD(array, root);
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (bones.Length == 0)
		{
			DKMPBDOFJNA = "IK chain has no Bones.";
			return false;
		}
		if (bones.Length < minBones)
		{
			DKMPBDOFJNA = "IK chain has less than " + minBones + " Bones.";
			return false;
		}
		Bone[] array = bones;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].transform == null)
			{
				DKMPBDOFJNA = "One of the Bones is null.";
				return false;
			}
		}
		Transform transform = IKSolver.ADIBFMIAOIN(bones);
		if (transform != null)
		{
			DKMPBDOFJNA = transform.name + " is represented multiple times in the Bones.";
			return false;
		}
		if (!allowCommonParent && !IKSolver.NNALEPLCMOB(bones))
		{
			DKMPBDOFJNA = "Invalid bone hierarchy detected. IK requires for it's bones to be parented to each other in descending order.";
			return false;
		}
		if (!boneLengthCanBeZero)
		{
			for (int j = 0; j < bones.Length - 1; j++)
			{
				if ((bones[j].transform.position - bones[j + 1].transform.position).magnitude == 0f)
				{
					DKMPBDOFJNA = "Bone " + j + " length is zero.";
					return false;
				}
			}
		}
		return true;
	}

	public override void JFNAPJILEAK()
	{
		for (int i = 0; i < bones.Length; i++)
		{
			bones[i].JFNAPJILEAK();
		}
	}
}
