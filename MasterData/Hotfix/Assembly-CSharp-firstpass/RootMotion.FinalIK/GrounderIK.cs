using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[HelpURL("http://www.root-motion.com/finalikdox/html/page9.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder IK")]
public class GrounderIK : Grounder
{
	public IK[] legs;

	[Tooltip("The pelvis transform. Common ancestor of all the legs.")]
	public Transform pelvis;

	[Tooltip("The root Transform of the character, with the rigidbody and the collider.")]
	public Transform characterRoot;

	[Range(0f, 1f)]
	[Tooltip("The weight of rotating the character root to the ground normal (range: 0 - 1).")]
	public float rootRotationWeight;

	[Tooltip("The speed of rotating the character root to the ground normal (range: 0 - inf).")]
	public float rootRotationSpeed = 5f;

	[Tooltip("The maximum angle of root rotation (range: 0 - 90).")]
	public float maxRootRotationAngle = 45f;

	private Transform[] LLOFEPDPCGP = new Transform[0];

	private Quaternion[] NPNGKNBDDFC = new Quaternion[0];

	private Vector3 NNEGDOLIFLB;

	private Vector3 GFLKGFNBDHE;

	private int LKAFNPDEIEM;

	private bool KLKFMILCIND;

	private float KOAMJLKEAPE;

	private Rigidbody GMFEOKGDHHO;

	private void OnDrawGizmos()
	{
		if (!enabled || solver == null || !solver.isLegBox || legs == null)
		{
			return;
		}
		for (int i = 0; i < legs.Length; i++)
		{
			if (legs[i] is LegIK legIK)
			{
				Gizmos.color = Color.yellow;
				Gizmos.matrix = Matrix4x4.TRS(legIK.solver.toe.transform.TransformPoint(solver.JNFHLFEBAHG(i)), legIK.solver.toe.transform.rotation, Vector3.one);
				Gizmos.DrawWireCube(Vector3.zero, solver.JHPNAMCAJOM(i));
			}
		}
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
		if (!KLKFMILCIND)
		{
			if (OnPreGrounder != null)
			{
				OnPreGrounder();
			}
			if (pelvis.localPosition != GFLKGFNBDHE)
			{
				NNEGDOLIFLB = pelvis.localPosition;
			}
			else
			{
				pelvis.localPosition = NNEGDOLIFLB;
			}
			solver.Update();
			for (int i = 0; i < legs.Length; i++)
			{
				NEDLLCBEPKC(i);
			}
			pelvis.position += solver.pelvis.PMPPKDHLAPD * weight;
			KLKFMILCIND = true;
			LKAFNPDEIEM = 0;
			if (OnPostGrounder != null)
			{
				OnPostGrounder();
			}
		}
	}

	private void OnDisable()
	{
		if (!JOHCLJKEGLP)
		{
			return;
		}
		for (int i = 0; i < legs.Length; i++)
		{
			if (legs[i] != null)
			{
				legs[i].DHGJKKAFHDN().IKPositionWeight = 0f;
			}
		}
	}

