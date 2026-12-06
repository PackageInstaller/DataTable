using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKMappingLimb : IKMapping
{
	[Serializable]
	public enum BoneMapType
	{
		Parent,
		Bone1,
		Bone2,
		Bone3
	}

	public Transform parentBone;

	public Transform bone1;

	public Transform bone2;

	public Transform bone3;

	[Range(0f, 1f)]
	public float maintainRotationWeight;

	[Range(0f, 1f)]
	public float weight = 1f;

	[NonSerialized]
	public bool updatePlaneRotations = true;

	private BoneMap boneMapParent = new BoneMap();

	private BoneMap boneMap1 = new BoneMap();

	private BoneMap boneMap2 = new BoneMap();

	private BoneMap boneMap3 = new BoneMap();

	public void AAOKGCFKMGK(IKSolverFullBody NJJAAKBPFPF, bool BDAJPKMHDKK)
	{
		if (weight <= 0f)
		{
			return;
		}
		if (BDAJPKMHDKK)
		{
			if (parentBone != null)
			{
				boneMapParent.LPGMPBBPICE(NJJAAKBPFPF.HBHPEJABANN(boneMap1.chainIndex, boneMap1.nodeIndex).solverPosition, weight);
			}
			boneMap1.NJIFNDCAGOI(NJJAAKBPFPF, weight);
		}
		boneMap1.JHLBCDPDEKD(NJJAAKBPFPF, weight);
		boneMap2.JHLBCDPDEKD(NJJAAKBPFPF, weight);
		boneMap3.IELNAOFGHMF(maintainRotationWeight * weight * NJJAAKBPFPF.IKPositionWeight);
		boneMap3.NILCJKANINE(NJJAAKBPFPF, weight);
	}

	public override bool AFFJPPPMDLD(IKSolver NJJAAKBPFPF, ref string DKMPBDOFJNA)
	{
		if (!base.AFFJPPPMDLD(NJJAAKBPFPF, ref DKMPBDOFJNA))
		{
			return false;
		}
		if (!AEFPKKMINHL(bone1, NJJAAKBPFPF, ref DKMPBDOFJNA))
		{
			return false;
		}
		if (!AEFPKKMINHL(bone2, NJJAAKBPFPF, ref DKMPBDOFJNA))
		{
			return false;
		}
		if (!AEFPKKMINHL(bone3, NJJAAKBPFPF, ref DKMPBDOFJNA))
		{
			return false;
		}
		return true;
	}

	public IKMappingLimb(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, Transform CMFJDHMENJE = null)
	{
		MNIFFBEPLKJ(JCCCJEAEHCB, OJDHCJHCAAJ, FHDBLHCPBDL, CMFJDHMENJE);
	}

	public IKMappingLimb()
	{
	}

	public BoneMap AEEPCHGCDFG(BoneMapType PDLAHDADPOI)
	{
		switch (PDLAHDADPOI)
		{
		case BoneMapType.Parent:
			if (parentBone == null)
			{
				FBGGNGGLJNB.CMHFCBLMKEL("This limb does not have a parent (shoulder) bone", bone1);
			}
			return boneMapParent;
		case BoneMapType.Bone1:
			return boneMap1;
		case BoneMapType.Bone2:
			return boneMap2;
		default:
			return boneMap3;
		}
	}

	public override void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
	{
		if (boneMapParent == null)
		{
			boneMapParent = new BoneMap();
		}
		if (boneMap1 == null)
		{
			boneMap1 = new BoneMap();
		}
		if (boneMap2 == null)
		{
			boneMap2 = new BoneMap();
		}
		if (boneMap3 == null)
		{
			boneMap3 = new BoneMap();
		}
		if (parentBone != null)
		{
			boneMapParent.DIJEBFFMCGA(parentBone, NJJAAKBPFPF);
		}
		boneMap1.DIJEBFFMCGA(bone1, NJJAAKBPFPF);
		boneMap2.DIJEBFFMCGA(bone2, NJJAAKBPFPF);
		boneMap3.DIJEBFFMCGA(bone3, NJJAAKBPFPF);
		boneMap1.CIEMPFBKIJC(NJJAAKBPFPF, boneMap1.transform, boneMap2.transform, boneMap3.transform);
		boneMap2.CIEMPFBKIJC(NJJAAKBPFPF, boneMap2.transform, boneMap3.transform, boneMap1.transform);
		if (parentBone != null)
		{
			boneMapParent.EJEDNDKBIEL(boneMap1);
		}
	}

	public void KGADBPEOJDC()
	{
		if (parentBone != null)
		{
			boneMapParent.KLCJMLOLBAG(OPADFCOKLIM: false);
		}
		boneMap1.KLCJMLOLBAG(OPADFCOKLIM: true);
		boneMap2.KLCJMLOLBAG(OPADFCOKLIM: false);
		boneMap3.KLCJMLOLBAG(OPADFCOKLIM: false);
	}

	public void APHLDNFAHJM()
	{
		boneMap1.AJEGMNINPNO(updatePlaneRotations, OPADFCOKLIM: true);
		boneMap2.AJEGMNINPNO(updatePlaneRotations, OPADFCOKLIM: false);
		weight = Mathf.Clamp(weight, 0f, 1f);
		boneMap3.NDABDGELDBF();
	}

	public void JFNAPJILEAK()
	{
		if (parentBone != null)
		{
			boneMapParent.JFNAPJILEAK();
		}
		boneMap1.JFNAPJILEAK();
		boneMap2.JFNAPJILEAK();
		boneMap3.JFNAPJILEAK();
	}

	public void MNIFFBEPLKJ(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, Transform CMFJDHMENJE = null)
	{
		bone1 = JCCCJEAEHCB;
		bone2 = OJDHCJHCAAJ;
		bone3 = FHDBLHCPBDL;
		parentBone = CMFJDHMENJE;
	}

	public void HNGHAGEKLGD(Vector3 BBJOKEPIFPG, Vector3 DHHCEHOOIHH)
	{
		boneMap1.defaultLocalTargetRotation = Quaternion.Inverse(Quaternion.Inverse(bone1.rotation) * Quaternion.LookRotation(bone2.position - bone1.position, bone1.rotation * -BBJOKEPIFPG));
		boneMap2.defaultLocalTargetRotation = Quaternion.Inverse(Quaternion.Inverse(bone2.rotation) * Quaternion.LookRotation(bone3.position - bone2.position, bone2.rotation * -DHHCEHOOIHH));
	}
}
