using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverTrigonometric : IKSolver
{
	[Serializable]
	public class TrigonometricBone : Bone
	{
		private Quaternion targetToLocalSpace;

		private Vector3 defaultLocalBendNormal;

		public void DIJEBFFMCGA(Vector3 LEFINHGMCHI, Vector3 OPIHLELLJLC)
		{
			Quaternion lLKOLAIIBDB = Quaternion.LookRotation(LEFINHGMCHI - transform.position, OPIHLELLJLC);
			targetToLocalSpace = KHMMPHLJJLJ.NIBNCKGBNNB(transform.rotation, lLKOLAIIBDB);
			defaultLocalBendNormal = Quaternion.Inverse(transform.rotation) * OPIHLELLJLC;
		}

		public Quaternion AJDEBIJLBLE(Vector3 MAFGBGEHLBJ, Vector3 OPIHLELLJLC)
		{
			return Quaternion.LookRotation(MAFGBGEHLBJ, OPIHLELLJLC) * targetToLocalSpace;
		}

		public Vector3 BKCJOGHMHFJ()
		{
			return transform.rotation * defaultLocalBendNormal;
		}

		public TrigonometricBone()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAC*/;
		}
	}

	public Transform target;

	[Range(0f, 1f)]
	public float IKRotationWeight = 1f;

	public Quaternion IKRotation = Quaternion.identity;

	public Vector3 bendNormal = Vector3.right;

	public TrigonometricBone bone1 = new TrigonometricBone();

	public TrigonometricBone bone2 = new TrigonometricBone();

	public TrigonometricBone bone3 = new TrigonometricBone();

	protected Vector3 weightIKPosition;

	protected bool directHierarchy = true;

	protected virtual void BEAHKCGGHHK()
	{
	}

	public void IMBFDJANFOO(Vector3 NNPCDGBBMHG, float HKBKMKOIBMD)
	{
		if (!initiated || HKBKMKOIBMD <= 0f)
		{
			return;
		}
		Vector3 vector = Vector3.Cross(NNPCDGBBMHG - bone1.transform.position, IKPosition - bone1.transform.position);
		if (vector != Vector3.zero)
		{
			if (HKBKMKOIBMD >= 1f)
			{
				bendNormal = vector;
			}
			else
			{
				bendNormal = Vector3.Lerp(bendNormal, vector, HKBKMKOIBMD);
			}
		}
	}

	public override Point[] EGIGNBIDGBN()
	{
		return new Point[3] { bone1, bone2, bone3 };
	}

	public static void JBAIHBCCAKG(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, Vector3 AIKBEILBMJH, Vector3 OPIHLELLJLC, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD <= 0f)
		{
			return;
		}
		AIKBEILBMJH = Vector3.Lerp(FHDBLHCPBDL.position, AIKBEILBMJH, HKBKMKOIBMD);
		Vector3 vector = AIKBEILBMJH - JCCCJEAEHCB.position;
		float magnitude = vector.magnitude;
		if (magnitude != 0f)
		{
			float sqrMagnitude = (OJDHCJHCAAJ.position - JCCCJEAEHCB.position).sqrMagnitude;
			float sqrMagnitude2 = (FHDBLHCPBDL.position - OJDHCJHCAAJ.position).sqrMagnitude;
			Vector3 mONIADGKGIK = Vector3.Cross(vector, OPIHLELLJLC);
			Vector3 toDirection = ENKGLHIIHLA(vector, magnitude, mONIADGKGIK, sqrMagnitude, sqrMagnitude2);
			Quaternion quaternion = Quaternion.FromToRotation(OJDHCJHCAAJ.position - JCCCJEAEHCB.position, toDirection);
			if (HKBKMKOIBMD < 1f)
			{
				quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, HKBKMKOIBMD);
			}
			JCCCJEAEHCB.rotation = quaternion * JCCCJEAEHCB.rotation;
			Quaternion quaternion2 = Quaternion.FromToRotation(FHDBLHCPBDL.position - OJDHCJHCAAJ.position, AIKBEILBMJH - OJDHCJHCAAJ.position);
			if (HKBKMKOIBMD < 1f)
			{
				quaternion2 = Quaternion.Lerp(Quaternion.identity, quaternion2, HKBKMKOIBMD);
			}
			OJDHCJHCAAJ.rotation = quaternion2 * OJDHCJHCAAJ.rotation;
		}
	}

	public override void JFNAPJILEAK()
	{
		bone1.JFNAPJILEAK();
		bone2.JFNAPJILEAK();
		bone3.JFNAPJILEAK();
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		if (bone1.transform == PPJGFEAOAKE)
		{
			return bone1;
		}
		if (bone2.transform == PPJGFEAOAKE)
		{
			return bone2;
		}
		if (bone3.transform == PPJGFEAOAKE)
		{
			return bone3;
		}
		return null;
	}

	public void HKMBGIILKMM(Quaternion LLKOLAIIBDB)
	{
		IKRotation = LLKOLAIIBDB;
	}

	protected virtual void KBIMKDEONEA()
	{
	}

	private static Vector3 ENKGLHIIHLA(Vector3 MAFGBGEHLBJ, float KJINAOGAFHF, Vector3 MONIADGKGIK, float HIJHAOPDCHD, float MFNIOBDKFAA)
	{
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I8
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between F8 and I4
		//IL_001c: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0008: Stack underflow*/ >= (int)(short)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000b: Stack underflow*/ >= 1)
			{
				if (/*Error near IL_000d: Stack underflow*/ != /*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0010: Stack underflow*/ <= (long)/*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ == /*Error near IL_0012: Stack underflow*/)
				{
					if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
					{
						if ((double)(int)/*Error near IL_0015: Stack underflow*/ < -1.0 || /*Error near IL_001b: Stack underflow*/< /*Error near IL_001b: Stack underflow*/)
						{
							goto IL_004c;
						}
						if ((int)/*Error near IL_001e: Stack underflow*/ >= 1)
						{
							/*Error near IL_001e: Unknown opcode: 0xB0*/;
						}
					}
					else if ((int)/*Error near IL_0057: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					goto IL_0057;
				}
				if ((int)/*Error near IL_004a: Stack underflow*/ != 4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004c: Stack underflow*/ < /*Error near IL_004c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				goto IL_004c;
			}
			_ = /*Error near IL_0044: Stack underflow*/>> 7;
			/*Error near IL_0044: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003b: Stack underflow*/ > 6)
		{
			/*Error near IL_003b: Not a type handle*/;
		}
		if (/*Error near IL_004d: Stack underflow*/ < /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004f: Stack underflow*/ >= /*Error near IL_004f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004f: Unknown opcode: 0xE7*/;
		IL_0057:
		if (/*Error near IL_0058: Stack underflow*/ > /*Error near IL_0058: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
		IL_004c:
		if (/*Error near IL_004e: Stack underflow*/ >= /*Error near IL_004e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0053: Stack underflow*/ > /*Error near IL_0053: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0057: Stack underflow*/ != (/*Error near IL_0055: Stack underflow*/ & 2))
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0057;
	}

	public float ADGDCAIFLNP()
	{
		return IKRotationWeight;
	}

	protected Vector3 DHDPCCPIENB(Vector3 PICDOLGCDAO, Vector3 OPIHLELLJLC)
	{
		Vector3 vector = PICDOLGCDAO - bone1.transform.position;
		if (vector == Vector3.zero)
		{
			return Vector3.zero;
		}
		float sqrMagnitude = vector.sqrMagnitude;
		float num = (float)Math.Sqrt(sqrMagnitude);
		float num2 = (sqrMagnitude + bone1.sqrMag - bone2.sqrMag) / 2f / num;
		float y = (float)Math.Sqrt(Mathf.Clamp(bone1.sqrMag - num2 * num2, 0f, float.PositiveInfinity));
		Vector3 upwards = Vector3.Cross(vector / num, OPIHLELLJLC);
		return Quaternion.LookRotation(vector, upwards) * new Vector3(0f, y, num2);
	}

	public override void KGADBPEOJDC()
	{
		if (initiated)
		{
			bone1.KLCJMLOLBAG();
			bone2.KLCJMLOLBAG();
			bone3.KLCJMLOLBAG();
		}
	}

	private bool FDFDDOBJMCM()
	{
		if (bone3.transform.parent != bone2.transform)
		{
			return false;
		}
		if (bone2.transform.parent != bone1.transform)
		{
			return false;
		}
		return true;
	}

	public void LAAMDGCMMBG(float HKBKMKOIBMD)
	{
		IKRotationWeight = Mathf.Clamp(HKBKMKOIBMD, 0f, 1f);
	}

	protected override void LKOLLIOIEBI()
	{
		IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
		IKRotationWeight = Mathf.Clamp(IKRotationWeight, 0f, 1f);
		if (target != null)
		{
			IKPosition = target.position;
			IKRotation = target.rotation;
		}
		KBIMKDEONEA();
		if (IKPositionWeight > 0f)
		{
			if (!directHierarchy)
			{
				bone1.DIJEBFFMCGA(bone2.transform.position, bendNormal);
				bone2.DIJEBFFMCGA(bone3.transform.position, bendNormal);
			}
			bone1.sqrMag = (bone2.transform.position - bone1.transform.position).sqrMagnitude;
			bone2.sqrMag = (bone3.transform.position - bone2.transform.position).sqrMagnitude;
			if (bendNormal == Vector3.zero && !FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				HAJCHPBDPMN("IKSolverTrigonometric Bend Normal is Vector3.zero.");
			}
			weightIKPosition = Vector3.Lerp(bone3.transform.position, IKPosition, IKPositionWeight);
			Vector3 oPIHLELLJLC = Vector3.Lerp(bone1.BKCJOGHMHFJ(), bendNormal, IKPositionWeight);
			Vector3 vector = Vector3.Lerp(bone2.transform.position - bone1.transform.position, DHDPCCPIENB(weightIKPosition, oPIHLELLJLC), IKPositionWeight);
			if (vector == Vector3.zero)
			{
				vector = bone2.transform.position - bone1.transform.position;
			}
			bone1.transform.rotation = bone1.AJDEBIJLBLE(vector, oPIHLELLJLC);
			bone2.transform.rotation = bone2.AJDEBIJLBLE(weightIKPosition - bone2.transform.position, bone2.BKCJOGHMHFJ());
		}
		if (IKRotationWeight > 0f)
		{
			bone3.transform.rotation = Quaternion.Slerp(bone3.transform.rotation, IKRotation, IKRotationWeight);
		}
		FLFNOPNCOOJ();
	}

	public void EEGLOEDKGCF()
	{
		if (initiated)
		{
			Vector3 vector = Vector3.Cross(bone2.transform.position - bone1.transform.position, bone3.transform.position - bone2.transform.position);
			if (vector != Vector3.zero)
			{
				bendNormal = vector;
			}
		}
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (bone1.transform == null || bone2.transform == null || bone3.transform == null)
		{
			DKMPBDOFJNA = "Please assign all Bones to the IK solver.";
			return false;
		}
		UnityEngine.Object[] iIMDABNHAKL = new Transform[3] { bone1.transform, bone2.transform, bone3.transform };
		Transform transform = (Transform)GCLKFHLGHLF.HMOCKAJEFGD(iIMDABNHAKL);
		if (transform != null)
		{
			DKMPBDOFJNA = transform.name + " is represented multiple times in the Bones.";
			return false;
		}
		if (bone1.transform.position == bone2.transform.position)
		{
			DKMPBDOFJNA = "first bone position is the same as second bone position.";
			return false;
		}
		if (bone2.transform.position == bone3.transform.position)
		{
			DKMPBDOFJNA = "second bone position is the same as third bone position.";
			return false;
		}
		return true;
	}

	public bool JJGGDAHJEMD(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, Transform IIHMKDNGOAA)
	{
		bone1.transform = JCCCJEAEHCB;
		bone2.transform = OJDHCJHCAAJ;
		bone3.transform = FHDBLHCPBDL;
		DIJEBFFMCGA(IIHMKDNGOAA);
		return initiated;
	}

	public Quaternion IJPBOIEAGOG()
	{
		return IKRotation;
	}

	protected override void DFFODAOPDON()
	{
		if (bendNormal == Vector3.zero)
		{
			bendNormal = Vector3.right;
		}
		BEAHKCGGHHK();
		IKPosition = bone3.transform.position;
		IKRotation = bone3.transform.rotation;
		OJFPGNEBPIB();
		directHierarchy = FDFDDOBJMCM();
	}

	protected virtual void FLFNOPNCOOJ()
	{
	}

	private void OJFPGNEBPIB()
	{
		bone1.DIJEBFFMCGA(bone2.transform.position, bendNormal);
		bone2.DIJEBFFMCGA(bone3.transform.position, bendNormal);
		EEGLOEDKGCF();
	}
}
