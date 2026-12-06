using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKConstraintBend
{
	public Transform bone1;

	public Transform bone2;

	public Transform bone3;

	public Transform bendGoal;

	public Vector3 direction = Vector3.right;

	public Quaternion rotationOffset;

	[Range(0f, 1f)]
	public float weight;

	public Vector3 defaultLocalDirection;

	public Vector3 defaultChildDirection;

	[NonSerialized]
	public float clampF = 0.505f;

	private int chainIndex1;

	private int nodeIndex1;

	private int chainIndex2;

	private int nodeIndex2;

	private int chainIndex3;

	private int nodeIndex3;

	private bool limbOrientationsSet;

	public bool initiated { get; private set; }

	public IKConstraintBend()
	{
	}

	public bool AFFJPPPMDLD(IKSolverFullBody NJJAAKBPFPF, FBGGNGGLJNB.OIJKDMLHDOL EGGMLHAMKEM)
	{
		if (bone1 == null || bone2 == null || bone3 == null)
		{
			EGGMLHAMKEM?.Invoke("Bend Constraint contains a null reference.");
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(bone1) == null)
		{
			EGGMLHAMKEM?.Invoke("Bend Constraint is referencing to a bone '" + bone1.name + "' that does not excist in the Node Chain.");
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(bone2) == null)
		{
			EGGMLHAMKEM?.Invoke("Bend Constraint is referencing to a bone '" + bone2.name + "' that does not excist in the Node Chain.");
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(bone3) == null)
		{
			EGGMLHAMKEM?.Invoke("Bend Constraint is referencing to a bone '" + bone3.name + "' that does not excist in the Node Chain.");
			return false;
		}
		return true;
	}

	public void MNNHCKFOMGJ(float AFKODEFKMLP, float EHHLDMIAAIA)
	{
		if (initiated)
		{
			Vector3 vector = bone1.rotation * -defaultLocalDirection;
			Vector3 vector2 = bone3.position - bone2.position;
			bool HGLHDPELNPL = false;
			Vector3 toDirection = GABLKEBLHNF.JKNEANIFOHE(vector2, vector, clampF * AFKODEFKMLP, 0, out HGLHDPELNPL);
			Quaternion rotation = bone3.rotation;
			if (HGLHDPELNPL)
			{
				Quaternion quaternion = Quaternion.FromToRotation(vector2, toDirection);
				bone2.rotation = quaternion * bone2.rotation;
			}
			if (EHHLDMIAAIA > 0f)
			{
				Vector3 normal = bone2.position - bone1.position;
				Vector3 tangent = bone3.position - bone2.position;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				Quaternion quaternion2 = Quaternion.FromToRotation(tangent, vector);
				bone2.rotation = Quaternion.Lerp(bone2.rotation, quaternion2 * bone2.rotation, EHHLDMIAAIA * AFKODEFKMLP);
			}
			if (HGLHDPELNPL || EHHLDMIAAIA > 0f)
			{
				bone3.rotation = rotation;
			}
		}
	}

	public void MNIFFBEPLKJ(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL)
	{
		bone1 = JCCCJEAEHCB;
		bone2 = OJDHCJHCAAJ;
		bone3 = FHDBLHCPBDL;
	}

	private Vector3 PDEKLIELADO(IKSolverFullBody NJJAAKBPFPF, Vector3 OKNEOPAPHGO)
	{
		Vector3 normal = NJJAAKBPFPF.HBHPEJABANN(chainIndex2, nodeIndex2).solverPosition - NJJAAKBPFPF.HBHPEJABANN(chainIndex1, nodeIndex1).solverPosition;
		Vector3.OrthoNormalize(ref normal, ref OKNEOPAPHGO);
		return OKNEOPAPHGO;
	}

	public IKConstraintBend(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL)
	{
		MNIFFBEPLKJ(JCCCJEAEHCB, OJDHCJHCAAJ, FHDBLHCPBDL);
	}

	public void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
	{
		NJJAAKBPFPF.JPGADFPFHHD(bone1, out chainIndex1, out nodeIndex1);
		NJJAAKBPFPF.JPGADFPFHHD(bone2, out chainIndex2, out nodeIndex2);
		NJJAAKBPFPF.JPGADFPFHHD(bone3, out chainIndex3, out nodeIndex3);
		direction = PDEKLIELADO(NJJAAKBPFPF, CPOLGNCJLMB(NJJAAKBPFPF, bone2.position - bone1.position));
		if (!limbOrientationsSet)
		{
			defaultLocalDirection = Quaternion.Inverse(bone1.rotation) * direction;
			Vector3 vector = Vector3.Cross((bone3.position - bone1.position).normalized, direction);
			defaultChildDirection = Quaternion.Inverse(bone3.rotation) * vector;
		}
		initiated = true;
	}

	private Vector3 CPOLGNCJLMB(IKSolverFullBody NJJAAKBPFPF, Vector3 OKNEOPAPHGO)
	{
		Vector3 normal = NJJAAKBPFPF.HBHPEJABANN(chainIndex3, nodeIndex3).solverPosition - NJJAAKBPFPF.HBHPEJABANN(chainIndex1, nodeIndex1).solverPosition;
		Vector3.OrthoNormalize(ref normal, ref OKNEOPAPHGO);
		return OKNEOPAPHGO;
	}

	public void HNGHAGEKLGD(Vector3 BBJOKEPIFPG, Vector3 DHHCEHOOIHH, Vector3 NHLLDNKMFMG)
	{
		if (BBJOKEPIFPG == Vector3.zero)
		{
			Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
		}
		if (DHHCEHOOIHH == Vector3.zero)
		{
			Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
		}
		if (NHLLDNKMFMG == Vector3.zero)
		{
			Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
		}
		defaultLocalDirection = BBJOKEPIFPG.normalized;
		defaultChildDirection = NHLLDNKMFMG.normalized;
		limbOrientationsSet = true;
	}

	public Vector3 EEHINFFNBBM(IKSolverFullBody NJJAAKBPFPF)
	{
		if (!initiated)
		{
			return Vector3.zero;
		}
		float num = weight * NJJAAKBPFPF.IKPositionWeight;
		if (bendGoal != null)
		{
			Vector3 vector = bendGoal.position - NJJAAKBPFPF.HBHPEJABANN(chainIndex1, nodeIndex1).solverPosition;
			if (vector != Vector3.zero)
			{
				direction = vector;
			}
		}
		if (num >= 1f)
		{
			return direction.normalized;
		}
		Vector3 vector2 = NJJAAKBPFPF.HBHPEJABANN(chainIndex3, nodeIndex3).solverPosition - NJJAAKBPFPF.HBHPEJABANN(chainIndex1, nodeIndex1).solverPosition;
		Vector3 vector3 = Quaternion.FromToRotation(bone3.position - bone1.position, vector2) * (bone2.position - bone1.position);
		if (NJJAAKBPFPF.HBHPEJABANN(chainIndex3, nodeIndex3).effectorRotationWeight > 0f)
		{
			Vector3 b = -Vector3.Cross(vector2, NJJAAKBPFPF.HBHPEJABANN(chainIndex3, nodeIndex3).solverRotation * defaultChildDirection);
			vector3 = Vector3.Lerp(vector3, b, NJJAAKBPFPF.HBHPEJABANN(chainIndex3, nodeIndex3).effectorRotationWeight);
		}
		if (rotationOffset != Quaternion.identity)
		{
			vector3 = Quaternion.FromToRotation(rotationOffset * vector2, vector2) * rotationOffset * vector3;
		}
		if (num <= 0f)
		{
			return vector3;
		}
		return Vector3.Lerp(vector3, direction.normalized, num);
	}
}
