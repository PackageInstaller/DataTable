using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[HelpURL("http://www.root-motion.com/finalikdox/html/page9.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Quadruped")]
public class GrounderQuadruped : Grounder
{
	public struct PCCADELJFCC(IKSolver NJJAAKBPFPF, Transform PPJGFEAOAKE)
	{
		public IKSolver NJJAAKBPFPF = NJJAAKBPFPF;

		public Transform PPJGFEAOAKE = PPJGFEAOAKE;

		public Quaternion LLKOLAIIBDB = PPJGFEAOAKE.rotation;

		public Grounding.NILMCKJFJDD BFDBKEPPBJN = null;
	}

	[Tooltip("The Grounding solver for the forelegs.")]
	public Grounding forelegSolver = new Grounding();

	[Range(0f, 1f)]
	[Tooltip("The weight of rotating the character root to the ground angle (range: 0 - 1).")]
	public float rootRotationWeight = 0.5f;

	[Tooltip("The maximum angle of rotating the quadruped downwards (going downhill, range: -90 - 0).")]
	[Range(-90f, 0f)]
	public float minRootRotation = -25f;

	[Tooltip("The maximum angle of rotating the quadruped upwards (going uphill, range: 0 - 90).")]
	[Range(0f, 90f)]
	public float maxRootRotation = 45f;

	[Tooltip("The speed of interpolating the character root rotation (range: 0 - inf).")]
	public float rootRotationSpeed = 5f;

	[Tooltip("The maximum IK offset for the legs (range: 0 - inf).")]
	public float maxLegOffset = 0.5f;

	[Tooltip("The maximum IK offset for the forelegs (range: 0 - inf).")]
	public float maxForeLegOffset = 0.5f;

	[Range(0f, 1f)]
	[Tooltip("The weight of maintaining the head's rotation as it was before solving the Grounding (range: 0 - 1).")]
	public float maintainHeadRotationWeight = 0.5f;

	[Tooltip("The root Transform of the character, with the rigidbody and the collider.")]
	public Transform characterRoot;

	[Tooltip("The pelvis transform. Common ancestor of both legs and the spine.")]
	public Transform pelvis;

	[Tooltip("The last bone in the spine that is the common parent for both forelegs.")]
	public Transform lastSpineBone;

	[Tooltip("The head (optional, if you intend to maintain it's rotation).")]
	public Transform head;

	public IK[] legs;

	public IK[] forelegs;

	[HideInInspector]
	public Vector3 gravity = Vector3.down;

	private PCCADELJFCC[] LLOFEPDPCGP = new PCCADELJFCC[0];

	private Vector3 NNEGDOLIFLB;

	private Quaternion OEEMOEBJFFF;

	private Quaternion FOMDAPKOFKB;

	private Vector3 GFLKGFNBDHE;

	private Quaternion MILBHAACGNM;

	private Quaternion DHJAEMBJHOA;

	private int LKAFNPDEIEM;

	private bool KLKFMILCIND;

	private float DHGMFPJDFNG;

	private Transform OCJIDGHFNIJ;

	private Quaternion HONLMPMACGL;

	private float KOAMJLKEAPE;

	private Rigidbody GMFEOKGDHHO;

	private void MALAHDOGDKO()
	{
		if (weight <= 0f || !enabled)
		{
			return;
		}
		LKAFNPDEIEM++;
		if (LKAFNPDEIEM >= LLOFEPDPCGP.Length)
		{
			for (int i = 0; i < LLOFEPDPCGP.Length; i++)
			{
				LLOFEPDPCGP[i].PPJGFEAOAKE.rotation = Quaternion.Slerp(Quaternion.identity, LLOFEPDPCGP[i].BFDBKEPPBJN.CFAMCHLGEMI, weight) * LLOFEPDPCGP[i].LLKOLAIIBDB;
			}
			if (head != null)
			{
				head.rotation = Quaternion.Lerp(head.rotation, HONLMPMACGL, maintainHeadRotationWeight * weight);
			}
			GFLKGFNBDHE = pelvis.localPosition;
			MILBHAACGNM = pelvis.localRotation;
			if (head != null)
			{
				DHJAEMBJHOA = head.localRotation;
			}
		}
	}

	public override void NIEPBAHFJHB()
	{
		solver.GGMBBFPLMHH();
		forelegSolver.GGMBBFPLMHH();
	}

	private void Update()
	{
		weight = Mathf.Clamp(weight, 0f, 1f);
		if (!(weight <= 0f))
		{
			KLKFMILCIND = false;
			if (!JOHCLJKEGLP && AJKAEIPBGIM())
			{
				DIJEBFFMCGA();
			}
		}
	}

