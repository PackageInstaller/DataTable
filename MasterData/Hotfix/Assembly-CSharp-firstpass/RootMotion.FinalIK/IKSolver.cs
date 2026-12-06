using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public abstract class IKSolver
{
	[Serializable]
	public class Point
	{
		public Transform transform;

		[Range(0f, 1f)]
		public float weight = 1f;

		public Vector3 solverPosition;

		public Quaternion solverRotation = Quaternion.identity;

		public Vector3 defaultLocalPosition;

		public Quaternion defaultLocalRotation;

		public void AHIDDBEIEBL()
		{
			solverPosition = transform.localPosition;
			solverRotation = transform.localRotation;
		}

		public void AKNHFMDNMGK()
		{
			solverPosition = transform.position;
			solverRotation = transform.rotation;
		}

		public void OHAIJAMGIJN()
		{
			solverPosition = transform.localPosition;
		}

		public void PIDIIIEEPPK()
		{
			solverPosition = transform.position;
		}

		public void KLCJMLOLBAG()
		{
			if (transform.localPosition != defaultLocalPosition)
			{
				transform.localPosition = defaultLocalPosition;
			}
			if (transform.localRotation != defaultLocalRotation)
			{
				transform.localRotation = defaultLocalRotation;
			}
		}

		public void JFNAPJILEAK()
		{
			defaultLocalPosition = transform.localPosition;
			defaultLocalRotation = transform.localRotation;
		}
	}

	[Serializable]
	public class Bone : Point
	{
		public float length;

		public float sqrMag;

		public Vector3 axis = -Vector3.right;

		private RotationLimit _rotationLimit;

		private bool isLimited = true;

		public RotationLimit rotationLimit
		{
			get
			{
				if (!isLimited)
				{
					return null;
				}
				if (_rotationLimit == null)
				{
					_rotationLimit = transform.GetComponent<RotationLimit>();
				}
				isLimited = _rotationLimit != null;
				return _rotationLimit;
			}
			set
			{
				_rotationLimit = value;
				isLimited = value != null;
			}
		}

		public Bone(Transform PPJGFEAOAKE, float HKBKMKOIBMD)
		{
			transform = PPJGFEAOAKE;
			weight = HKBKMKOIBMD;
		}

		public Bone()
		{
		}

		public void FGLCJDDJMDO(Vector3 LMKIOJCJNDA, float HKBKMKOIBMD = 1f)
		{
			if (!(HKBKMKOIBMD <= 0f))
			{
				Vector3 vector = transform.rotation * axis;
				Vector3 vector2 = LMKIOJCJNDA - transform.position;
				float current = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
				float target = Mathf.Atan2(vector2.x, vector2.y) * 57.29578f;
				transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(current, target) * HKBKMKOIBMD, Vector3.back) * transform.rotation;
			}
		}

		public Bone(Transform PPJGFEAOAKE)
		{
			transform = PPJGFEAOAKE;
		}

		public static void LDCNGOGOGBH(Bone[] MNDEJEILIJC, int JFDBEBMJNEE, Vector3 LMKIOJCJNDA, float HKBKMKOIBMD = 1f)
		{
			if (HKBKMKOIBMD <= 0f)
			{
				return;
			}
			Quaternion quaternion = Quaternion.FromToRotation(MNDEJEILIJC[JFDBEBMJNEE].solverRotation * MNDEJEILIJC[JFDBEBMJNEE].axis, LMKIOJCJNDA - MNDEJEILIJC[JFDBEBMJNEE].solverPosition);
			if (HKBKMKOIBMD >= 1f)
			{
				for (int i = JFDBEBMJNEE; i < MNDEJEILIJC.Length; i++)
				{
					MNDEJEILIJC[i].solverRotation = quaternion * MNDEJEILIJC[i].solverRotation;
				}
			}
			else
			{
				for (int j = JFDBEBMJNEE; j < MNDEJEILIJC.Length; j++)
				{
					MNDEJEILIJC[j].solverRotation = Quaternion.Lerp(Quaternion.identity, quaternion, HKBKMKOIBMD) * MNDEJEILIJC[j].solverRotation;
				}
			}
		}

		public void LPGMPBBPICE(Vector3 LMKIOJCJNDA, float HKBKMKOIBMD = 1f)
		{
			if (!(HKBKMKOIBMD <= 0f))
			{
				Quaternion quaternion = Quaternion.FromToRotation(transform.rotation * axis, LMKIOJCJNDA - transform.position);
				if (HKBKMKOIBMD >= 1f)
				{
					transform.rotation = quaternion * transform.rotation;
				}
				else
				{
					transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, HKBKMKOIBMD) * transform.rotation;
				}
			}
		}

		public void JDMOBFKMHMI()
		{
			transform.position = solverPosition;
		}
	}

	[Serializable]
	public class Node : Point
	{
		public float length;

		public float effectorPositionWeight;

		public float effectorRotationWeight;

		public Vector3 offset;

		public Node()
		{
		}

		public Node(Transform PPJGFEAOAKE)
		{
			transform = PPJGFEAOAKE;
		}

		public Node(Transform PPJGFEAOAKE, float HKBKMKOIBMD)
		{
			transform = PPJGFEAOAKE;
			weight = HKBKMKOIBMD;
		}
	}

	public delegate void BAOKIKPBPCC();

	public delegate void CBCHOOEKOCG(int LMOJOLOLOCJ);

	[HideInInspector]
	public bool executedInEditor;

	[HideInInspector]
	public Vector3 IKPosition;

	[Range(0f, 1f)]
	[Tooltip("The positional or the master weight of the solver.")]
	public float IKPositionWeight = 1f;

	public BAOKIKPBPCC OnPreInitiate;

	public BAOKIKPBPCC OnPostInitiate;

	public BAOKIKPBPCC OnPreUpdate;

	public BAOKIKPBPCC OnPostUpdate;

	protected bool firstInitiation = true;

	[SerializeField]
	[HideInInspector]
	protected Transform root;

	public bool initiated { get; private set; }

	public abstract void JFNAPJILEAK();

	public abstract Point[] EGIGNBIDGBN();

	public abstract Point GNGLOGNENCG(Transform PPJGFEAOAKE);

	public abstract bool AFFJPPPMDLD(ref string DKMPBDOFJNA);

	protected static float AFJODCAMCOA(ref Bone[] MNDEJEILIJC)
	{
		float num = 0f;
		for (int i = 0; i < MNDEJEILIJC.Length; i++)
		{
			MNDEJEILIJC[i].solverPosition = MNDEJEILIJC[i].transform.position;
			MNDEJEILIJC[i].solverRotation = MNDEJEILIJC[i].transform.rotation;
		}
		for (int j = 0; j < MNDEJEILIJC.Length; j++)
		{
			if (j < MNDEJEILIJC.Length - 1)
			{
				MNDEJEILIJC[j].sqrMag = (MNDEJEILIJC[j + 1].solverPosition - MNDEJEILIJC[j].solverPosition).sqrMagnitude;
				MNDEJEILIJC[j].length = Mathf.Sqrt(MNDEJEILIJC[j].sqrMag);
				num += MNDEJEILIJC[j].length;
				MNDEJEILIJC[j].axis = Quaternion.Inverse(MNDEJEILIJC[j].solverRotation) * (MNDEJEILIJC[j + 1].solverPosition - MNDEJEILIJC[j].solverPosition);
			}
			else
			{
				MNDEJEILIJC[j].sqrMag = 0f;
				MNDEJEILIJC[j].length = 0f;
			}
		}
		return num;
	}

	public static bool NNALEPLCMOB(Bone[] MNDEJEILIJC)
	{
		for (int i = 1; i < MNDEJEILIJC.Length; i++)
		{
			if (!GCLKFHLGHLF.INBCCJFFEMA(MNDEJEILIJC[i].transform, MNDEJEILIJC[i - 1].transform))
			{
				return false;
			}
		}
		return true;
	}

	public virtual Vector3 JEIECADFLNO()
	{
		return IKPosition;
	}

	protected abstract void LKOLLIOIEBI();

	protected void HAJCHPBDPMN(string DKMPBDOFJNA)
	{
		FBGGNGGLJNB.CMHFCBLMKEL(DKMPBDOFJNA, root, JLNGPLPGIEM: true);
	}

	public void DIJEBFFMCGA(Transform IIHMKDNGOAA)
	{
		if (executedInEditor)
		{
			return;
		}
		if (OnPreInitiate != null)
		{
			OnPreInitiate();
		}
		if (IIHMKDNGOAA == null)
		{
			Debug.LogError("Initiating IKSolver with null root Transform.");
		}
		root = IIHMKDNGOAA;
		initiated = false;
		string DKMPBDOFJNA = string.Empty;
		if (!AFFJPPPMDLD(ref DKMPBDOFJNA))
		{
			FBGGNGGLJNB.CMHFCBLMKEL(DKMPBDOFJNA, IIHMKDNGOAA);
			return;
		}
		DFFODAOPDON();
		JFNAPJILEAK();
		initiated = true;
		firstInitiation = false;
		if (OnPostInitiate != null)
		{
			OnPostInitiate();
		}
	}

	public static Transform ADIBFMIAOIN(Bone[] MNDEJEILIJC)
	{
		for (int i = 0; i < MNDEJEILIJC.Length; i++)
		{
			for (int j = 0; j < MNDEJEILIJC.Length; j++)
			{
				if (i != j && MNDEJEILIJC[i].transform == MNDEJEILIJC[j].transform)
				{
					return MNDEJEILIJC[i].transform;
				}
			}
		}
		return null;
	}

	public void KJFMAGFJALF(Vector3 OPADFCOKLIM)
	{
		IKPosition = OPADFCOKLIM;
	}

	public float APNIIKPPKDN()
	{
		return IKPositionWeight;
	}

	public void AFDNJLJFNAG(float HKBKMKOIBMD)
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

	public Transform PJAAFIACCHN()
	{
		return root;
	}

	protected abstract void DFFODAOPDON();

	public void Update()
	{
		if (OnPreUpdate != null)
		{
			OnPreUpdate();
		}
		if (firstInitiation)
		{
			DIJEBFFMCGA(root);
		}
		if (initiated)
		{
			LKOLLIOIEBI();
			if (OnPostUpdate != null)
			{
				OnPostUpdate();
			}
		}
	}

	public bool AFFJPPPMDLD()
	{
		string DKMPBDOFJNA = string.Empty;
		return AFFJPPPMDLD(ref DKMPBDOFJNA);
	}

	public abstract void KGADBPEOJDC();
}
