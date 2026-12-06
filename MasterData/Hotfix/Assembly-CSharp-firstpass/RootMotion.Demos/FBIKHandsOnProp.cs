using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class FBIKHandsOnProp : MonoBehaviour
{
	public FullBodyBipedIK ik;

	public bool leftHanded;

	private void PAAGMGMOHMH()
	{
		if (leftHanded)
		{
			FDODCPBAJON(ik.solver.leftHandEffector, ik.solver.rightHandEffector);
		}
		else
		{
			FDODCPBAJON(ik.solver.rightHandEffector, ik.solver.leftHandEffector);
		}
	}

	private void FDODCPBAJON(IKEffector LAEDBOPJMGI, IKEffector CIFHIGAPFPA)
	{
		Vector3 vector = CIFHIGAPFPA.bone.position - LAEDBOPJMGI.bone.position;
		Vector3 vector2 = Quaternion.Inverse(LAEDBOPJMGI.bone.rotation) * vector;
		Vector3 vector3 = LAEDBOPJMGI.bone.position + vector * 0.5f;
		Quaternion quaternion = Quaternion.Inverse(LAEDBOPJMGI.bone.rotation) * CIFHIGAPFPA.bone.rotation;
		Vector3 toDirection = CIFHIGAPFPA.bone.position + CIFHIGAPFPA.positionOffset - (LAEDBOPJMGI.bone.position + LAEDBOPJMGI.positionOffset);
		Vector3 vector4 = LAEDBOPJMGI.bone.position + LAEDBOPJMGI.positionOffset + vector * 0.5f;
		LAEDBOPJMGI.position = LAEDBOPJMGI.bone.position + LAEDBOPJMGI.positionOffset + (vector4 - vector3);
		LAEDBOPJMGI.positionWeight = 1f;
		Quaternion quaternion2 = Quaternion.FromToRotation(vector, toDirection);
		LAEDBOPJMGI.bone.rotation = quaternion2 * LAEDBOPJMGI.bone.rotation;
		CIFHIGAPFPA.position = LAEDBOPJMGI.position + LAEDBOPJMGI.bone.rotation * vector2;
		CIFHIGAPFPA.positionWeight = 1f;
		CIFHIGAPFPA.bone.rotation = LAEDBOPJMGI.bone.rotation * quaternion;
		ik.solver.leftArmMapping.maintainRotationWeight = 1f;
		ik.solver.rightArmMapping.maintainRotationWeight = 1f;
	}

	private void OnDestroy()
	{
		if (ik != null)
		{
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPreRead = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPreRead, new IKSolver.BAOKIKPBPCC(PAAGMGMOHMH));
		}
	}

	private void Awake()
	{
		IKSolverFullBodyBiped solver = ik.solver;
		solver.OnPreRead = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPreRead, new IKSolver.BAOKIKPBPCC(PAAGMGMOHMH));
	}
}