	private void NNBMMBFCMGJ(IK[] IKLDAPBLJOD)
	{
		foreach (IK iK in IKLDAPBLJOD)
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
		if (KLKFMILCIND)
		{
			return;
		}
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
		if (pelvis.localRotation != MILBHAACGNM)
		{
			OEEMOEBJFFF = pelvis.localRotation;
		}
		else
		{
			pelvis.localRotation = OEEMOEBJFFF;
		}
		if (head != null)
		{
			if (head.localRotation != DHJAEMBJHOA)
			{
				FOMDAPKOFKB = head.localRotation;
			}
			else
			{
				head.localRotation = FOMDAPKOFKB;
			}
		}
		for (int i = 0; i < LLOFEPDPCGP.Length; i++)
		{
			LLOFEPDPCGP[i].LLKOLAIIBDB = LLOFEPDPCGP[i].PPJGFEAOAKE.rotation;
		}
		if (head != null)
		{
			HONLMPMACGL = head.rotation;
		}
		IKGIDKJJGJI();
		solver.Update();
		forelegSolver.Update();
		pelvis.position += solver.pelvis.PMPPKDHLAPD * weight;
		Vector3 fromDirection = lastSpineBone.position - pelvis.position;
		Vector3 toDirection = lastSpineBone.position + forelegSolver.root.up * Mathf.Clamp(forelegSolver.pelvis.LKGENLHAFCK, float.NegativeInfinity, 0f) - solver.root.up * solver.pelvis.LKGENLHAFCK - pelvis.position;
		Quaternion b = Quaternion.FromToRotation(fromDirection, toDirection);
		pelvis.rotation = Quaternion.Slerp(Quaternion.identity, b, weight) * pelvis.rotation;
		for (int j = 0; j < LLOFEPDPCGP.Length; j++)
		{
			NNHPEIBCLJK(LLOFEPDPCGP[j], (j < 2) ? maxLegOffset : maxForeLegOffset);
		}
		KLKFMILCIND = true;
		LKAFNPDEIEM = 0;
		if (OnPostGrounder != null)
		{
			OnPostGrounder();
		}
	}

