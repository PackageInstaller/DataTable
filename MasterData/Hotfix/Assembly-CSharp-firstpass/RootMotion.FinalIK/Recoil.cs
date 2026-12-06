using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class Recoil : OffsetModifier
{
	[Serializable]
	public class RecoilOffset
	{
		[Serializable]
		public class EffectorLink
		{
			[Tooltip("Type of the FBBIK effector to use")]
			public FullBodyBipedEffector effector;

			[Tooltip("Weight of using this effector")]
			public float weight;

			public EffectorLink()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[Tooltip("Offset vector for the associated effector when doing recoil.")]
		public Vector3 offset;

		[Tooltip("When firing before the last recoil has faded, how much of the current recoil offset will be maintained?")]
		[Range(0f, 1f)]
		public float additivity = 1f;

		[Tooltip("Max additive recoil for automatic fire.")]
		public float maxAdditiveOffsetMag = 0.2f;

		[Tooltip("Linking this recoil offset to FBBIK effectors.")]
		public EffectorLink[] effectorLinks;

		private Vector3 additiveOffset;

		private Vector3 lastOffset;

		public void Start()
		{
			if (!(additivity <= 0f))
			{
				additiveOffset = Vector3.ClampMagnitude(lastOffset * additivity, maxAdditiveOffsetMag);
			}
		}

		public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, Quaternion LLKOLAIIBDB, float FLIHMLHPCFB, float JKGKBGCPPDN, float MKNGBNHOFAO)
		{
			additiveOffset = Vector3.Lerp(Vector3.zero, additiveOffset, MKNGBNHOFAO / JKGKBGCPPDN);
			lastOffset = LLKOLAIIBDB * (offset * FLIHMLHPCFB) + LLKOLAIIBDB * additiveOffset;
			EffectorLink[] array = effectorLinks;
			foreach (EffectorLink effectorLink in array)
			{
				NJJAAKBPFPF.MFLOGMKLINF(effectorLink.effector).positionOffset += lastOffset * effectorLink.weight;
			}
		}
	}

	[Serializable]
	public enum Handedness
	{
		Right,
		Left
	}

	[Tooltip("Reference to the AimIK component. Optional, only used to getting the aiming direction.")]
	public AimIK aimIK;

	[Tooltip("Set this true if you are using IKExecutionOrder.cs or a custom script to force AimIK solve after FBBIK.")]
	public bool aimIKSolvedLast;

	[Tooltip("Which hand is holding the weapon?")]
	public Handedness handedness;

	[Tooltip("Check for 2-handed weapons.")]
	public bool twoHanded = true;

	[Tooltip("Weight curve for the recoil offsets. Recoil procedure is as long as this curve.")]
	public AnimationCurve recoilWeight;

	[Tooltip("How much is the magnitude randomized each time Recoil is called?")]
	public float magnitudeRandom = 0.1f;

	[Tooltip("How much is the rotation randomized each time Recoil is called?")]
	public Vector3 rotationRandom;

	[Tooltip("Rotating the primary hand bone for the recoil (in local space).")]
	public Vector3 handRotationOffset;

	[Tooltip("Time of blending in another recoil when doing automatic fire.")]
	public float blendTime;

	[Tooltip("FBBIK effector position offsets for the recoil (in aiming direction space).")]
	[Space(10f)]
	public RecoilOffset[] offsets;

	[HideInInspector]
	public Quaternion rotationOffset = Quaternion.identity;

	private float GBIDPCHPBJI = 1f;

	private float JIOKLLGBMKC = -1f;

	private Quaternion DCIGEOFPCCF;

	private Quaternion DJFGKOFOGDA;

	private Quaternion CNMGMOJGIAM;

	private float JKGKBGCPPDN = 1f;

	private bool JOHCLJKEGLP;

	private float GHFOKKPMMAE;

	private float IEPEBCKJHKF;

	private Quaternion FAAKHDJMEEB = Quaternion.identity;

	private bool PIKFHMNCFHM;

	private Vector3 BCCMLKDFJAJ;

	public bool OGLKPEKPCIA => Time.time > JIOKLLGBMKC;

	private IKEffector LBPKBCHEAPL
	{
		get
		{
			if (handedness == Handedness.Right)
			{
				return ik.solver.rightHandEffector;
			}
			return ik.solver.leftHandEffector;
		}
	}

	private IKEffector KPNIACPDOBK
	{
		get
		{
			if (handedness == Handedness.Right)
			{
				return ik.solver.leftHandEffector;
			}
			return ik.solver.rightHandEffector;
		}
	}

	private Transform NECACOGJOAF => LBPKBCHEAPL.bone;

	private Transform ANCPKNAOAHI => KPNIACPDOBK.bone;

	private void JMMNGNPICBF()
	{
		if (!(Time.time >= JIOKLLGBMKC))
		{
			NECACOGJOAF.rotation = DCIGEOFPCCF;
			if (twoHanded)
			{
				ANCPKNAOAHI.rotation = NECACOGJOAF.rotation * DJFGKOFOGDA;
			}
		}
	}

	private void CMGDICOLMIA()
	{
		if (aimIKSolvedLast)
		{
			aimIK.solver.axis = BCCMLKDFJAJ;
		}
	}

	protected override void KHGICOIJGPG()
	{
		if (aimIK != null)
		{
			BCCMLKDFJAJ = aimIK.solver.axis;
		}
		if (Time.time >= JIOKLLGBMKC)
		{
			rotationOffset = Quaternion.identity;
			return;
		}
		if (!JOHCLJKEGLP && ik != null)
		{
			JOHCLJKEGLP = true;
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(JMMNGNPICBF));
			if (aimIK != null)
			{
				IKSolverAim solver2 = aimIK.solver;
				solver2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(CMGDICOLMIA));
			}
		}
		blendTime = Mathf.Max(blendTime, 0f);
		if (blendTime > 0f)
		{
			GHFOKKPMMAE = Mathf.Min(GHFOKKPMMAE + Time.deltaTime * (1f / blendTime), 1f);
		}
		else
		{
			GHFOKKPMMAE = 1f;
		}
		float b = recoilWeight.Evaluate(JKGKBGCPPDN - (JIOKLLGBMKC - Time.time)) * GBIDPCHPBJI;
		IEPEBCKJHKF = Mathf.Lerp(IEPEBCKJHKF, b, GHFOKKPMMAE);
		Quaternion quaternion = ((aimIK != null && aimIK.solver.transform != null && !aimIKSolvedLast) ? Quaternion.LookRotation(aimIK.solver.IKPosition - aimIK.solver.transform.position, ik.references.root.up) : ik.references.root.rotation);
		quaternion = CNMGMOJGIAM * quaternion;
		RecoilOffset[] array = offsets;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].KHHAIAPMDAF(ik.solver, quaternion, IEPEBCKJHKF, JKGKBGCPPDN, JIOKLLGBMKC - Time.time);
		}
		if (!PIKFHMNCFHM)
		{
			FAAKHDJMEEB = NECACOGJOAF.rotation;
		}
		PIKFHMNCFHM = false;
		rotationOffset = Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(CNMGMOJGIAM * FAAKHDJMEEB * handRotationOffset), IEPEBCKJHKF);
		DCIGEOFPCCF = rotationOffset * FAAKHDJMEEB;
		if (twoHanded)
		{
			Vector3 vector = Quaternion.Inverse(NECACOGJOAF.rotation) * (ANCPKNAOAHI.position - NECACOGJOAF.position);
			DJFGKOFOGDA = Quaternion.Inverse(NECACOGJOAF.rotation) * ANCPKNAOAHI.rotation;
			Vector3 vector2 = NECACOGJOAF.position + LBPKBCHEAPL.positionOffset + DCIGEOFPCCF * vector;
			KPNIACPDOBK.positionOffset += vector2 - (ANCPKNAOAHI.position + KPNIACPDOBK.positionOffset);
		}
		if (aimIK != null && aimIKSolvedLast)
		{
			aimIK.solver.axis = Quaternion.Inverse(ik.references.root.rotation) * Quaternion.Inverse(rotationOffset) * BCCMLKDFJAJ;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (ik != null && JOHCLJKEGLP)
		{
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(JMMNGNPICBF));
			if (aimIK != null)
			{
				IKSolverAim solver2 = aimIK.solver;
				solver2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(CMGDICOLMIA));
			}
		}
	}

	public void MGKGKLHBNBM(float KPFMABIPGCI)
	{
		float num = KPFMABIPGCI * UnityEngine.Random.value * magnitudeRandom;
		GBIDPCHPBJI = KPFMABIPGCI + num;
		CNMGMOJGIAM = Quaternion.Euler(rotationRandom * UnityEngine.Random.value);
		RecoilOffset[] array = offsets;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Start();
		}
		if (Time.time < JIOKLLGBMKC)
		{
			GHFOKKPMMAE = 0f;
		}
		else
		{
			GHFOKKPMMAE = 1f;
		}
		Keyframe[] keys = recoilWeight.keys;
		JKGKBGCPPDN = keys[keys.Length - 1].time;
		JIOKLLGBMKC = Time.time + JKGKBGCPPDN;
	}

	public void PPMJOBNJHAC(Quaternion EGNGKJINNEP, Quaternion FNHJHIBEJEN)
	{
		if (handedness == Handedness.Left)
		{
			FAAKHDJMEEB = EGNGKJINNEP;
		}
		else
		{
			FAAKHDJMEEB = FNHJHIBEJEN;
		}
		PIKFHMNCFHM = true;
	}
}
