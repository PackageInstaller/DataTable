using System;
using UnityEngine;

namespace RootMotion;

[Serializable]
public class BipedReferences
{
	public struct GJNIBMONFNG(bool GLMKFGJLFGP, bool MBAOIOJEAHE)
	{
		public bool GLMKFGJLFGP = GLMKFGJLFGP;

		public bool MBAOIOJEAHE = MBAOIOJEAHE;

		public static GJNIBMONFNG KFEPNBEHGIC => new GJNIBMONFNG(GLMKFGJLFGP: true, MBAOIOJEAHE: true);
	}

	public Transform root;

	public Transform pelvis;

	public Transform leftThigh;

	public Transform leftCalf;

	public Transform leftFoot;

	public Transform rightThigh;

	public Transform rightCalf;

	public Transform rightFoot;

	public Transform leftUpperArm;

	public Transform leftForearm;

	public Transform leftHand;

	public Transform rightUpperArm;

	public Transform rightForearm;

	public Transform rightHand;

	public Transform head;

	public Transform[] spine = new Transform[0];

	public Transform[] eyes = new Transform[0];

	public virtual bool isFilled
	{
		get
		{
			if (root == null)
			{
				return false;
			}
			if (pelvis == null)
			{
				return false;
			}
			if (leftThigh == null || leftCalf == null || leftFoot == null)
			{
				return false;
			}
			if (rightThigh == null || rightCalf == null || rightFoot == null)
			{
				return false;
			}
			if (leftUpperArm == null || leftForearm == null || leftHand == null)
			{
				return false;
			}
			if (rightUpperArm == null || rightForearm == null || rightHand == null)
			{
				return false;
			}
			Transform[] array = spine;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == null)
				{
					return false;
				}
			}
			array = eyes;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == null)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool isEmpty => ACICCCDGLIF(JBEINJIHCJA: true);

	private static void KEMEHHNKBCC(ref Transform[] MNDEJEILIJC, Transform PPJGFEAOAKE)
	{
		if (!(PPJGFEAOAKE == null))
		{
			Array.Resize(ref MNDEJEILIJC, MNDEJEILIJC.Length + 1);
			MNDEJEILIJC[MNDEJEILIJC.Length - 1] = PPJGFEAOAKE;
		}
	}

	public static void DDGFGDCBKKC(ref BipedReferences OMAPICLAIFM, Transform IIHMKDNGOAA, GJNIBMONFNG JPIKDLGIFDF)
	{
		if (OMAPICLAIFM == null)
		{
			OMAPICLAIFM = new BipedReferences();
		}
		Transform[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Transform>();
		GMOKDJIBLAE(PKMMBDNDJEC.BoneType.Arm, PKMMBDNDJEC.BoneSide.Left, ref OMAPICLAIFM.leftUpperArm, ref OMAPICLAIFM.leftForearm, ref OMAPICLAIFM.leftHand, componentsInChildren);
		GMOKDJIBLAE(PKMMBDNDJEC.BoneType.Arm, PKMMBDNDJEC.BoneSide.Right, ref OMAPICLAIFM.rightUpperArm, ref OMAPICLAIFM.rightForearm, ref OMAPICLAIFM.rightHand, componentsInChildren);
		GMOKDJIBLAE(PKMMBDNDJEC.BoneType.Leg, PKMMBDNDJEC.BoneSide.Left, ref OMAPICLAIFM.leftThigh, ref OMAPICLAIFM.leftCalf, ref OMAPICLAIFM.leftFoot, componentsInChildren);
		GMOKDJIBLAE(PKMMBDNDJEC.BoneType.Leg, PKMMBDNDJEC.BoneSide.Right, ref OMAPICLAIFM.rightThigh, ref OMAPICLAIFM.rightCalf, ref OMAPICLAIFM.rightFoot, componentsInChildren);
		OMAPICLAIFM.head = PKMMBDNDJEC.AIJDBFHKCBJ(componentsInChildren, PKMMBDNDJEC.BoneType.Head, PKMMBDNDJEC.BoneSide.Center);
		OMAPICLAIFM.pelvis = PKMMBDNDJEC.KDEJGFEIAAP(componentsInChildren, PKMMBDNDJEC.EEGEHJJIGOL);
		if ((OMAPICLAIFM.pelvis == null || !GCLKFHLGHLF.INBCCJFFEMA(OMAPICLAIFM.leftThigh, OMAPICLAIFM.pelvis)) && OMAPICLAIFM.leftThigh != null)
		{
			OMAPICLAIFM.pelvis = OMAPICLAIFM.leftThigh.parent;
		}
		if (OMAPICLAIFM.leftUpperArm != null && OMAPICLAIFM.rightUpperArm != null && OMAPICLAIFM.pelvis != null && OMAPICLAIFM.leftThigh != null)
		{
			Transform transform = GCLKFHLGHLF.EPJKGLJMPHB(OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.rightUpperArm);
			if (transform != null)
			{
				Transform[] GNCIPBELLEF = new Transform[1] { transform };
				GCLKFHLGHLF.JEFCJDMPKFK(GNCIPBELLEF[0], OMAPICLAIFM.pelvis, ref GNCIPBELLEF);
				OMAPICLAIFM.spine = new Transform[0];
				for (int num = GNCIPBELLEF.Length - 1; num > -1; num--)
				{
					if (KPFBJJLEPIP(GNCIPBELLEF[num], ref OMAPICLAIFM, JPIKDLGIFDF))
					{
						Array.Resize(ref OMAPICLAIFM.spine, OMAPICLAIFM.spine.Length + 1);
						OMAPICLAIFM.spine[OMAPICLAIFM.spine.Length - 1] = GNCIPBELLEF[num];
					}
				}
				if (OMAPICLAIFM.head == null)
				{
					for (int i = 0; i < transform.childCount; i++)
					{
						Transform child = transform.GetChild(i);
						if (!GCLKFHLGHLF.OIIIDBMMENN(child, OMAPICLAIFM.leftUpperArm) && !GCLKFHLGHLF.OIIIDBMMENN(child, OMAPICLAIFM.rightUpperArm))
						{
							OMAPICLAIFM.head = child;
							break;
						}
					}
				}
			}
		}
		Transform[] array = PKMMBDNDJEC.HJDJBHJDOHN(PKMMBDNDJEC.BoneType.Eye, componentsInChildren);
		OMAPICLAIFM.eyes = new Transform[0];
		if (!JPIKDLGIFDF.MBAOIOJEAHE)
		{
			return;
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (CLPPMFELEGP(array[j], ref OMAPICLAIFM, JPIKDLGIFDF))
			{
				Array.Resize(ref OMAPICLAIFM.eyes, OMAPICLAIFM.eyes.Length + 1);
				OMAPICLAIFM.eyes[OMAPICLAIFM.eyes.Length - 1] = array[j];
			}
		}
	}

	private static float MBNBHMPLEOG(Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Quaternion LLKOLAIIBDB)
	{
		return (Quaternion.Inverse(LLKOLAIIBDB) * (DHJCDCCAMOA - MMDAOCFNNBE)).y;
	}

	private static bool GIKDOJGFPMJ(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, ref string HKNMKFBHNHA)
	{
		if (Vector3.Cross(OJDHCJHCAAJ.position - JCCCJEAEHCB.position, FHDBLHCPBDL.position - JCCCJEAEHCB.position) == Vector3.zero)
		{
			HKNMKFBHNHA = "BipedReferences limb is completely stretched out in the initial pose. IK solver can not calculate the default bend plane for the limb. Please make sure you character's limbs are at least slightly bent in the initial pose. First bone: " + JCCCJEAEHCB.name + ", second bone: " + OJDHCJHCAAJ.name + ".";
			return true;
		}
		return false;
	}

	private static bool LEJIALHJLEE(Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, ref string MMIMCGDGAMJ)
	{
		if (JCCCJEAEHCB == null)
		{
			MMIMCGDGAMJ = "Bone 1 of a BipedReferences limb is null.";
			return true;
		}
		if (OJDHCJHCAAJ == null)
		{
			MMIMCGDGAMJ = "Bone 2 of a BipedReferences limb is null.";
			return true;
		}
		if (FHDBLHCPBDL == null)
		{
			MMIMCGDGAMJ = "Bone 3 of a BipedReferences limb is null.";
			return true;
		}
		UnityEngine.Object[] iIMDABNHAKL = new Transform[3] { JCCCJEAEHCB, OJDHCJHCAAJ, FHDBLHCPBDL };
		Transform transform = (Transform)GCLKFHLGHLF.HMOCKAJEFGD(iIMDABNHAKL);
		if (transform != null)
		{
			MMIMCGDGAMJ = transform.name + " is represented multiple times in the same BipedReferences limb.";
			return true;
		}
		if (OJDHCJHCAAJ.position == JCCCJEAEHCB.position)
		{
			MMIMCGDGAMJ = "Second bone's position equals first bone's position in the biped's limb.";
			return true;
		}
		if (FHDBLHCPBDL.position == OJDHCJHCAAJ.position)
		{
			MMIMCGDGAMJ = "Third bone's position equals second bone's position in the biped's limb.";
			return true;
		}
		if (!GCLKFHLGHLF.NNALEPLCMOB(new Transform[3] { JCCCJEAEHCB, OJDHCJHCAAJ, FHDBLHCPBDL }))
		{
			MMIMCGDGAMJ = "BipedReferences limb hierarchy is invalid. Bone transforms in a limb do not belong to the same ancestry. Please make sure the bones are parented to each other. Bones: " + JCCCJEAEHCB.name + ", " + OJDHCJHCAAJ.name + ", " + FHDBLHCPBDL.name;
			return true;
		}
		return false;
	}

	public static bool CLHMKFEJPID(BipedReferences OMAPICLAIFM, ref string MMIMCGDGAMJ)
	{
		if (!OMAPICLAIFM.isFilled)
		{
			MMIMCGDGAMJ = "BipedReferences contains one or more missing Transforms.";
			return true;
		}
		if (LEJIALHJLEE(OMAPICLAIFM.leftThigh, OMAPICLAIFM.leftCalf, OMAPICLAIFM.leftFoot, ref MMIMCGDGAMJ))
		{
			return true;
		}
		if (LEJIALHJLEE(OMAPICLAIFM.rightThigh, OMAPICLAIFM.rightCalf, OMAPICLAIFM.rightFoot, ref MMIMCGDGAMJ))
		{
			return true;
		}
		if (LEJIALHJLEE(OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.leftForearm, OMAPICLAIFM.leftHand, ref MMIMCGDGAMJ))
		{
			return true;
		}
		if (LEJIALHJLEE(OMAPICLAIFM.rightUpperArm, OMAPICLAIFM.rightForearm, OMAPICLAIFM.rightHand, ref MMIMCGDGAMJ))
		{
			return true;
		}
		if (LEBMKGFCCIM(OMAPICLAIFM, ref MMIMCGDGAMJ))
		{
			return true;
		}
		if (IHKHPLKLBKP(OMAPICLAIFM, ref MMIMCGDGAMJ))
		{
			return true;
		}
		return false;
	}

	private static bool BONAPBGPJMK(BipedReferences OMAPICLAIFM, ref string HKNMKFBHNHA)
	{
		Vector3 vector = OMAPICLAIFM.rightHand.position - OMAPICLAIFM.leftHand.position;
		Vector3 vector2 = OMAPICLAIFM.rightFoot.position - OMAPICLAIFM.leftFoot.position;
		float num = Vector3.Dot(vector.normalized, OMAPICLAIFM.root.right);
		float num2 = Vector3.Dot(vector2.normalized, OMAPICLAIFM.root.right);
		if (num < 0f || num2 < 0f)
		{
			HKNMKFBHNHA = "Biped does not seem to be facing it's forward axis. Please make sure that in the initial pose the character is facing towards the positive Z axis of the Biped root gameobject.";
			return true;
		}
		return false;
	}

	private static bool KFADFDLJEBM(BipedReferences OMAPICLAIFM, ref string HKNMKFBHNHA)
	{
		return false;
	}

	private static bool IHKHPLKLBKP(BipedReferences OMAPICLAIFM, ref string MMIMCGDGAMJ)
	{
		if (OMAPICLAIFM.eyes.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < OMAPICLAIFM.eyes.Length; i++)
		{
			if (OMAPICLAIFM.eyes[i] == null)
			{
				MMIMCGDGAMJ = "BipedReferences eye bone at index " + i + " is null.";
				return true;
			}
		}
		UnityEngine.Object[] iIMDABNHAKL = OMAPICLAIFM.eyes;
		Transform transform = (Transform)GCLKFHLGHLF.HMOCKAJEFGD(iIMDABNHAKL);
		if (transform != null)
		{
			MMIMCGDGAMJ = transform.name + " is represented multiple times in BipedReferences eyes.";
			return true;
		}
		return false;
	}

	private static bool KPFBJJLEPIP(Transform AJLOLMHNIPN, ref BipedReferences OMAPICLAIFM, GJNIBMONFNG JPIKDLGIFDF)
	{
		if (AJLOLMHNIPN == OMAPICLAIFM.root)
		{
			return false;
		}
		if (AJLOLMHNIPN == OMAPICLAIFM.leftThigh.parent && !JPIKDLGIFDF.GLMKFGJLFGP)
		{
			return false;
		}
		if (OMAPICLAIFM.pelvis != null)
		{
			if (AJLOLMHNIPN == OMAPICLAIFM.pelvis)
			{
				return false;
			}
			if (GCLKFHLGHLF.INBCCJFFEMA(OMAPICLAIFM.pelvis, AJLOLMHNIPN))
			{
				return false;
			}
		}
		return true;
	}

	public virtual bool ACICCCDGLIF(bool JBEINJIHCJA)
	{
		if (JBEINJIHCJA && root != null)
		{
			return false;
		}
		if (pelvis != null || head != null)
		{
			return false;
		}
		if (leftThigh != null || leftCalf != null || leftFoot != null)
		{
			return false;
		}
		if (rightThigh != null || rightCalf != null || rightFoot != null)
		{
			return false;
		}
		if (leftUpperArm != null || leftForearm != null || leftHand != null)
		{
			return false;
		}
		if (rightUpperArm != null || rightForearm != null || rightHand != null)
		{
			return false;
		}
		Transform[] array = spine;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				return false;
			}
		}
		array = eyes;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				return false;
			}
		}
		return true;
	}

	private static bool HIMPPFHLKCP(BipedReferences OMAPICLAIFM, ref string HKNMKFBHNHA)
	{
		return false;
	}

	private static bool OJJEOOMJDEL(Transform AJLOLMHNIPN, Transform FLNPGNGJAPM)
	{
		if (FLNPGNGJAPM.parent != null && FLNPGNGJAPM.parent == AJLOLMHNIPN)
		{
			return false;
		}
		if (GCLKFHLGHLF.INBCCJFFEMA(FLNPGNGJAPM, AJLOLMHNIPN))
		{
			return false;
		}
		return true;
	}

	public virtual bool IFJABGMAMOB(Transform GIANBBJADPH, bool CPEPMIAKADN = false)
	{
		if (!CPEPMIAKADN && root == GIANBBJADPH)
		{
			return true;
		}
		if (pelvis == GIANBBJADPH)
		{
			return true;
		}
		if (leftThigh == GIANBBJADPH)
		{
			return true;
		}
		if (leftCalf == GIANBBJADPH)
		{
			return true;
		}
		if (leftFoot == GIANBBJADPH)
		{
			return true;
		}
		if (rightThigh == GIANBBJADPH)
		{
			return true;
		}
		if (rightCalf == GIANBBJADPH)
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
		if (leftForearm == GIANBBJADPH)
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
		if (rightForearm == GIANBBJADPH)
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
		Transform[] array = spine;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == GIANBBJADPH)
			{
				return true;
			}
		}
		array = eyes;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == GIANBBJADPH)
			{
				return true;
			}
		}
		return false;
	}

	private static bool JBOKJLCMGII(BipedReferences OMAPICLAIFM, ref string HKNMKFBHNHA)
	{
		if (OMAPICLAIFM.head == null)
		{
			return false;
		}
		float num = MBNBHMPLEOG(OMAPICLAIFM.head.position, OMAPICLAIFM.leftFoot.position, OMAPICLAIFM.root.rotation);
		if (MBNBHMPLEOG(OMAPICLAIFM.root.position, OMAPICLAIFM.leftFoot.position, OMAPICLAIFM.root.rotation) / num > 0.2f)
		{
			HKNMKFBHNHA = "Biped's root Transform's position should be at ground level relative to the character (at the character's feet not at it's pelvis).";
			return true;
		}
		return false;
	}

	public static void OKPIGNKPFCE(ref BipedReferences OMAPICLAIFM, Animator JODIKCJCEIP, GJNIBMONFNG JPIKDLGIFDF)
	{
		if (OMAPICLAIFM == null)
		{
			OMAPICLAIFM = new BipedReferences();
		}
		if (!(JODIKCJCEIP == null) && JODIKCJCEIP.isHuman)
		{
			OMAPICLAIFM.spine = new Transform[0];
			OMAPICLAIFM.eyes = new Transform[0];
			OMAPICLAIFM.head = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Head);
			OMAPICLAIFM.leftThigh = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
			OMAPICLAIFM.leftCalf = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
			OMAPICLAIFM.leftFoot = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftFoot);
			OMAPICLAIFM.rightThigh = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightUpperLeg);
			OMAPICLAIFM.rightCalf = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightLowerLeg);
			OMAPICLAIFM.rightFoot = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightFoot);
			OMAPICLAIFM.leftUpperArm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftUpperArm);
			OMAPICLAIFM.leftForearm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftLowerArm);
			OMAPICLAIFM.leftHand = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftHand);
			OMAPICLAIFM.rightUpperArm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightUpperArm);
			OMAPICLAIFM.rightForearm = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightLowerArm);
			OMAPICLAIFM.rightHand = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightHand);
			OMAPICLAIFM.pelvis = JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Hips);
			KEMEHHNKBCC(ref OMAPICLAIFM.spine, JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Spine));
			KEMEHHNKBCC(ref OMAPICLAIFM.spine, JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Chest));
			if (OMAPICLAIFM.leftUpperArm != null && !OJJEOOMJDEL(JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Neck), OMAPICLAIFM.leftUpperArm))
			{
				KEMEHHNKBCC(ref OMAPICLAIFM.spine, JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Neck));
			}
			if (JPIKDLGIFDF.MBAOIOJEAHE)
			{
				KEMEHHNKBCC(ref OMAPICLAIFM.eyes, JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftEye));
				KEMEHHNKBCC(ref OMAPICLAIFM.eyes, JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightEye));
			}
		}
	}

	private static bool LEBMKGFCCIM(BipedReferences OMAPICLAIFM, ref string MMIMCGDGAMJ)
	{
		if (OMAPICLAIFM.spine.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < OMAPICLAIFM.spine.Length; i++)
		{
			if (OMAPICLAIFM.spine[i] == null)
			{
				MMIMCGDGAMJ = "BipedReferences spine bone at index " + i + " is null.";
				return true;
			}
		}
		UnityEngine.Object[] iIMDABNHAKL = OMAPICLAIFM.spine;
		Transform transform = (Transform)GCLKFHLGHLF.HMOCKAJEFGD(iIMDABNHAKL);
		if (transform != null)
		{
			MMIMCGDGAMJ = transform.name + " is represented multiple times in BipedReferences spine.";
			return true;
		}
		if (!GCLKFHLGHLF.NNALEPLCMOB(OMAPICLAIFM.spine))
		{
			MMIMCGDGAMJ = "BipedReferences spine hierarchy is invalid. Bone transforms in the spine do not belong to the same ancestry. Please make sure the bones are parented to each other.";
			return true;
		}
		for (int j = 0; j < OMAPICLAIFM.spine.Length; j++)
		{
			bool flag = false;
			if (j == 0 && OMAPICLAIFM.spine[j].position == OMAPICLAIFM.pelvis.position)
			{
				flag = true;
			}
			if (j != 0 && OMAPICLAIFM.spine.Length > 1 && OMAPICLAIFM.spine[j].position == OMAPICLAIFM.spine[j - 1].position)
			{
				flag = true;
			}
			if (flag)
			{
				MMIMCGDGAMJ = "Biped's spine bone nr " + j + " position is the same as it's parent spine/pelvis bone's position. Please remove this bone from the spine.";
				return true;
			}
		}
		return false;
	}

	private static bool CLPPMFELEGP(Transform AJLOLMHNIPN, ref BipedReferences OMAPICLAIFM, GJNIBMONFNG JPIKDLGIFDF)
	{
		if (OMAPICLAIFM.head != null && !GCLKFHLGHLF.INBCCJFFEMA(AJLOLMHNIPN, OMAPICLAIFM.head))
		{
			return false;
		}
		if (AJLOLMHNIPN.GetComponent<SkinnedMeshRenderer>() != null)
		{
			return false;
		}
		return true;
	}

	public static bool DEOJMKMEELI(ref BipedReferences OMAPICLAIFM, Transform IIHMKDNGOAA, GJNIBMONFNG JPIKDLGIFDF)
	{
		if (OMAPICLAIFM == null)
		{
			OMAPICLAIFM = new BipedReferences();
		}
		OMAPICLAIFM.root = IIHMKDNGOAA;
		Animator component = IIHMKDNGOAA.GetComponent<Animator>();
		if (component != null && component.isHuman)
		{
			OKPIGNKPFCE(ref OMAPICLAIFM, component, JPIKDLGIFDF);
			return true;
		}
		DDGFGDCBKKC(ref OMAPICLAIFM, IIHMKDNGOAA, JPIKDLGIFDF);
		FBGGNGGLJNB.CLKMPNNGKDJ = false;
		if (!OMAPICLAIFM.isFilled)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("BipedReferences contains one or more missing Transforms.", IIHMKDNGOAA, JLNGPLPGIEM: true);
			return false;
		}
		string MMIMCGDGAMJ = "";
		if (CLHMKFEJPID(OMAPICLAIFM, ref MMIMCGDGAMJ))
		{
			FBGGNGGLJNB.CMHFCBLMKEL(MMIMCGDGAMJ, OMAPICLAIFM.root, JLNGPLPGIEM: true);
			return false;
		}
		if (OHPBJIFBCNK(OMAPICLAIFM, ref MMIMCGDGAMJ))
		{
			FBGGNGGLJNB.CMHFCBLMKEL(MMIMCGDGAMJ, OMAPICLAIFM.root, JLNGPLPGIEM: true);
		}
		return true;
	}

	public static bool OHPBJIFBCNK(BipedReferences OMAPICLAIFM, ref string HKNMKFBHNHA)
	{
		if (GIKDOJGFPMJ(OMAPICLAIFM.leftThigh, OMAPICLAIFM.leftCalf, OMAPICLAIFM.leftFoot, ref HKNMKFBHNHA))
		{
			return true;
		}
		if (GIKDOJGFPMJ(OMAPICLAIFM.rightThigh, OMAPICLAIFM.rightCalf, OMAPICLAIFM.rightFoot, ref HKNMKFBHNHA))
		{
			return true;
		}
		if (GIKDOJGFPMJ(OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.leftForearm, OMAPICLAIFM.leftHand, ref HKNMKFBHNHA))
		{
			return true;
		}
		if (GIKDOJGFPMJ(OMAPICLAIFM.rightUpperArm, OMAPICLAIFM.rightForearm, OMAPICLAIFM.rightHand, ref HKNMKFBHNHA))
		{
			return true;
		}
		if (HIMPPFHLKCP(OMAPICLAIFM, ref HKNMKFBHNHA))
		{
			return true;
		}
		if (KFADFDLJEBM(OMAPICLAIFM, ref HKNMKFBHNHA))
		{
			return true;
		}
		if (JBOKJLCMGII(OMAPICLAIFM, ref HKNMKFBHNHA))
		{
			return true;
		}
		if (BONAPBGPJMK(OMAPICLAIFM, ref HKNMKFBHNHA))
		{
			return true;
		}
		return false;
	}

	private static void GMOKDJIBLAE(PKMMBDNDJEC.BoneType KCHNFGCFAOM, PKMMBDNDJEC.BoneSide JGPDCOODGFP, ref Transform JLJDBGHGAPP, ref Transform EOJIOBHHGMP, ref Transform HCCIDPBNPJM, Transform[] NINHNGHMLKN)
	{
		Transform[] array = PKMMBDNDJEC.OPACFNDLHHA(KCHNFGCFAOM, JGPDCOODGFP, NINHNGHMLKN);
		if (array.Length >= 3)
		{
			if (array.Length == 3)
			{
				JLJDBGHGAPP = array[0];
				EOJIOBHHGMP = array[1];
				HCCIDPBNPJM = array[2];
			}
			if (array.Length > 3)
			{
				JLJDBGHGAPP = array[0];
				EOJIOBHHGMP = array[2];
				HCCIDPBNPJM = array[array.Length - 1];
			}
		}
	}
}