	private void DIJEBFFMCGA()
	{
		LLOFEPDPCGP = new Transform[legs.Length];
		NPNGKNBDDFC = new Quaternion[legs.Length];
		for (int i = 0; i < LLOFEPDPCGP.Length; i++)
		{
			NPNGKNBDDFC[i] = Quaternion.identity;
		}
		for (int j = 0; j < legs.Length; j++)
		{
			IKSolver.Point[] array = legs[j].DHGJKKAFHDN().EGIGNBIDGBN();
			LLOFEPDPCGP[j] = array[array.Length - 1].transform;
			IKSolver iKSolver = legs[j].DHGJKKAFHDN();
			iKSolver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
			IKSolver iKSolver2 = legs[j].DHGJKKAFHDN();
			iKSolver2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolver2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MALAHDOGDKO));
		}
		NNEGDOLIFLB = pelvis.localPosition;
		solver.DIJEBFFMCGA(transform, LLOFEPDPCGP);
		for (int k = 0; k < legs.Length; k++)
		{
			if (legs[k] is LegIK)
			{
				solver.legs[k].IIMOLGOHLBB = true;
			}
		}
		GMFEOKGDHHO = characterRoot.GetComponent<Rigidbody>();
		JOHCLJKEGLP = true;
	}

	private void Update()
	{
		weight = Mathf.Clamp(weight, 0f, 1f);
		if (weight <= 0f)
		{
			return;
		}
		KLKFMILCIND = false;
		if (JOHCLJKEGLP)
		{
			rootRotationWeight = Mathf.Clamp(rootRotationWeight, 0f, 1f);
			rootRotationSpeed = Mathf.Clamp(rootRotationSpeed, 0f, rootRotationSpeed);
			if (characterRoot != null && rootRotationSpeed > 0f && rootRotationWeight > 0f && solver.isGrounded)
			{
				Vector3 vector = solver.BNFMOCDNEHC();
				if (rootRotationWeight < 1f)
				{
					vector = Vector3.Slerp(Vector3.up, vector, rootRotationWeight);
				}
				Quaternion b = Quaternion.RotateTowards(Quaternion.FromToRotation(transform.up, Vector3.up) * characterRoot.rotation, Quaternion.FromToRotation(transform.up, vector) * characterRoot.rotation, maxRootRotationAngle);
				if (GMFEOKGDHHO == null)
				{
					characterRoot.rotation = Quaternion.Lerp(characterRoot.rotation, b, Time.deltaTime * rootRotationSpeed);
				}
				else
				{
					GMFEOKGDHHO.MoveRotation(Quaternion.Lerp(characterRoot.rotation, b, Time.deltaTime * rootRotationSpeed));
				}
			}
		}
		else if (AJKAEIPBGIM())
		{
			DIJEBFFMCGA();
		}
	}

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

	private bool AJKAEIPBGIM()
	{
		if (pelvis == null)
		{
			return false;
		}
		if (legs.Length == 0)
		{
			return false;
		}
		IK[] array = legs;
		foreach (IK iK in array)
		{
			if (iK == null)
			{
				return false;
			}
			if (iK is FullBodyBipedIK)
			{
				HAJCHPBDPMN("GrounderIK does not support FullBodyBipedIK, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead. If you want to use FullBodyBipedIK, use the GrounderFBBIK component.");
				return false;
			}
			if (iK is FABRIKRoot)
			{
				HAJCHPBDPMN("GrounderIK does not support FABRIKRoot, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead.");
				return false;
			}
			if (iK is AimIK)
			{
				HAJCHPBDPMN("GrounderIK does not support AimIK, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead.");
				return false;
			}
		}
		return true;
	}

	private void MALAHDOGDKO()
	{
		if (weight <= 0f || !enabled)
		{
			return;
		}
		LKAFNPDEIEM++;
		if (LKAFNPDEIEM >= LLOFEPDPCGP.Length)
		{
			KLKFMILCIND = false;
			for (int i = 0; i < LLOFEPDPCGP.Length; i++)
			{
				LLOFEPDPCGP[i].rotation = Quaternion.Slerp(Quaternion.identity, solver.legs[i].CFAMCHLGEMI, weight) * NPNGKNBDDFC[i];
			}
			GFLKGFNBDHE = pelvis.localPosition;
		}
	}

	private void OnDestroy()
	{
		if (!JOHCLJKEGLP)
		{
			return;
		}
		IK[] array = legs;
		foreach (IK iK in array)
		{
			if (iK != null)
			{
				IKSolver iKSolver = iK.DHGJKKAFHDN();
				iKSolver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(iKSolver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
				IKSolver iKSolver2 = iK.DHGJKKAFHDN();
				iKSolver2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(iKSolver2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MALAHDOGDKO));
			}
		}
	}

	private void NEDLLCBEPKC(int JFDBEBMJNEE)
	{
		NPNGKNBDDFC[JFDBEBMJNEE] = LLOFEPDPCGP[JFDBEBMJNEE].rotation;
		if (legs[JFDBEBMJNEE] is LegIK)
		{
			(legs[JFDBEBMJNEE].DHGJKKAFHDN() as IKSolverLeg).IKRotation = Quaternion.Slerp(Quaternion.identity, solver.legs[JFDBEBMJNEE].CFAMCHLGEMI, weight) * NPNGKNBDDFC[JFDBEBMJNEE];
			(legs[JFDBEBMJNEE].DHGJKKAFHDN() as IKSolverLeg).IKRotationWeight = 1f;
		}
		legs[JFDBEBMJNEE].DHGJKKAFHDN().IKPosition = solver.legs[JFDBEBMJNEE].PICDOLGCDAO;
		legs[JFDBEBMJNEE].DHGJKKAFHDN().IKPositionWeight = weight;
	}

	protected override void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_i_k.html");
	}

	protected override void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
	}
}
