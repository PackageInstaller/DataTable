using System;
using UnityEngine;

namespace RootMotion.Dynamics;

[Serializable]
public struct BipedRagdollReferences
{
	public Transform root;

	public Transform hips;

	public Transform spine;

	public Transform chest;

	public Transform head;

	public Transform leftUpperLeg;

	public Transform leftLowerLeg;

	public Transform leftFoot;

	public Transform rightUpperLeg;

	public Transform rightLowerLeg;

	public Transform rightFoot;

	public Transform leftUpperArm;

	public Transform leftLowerArm;

	public Transform leftHand;

	public Transform rightUpperArm;

	public Transform rightLowerArm;

	public Transform rightHand;

	public bool IFJABGMAMOB(Transform GIANBBJADPH, bool CPEPMIAKADN = false)
	{
		if (!CPEPMIAKADN && root == GIANBBJADPH)
		{
			return true;
		}
		if (hips == GIANBBJADPH)
		{
			return true;
		}
		if (spine == GIANBBJADPH)
		{
			return true;
		}
		if (chest == GIANBBJADPH)
		{
			return true;
		}
		if (leftUpperLeg == GIANBBJADPH)
		{
			return true;
		}
		if (leftLowerLeg == GIANBBJADPH)
		{
			return true;
		}
		if (leftFoot == GIANBBJADPH)
		{
			return true;
		}
		if (rightUpperLeg == GIANBBJADPH)
		{
			return true;
		}
		if (rightLowerLeg == GIANBBJADPH)
		{
			return true;
		}
		if (rightFoot == GIANBBJADPH)
		{
			return true;
		}
		if (leftUpperArm == GIANBBJADPH)
		{
			return true;
		}
		if (leftLowerArm == GIANBBJADPH)
		{
			return true;
		}
		if (leftHand == GIANBBJADPH)
		{
			return true;
		}
		if (rightUpperArm == GIANBBJADPH)
		{
			return true;
		}
		if (rightLowerArm == GIANBBJADPH)
		{
			return true;
		}
		if (rightHand == GIANBBJADPH)
		{
			return true;
		}
		if (head == GIANBBJADPH)
		{
			return true;
		}
		return false;
	}

	private bool OBOBHLLFGHK(Transform GIANBBJADPH, Transform NMMILDIJDLE)
	{
		if (GIANBBJADPH.parent == NMMILDIJDLE)
		{
			return true;
		}
		if (GIANBBJADPH.parent != null)
		{
			return OBOBHLLFGHK(GIANBBJADPH.parent, NMMILDIJDLE);
		}
		return false;
	}

	public static BipedRagdollReferences GJLAJAHMMLG(BipedReferences NBOBGHDBFMO)
	{
		BipedRagdollReferences result = new BipedRagdollReferences
		{
			root = NBOBGHDBFMO.root,
			hips = NBOBGHDBFMO.pelvis
		};
		if (NBOBGHDBFMO.spine != null && NBOBGHDBFMO.spine.Length != 0)
		{
			result.spine = NBOBGHDBFMO.spine[0];
			if (NBOBGHDBFMO.spine.Length > 1)
			{
				result.chest = NBOBGHDBFMO.spine[NBOBGHDBFMO.spine.Length - 1];
			}
		}
		result.head = NBOBGHDBFMO.head;
		result.leftUpperArm = NBOBGHDBFMO.leftUpperArm;
		result.leftLowerArm = NBOBGHDBFMO.leftForearm;
		result.leftHand = NBOBGHDBFMO.leftHand;
		result.rightUpperArm = NBOBGHDBFMO.rightUpperArm;
		result.rightLowerArm = NBOBGHDBFMO.rightForearm;
		result.rightHand = NBOBGHDBFMO.rightHand;
		result.leftUpperLeg = NBOBGHDBFMO.leftThigh;
		result.leftLowerLeg = NBOBGHDBFMO.leftCalf;
		result.leftFoot = NBOBGHDBFMO.leftFoot;
		result.rightUpperLeg = NBOBGHDBFMO.rightThigh;
		result.rightLowerLeg = NBOBGHDBFMO.rightCalf;
		result.rightFoot = NBOBGHDBFMO.rightFoot;
		return result;
	}

	public bool ACICCCDGLIF(bool DNLHAMPNFKP)
	{
		if (DNLHAMPNFKP && root != null)
		{
			return false;
		}
		if (hips != null || head != null || spine != null || chest != null || leftUpperArm != null || leftLowerArm != null || leftHand != null || rightUpperArm != null || rightLowerArm != null || rightHand != null || leftUpperLeg != null || leftLowerLeg != null || leftFoot != null || rightUpperLeg != null || rightLowerLeg != null || rightFoot != null)
		{
			return false;
		}
		return true;
	}

	public Transform[] PMFKGJNLHIG()
	{
		return new Transform[16]
		{
			hips, spine, chest, head, leftUpperArm, leftLowerArm, leftHand, rightUpperArm, rightLowerArm, rightHand,
			leftUpperLeg, leftLowerLeg, leftFoot, rightUpperLeg, rightLowerLeg, rightFoot
		};
	}

	public bool AFFJPPPMDLD(ref string IHIJNGMLPPK)
	{
		if (root == null || hips == null || head == null || leftUpperArm == null || leftLowerArm == null || leftHand == null || rightUpperArm == null || rightLowerArm == null || rightHand == null || leftUpperLeg == null || leftLowerLeg == null || leftFoot == null || rightUpperLeg == null || rightLowerLeg == null || rightFoot == null)
		{
			IHIJNGMLPPK = "Invalid References, one or more Transforms missing.";
			return false;
		}
		Transform[] array = new Transform[15]
		{
			root, hips, head, leftUpperArm, leftLowerArm, leftHand, rightUpperArm, rightLowerArm, rightHand, leftUpperLeg,
			leftLowerLeg, leftFoot, rightUpperLeg, rightLowerLeg, rightFoot
		};
		for (int i = 1; i < array.Length; i++)
		{
			if (!OBOBHLLFGHK(array[i], root))
			{
				IHIJNGMLPPK = "Invalid References, " + array[i].name + " is not in the Root's hierarchy.";
				return false;
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			for (int k = 0; k < array.Length; k++)
			{
				if (j != k && array[j] == array[k])
				{
					IHIJNGMLPPK = "Invalid References, " + array[j].name + " is represented more than once.";
					return false;
				}
			}
		}
		return true;
	}

	public static BipedRagdollReferences DPHHJHGCJNM(Animator JODIKCJCEIP)
	{
		BipedRagdollReferences result = default;
		if (!JODIKCJCEIP.isHuman)
		{
			return result;
		}
		result.root = JODIKCJCEIP.transform;
		result.hips = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Hips);
		result.spine = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Spine);
		result.chest = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Chest);
		result.head = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Head);
		result.leftUpperArm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftUpperArm);
		result.leftLowerArm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftLowerArm);
		result.leftHand = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftHand);
		result.rightUpperArm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightUpperArm);
		result.rightLowerArm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightLowerArm);
		result.rightHand = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightHand);
		result.leftUpperLeg = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
		result.leftLowerLeg = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
		result.leftFoot = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftFoot);
		result.rightUpperLeg = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightUpperLeg);
		result.rightLowerLeg = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightLowerLeg);
		result.rightFoot = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightFoot);
		return result;
	}
}
