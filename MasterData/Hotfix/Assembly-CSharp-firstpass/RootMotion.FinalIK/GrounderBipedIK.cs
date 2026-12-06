using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Biped")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page9.html")]
public class GrounderBipedIK : Grounder
{
	[Tooltip("The BipedIK componet.")]
	public BipedIK ik;

	[Tooltip("The amount of spine bending towards upward slopes.")]
	public float spineBend = 7f;

	[Tooltip("The interpolation speed of spine bending.")]
	public float spineSpeed = 3f;

	private Transform[] LLOFEPDPCGP = new Transform[2];

	private Quaternion[] NPNGKNBDDFC = new Quaternion[2];

	private Vector3 NNEGDOLIFLB;

	private Vector3 GFLKGFNBDHE;

	private Vector3 GFBPBPDENHO;

	private float KOAMJLKEAPE;

	private void OnDisable()
	{
		if (JOHCLJKEGLP)
		{
			ik.solvers.leftFoot.IKPositionWeight = 0f;
			ik.solvers.rightFoot.IKPositionWeight = 0f;
		}
	}

	protected override void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_biped_i_k.html");
	}

	private void NEDLLCBEPKC(IKSolverLimb LHIGPKBPGOM, int JFDBEBMJNEE)
	{
		NPNGKNBDDFC[JFDBEBMJNEE] = LLOFEPDPCGP[JFDBEBMJNEE].rotation;
		LHIGPKBPGOM.IKPosition = solver.legs[JFDBEBMJNEE].PICDOLGCDAO;
		LHIGPKBPGOM.IKPositionWeight = weight;
	}

	private bool AJKAEIPBGIM()
	{
		if (ik == null)
		{
			return false;
		}
		if (!ik.solvers.leftFoot.initiated)
		{
			return false;
		}
		if (!ik.solvers.rightFoot.initiated)
		{
			return false;
		}
		return true;
	}

	protected override void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
	}

	private void GIJGCDELHNH()
	{
		if (!enabled)
		{
			return;
		}
		if (weight <= 0f)
		{
			if (KOAMJLKEAPE <= 0f)
			{
				return;
			}
			OnDisable();
		}
		KOAMJLKEAPE = weight;
		if (OnPreGrounder != null)
		{
			OnPreGrounder();
		}
		if (ik.references.pelvis.localPosition != GFLKGFNBDHE)
		{
			NNEGDOLIFLB = ik.references.pelvis.localPosition;
		}
		else
		{
			ik.references.pelvis.localPosition = NNEGDOLIFLB;
		}
		solver.Update();
		ik.references.pelvis.position += solver.pelvis.PMPPKDHLAPD * weight;
		NEDLLCBEPKC(ik.solvers.leftFoot, 0);
		NEDLLCBEPKC(ik.solvers.rightFoot, 1);
		if (spineBend != 0f && ik.references.spine.Length != 0)
		{
			spineSpeed = Mathf.Clamp(spineSpeed, 0f, spineSpeed);
			Vector3 vector = JLAAPDABMDI() * weight;
			GFBPBPDENHO = Vector3.Lerp(GFBPBPDENHO, vector * spineBend, Time.deltaTime * spineSpeed);
			Quaternion rotation = ik.references.leftUpperArm.rotation;
			Quaternion rotation2 = ik.references.rightUpperArm.rotation;
			Vector3 up = solver.up;
			Quaternion quaternion = Quaternion.FromToRotation(up, up + GFBPBPDENHO);
			ik.references.spine[0].rotation = quaternion * ik.references.spine[0].rotation;
			ik.references.leftUpperArm.rotation = rotation;
			ik.references.rightUpperArm.rotation = rotation2;
			ik.solvers.lookAt.EFNKABBDJLN();
		}
		if (OnPostGrounder != null)
		{
			OnPostGrounder();
		}
	}

	public override void NIEPBAHFJHB()
	{
		solver.GGMBBFPLMHH();
		GFBPBPDENHO = Vector3.zero;
	}

	private void Update()
	{
		weight = Mathf.Clamp(weight, 0f, 1f);
		if (!(weight <= 0f) && !JOHCLJKEGLP && AJKAEIPBGIM())
		{
			DIJEBFFMCGA();
		}
	}

	private void DIJEBFFMCGA()
	{
		LLOFEPDPCGP = new Transform[2];
		NPNGKNBDDFC = new Quaternion[2];
		LLOFEPDPCGP[0] = ik.references.leftFoot;
		LLOFEPDPCGP[1] = ik.references.rightFoot;
		NPNGKNBDDFC[0] = Quaternion.identity;
		NPNGKNBDDFC[1] = Quaternion.identity;
		IKSolverFABRIK spine = ik.solvers.spine;
		spine.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(spine.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
		IKSolverLimb rightFoot = ik.solvers.rightFoot;
		rightFoot.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(rightFoot.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MALAHDOGDKO));
		NNEGDOLIFLB = ik.references.pelvis.localPosition;
		solver.DIJEBFFMCGA(ik.references.root, LLOFEPDPCGP);
		JOHCLJKEGLP = true;
	}

	private void MALAHDOGDKO()
	{
		if (!(weight <= 0f) && enabled)
		{
			for (int i = 0; i < LLOFEPDPCGP.Length; i++)
			{
				LLOFEPDPCGP[i].rotation = Quaternion.Slerp(Quaternion.identity, solver.legs[i].CFAMCHLGEMI, weight) * NPNGKNBDDFC[i];
			}
			GFLKGFNBDHE = ik.references.pelvis.localPosition;
		}
	}

	private void OnDestroy()
	{
		if (JOHCLJKEGLP && ik != null)
		{
			IKSolverFABRIK spine = ik.solvers.spine;
			spine.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(spine.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
			IKSolverLimb rightFoot = ik.solvers.rightFoot;
			rightFoot.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(rightFoot.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MALAHDOGDKO));
		}
	}
}