	private void IKGIDKJJGJI()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < forelegSolver.legs.Length; i++)
		{
			zero += forelegSolver.legs[i].PPJGFEAOAKE.position;
		}
		zero /= (float)forelegs.Length;
		Vector3 vector = zero - transform.position;
		Vector3 normal = transform.up;
		Vector3 tangent = vector;
		Vector3.OrthoNormalize(ref normal, ref tangent);
		OCJIDGHFNIJ.position = transform.position + tangent.normalized * vector.magnitude;
	}

	private void NNHPEIBCLJK(PCCADELJFCC EPHLMOAEEOJ, float OILBAJHAFLM)
	{
		Vector3 vector = EPHLMOAEEOJ.BFDBKEPPBJN.PICDOLGCDAO - EPHLMOAEEOJ.PPJGFEAOAKE.position;
		EPHLMOAEEOJ.NJJAAKBPFPF.IKPosition = EPHLMOAEEOJ.PPJGFEAOAKE.position + Vector3.ClampMagnitude(vector, OILBAJHAFLM);
		EPHLMOAEEOJ.NJJAAKBPFPF.IKPositionWeight = weight;
	}

	private void OnDisable()
	{
		if (!JOHCLJKEGLP)
		{
			return;
		}
		for (int i = 0; i < LLOFEPDPCGP.Length; i++)
		{
			if (LLOFEPDPCGP[i].NJJAAKBPFPF != null)
			{
				LLOFEPDPCGP[i].NJJAAKBPFPF.IKPositionWeight = 0f;
			}
		}
	}

	private void LateUpdate()
	{
		if (!(weight <= 0f))
		{
			rootRotationWeight = Mathf.Clamp(rootRotationWeight, 0f, 1f);
			minRootRotation = Mathf.Clamp(minRootRotation, -90f, maxRootRotation);
			maxRootRotation = Mathf.Clamp(maxRootRotation, minRootRotation, 90f);
			rootRotationSpeed = Mathf.Clamp(rootRotationSpeed, 0f, rootRotationSpeed);
			maxLegOffset = Mathf.Clamp(maxLegOffset, 0f, maxLegOffset);
			maxForeLegOffset = Mathf.Clamp(maxForeLegOffset, 0f, maxForeLegOffset);
			maintainHeadRotationWeight = Mathf.Clamp(maintainHeadRotationWeight, 0f, 1f);
			GAPHFAKLOKK();
		}
	}

	private void OnDestroy()
	{
		if (JOHCLJKEGLP)
		{
			NNBMMBFCMGJ(legs);
			NNBMMBFCMGJ(forelegs);
		}
	}

	private void DIJEBFFMCGA()
	{
		LLOFEPDPCGP = new PCCADELJFCC[legs.Length + forelegs.Length];
		Transform[] array = GFBOOIPHGDD(legs, ref LLOFEPDPCGP, 0);
		Transform[] array2 = GFBOOIPHGDD(forelegs, ref LLOFEPDPCGP, legs.Length);
		NNEGDOLIFLB = pelvis.localPosition;
		OEEMOEBJFFF = pelvis.localRotation;
		if (head != null)
		{
			FOMDAPKOFKB = head.localRotation;
		}
		OCJIDGHFNIJ = new GameObject().transform;
		OCJIDGHFNIJ.parent = transform;
		OCJIDGHFNIJ.name = "Forefeet Root";
		solver.DIJEBFFMCGA(transform, array);
		forelegSolver.DIJEBFFMCGA(OCJIDGHFNIJ, array2);
		for (int i = 0; i < array.Length; i++)
		{
			LLOFEPDPCGP[i].BFDBKEPPBJN = solver.legs[i];
		}
		for (int j = 0; j < array2.Length; j++)
		{
			LLOFEPDPCGP[j + legs.Length].BFDBKEPPBJN = forelegSolver.legs[j];
		}
		GMFEOKGDHHO = characterRoot.GetComponent<Rigidbody>();
		JOHCLJKEGLP = true;
	}

	protected override void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
	}

	private Transform[] GFBOOIPHGDD(IK[] IKLDAPBLJOD, ref PCCADELJFCC[] PPOHPBNCOJC, int ECONBPMHHLK)
	{
		Transform[] array = new Transform[IKLDAPBLJOD.Length];
		for (int i = 0; i < IKLDAPBLJOD.Length; i++)
		{
			IKSolver.Point[] array2 = IKLDAPBLJOD[i].DHGJKKAFHDN().EGIGNBIDGBN();
			PPOHPBNCOJC[i + ECONBPMHHLK] = new PCCADELJFCC(IKLDAPBLJOD[i].DHGJKKAFHDN(), array2[array2.Length - 1].transform);
			array[i] = PPOHPBNCOJC[i + ECONBPMHHLK].PPJGFEAOAKE;
			IKSolver nJJAAKBPFPF = PPOHPBNCOJC[i + ECONBPMHHLK].NJJAAKBPFPF;
			nJJAAKBPFPF.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(nJJAAKBPFPF.OnPreUpdate, new IKSolver.BAOKIKPBPCC(GIJGCDELHNH));
			IKSolver nJJAAKBPFPF2 = PPOHPBNCOJC[i + ECONBPMHHLK].NJJAAKBPFPF;
			nJJAAKBPFPF2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(nJJAAKBPFPF2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MALAHDOGDKO));
		}
		return array;
	}

	protected override void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_quadruped.html");
	}

	private bool AJKAEIPBGIM()
	{
		if (pelvis == null)
		{
			return false;
		}
		if (lastSpineBone == null)
		{
			return false;
		}
		if (legs.Length == 0)
		{
			return false;
		}
		if (forelegs.Length == 0)
		{
			return false;
		}
		if (characterRoot == null)
		{
			return false;
		}
		if (!NFEALCNLBFP(legs))
		{
			return false;
		}
		if (!NFEALCNLBFP(forelegs))
		{
			return false;
		}
		return true;
	}

	private bool NFEALCNLBFP(IK[] IKLDAPBLJOD)
	{
		foreach (IK iK in IKLDAPBLJOD)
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

	private void GAPHFAKLOKK()
	{
		if (!(rootRotationWeight <= 0f) && !(rootRotationSpeed <= 0f))
		{
			solver.rotateSolver = true;
			forelegSolver.rotateSolver = true;
			Vector3 tangent = characterRoot.forward;
			Vector3 normal = -gravity;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			Quaternion quaternion = Quaternion.LookRotation(tangent, -gravity);
			Vector3 vector = forelegSolver.rootHit.point - solver.rootHit.point;
			Vector3 vector2 = Quaternion.Inverse(quaternion) * vector;
			float num = Mathf.Atan2(vector2.y, vector2.z) * 57.29578f;
			num = Mathf.Clamp(num * rootRotationWeight, minRootRotation, maxRootRotation);
			DHGMFPJDFNG = Mathf.Lerp(DHGMFPJDFNG, num, Time.deltaTime * rootRotationSpeed);
			if (GMFEOKGDHHO == null)
			{
				characterRoot.rotation = Quaternion.Slerp(characterRoot.rotation, Quaternion.AngleAxis(0f - DHGMFPJDFNG, characterRoot.right) * quaternion, weight);
			}
			else
			{
				GMFEOKGDHHO.MoveRotation(Quaternion.Slerp(characterRoot.rotation, Quaternion.AngleAxis(0f - DHGMFPJDFNG, characterRoot.right) * quaternion, weight));
			}
		}
	}
}
