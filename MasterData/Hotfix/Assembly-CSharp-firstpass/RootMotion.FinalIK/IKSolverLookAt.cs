using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverLookAt : IKSolver
{
	[Serializable]
	public class LookAtBone : Bone
	{
		public Vector3 baseForwardOffsetEuler;

		public Vector3 forward => transform.rotation * axis;

		public LookAtBone()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAC*/;
		}

		public void FPEKHBFGMLL(Vector3 MAFGBGEHLBJ, float HKBKMKOIBMD)
		{
			Quaternion quaternion = Quaternion.FromToRotation(forward, MAFGBGEHLBJ);
			Quaternion rotation = transform.rotation;
			transform.rotation = Quaternion.Lerp(rotation, quaternion * rotation, HKBKMKOIBMD);
		}

		public void DIJEBFFMCGA(Transform IIHMKDNGOAA)
		{
			if (!(transform == null))
			{
				axis = Quaternion.Inverse(transform.rotation) * IIHMKDNGOAA.forward;
			}
		}

		public LookAtBone(Transform PPJGFEAOAKE)
		{
			transform = PPJGFEAOAKE;
		}
	}

	public Transform target;

	public LookAtBone[] spine = new LookAtBone[0];

	public LookAtBone head = new LookAtBone();

	public LookAtBone[] eyes = new LookAtBone[0];

	[Range(0f, 1f)]
	public float bodyWeight = 0.5f;

	[Range(0f, 1f)]
	public float headWeight = 0.5f;

	[Range(0f, 1f)]
	public float eyesWeight = 1f;

	[Range(0f, 1f)]
	public float clampWeight = 0.5f;

	[Range(0f, 1f)]
	public float clampWeightHead = 0.5f;

	[Range(0f, 1f)]
	public float clampWeightEyes = 0.5f;

	[Range(0f, 2f)]
	public int clampSmoothing = 2;

	public AnimationCurve spineWeightCurve = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(1f, 1f));

	public Vector3 spineTargetOffset;

	protected Vector3[] spineForwards = new Vector3[0];

	protected Vector3[] headForwards = new Vector3[1];

	protected Vector3[] eyeForward = new Vector3[1];

	private bool isDirty;

	protected bool spineIsValid
	{
		get
		{
			if (spine == null)
			{
				return false;
			}
			if (spine.Length == 0)
			{
				return true;
			}
			for (int i = 0; i < spine.Length; i++)
			{
				if (spine[i] == null || spine[i].transform == null)
				{
					return false;
				}
			}
			return true;
		}
	}

	protected bool spineIsEmpty => spine.Length == 0;

	protected bool headIsValid
	{
		get
		{
			if (head == null)
			{
				return false;
			}
			return true;
		}
	}

	protected bool headIsEmpty => head.transform == null;

	protected bool eyesIsValid
	{
		get
		{
			if (eyes == null)
			{
				return false;
			}
			if (eyes.Length == 0)
			{
				return true;
			}
			for (int i = 0; i < eyes.Length; i++)
			{
				if (eyes[i] == null || eyes[i].transform == null)
				{
					return false;
				}
			}
			return true;
		}
	}

	protected bool eyesIsEmpty => eyes.Length == 0;

	public override void JFNAPJILEAK()
	{
		for (int i = 0; i < spine.Length; i++)
		{
			spine[i].JFNAPJILEAK();
		}
		for (int j = 0; j < eyes.Length; j++)
		{
			eyes[j].JFNAPJILEAK();
		}
		if (head != null && head.transform != null)
		{
			head.JFNAPJILEAK();
		}
	}

	public override Point[] EGIGNBIDGBN()
	{
		Point[] array = new Point[spine.Length + eyes.Length + ((head.transform != null) ? 1 : 0)];
		for (int i = 0; i < spine.Length; i++)
		{
			array[i] = spine[i];
		}
		int num = 0;
		for (int j = spine.Length; j < spine.Length + eyes.Length; j++)
		{
			array[j] = eyes[num];
			num++;
		}
		if (head.transform != null)
		{
			array[array.Length - 1] = head;
		}
		return array;
	}

	protected void MNIFFBEPLKJ(Transform[] GNCIPBELLEF, ref LookAtBone[] MNDEJEILIJC)
	{
		if (GNCIPBELLEF == null)
		{
			MNDEJEILIJC = new LookAtBone[0];
			return;
		}
		if (MNDEJEILIJC.Length != GNCIPBELLEF.Length)
		{
			MNDEJEILIJC = new LookAtBone[GNCIPBELLEF.Length];
		}
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (MNDEJEILIJC[i] == null)
			{
				MNDEJEILIJC[i] = new LookAtBone(GNCIPBELLEF[i]);
			}
			else
			{
				MNDEJEILIJC[i].transform = GNCIPBELLEF[i];
			}
		}
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		LookAtBone[] array = spine;
		foreach (LookAtBone lookAtBone in array)
		{
			if (lookAtBone.transform == PPJGFEAOAKE)
			{
				return lookAtBone;
			}
		}
		array = eyes;
		foreach (LookAtBone lookAtBone2 in array)
		{
			if (lookAtBone2.transform == PPJGFEAOAKE)
			{
				return lookAtBone2;
			}
		}
		if (head.transform == PPJGFEAOAKE)
		{
			return head;
		}
		return null;
	}

	protected void FBKPNMOEDEB()
	{
		if (eyesWeight <= 0f || eyesIsEmpty)
		{
			return;
		}
		for (int i = 0; i < eyes.Length; i++)
		{
			Quaternion quaternion;
			if (head.transform != null)
			{
				quaternion = head.transform.rotation;
			}
			else
			{
				quaternion = ((spine.Length != 0) ? spine[spine.Length - 1].transform.rotation : root.rotation);
			}
			Vector3 vector;
			if (head.transform != null)
			{
				vector = head.axis;
			}
			else
			{
				vector = ((spine.Length != 0) ? spine[spine.Length - 1].axis : root.forward);
			}
			if (eyes[i].baseForwardOffsetEuler != Vector3.zero)
			{
				quaternion *= Quaternion.Euler(eyes[i].baseForwardOffsetEuler);
			}
			Vector3 iMKCJIFBEHL = quaternion * vector;
			BNOFGAANHMB(ref eyeForward, iMKCJIFBEHL, (IKPosition - eyes[i].transform.position).normalized, 1, clampWeightEyes);
			eyes[i].FPEKHBFGMLL(eyeForward[0], eyesWeight * IKPositionWeight);
		}
	}

	protected void GBPPNNLMHFK()
	{
		if (!(bodyWeight <= 0f) && !spineIsEmpty)
		{
			Vector3 normalized = (IKPosition + spineTargetOffset - spine[spine.Length - 1].transform.position).normalized;
			BNOFGAANHMB(ref spineForwards, spine[0].forward, normalized, spine.Length, clampWeight);
			for (int i = 0; i < spine.Length; i++)
			{
				spine[i].FPEKHBFGMLL(spineForwards[i], bodyWeight * IKPositionWeight);
			}
		}
	}

	public void BLIACACOCKE(float HKBKMKOIBMD, float DOKPCPNAOMK)
	{
		IKPositionWeight = Mathf.Clamp(HKBKMKOIBMD, 0f, 1f);
		bodyWeight = Mathf.Clamp(DOKPCPNAOMK, 0f, 1f);
	}

	public override void KGADBPEOJDC()
	{
		if (initiated && (!(IKPositionWeight <= 0f) || isDirty))
		{
			for (int i = 0; i < spine.Length; i++)
			{
				spine[i].KLCJMLOLBAG();
			}
			for (int j = 0; j < eyes.Length; j++)
			{
				eyes[j].KLCJMLOLBAG();
			}
			if (head != null && head.transform != null)
			{
				head.KLCJMLOLBAG();
			}
			isDirty = false;
		}
	}

	protected Vector3[] BNOFGAANHMB(ref Vector3[] NNIGPFCNNKF, Vector3 IMKCJIFBEHL, Vector3 BADDDFJEJNO, int MNDEJEILIJC, float APOEIHBBBHF)
	{
		if (APOEIHBBBHF >= 1f || IKPositionWeight <= 0f)
		{
			for (int i = 0; i < NNIGPFCNNKF.Length; i++)
			{
				NNIGPFCNNKF[i] = IMKCJIFBEHL;
			}
			return NNIGPFCNNKF;
		}
		float num = Vector3.Angle(IMKCJIFBEHL, BADDDFJEJNO);
		float num2 = 1f - num / 180f;
		float num3 = ((APOEIHBBBHF > 0f) ? Mathf.Clamp(1f - (APOEIHBBBHF - num2) / (1f - num2), 0f, 1f) : 1f);
		float num4 = ((APOEIHBBBHF > 0f) ? Mathf.Clamp(num2 / APOEIHBBBHF, 0f, 1f) : 1f);
		for (int j = 0; j < clampSmoothing; j++)
		{
			num4 = Mathf.Sin(num4 * (float)Math.PI * 0.5f);
		}
		if (NNIGPFCNNKF.Length == 1)
		{
			NNIGPFCNNKF[0] = Vector3.Slerp(IMKCJIFBEHL, BADDDFJEJNO, num4 * num3);
		}
		else
		{
			float num5 = 1f / (float)(NNIGPFCNNKF.Length - 1);
			for (int k = 0; k < NNIGPFCNNKF.Length; k++)
			{
				NNIGPFCNNKF[k] = Vector3.Slerp(IMKCJIFBEHL, BADDDFJEJNO, spineWeightCurve.Evaluate(num5 * (float)k) * num4 * num3);
			}
		}
		return NNIGPFCNNKF;
	}

	public void BLIACACOCKE(float HKBKMKOIBMD, float DOKPCPNAOMK = 0f, float ECCNIFIJJOA = 1f, float NKPIIHJIHNN = 0.5f, float FNDDFPIMMFK = 0.5f, float JOALCPAPJHE = 0.5f, float JHALLGFKGPA = 0.3f)
	{
		IKPositionWeight = Mathf.Clamp(HKBKMKOIBMD, 0f, 1f);
		bodyWeight = Mathf.Clamp(DOKPCPNAOMK, 0f, 1f);
		headWeight = Mathf.Clamp(ECCNIFIJJOA, 0f, 1f);
		eyesWeight = Mathf.Clamp(NKPIIHJIHNN, 0f, 1f);
		clampWeight = Mathf.Clamp(FNDDFPIMMFK, 0f, 1f);
		clampWeightHead = Mathf.Clamp(JOALCPAPJHE, 0f, 1f);
		clampWeightEyes = Mathf.Clamp(JHALLGFKGPA, 0f, 1f);
	}

	public void BLIACACOCKE(float HKBKMKOIBMD)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 1)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ <= 5)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xB2*/;
	}

	public void BLIACACOCKE(float HKBKMKOIBMD, float DOKPCPNAOMK, float ECCNIFIJJOA, float NKPIIHJIHNN)
	{
		IKPositionWeight = Mathf.Clamp(HKBKMKOIBMD, 0f, 1f);
		bodyWeight = Mathf.Clamp(DOKPCPNAOMK, 0f, 1f);
		headWeight = Mathf.Clamp(ECCNIFIJJOA, 0f, 1f);
		eyesWeight = Mathf.Clamp(NKPIIHJIHNN, 0f, 1f);
	}

	public void EFNKABBDJLN()
	{
		isDirty = true;
	}

	public void BLIACACOCKE(float HKBKMKOIBMD, float DOKPCPNAOMK, float ECCNIFIJJOA)
	{
		IKPositionWeight = Mathf.Clamp(HKBKMKOIBMD, 0f, 1f);
		bodyWeight = Mathf.Clamp(DOKPCPNAOMK, 0f, 1f);
		headWeight = Mathf.Clamp(ECCNIFIJJOA, 0f, 1f);
	}

	protected override void DFFODAOPDON()
	{
		if (firstInitiation || !Application.isPlaying)
		{
			if (spine.Length != 0)
			{
				IKPosition = spine[spine.Length - 1].transform.position + root.forward * 3f;
			}
			else if (head.transform != null)
			{
				IKPosition = head.transform.position + root.forward * 3f;
			}
			else if (eyes.Length != 0 && eyes[0].transform != null)
			{
				IKPosition = eyes[0].transform.position + root.forward * 3f;
			}
		}
		LookAtBone[] array = spine;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DIJEBFFMCGA(root);
		}
		if (head != null)
		{
			head.DIJEBFFMCGA(root);
		}
		array = eyes;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DIJEBFFMCGA(root);
		}
		if (spineForwards == null || spineForwards.Length != spine.Length)
		{
			spineForwards = new Vector3[spine.Length];
		}
		if (headForwards == null)
		{
			headForwards = new Vector3[1];
		}
		if (eyeForward == null)
		{
			eyeForward = new Vector3[1];
		}
	}

	protected void KKEHKEPCMPO()
	{
		if (!(headWeight <= 0f) && !headIsEmpty)
		{
			Vector3 vector = ((spine.Length != 0 && spine[spine.Length - 1].transform != null) ? spine[spine.Length - 1].forward : head.forward);
			Vector3 normalized = Vector3.Lerp(vector, (IKPosition - head.transform.position).normalized, headWeight * IKPositionWeight).normalized;
			BNOFGAANHMB(ref headForwards, vector, normalized, 1, clampWeightHead);
			head.FPEKHBFGMLL(headForwards[0], headWeight * IKPositionWeight);
		}
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (!spineIsValid)
		{
			DKMPBDOFJNA = "IKSolverLookAt spine setup is invalid. Can't initiate solver.";
			return false;
		}
		if (!headIsValid)
		{
			DKMPBDOFJNA = "IKSolverLookAt head transform is null. Can't initiate solver.";
			return false;
		}
		if (!eyesIsValid)
		{
			DKMPBDOFJNA = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
			return false;
		}
		if (spineIsEmpty && headIsEmpty && eyesIsEmpty)
		{
			DKMPBDOFJNA = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
			return false;
		}
		Bone[] mNDEJEILIJC = spine;
		Transform transform = IKSolver.ADIBFMIAOIN(mNDEJEILIJC);
		if (transform != null)
		{
			DKMPBDOFJNA = transform.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
			return false;
		}
		mNDEJEILIJC = eyes;
		Transform transform2 = IKSolver.ADIBFMIAOIN(mNDEJEILIJC);
		if (transform2 != null)
		{
			DKMPBDOFJNA = transform2.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
			return false;
		}
		return true;
	}

	protected override void LKOLLIOIEBI()
	{
		if (!(IKPositionWeight <= 0f))
		{
			IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
			if (target != null)
			{
				IKPosition = target.position;
			}
			GBPPNNLMHFK();
			KKEHKEPCMPO();
			FBKPNMOEDEB();
		}
	}

	public void BLIACACOCKE(float HKBKMKOIBMD, float DOKPCPNAOMK, float ECCNIFIJJOA, float NKPIIHJIHNN, float FNDDFPIMMFK)
	{
		IKPositionWeight = Mathf.Clamp(HKBKMKOIBMD, 0f, 1f);
		bodyWeight = Mathf.Clamp(DOKPCPNAOMK, 0f, 1f);
		headWeight = Mathf.Clamp(ECCNIFIJJOA, 0f, 1f);
		eyesWeight = Mathf.Clamp(NKPIIHJIHNN, 0f, 1f);
		clampWeight = Mathf.Clamp(FNDDFPIMMFK, 0f, 1f);
		clampWeightHead = clampWeight;
		clampWeightEyes = clampWeight;
	}

	public bool JJGGDAHJEMD(Transform[] ENLMGGLOEFO, Transform GNNNDOEBKNB, Transform[] BJOKEHNCINE, Transform IIHMKDNGOAA)
	{
		MNIFFBEPLKJ(ENLMGGLOEFO, ref spine);
		head = new LookAtBone(GNNNDOEBKNB);
		MNIFFBEPLKJ(BJOKEHNCINE, ref eyes);
		DIJEBFFMCGA(IIHMKDNGOAA);
		return initiated;
	}
}
