using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder VRIK")]
[HelpURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
public class GrounderVRIK : Grounder
{
	[Tooltip("Reference to the VRIK componet.")]
	public VRIK ik;

	private Transform[] LLOFEPDPCGP = new Transform[2];

	public override void NIEPBAHFJHB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/) >= -77906891)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void GIJGCDELHNH()
	{
		if (enabled && !(weight <= 0f))
		{
			if (OnPreGrounder != null)
			{
				OnPreGrounder();
			}
			solver.Update();
			ik.references.pelvis.position += solver.pelvis.PMPPKDHLAPD * weight;
			ik.solver.NGJIEFNDJEA(IKSolverVR.PositionOffset.LeftFoot, (solver.legs[0].PICDOLGCDAO - ik.references.leftFoot.position) * weight);
			ik.solver.NGJIEFNDJEA(IKSolverVR.PositionOffset.RightFoot, (solver.legs[1].PICDOLGCDAO - ik.references.rightFoot.position) * weight);
			if (OnPostGrounder != null)
			{
				OnPostGrounder();
			}
		}
	}

	protected override void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
	}

	private void OnDrawGizmosSelected()
	{
		if (ik == null)
		{
			ik = GetComponent<VRIK>();
		}
		if (ik == null)
		{
			ik = GetComponentInParent<VRIK>();
		}
		if (ik == null)
		{
			ik = GetComponentInChildren<VRIK>();
		}
	}

	private void DNBLJGGKKKP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		weight = Mathf.Clamp(weight, 0f, 1f);
		if (!(weight <= 0f) && !JOHCLJKEGLP && AJKAEIPBGIM())
		{
			DIJEBFFMCGA();
		}
	}

	private void OnDestroy()
	{
		if (JOHCLJKEGLP && ik != null)
		{
			IKSolverVR iKSolverVR = ik.solver;
			iKSolverVR.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(iKSolverVR.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
			IKSolverVR iKSolverVR2 = ik.solver;
			iKSolverVR2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(iKSolverVR2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MALAHDOGDKO));
		}
	}

	private void DIJEBFFMCGA()
	{
		LLOFEPDPCGP = new Transform[2];
		LLOFEPDPCGP[0] = ik.references.leftFoot;
		LLOFEPDPCGP[1] = ik.references.rightFoot;
		IKSolverVR iKSolverVR = ik.solver;
		iKSolverVR.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolverVR.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
		IKSolverVR iKSolverVR2 = ik.solver;
		iKSolverVR2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolverVR2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MALAHDOGDKO));
		solver.DIJEBFFMCGA(ik.references.root, LLOFEPDPCGP);
		JOHCLJKEGLP = true;
	}

	private void MALAHDOGDKO()
	{
		ik.references.leftFoot.rotation = Quaternion.Slerp(Quaternion.identity, solver.legs[0].CFAMCHLGEMI, weight) * ik.references.leftFoot.rotation;
		ik.references.rightFoot.rotation = Quaternion.Slerp(Quaternion.identity, solver.legs[1].CFAMCHLGEMI, weight) * ik.references.rightFoot.rotation;
	}

	protected override void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_v_r_i_k.html");
	}

	private bool AJKAEIPBGIM()
	{
		if (ik == null)
		{
			return false;
		}
		if (!ik.solver.initiated)
		{
			return false;
		}
		return true;
	}

	private void NEDLLCBEPKC(IKSolverVR.PositionOffset FKGGEELLLPL, Transform AJLOLMHNIPN, Grounding.NILMCKJFJDD BFDBKEPPBJN)
	{
		ik.solver.NGJIEFNDJEA(FKGGEELLLPL, (BFDBKEPPBJN.PICDOLGCDAO - AJLOLMHNIPN.position) * weight);
	}
}
