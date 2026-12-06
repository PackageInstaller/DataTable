using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/VR IK")]
public class VRIK : IK
{
	[Serializable]
	public class References
	{
		public Transform root;

		public Transform pelvis;

		public Transform spine;

		[Tooltip("Optional")]
		public Transform chest;

		[Tooltip("Optional")]
		public Transform neck;

		public Transform head;

		[Tooltip("Optional")]
		public Transform leftShoulder;

		public Transform leftUpperArm;

		public Transform leftForearm;

		public Transform leftHand;

		[Tooltip("Optional")]
		public Transform rightShoulder;

		public Transform rightUpperArm;

		public Transform rightForearm;

		public Transform rightHand;

		[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
		public Transform leftThigh;

		[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
		public Transform leftCalf;

		[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
		public Transform leftFoot;

		[Tooltip("Optional")]
		public Transform leftToes;

		[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
		public Transform rightThigh;

		[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
		public Transform rightCalf;

		[Tooltip("VRIK also supports legless characters.If you do not wish to use legs, leave all leg references empty.")]
		public Transform rightFoot;

		[Tooltip("Optional")]
		public Transform rightToes;

		public bool isFilled
		{
			get
			{
				if (root == null || pelvis == null || spine == null || head == null || leftUpperArm == null || leftForearm == null || leftHand == null || rightUpperArm == null || rightForearm == null || rightHand == null)
				{
					return false;
				}
				if (leftThigh == null && leftCalf == null && leftFoot == null && rightThigh == null && rightCalf == null && rightFoot == null)
				{
					return true;
				}
				if (leftThigh == null || leftCalf == null || leftFoot == null || rightThigh == null || rightCalf == null || rightFoot == null)
				{
					return false;
				}
				return true;
			}
		}

		public bool isEmpty
		{
			get
			{
				if (root != null || pelvis != null || spine != null || chest != null || neck != null || head != null || leftShoulder != null || leftUpperArm != null || leftForearm != null || leftHand != null || rightShoulder != null || rightUpperArm != null || rightForearm != null || rightHand != null || leftThigh != null || leftCalf != null || leftFoot != null || leftToes != null || rightThigh != null || rightCalf != null || rightFoot != null || rightToes != null)
				{
					return false;
				}
				return true;
			}
		}

		public static bool DEOJMKMEELI(Transform IIHMKDNGOAA, out References OMAPICLAIFM)
		{
			OMAPICLAIFM = new References();
			Animator componentInChildren = IIHMKDNGOAA.GetComponentInChildren<Animator>();
			if (componentInChildren == null || !componentInChildren.isHuman)
			{
				Debug.LogWarning("VRIK needs a Humanoid Animator to auto-detect biped references. Please assign references manually.");
				return false;
			}
			OMAPICLAIFM.root = IIHMKDNGOAA;
			OMAPICLAIFM.pelvis = componentInChildren.GetBoneTransform(HumanBodyBones.Hips);
			OMAPICLAIFM.spine = componentInChildren.GetBoneTransform(HumanBodyBones.Spine);
			OMAPICLAIFM.chest = componentInChildren.GetBoneTransform(HumanBodyBones.Chest);
			OMAPICLAIFM.neck = componentInChildren.GetBoneTransform(HumanBodyBones.Neck);
			OMAPICLAIFM.head = componentInChildren.GetBoneTransform(HumanBodyBones.Head);
			OMAPICLAIFM.leftShoulder = componentInChildren.GetBoneTransform(HumanBodyBones.LeftShoulder);
			OMAPICLAIFM.leftUpperArm = componentInChildren.GetBoneTransform(HumanBodyBones.LeftUpperArm);
			OMAPICLAIFM.leftForearm = componentInChildren.GetBoneTransform(HumanBodyBones.LeftLowerArm);
			OMAPICLAIFM.leftHand = componentInChildren.GetBoneTransform(HumanBodyBones.LeftHand);
			OMAPICLAIFM.rightShoulder = componentInChildren.GetBoneTransform(HumanBodyBones.RightShoulder);
			OMAPICLAIFM.rightUpperArm = componentInChildren.GetBoneTransform(HumanBodyBones.RightUpperArm);
			OMAPICLAIFM.rightForearm = componentInChildren.GetBoneTransform(HumanBodyBones.RightLowerArm);
			OMAPICLAIFM.rightHand = componentInChildren.GetBoneTransform(HumanBodyBones.RightHand);
			OMAPICLAIFM.leftThigh = componentInChildren.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
			OMAPICLAIFM.leftCalf = componentInChildren.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
			OMAPICLAIFM.leftFoot = componentInChildren.GetBoneTransform(HumanBodyBones.LeftFoot);
			OMAPICLAIFM.leftToes = componentInChildren.GetBoneTransform(HumanBodyBones.LeftToes);
			OMAPICLAIFM.rightThigh = componentInChildren.GetBoneTransform(HumanBodyBones.RightUpperLeg);
			OMAPICLAIFM.rightCalf = componentInChildren.GetBoneTransform(HumanBodyBones.RightLowerLeg);
			OMAPICLAIFM.rightFoot = componentInChildren.GetBoneTransform(HumanBodyBones.RightFoot);
			OMAPICLAIFM.rightToes = componentInChildren.GetBoneTransform(HumanBodyBones.RightToes);
			return true;
		}

		public Transform[] CAIAOFOCAED()
		{
			return new Transform[22]
			{
				root, pelvis, spine, chest, neck, head, leftShoulder, leftUpperArm, leftForearm, leftHand,
				rightShoulder, rightUpperArm, rightForearm, rightHand, leftThigh, leftCalf, leftFoot, leftToes, rightThigh, rightCalf,
				rightFoot, rightToes
			};
		}

		public References()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	[Tooltip("Bone mapping. Right-click on the component header and select 'Auto-detect References' of fill in manually if not a Humanoid character. Chest, neck, shoulder and toe bones are optional. VRIK also supports legless characters. If you do not wish to use legs, leave all leg references empty.")]
	[ContextMenuItem("Auto-detect References", "AutoDetectReferences")]
	public References references = new References();

	[Tooltip("The VRIK solver.")]
	public IKSolverVR solver = new IKSolverVR();

	private void EEHMIOOPAGD()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=6Pfx7lYQiIA&feature=youtu.be");
	}

	protected override void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page16.html");
	}

	protected override void MDOINGLALGO()
	{
		if (references.isEmpty)
		{
			DEOJMKMEELI();
		}
		if (references.isFilled)
		{
			solver.BFKEAAKHPGA(references);
		}
		base.MDOINGLALGO();
	}

	public void BMEDCMIAKKI()
	{
		solver.BMEDCMIAKKI(references, MALDGNKABHF: false);
	}

	protected override void PEDJIJHHONO()
	{
		if (references.root != null && references.root.localScale == Vector3.zero)
		{
			Debug.LogError("VRIK Root Transform's scale is zero, can not update VRIK. Make sure you have not calibrated the character to a zero scale.", transform);
			enabled = false;
		}
		else
		{
			base.PEDJIJHHONO();
		}
	}

	protected override void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_v_r_i_k.html");
	}

	public void DEOJMKMEELI()
	{
		References.DEOJMKMEELI(transform, out references);
	}

	public override IKSolver DHGJKKAFHDN()
	{
		return solver;
	}
}
