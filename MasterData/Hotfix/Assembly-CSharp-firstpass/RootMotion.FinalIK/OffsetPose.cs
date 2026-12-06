using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class OffsetPose : MonoBehaviour
{
	[Serializable]
	public class EffectorLink
	{
		public FullBodyBipedEffector effector;

		public Vector3 offset;

		public Vector3 pin;

		public Vector3 pinWeight;

		public EffectorLink()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD, Quaternion LLKOLAIIBDB)
		{
			NJJAAKBPFPF.MFLOGMKLINF(effector).positionOffset += LLKOLAIIBDB * offset * HKBKMKOIBMD;
			Vector3 vector = NJJAAKBPFPF.PJAAFIACCHN().position + LLKOLAIIBDB * pin - NJJAAKBPFPF.MFLOGMKLINF(effector).bone.position;
			Vector3 vector2 = pinWeight * Mathf.Abs(HKBKMKOIBMD);
			NJJAAKBPFPF.MFLOGMKLINF(effector).positionOffset = new Vector3(Mathf.Lerp(NJJAAKBPFPF.MFLOGMKLINF(effector).positionOffset.x, vector.x, vector2.x), Mathf.Lerp(NJJAAKBPFPF.MFLOGMKLINF(effector).positionOffset.y, vector.y, vector2.y), Mathf.Lerp(NJJAAKBPFPF.MFLOGMKLINF(effector).positionOffset.z, vector.z, vector2.z));
		}
	}

	public EffectorLink[] effectorLinks = new EffectorLink[0];

	public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD)
	{
		for (int i = 0; i < effectorLinks.Length; i++)
		{
			effectorLinks[i].KHHAIAPMDAF(NJJAAKBPFPF, HKBKMKOIBMD, NJJAAKBPFPF.PJAAFIACCHN().rotation);
		}
	}

	public void KHHAIAPMDAF(IKSolverFullBodyBiped NJJAAKBPFPF, float HKBKMKOIBMD, Quaternion LLKOLAIIBDB)
	{
		for (int i = 0; i < effectorLinks.Length; i++)
		{
			effectorLinks[i].KHHAIAPMDAF(NJJAAKBPFPF, HKBKMKOIBMD, LLKOLAIIBDB);
		}
	}
}
