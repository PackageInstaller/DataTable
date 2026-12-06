using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKMappingBone : IKMapping
{
	public Transform bone;

	[Range(0f, 1f)]
	public float maintainRotationWeight = 1f;

	private BoneMap boneMap = new BoneMap();

	public void JFNAPJILEAK()
	{
		boneMap.JFNAPJILEAK();
	}

	public IKMappingBone()
	{
	}

	public void KGADBPEOJDC()
	{
		boneMap.KLCJMLOLBAG(OPADFCOKLIM: false);
	}

	public override bool AFFJPPPMDLD(IKSolver NJJAAKBPFPF, ref string DKMPBDOFJNA)
	{
		if (!base.AFFJPPPMDLD(NJJAAKBPFPF, ref DKMPBDOFJNA))
		{
			return false;
		}
		if (bone == null)
		{
			DKMPBDOFJNA = "IKMappingBone's bone is null.";
			return false;
		}
		return true;
	}

	public void AAOKGCFKMGK(float AFKODEFKMLP)
	{
		boneMap.IELNAOFGHMF(AFKODEFKMLP * maintainRotationWeight);
	}

	public override void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
	{
		if (boneMap == null)
		{
			boneMap = new BoneMap();
		}
		boneMap.DIJEBFFMCGA(bone, NJJAAKBPFPF);
	}

	public IKMappingBone(Transform AJLOLMHNIPN)
	{
		bone = AJLOLMHNIPN;
	}

	public void APHLDNFAHJM()
	{
		boneMap.NDABDGELDBF();
	}
}
