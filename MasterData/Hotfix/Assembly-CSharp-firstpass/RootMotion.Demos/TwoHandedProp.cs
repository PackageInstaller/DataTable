using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class TwoHandedProp : MonoBehaviour
{
	[Tooltip("The left hand target parented to the right hand.")]
	public Transform leftHandTarget;

	private FullBodyBipedIK PLCPKFDFEGJ;

	private Vector3 MNELBJGPKMA;

	private Quaternion CHEKCAKHJFF;

	private void LateUpdate()
	{
		MNELBJGPKMA = PLCPKFDFEGJ.references.rightHand.InverseTransformPoint(leftHandTarget.position);
		CHEKCAKHJFF = Quaternion.Inverse(PLCPKFDFEGJ.references.rightHand.rotation) * leftHandTarget.rotation;
		PLCPKFDFEGJ.solver.leftHandEffector.position = PLCPKFDFEGJ.solver.rightHandEffector.target.position + PLCPKFDFEGJ.solver.rightHandEffector.target.rotation * MNELBJGPKMA;
		PLCPKFDFEGJ.solver.leftHandEffector.rotation = PLCPKFDFEGJ.solver.rightHandEffector.target.rotation * CHEKCAKHJFF;
	}

	private void OnDestroy()
	{
		if (PLCPKFDFEGJ != null)
		{
			IKSolverFullBodyBiped solver = PLCPKFDFEGJ.solver;
			solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(JMMNGNPICBF));
		}
	}

	private void JMMNGNPICBF()
	{
		PLCPKFDFEGJ.solver.leftHandEffector.bone.rotation = PLCPKFDFEGJ.solver.leftHandEffector.rotation;
		PLCPKFDFEGJ.solver.rightHandEffector.bone.rotation = PLCPKFDFEGJ.solver.rightHandEffector.rotation;
	}

	private void Start()
	{
		PLCPKFDFEGJ = GetComponent<FullBodyBipedIK>();
		IKSolverFullBodyBiped solver = PLCPKFDFEGJ.solver;
		solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(JMMNGNPICBF));
		PLCPKFDFEGJ.solver.leftHandEffector.positionWeight = 1f;
		PLCPKFDFEGJ.solver.rightHandEffector.positionWeight = 1f;
		if (PLCPKFDFEGJ.solver.rightHandEffector.target == null)
		{
			Debug.LogError("Right Hand Effector needs a Target in this demo.");
		}
	}
}
