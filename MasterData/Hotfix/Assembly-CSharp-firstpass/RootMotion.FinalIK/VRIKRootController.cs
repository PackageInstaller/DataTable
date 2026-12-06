using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public class VRIKRootController : MonoBehaviour
{
	[CompilerGenerated]
	private Vector3 EBJAKDIPALJ__BackingField;

	private Transform GFHHABELPBI;

	private Transform CPHHOBIMPBC;

	private Transform CDABLHNGOHE;

	private VRIK PLCPKFDFEGJ;

	public Vector3 MILIADLCHGF
	{
		[CompilerGenerated]
		get
		{
			return EBJAKDIPALJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EBJAKDIPALJ__BackingField = value;
		}
	}

	public void HDKALPGDDFK(AFCKNNOMMCC.CalibrationData DMLAAAJAFLL)
	{
		if (PLCPKFDFEGJ == null)
		{
			Debug.LogError("No VRIK found on VRIKRootController's GameObject.", transform);
			return;
		}
		GFHHABELPBI = PLCPKFDFEGJ.solver.spine.pelvisTarget;
		CPHHOBIMPBC = PLCPKFDFEGJ.solver.leftLeg.target;
		CDABLHNGOHE = PLCPKFDFEGJ.solver.rightLeg.target;
		if (GFHHABELPBI != null)
		{
			MILIADLCHGF = DMLAAAJAFLL.pelvisTargetRight;
		}
	}

	public void HDKALPGDDFK()
	{
		if (PLCPKFDFEGJ == null)
		{
			Debug.LogError("No VRIK found on VRIKRootController's GameObject.", transform);
			return;
		}
		GFHHABELPBI = PLCPKFDFEGJ.solver.spine.pelvisTarget;
		CPHHOBIMPBC = PLCPKFDFEGJ.solver.leftLeg.target;
		CDABLHNGOHE = PLCPKFDFEGJ.solver.rightLeg.target;
		if (GFHHABELPBI != null)
		{
			MILIADLCHGF = Quaternion.Inverse(GFHHABELPBI.rotation) * PLCPKFDFEGJ.references.root.right;
		}
	}

	private void OnDestroy()
	{
		if (PLCPKFDFEGJ != null)
		{
			IKSolverVR solver = PLCPKFDFEGJ.solver;
			solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(PEIBPNBGMBM));
		}
	}

	private void Awake()
	{
		PLCPKFDFEGJ = GetComponent<VRIK>();
		IKSolverVR solver = PLCPKFDFEGJ.solver;
		solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(PEIBPNBGMBM));
		HDKALPGDDFK();
	}

	private void PEIBPNBGMBM()
	{
		if (enabled)
		{
			if (GFHHABELPBI != null)
			{
				PLCPKFDFEGJ.references.root.position = new Vector3(GFHHABELPBI.position.x, PLCPKFDFEGJ.references.root.position.y, GFHHABELPBI.position.z);
				Vector3 forward = Vector3.Cross(GFHHABELPBI.rotation * MILIADLCHGF, PLCPKFDFEGJ.references.root.up);
				forward.y = 0f;
				PLCPKFDFEGJ.references.root.rotation = Quaternion.LookRotation(forward);
				PLCPKFDFEGJ.references.pelvis.position = Vector3.Lerp(PLCPKFDFEGJ.references.pelvis.position, GFHHABELPBI.position, PLCPKFDFEGJ.solver.spine.pelvisPositionWeight);
				PLCPKFDFEGJ.references.pelvis.rotation = Quaternion.Slerp(PLCPKFDFEGJ.references.pelvis.rotation, GFHHABELPBI.rotation, PLCPKFDFEGJ.solver.spine.pelvisRotationWeight);
			}
			else if (CPHHOBIMPBC != null && CDABLHNGOHE != null)
			{
				PLCPKFDFEGJ.references.root.position = Vector3.Lerp(CPHHOBIMPBC.position, CDABLHNGOHE.position, 0.5f);
			}
		}
	}
}
