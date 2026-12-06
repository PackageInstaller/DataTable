using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Full Body Biped")]
[HelpURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
public class GrounderFBBIK : Grounder
{
	[Serializable]
	public class SpineEffector
	{
		[Tooltip("The type of the effector.")]
		public FullBodyBipedEffector effectorType;

		[Tooltip("The weight of horizontal bend offset towards the slope.")]
		public float horizontalWeight = 1f;

		[Tooltip("The vertical bend offset weight.")]
		public float verticalWeight;

		public SpineEffector()
		{
		}

		public SpineEffector(FullBodyBipedEffector HPPGPPIBCAA, float KFFGMHIEBEN, float LLNJLPCMBEE)
		{
			effectorType = HPPGPPIBCAA;
			horizontalWeight = KFFGMHIEBEN;
			verticalWeight = LLNJLPCMBEE;
		}
	}

	[Tooltip("Reference to the FBBIK componet.")]
	public FullBodyBipedIK ik;

	[Tooltip("The amount of spine bending towards upward slopes.")]
	public float spineBend = 2f;

	[Tooltip("The interpolation speed of spine bending.")]
	public float spineSpeed = 3f;

	public SpineEffector[] spine = new SpineEffector[0];

	private Transform[] LLOFEPDPCGP = new Transform[2];

	private Vector3 GFBPBPDENHO;

	private bool FJLLKAKELCF;

	protected override void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_f_b_b_i_k.html");
	}

	private void NEDLLCBEPKC(IKEffector EFOLGKFBGPC, Grounding.NILMCKJFJDD BFDBKEPPBJN)
	{
		EFOLGKFBGPC.positionOffset += (BFDBKEPPBJN.PICDOLGCDAO - EFOLGKFBGPC.bone.position) * weight;
		EFOLGKFBGPC.bone.rotation = Quaternion.Slerp(Quaternion.identity, BFDBKEPPBJN.CFAMCHLGEMI, weight) * EFOLGKFBGPC.bone.rotation;
	}

	private unsafe void LateUpdate()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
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

	private unsafe void FixedUpdate()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void DIJEBFFMCGA()
	{
		ik.solver.leftLegMapping.maintainRotationWeight = 1f;
		ik.solver.rightLegMapping.maintainRotationWeight = 1f;
		LLOFEPDPCGP = new Transform[2];
		LLOFEPDPCGP[0] = ik.solver.leftFootEffector.bone;
		LLOFEPDPCGP[1] = ik.solver.rightFootEffector.bone;
		IKSolverFullBodyBiped iKSolverFullBodyBiped = ik.solver;
		iKSolverFullBodyBiped.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolverFullBodyBiped.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
		solver.DIJEBFFMCGA(ik.references.root, LLOFEPDPCGP);
		JOHCLJKEGLP = true;
	}

	private void OnDestroy()
	{
		if (JOHCLJKEGLP && ik != null)
		{
			IKSolverFullBodyBiped iKSolverFullBodyBiped = ik.solver;
			iKSolverFullBodyBiped.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(iKSolverFullBodyBiped.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
		}
	}

	public override void NIEPBAHFJHB()
	{
		solver.GGMBBFPLMHH();
		GFBPBPDENHO = Vector3.zero;
	}

	protected override void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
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

	private void GIJGCDELHNH()
	{
		if (!FJLLKAKELCF)
		{
			return;
		}
		FJLLKAKELCF = false;
		if (!enabled || weight <= 0f)
		{
			return;
		}
		if (OnPreGrounder != null)
		{
			OnPreGrounder();
		}
		solver.Update();
		ik.references.pelvis.position += solver.pelvis.PMPPKDHLAPD * weight;
		NEDLLCBEPKC(ik.solver.leftFootEffector, solver.legs[0]);
		NEDLLCBEPKC(ik.solver.rightFootEffector, solver.legs[1]);
		if (spineBend != 0f)
		{
			spineSpeed = Mathf.Clamp(spineSpeed, 0f, spineSpeed);
			Vector3 vector = JLAAPDABMDI() * weight;
			GFBPBPDENHO = Vector3.Lerp(GFBPBPDENHO, vector * spineBend, Time.deltaTime * spineSpeed);
			Vector3 vector2 = ik.references.root.up * GFBPBPDENHO.magnitude;
			for (int i = 0; i < spine.Length; i++)
			{
				ik.solver.MFLOGMKLINF(spine[i].effectorType).positionOffset += GFBPBPDENHO * spine[i].horizontalWeight + vector2 * spine[i].verticalWeight;
			}
		}
		if (OnPostGrounder != null)
		{
			OnPostGrounder();
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (ik == null)
		{
			ik = GetComponent<FullBodyBipedIK>();
		}
		if (ik == null)
		{
			ik = GetComponentInParent<FullBodyBipedIK>();
		}
		if (ik == null)
		{
			ik = GetComponentInChildren<FullBodyBipedIK>();
		}
	}

	private void Update()
	{
		FJLLKAKELCF = true;
		weight = Mathf.Clamp(weight, 0f, 1f);
		if (!(weight <= 0f) && !JOHCLJKEGLP && AJKAEIPBGIM())
		{
			DIJEBFFMCGA();
		}
	}
}
