using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKMapping
{
	[Serializable]
	public class BoneMap
	{
		public Transform transform;

		public int chainIndex = -1;

		public int nodeIndex = -1;

		public Vector3 defaultLocalPosition;

		public Quaternion defaultLocalRotation;

		public Vector3 localSwingAxis;

		public Vector3 localTwistAxis;

		public Vector3 planePosition;

		public Vector3 ikPosition;

		public Quaternion defaultLocalTargetRotation;

		private Quaternion maintainRotation;

		public float length;

		public Quaternion animatedRotation;

		private Transform planeBone1;

		private Transform planeBone2;

		private Transform planeBone3;

		private int plane1ChainIndex = -1;

		private int plane1NodeIndex = -1;

		private int plane2ChainIndex = -1;

		private int plane2NodeIndex = -1;

		private int plane3ChainIndex = -1;

		private int plane3NodeIndex = -1;

		public Vector3 swingDirection => transform.rotation * localSwingAxis;

		public bool isNodeBone => nodeIndex != -1;

		private Quaternion lastAnimatedTargetRotation
		{
			get
			{
				if (planeBone1.position == planeBone3.position)
				{
					return Quaternion.identity;
				}
				return Quaternion.LookRotation(planeBone2.position - planeBone1.position, planeBone3.position - planeBone1.position);
			}
		}

		public void DIJEBFFMCGA(Transform PPJGFEAOAKE, IKSolverFullBody NJJAAKBPFPF)
		{
			transform = PPJGFEAOAKE;
			NJJAAKBPFPF.JPGADFPFHHD(PPJGFEAOAKE, out chainIndex, out nodeIndex);
		}

		public void EGNOKKJJPLD(Vector3 DOGELOBEEFO, Vector3 HPFPPCECKFG)
		{
			Vector3.OrthoNormalize(ref HPFPPCECKFG, ref DOGELOBEEFO);
			localTwistAxis = Quaternion.Inverse(transform.rotation) * DOGELOBEEFO;
		}

		public void PBHPADPMGII()
		{
			transform.position = ikPosition;
		}

		public void LPGMPBBPICE(Vector3 LMKIOJCJNDA, float HKBKMKOIBMD)
		{
			LPGMPBBPICE(LMKIOJCJNDA, transform.position, HKBKMKOIBMD);
		}

		public void EJEDNDKBIEL(BoneMap JCCCJEAEHCB, BoneMap OJDHCJHCAAJ)
		{
			localSwingAxis = Quaternion.Inverse(transform.rotation) * (JCCCJEAEHCB.transform.position - OJDHCJHCAAJ.transform.position);
		}

		public void NILCJKANINE(IKSolverFullBody NJJAAKBPFPF, float HKBKMKOIBMD)
		{
			if (!isNodeBone)
			{
				return;
			}
			float num = HKBKMKOIBMD * NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).effectorRotationWeight;
			if (!(num <= 0f))
			{
				if (num >= 1f)
				{
					transform.rotation = NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).solverRotation;
				}
				else
				{
					transform.rotation = Quaternion.Lerp(transform.rotation, NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).solverRotation, num);
				}
			}
		}

		public void JFNAPJILEAK()
		{
			defaultLocalPosition = transform.localPosition;
			defaultLocalRotation = transform.localRotation;
		}

		public void KLCJMLOLBAG(bool OPADFCOKLIM)
		{
			if (OPADFCOKLIM)
			{
				transform.localPosition = defaultLocalPosition;
			}
			transform.localRotation = defaultLocalRotation;
		}

		public void NDABDGELDBF()
		{
			maintainRotation = transform.rotation;
		}

		public void AJEGMNINPNO(bool LLKOLAIIBDB, bool OPADFCOKLIM)
		{
			Quaternion quaternion = lastAnimatedTargetRotation;
			if (LLKOLAIIBDB)
			{
				defaultLocalTargetRotation = KHMMPHLJJLJ.NIBNCKGBNNB(transform.rotation, quaternion);
			}
			if (OPADFCOKLIM)
			{
				planePosition = Quaternion.Inverse(quaternion) * (transform.position - planeBone1.position);
			}
		}

		public void EJEDNDKBIEL(BoneMap LMKIOJCJNDA)
		{
			EJEDNDKBIEL(LMKIOJCJNDA, this);
		}

		public void NJDFOMMNMDG(BoneMap BKJILJKJMFM)
		{
			length = Vector3.Distance(transform.position, BKJILJKJMFM.transform.position);
		}

		public void IFINPNMFGOD(Vector3 DOGELOBEEFO, Vector3 HPFPPCECKFG, float HKBKMKOIBMD)
		{
			Vector3.OrthoNormalize(ref HPFPPCECKFG, ref DOGELOBEEFO);
			Quaternion quaternion = Quaternion.FromToRotation(transform.rotation * localTwistAxis, DOGELOBEEFO) * transform.rotation;
			if (HKBKMKOIBMD >= 1f)
			{
				transform.rotation = quaternion;
			}
			else
			{
				transform.rotation = Quaternion.Lerp(transform.rotation, quaternion, HKBKMKOIBMD);
			}
		}

		public void NJIFNDCAGOI(IKSolverFullBody NJJAAKBPFPF, float HKBKMKOIBMD, IKSolver.Node DLOLCPLKKCP = null)
		{
			if (DLOLCPLKKCP == null)
			{
				DLOLCPLKKCP = NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex);
			}
			if (HKBKMKOIBMD >= 1f)
			{
				transform.position = DLOLCPLKKCP.solverPosition;
			}
			else
			{
				transform.position = Vector3.Lerp(transform.position, DLOLCPLKKCP.solverPosition, HKBKMKOIBMD);
			}
		}

		public void KJFMAGFJALF()
		{
			ikPosition = transform.position;
		}

		public void IELNAOFGHMF(float HKBKMKOIBMD)
		{
			if (!(HKBKMKOIBMD <= 0f))
			{
				transform.rotation = Quaternion.Lerp(transform.rotation, maintainRotation, HKBKMKOIBMD);
			}
		}

		public void AJHDDJCFIPI(IKSolverFullBody NJJAAKBPFPF)
		{
			transform.position = DFAOBKODAKJ(NJJAAKBPFPF);
		}

		public Vector3 DFAOBKODAKJ(IKSolverFullBody NJJAAKBPFPF)
		{
			return NJJAAKBPFPF.HBHPEJABANN(plane1ChainIndex, plane1NodeIndex).solverPosition + PAPAGJHMEEC(NJJAAKBPFPF) * planePosition;
		}

		public void LPGMPBBPICE(Vector3 IFGBNJHLALG, Vector3 PDGHBPFFIJB, float HKBKMKOIBMD)
		{
			Quaternion quaternion = Quaternion.FromToRotation(transform.rotation * localSwingAxis, IFGBNJHLALG - PDGHBPFFIJB) * transform.rotation;
			if (HKBKMKOIBMD >= 1f)
			{
				transform.rotation = quaternion;
			}
			else
			{
				transform.rotation = Quaternion.Lerp(transform.rotation, quaternion, HKBKMKOIBMD);
			}
		}

		private Quaternion PAPAGJHMEEC(IKSolverFullBody NJJAAKBPFPF)
		{
			Vector3 solverPosition = NJJAAKBPFPF.HBHPEJABANN(plane1ChainIndex, plane1NodeIndex).solverPosition;
			Vector3 solverPosition2 = NJJAAKBPFPF.HBHPEJABANN(plane2ChainIndex, plane2NodeIndex).solverPosition;
			Vector3 solverPosition3 = NJJAAKBPFPF.HBHPEJABANN(plane3ChainIndex, plane3NodeIndex).solverPosition;
			if (solverPosition == solverPosition3)
			{
				return Quaternion.identity;
			}
			return Quaternion.LookRotation(solverPosition2 - solverPosition, solverPosition3 - solverPosition);
		}

		public void JHLBCDPDEKD(IKSolverFullBody NJJAAKBPFPF, float HKBKMKOIBMD)
		{
			Quaternion quaternion = PAPAGJHMEEC(NJJAAKBPFPF) * defaultLocalTargetRotation;
			if (HKBKMKOIBMD >= 1f)
			{
				transform.rotation = quaternion;
			}
			else
			{
				transform.rotation = Quaternion.Lerp(transform.rotation, quaternion, HKBKMKOIBMD);
			}
		}

		public void CIEMPFBKIJC(IKSolverFullBody NJJAAKBPFPF, Transform IHCNINJHGAD, Transform MAJNENILHPJ, Transform NKHEIKNFABK)
		{
			planeBone1 = IHCNINJHGAD;
			planeBone2 = MAJNENILHPJ;
			planeBone3 = NKHEIKNFABK;
			NJJAAKBPFPF.JPGADFPFHHD(IHCNINJHGAD, out plane1ChainIndex, out plane1NodeIndex);
			NJJAAKBPFPF.JPGADFPFHHD(MAJNENILHPJ, out plane2ChainIndex, out plane2NodeIndex);
			NJJAAKBPFPF.JPGADFPFHHD(NKHEIKNFABK, out plane3ChainIndex, out plane3NodeIndex);
			AJEGMNINPNO(LLKOLAIIBDB: true, OPADFCOKLIM: true);
		}
	}

	protected bool AEFPKKMINHL(Transform AJLOLMHNIPN, IKSolver NJJAAKBPFPF, ref string DKMPBDOFJNA, FBGGNGGLJNB.OIJKDMLHDOL EGGMLHAMKEM = null)
	{
		if (AJLOLMHNIPN == null)
		{
			DKMPBDOFJNA = "IKMappingLimb contains a null reference.";
			EGGMLHAMKEM?.Invoke(DKMPBDOFJNA);
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(AJLOLMHNIPN) == null)
		{
			DKMPBDOFJNA = "IKMappingLimb is referencing to a bone '" + AJLOLMHNIPN.name + "' that does not excist in the Node Chain.";
			EGGMLHAMKEM?.Invoke(DKMPBDOFJNA);
			return false;
		}
		return true;
	}

	public virtual void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
	{
	}

	protected Vector3 ONPCFLBJPBM(Vector3 IFGBNJHLALG, Vector3 PDGHBPFFIJB, float JKGKBGCPPDN)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public IKMapping()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public virtual bool AFFJPPPMDLD(IKSolver NJJAAKBPFPF, ref string DKMPBDOFJNA)
	{
		return true;
	}
}
