using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKMappingSpine : IKMapping
{
	public Transform[] spineBones;

	public Transform leftUpperArmBone;

	public Transform rightUpperArmBone;

	public Transform leftThighBone;

	public Transform rightThighBone;

	[Range(1f, 3f)]
	public int iterations = 3;

	[Range(0f, 1f)]
	public float twistWeight = 1f;

	private int rootNodeIndex;

	private BoneMap[] spine = new BoneMap[0];

	private BoneMap leftUpperArm = new BoneMap();

	private BoneMap rightUpperArm = new BoneMap();

	private BoneMap leftThigh = new BoneMap();

	private BoneMap rightThigh = new BoneMap();

	private bool useFABRIK;

	public IKMappingSpine()
	{
	}

	public void JFNAPJILEAK()
	{
		for (int i = 0; i < spine.Length; i++)
		{
			spine[i].JFNAPJILEAK();
		}
	}

	private bool JOGIDAIAPLG()
	{
		if (spine.Length > 3)
		{
			return true;
		}
		if (rootNodeIndex != 1)
		{
			return true;
		}
		return false;
	}

	private void IIOOBCBDDNP(Vector3 OPADFCOKLIM)
	{
		spine[0].ikPosition = OPADFCOKLIM;
		for (int i = 1; i < spine.Length; i++)
		{
			spine[i].ikPosition = ONPCFLBJPBM(spine[i].ikPosition, spine[i - 1].ikPosition, spine[i - 1].length);
		}
	}

	public IKMappingSpine(Transform[] CFIOCKGMLAC, Transform IMDCKIILHPJ, Transform KPBBGFMNKPE, Transform OCHFPMKHAAH, Transform NMCMNCOOGCA)
	{
		MNIFFBEPLKJ(CFIOCKGMLAC, IMDCKIILHPJ, KPBBGFMNKPE, OCHFPMKHAAH, NMCMNCOOGCA);
	}

	public override bool AFFJPPPMDLD(IKSolver NJJAAKBPFPF, ref string DKMPBDOFJNA)
	{
		if (!base.AFFJPPPMDLD(NJJAAKBPFPF, ref DKMPBDOFJNA))
		{
			return false;
		}
		Transform[] array = spineBones;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				DKMPBDOFJNA = "Spine bones contains a null reference.";
				return false;
			}
		}
		int num = 0;
		for (int j = 0; j < spineBones.Length; j++)
		{
			if (NJJAAKBPFPF.GNGLOGNENCG(spineBones[j]) != null)
			{
				num++;
			}
		}
		if (num == 0)
		{
			DKMPBDOFJNA = "IKMappingSpine does not contain any nodes.";
			return false;
		}
		if (leftUpperArmBone == null)
		{
			DKMPBDOFJNA = "IKMappingSpine is missing the left upper arm bone.";
			return false;
		}
		if (rightUpperArmBone == null)
		{
			DKMPBDOFJNA = "IKMappingSpine is missing the right upper arm bone.";
			return false;
		}
		if (leftThighBone == null)
		{
			DKMPBDOFJNA = "IKMappingSpine is missing the left thigh bone.";
			return false;
		}
		if (rightThighBone == null)
		{
			DKMPBDOFJNA = "IKMappingSpine is missing the right thigh bone.";
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(leftUpperArmBone) == null)
		{
			DKMPBDOFJNA = "Full Body IK is missing the left upper arm node.";
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(rightUpperArmBone) == null)
		{
			DKMPBDOFJNA = "Full Body IK is missing the right upper arm node.";
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(leftThighBone) == null)
		{
			DKMPBDOFJNA = "Full Body IK is missing the left thigh node.";
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(rightThighBone) == null)
		{
			DKMPBDOFJNA = "Full Body IK is missing the right thigh node.";
			return false;
		}
		return true;
	}

	private void MMBALBEBPED(IKSolverFullBody NJJAAKBPFPF)
	{
		spine[0].PBHPADPMGII();
		spine[0].JHLBCDPDEKD(NJJAAKBPFPF, 1f);
		for (int i = 1; i < spine.Length - 1; i++)
		{
			spine[i].LPGMPBBPICE(spine[i + 1].ikPosition, 1f);
			if (twistWeight > 0f)
			{
				float num = (float)i / ((float)spine.Length - 2f);
				Vector3 solverPosition = NJJAAKBPFPF.HBHPEJABANN(leftUpperArm.chainIndex, leftUpperArm.nodeIndex).solverPosition;
				Vector3 solverPosition2 = NJJAAKBPFPF.HBHPEJABANN(rightUpperArm.chainIndex, rightUpperArm.nodeIndex).solverPosition;
				spine[i].IFINPNMFGOD(solverPosition - solverPosition2, spine[i + 1].ikPosition - spine[i].transform.position, num * twistWeight);
			}
		}
		spine[spine.Length - 1].PBHPADPMGII();
		spine[spine.Length - 1].JHLBCDPDEKD(NJJAAKBPFPF, 1f);
	}

	public override void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
	{
		if (iterations <= 0)
		{
			iterations = 3;
		}
		if (spine == null || spine.Length != spineBones.Length)
		{
			spine = new BoneMap[spineBones.Length];
		}
		rootNodeIndex = -1;
		for (int i = 0; i < spineBones.Length; i++)
		{
			if (spine[i] == null)
			{
				spine[i] = new BoneMap();
			}
			spine[i].DIJEBFFMCGA(spineBones[i], NJJAAKBPFPF);
			if (spine[i].isNodeBone)
			{
				rootNodeIndex = i;
			}
		}
		if (leftUpperArm == null)
		{
			leftUpperArm = new BoneMap();
		}
		if (rightUpperArm == null)
		{
			rightUpperArm = new BoneMap();
		}
		if (leftThigh == null)
		{
			leftThigh = new BoneMap();
		}
		if (rightThigh == null)
		{
			rightThigh = new BoneMap();
		}
		leftUpperArm.DIJEBFFMCGA(leftUpperArmBone, NJJAAKBPFPF);
		rightUpperArm.DIJEBFFMCGA(rightUpperArmBone, NJJAAKBPFPF);
		leftThigh.DIJEBFFMCGA(leftThighBone, NJJAAKBPFPF);
		rightThigh.DIJEBFFMCGA(rightThighBone, NJJAAKBPFPF);
		for (int j = 0; j < spine.Length; j++)
		{
			spine[j].KJFMAGFJALF();
		}
		spine[0].CIEMPFBKIJC(NJJAAKBPFPF, spine[rootNodeIndex].transform, leftThigh.transform, rightThigh.transform);
		for (int k = 0; k < spine.Length - 1; k++)
		{
			spine[k].NJDFOMMNMDG(spine[k + 1]);
			spine[k].EJEDNDKBIEL(spine[k + 1]);
			spine[k].EGNOKKJJPLD(leftUpperArm.transform.position - rightUpperArm.transform.position, spine[k + 1].transform.position - spine[k].transform.position);
		}
		spine[spine.Length - 1].CIEMPFBKIJC(NJJAAKBPFPF, spine[rootNodeIndex].transform, leftUpperArm.transform, rightUpperArm.transform);
		spine[spine.Length - 1].EJEDNDKBIEL(leftUpperArm, rightUpperArm);
		useFABRIK = JOGIDAIAPLG();
	}

	public void MNIFFBEPLKJ(Transform[] CFIOCKGMLAC, Transform IMDCKIILHPJ, Transform KPBBGFMNKPE, Transform OCHFPMKHAAH, Transform NMCMNCOOGCA)
	{
		spineBones = CFIOCKGMLAC;
		leftUpperArmBone = IMDCKIILHPJ;
		rightUpperArmBone = KPBBGFMNKPE;
		leftThighBone = OCHFPMKHAAH;
		rightThighBone = NMCMNCOOGCA;
	}

	public void KGADBPEOJDC()
	{
		for (int i = 0; i < spine.Length; i++)
		{
			spine[i].KLCJMLOLBAG(i == 0 || i == spine.Length - 1);
		}
	}

	public void IJOPIOHFDJN(Vector3 OPADFCOKLIM)
	{
		spine[spineBones.Length - 1].ikPosition = OPADFCOKLIM;
		for (int num = spine.Length - 2; num > -1; num--)
		{
			spine[num].ikPosition = ONPCFLBJPBM(spine[num].ikPosition, spine[num + 1].ikPosition, spine[num].length);
		}
	}

	public void AAOKGCFKMGK(IKSolverFullBody NJJAAKBPFPF)
	{
		Vector3 vector = spine[0].DFAOBKODAKJ(NJJAAKBPFPF);
		Vector3 solverPosition = NJJAAKBPFPF.HBHPEJABANN(spine[rootNodeIndex].chainIndex, spine[rootNodeIndex].nodeIndex).solverPosition;
		Vector3 vector2 = spine[spine.Length - 1].DFAOBKODAKJ(NJJAAKBPFPF);
		if (useFABRIK)
		{
			Vector3 vector3 = NJJAAKBPFPF.HBHPEJABANN(spine[rootNodeIndex].chainIndex, spine[rootNodeIndex].nodeIndex).solverPosition - spine[rootNodeIndex].transform.position;
			for (int i = 0; i < spine.Length; i++)
			{
				spine[i].ikPosition = spine[i].transform.position + vector3;
			}
			for (int j = 0; j < iterations; j++)
			{
				IJOPIOHFDJN(vector2);
				IIOOBCBDDNP(vector);
				spine[rootNodeIndex].ikPosition = solverPosition;
			}
		}
		else
		{
			spine[0].ikPosition = vector;
			spine[rootNodeIndex].ikPosition = solverPosition;
		}
		spine[spine.Length - 1].ikPosition = vector2;
		MMBALBEBPED(NJJAAKBPFPF);
	}

	public void APHLDNFAHJM()
	{
		spine[0].AJEGMNINPNO(LLKOLAIIBDB: true, OPADFCOKLIM: true);
		for (int i = 0; i < spine.Length - 1; i++)
		{
			spine[i].NJDFOMMNMDG(spine[i + 1]);
			spine[i].EJEDNDKBIEL(spine[i + 1]);
			spine[i].EGNOKKJJPLD(leftUpperArm.transform.position - rightUpperArm.transform.position, spine[i + 1].transform.position - spine[i].transform.position);
		}
		spine[spine.Length - 1].AJEGMNINPNO(LLKOLAIIBDB: true, OPADFCOKLIM: true);
		spine[spine.Length - 1].EJEDNDKBIEL(leftUpperArm, rightUpperArm);
	}
}
