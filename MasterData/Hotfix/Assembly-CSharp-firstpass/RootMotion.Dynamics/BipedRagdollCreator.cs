using System;
using UnityEngine;

namespace RootMotion.Dynamics;

[HelpURL("https://www.youtube.com/watch?v=y-luLRVmL7E&index=1&list=PLVxSIA1OaTOuE2SB9NUbckQ9r2hTg4mvL")]
[AddComponentMenu("Scripts/RootMotion.Dynamics/Ragdoll Manager/Biped Ragdoll Creator")]
public class BipedRagdollCreator : RagdollCreator
{
	[Serializable]
	public struct Options
	{
		public float weight;

		[Header("Optional Bones")]
		public bool spine;

		public bool chest;

		public bool hands;

		public bool feet;

		[Header("Joints")]
		public JointType joints;

		public float jointRange;

		[Header("Colliders")]
		public float colliderLengthOverlap;

		public ColliderType torsoColliders;

		public ColliderType headCollider;

		public ColliderType armColliders;

		public ColliderType handColliders;

		public ColliderType legColliders;

		public ColliderType footColliders;

		public static Options Default => new Options
		{
			weight = 75f,
			colliderLengthOverlap = 0.1f,
			jointRange = 1f,
			chest = true,
			headCollider = ColliderType.Capsule,
			armColliders = ColliderType.Capsule,
			hands = true,
			handColliders = ColliderType.Capsule,
			legColliders = ColliderType.Capsule,
			feet = true
		};
	}

	public bool canBuild;

	public BipedRagdollReferences references;

	public Options options = Options.Default;

	public static Options CKAACPLPCCC(BipedRagdollReferences JEOBKKJDPFE)
	{
		Options result = Options.Default;
		if (JEOBKKJDPFE.spine == null)
		{
			result.spine = false;
		}
		if (JEOBKKJDPFE.chest == null)
		{
			result.chest = false;
		}
		if (result.chest && Vector3.Dot(JEOBKKJDPFE.root.up, JEOBKKJDPFE.chest.position - BMFGMFEHAGO(JEOBKKJDPFE)) > 0f)
		{
			result.chest = false;
			if (JEOBKKJDPFE.spine != null)
			{
				result.spine = true;
			}
		}
		return result;
	}

	private static void ECCKPOGADFJ(BipedRagdollReferences JEOBKKJDPFE, Options EGDBNFCGDDA)
	{
		Vector3 vector = NBMGJODFFCP(JEOBKKJDPFE);
		if (JEOBKKJDPFE.spine == null)
		{
			EGDBNFCGDDA.spine = false;
		}
		if (JEOBKKJDPFE.chest == null)
		{
			EGDBNFCGDDA.chest = false;
		}
		Vector3 kDLKCPPGNFK = JEOBKKJDPFE.rightUpperArm.position - JEOBKKJDPFE.leftUpperArm.position;
		float magnitude = kDLKCPPGNFK.magnitude;
		float nOHMKLIMAOP = 0.6f;
		Vector3 vector2 = JEOBKKJDPFE.hips.position;
		float num = Vector3.Distance(JEOBKKJDPFE.head.position, JEOBKKJDPFE.root.position);
		if (Vector3.Distance(JEOBKKJDPFE.hips.position, JEOBKKJDPFE.root.position) < num * 0.2f)
		{
			vector2 = Vector3.Lerp(JEOBKKJDPFE.leftUpperLeg.position, JEOBKKJDPFE.rightUpperLeg.position, 0.5f);
		}
		Vector3 vector3;
		if (EGDBNFCGDDA.spine)
		{
			vector3 = JEOBKKJDPFE.spine.position;
		}
		else
		{
			vector3 = (EGDBNFCGDDA.chest ? JEOBKKJDPFE.chest.position : vector);
		}
		vector2 += (vector2 - vector) * 0.1f;
		float fGCMPAFPBJP = ((EGDBNFCGDDA.spine || EGDBNFCGDDA.chest) ? (magnitude * 0.8f) : magnitude);
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.hips, vector2, vector3, EGDBNFCGDDA.torsoColliders, EGDBNFCGDDA.colliderLengthOverlap, fGCMPAFPBJP, nOHMKLIMAOP, kDLKCPPGNFK);
		if (EGDBNFCGDDA.spine)
		{
			Vector3 jNLDMJGCKEP = vector3;
			vector3 = (EGDBNFCGDDA.chest ? JEOBKKJDPFE.chest.position : vector);
			float fGCMPAFPBJP2 = (EGDBNFCGDDA.chest ? (magnitude * 0.75f) : magnitude);
			RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.spine, jNLDMJGCKEP, vector3, EGDBNFCGDDA.torsoColliders, EGDBNFCGDDA.colliderLengthOverlap, fGCMPAFPBJP2, nOHMKLIMAOP, kDLKCPPGNFK);
		}
		if (EGDBNFCGDDA.chest)
		{
			Vector3 jNLDMJGCKEP2 = vector3;
			vector3 = vector;
			RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.chest, jNLDMJGCKEP2, vector3, EGDBNFCGDDA.torsoColliders, EGDBNFCGDDA.colliderLengthOverlap, magnitude, nOHMKLIMAOP, kDLKCPPGNFK);
		}
		Vector3 vector4 = vector3;
		Vector3 vector5 = vector4 + (vector4 - vector2) * 0.45f;
		Vector3 onNormal = JEOBKKJDPFE.head.TransformVector(GKNJDNFJFOM.FGEIKKHLOJJ(JEOBKKJDPFE.head, vector5 - vector4));
		vector5 = vector4 + Vector3.Project(vector5 - vector4, onNormal).normalized * (vector5 - vector4).magnitude;
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.head, vector4, vector5, EGDBNFCGDDA.headCollider, EGDBNFCGDDA.colliderLengthOverlap, Vector3.Distance(vector4, vector5) * 0.8f);
		float num2 = 0.4f;
		float num3 = Vector3.Distance(JEOBKKJDPFE.leftUpperArm.position, JEOBKKJDPFE.leftLowerArm.position) * num2;
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.leftUpperArm, JEOBKKJDPFE.leftUpperArm.position, JEOBKKJDPFE.leftLowerArm.position, EGDBNFCGDDA.armColliders, EGDBNFCGDDA.colliderLengthOverlap, num3);
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.leftLowerArm, JEOBKKJDPFE.leftLowerArm.position, JEOBKKJDPFE.leftHand.position, EGDBNFCGDDA.armColliders, EGDBNFCGDDA.colliderLengthOverlap, num3 * 0.9f);
		float num4 = Vector3.Distance(JEOBKKJDPFE.rightUpperArm.position, JEOBKKJDPFE.rightLowerArm.position) * num2;
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.rightUpperArm, JEOBKKJDPFE.rightUpperArm.position, JEOBKKJDPFE.rightLowerArm.position, EGDBNFCGDDA.armColliders, EGDBNFCGDDA.colliderLengthOverlap, num4);
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.rightLowerArm, JEOBKKJDPFE.rightLowerArm.position, JEOBKKJDPFE.rightHand.position, EGDBNFCGDDA.armColliders, EGDBNFCGDDA.colliderLengthOverlap, num4 * 0.9f);
		float num5 = 0.3f;
		float num6 = Vector3.Distance(JEOBKKJDPFE.leftUpperLeg.position, JEOBKKJDPFE.leftLowerLeg.position) * num5;
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.leftUpperLeg, JEOBKKJDPFE.leftUpperLeg.position, JEOBKKJDPFE.leftLowerLeg.position, EGDBNFCGDDA.legColliders, EGDBNFCGDDA.colliderLengthOverlap, num6);
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.leftLowerLeg, JEOBKKJDPFE.leftLowerLeg.position, JEOBKKJDPFE.leftFoot.position, EGDBNFCGDDA.legColliders, EGDBNFCGDDA.colliderLengthOverlap, num6 * 0.9f);
		float num7 = Vector3.Distance(JEOBKKJDPFE.rightUpperLeg.position, JEOBKKJDPFE.rightLowerLeg.position) * num5;
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.rightUpperLeg, JEOBKKJDPFE.rightUpperLeg.position, JEOBKKJDPFE.rightLowerLeg.position, EGDBNFCGDDA.legColliders, EGDBNFCGDDA.colliderLengthOverlap, num7);
		RagdollCreator.IDBOODGIGAB(JEOBKKJDPFE.rightLowerLeg, JEOBKKJDPFE.rightLowerLeg.position, JEOBKKJDPFE.rightFoot.position, EGDBNFCGDDA.legColliders, EGDBNFCGDDA.colliderLengthOverlap, num7 * 0.9f);
		if (EGDBNFCGDDA.hands)
		{
			HGKCDKKOGJD(JEOBKKJDPFE.leftHand, JEOBKKJDPFE.leftLowerArm, JEOBKKJDPFE.root, EGDBNFCGDDA);
			HGKCDKKOGJD(JEOBKKJDPFE.rightHand, JEOBKKJDPFE.rightLowerArm, JEOBKKJDPFE.root, EGDBNFCGDDA);
		}
		if (EGDBNFCGDDA.feet)
		{
			LIIMFGPGBAP(JEOBKKJDPFE.leftFoot, JEOBKKJDPFE.leftLowerLeg, JEOBKKJDPFE.leftUpperLeg, JEOBKKJDPFE.root, EGDBNFCGDDA);
			LIIMFGPGBAP(JEOBKKJDPFE.rightFoot, JEOBKKJDPFE.rightLowerLeg, JEOBKKJDPFE.rightUpperLeg, JEOBKKJDPFE.root, EGDBNFCGDDA);
		}
	}

	private static void FOOKJBHOEFG(BipedRagdollReferences JEOBKKJDPFE, Options BPHHALPPCME)
	{
		int num = 3;
		if (JEOBKKJDPFE.spine == null)
		{
			BPHHALPPCME.spine = false;
			num--;
		}
		if (JEOBKKJDPFE.chest == null)
		{
			BPHHALPPCME.chest = false;
			num--;
		}
		float num2 = 0.508f / (float)num;
		float num3 = 0.0732f;
		float num4 = 0.027f;
		float num5 = 0.016f;
		float num6 = 0.0066f;
		float num7 = 0.0988f;
		float num8 = 0.0465f;
		float num9 = 0.0145f;
		JEOBKKJDPFE.hips.GetComponent<Rigidbody>().mass = num2 * BPHHALPPCME.weight;
		if (BPHHALPPCME.spine)
		{
			JEOBKKJDPFE.spine.GetComponent<Rigidbody>().mass = num2 * BPHHALPPCME.weight;
		}
		if (BPHHALPPCME.chest)
		{
			JEOBKKJDPFE.chest.GetComponent<Rigidbody>().mass = num2 * BPHHALPPCME.weight;
		}
		JEOBKKJDPFE.head.GetComponent<Rigidbody>().mass = num3 * BPHHALPPCME.weight;
		JEOBKKJDPFE.leftUpperArm.GetComponent<Rigidbody>().mass = num4 * BPHHALPPCME.weight;
		JEOBKKJDPFE.rightUpperArm.GetComponent<Rigidbody>().mass = JEOBKKJDPFE.leftUpperArm.GetComponent<Rigidbody>().mass;
		JEOBKKJDPFE.leftLowerArm.GetComponent<Rigidbody>().mass = num5 * BPHHALPPCME.weight;
		JEOBKKJDPFE.rightLowerArm.GetComponent<Rigidbody>().mass = JEOBKKJDPFE.leftLowerArm.GetComponent<Rigidbody>().mass;
		if (BPHHALPPCME.hands)
		{
			JEOBKKJDPFE.leftHand.GetComponent<Rigidbody>().mass = num6 * BPHHALPPCME.weight;
			JEOBKKJDPFE.rightHand.GetComponent<Rigidbody>().mass = JEOBKKJDPFE.leftHand.GetComponent<Rigidbody>().mass;
		}
		JEOBKKJDPFE.leftUpperLeg.GetComponent<Rigidbody>().mass = num7 * BPHHALPPCME.weight;
		JEOBKKJDPFE.rightUpperLeg.GetComponent<Rigidbody>().mass = JEOBKKJDPFE.leftUpperLeg.GetComponent<Rigidbody>().mass;
		JEOBKKJDPFE.leftLowerLeg.GetComponent<Rigidbody>().mass = num8 * BPHHALPPCME.weight;
		JEOBKKJDPFE.rightLowerLeg.GetComponent<Rigidbody>().mass = JEOBKKJDPFE.leftLowerLeg.GetComponent<Rigidbody>().mass;
		if (BPHHALPPCME.feet)
		{
			JEOBKKJDPFE.leftFoot.GetComponent<Rigidbody>().mass = num9 * BPHHALPPCME.weight;
			JEOBKKJDPFE.rightFoot.GetComponent<Rigidbody>().mass = JEOBKKJDPFE.leftFoot.GetComponent<Rigidbody>().mass;
		}
	}

	private static Vector3 BMFGMFEHAGO(BipedRagdollReferences JEOBKKJDPFE)
	{
		return Vector3.Lerp(JEOBKKJDPFE.leftUpperArm.position, JEOBKKJDPFE.rightUpperArm.position, 0.5f);
	}

	private static void HGKCDKKOGJD(Transform MFCBCEADHPJ, Transform EMGMLJGNDGK, Transform IIHMKDNGOAA, Options EGDBNFCGDDA)
	{
		Vector3 onNormal = MFCBCEADHPJ.TransformVector(GKNJDNFJFOM.KFMCCLDMGFN(MFCBCEADHPJ, LADFEDJDNOD(MFCBCEADHPJ, EMGMLJGNDGK.position)));
		Vector3 vector = MFCBCEADHPJ.position - (EMGMLJGNDGK.position - MFCBCEADHPJ.position) * 0.75f;
		vector = MFCBCEADHPJ.position + Vector3.Project(vector - MFCBCEADHPJ.position, onNormal).normalized * (vector - MFCBCEADHPJ.position).magnitude;
		RagdollCreator.IDBOODGIGAB(MFCBCEADHPJ, MFCBCEADHPJ.position, vector, EGDBNFCGDDA.handColliders, EGDBNFCGDDA.colliderLengthOverlap, Vector3.Distance(vector, MFCBCEADHPJ.position) * 0.5f);
	}

	private void DNBLJGGKKKP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private static void MKGDKOADDEB(Transform PNIELJMJDDF, Transform JCCCJEAEHCB, Transform OJDHCJHCAAJ, Transform FHDBLHCPBDL, Transform IIHMKDNGOAA, Vector3 MNGFCGIAJII, JointType EKMFIAIGHAF, FIPEBGEBNIE.OCEBNNDAFOH CIMFDKFBINK, FIPEBGEBNIE.OCEBNNDAFOH EHNGFCIHKHI, FIPEBGEBNIE.OCEBNNDAFOH KDDJLJCAEEO)
	{
		Quaternion localRotation = JCCCJEAEHCB.localRotation;
		JCCCJEAEHCB.rotation = Quaternion.FromToRotation(JCCCJEAEHCB.rotation * (OJDHCJHCAAJ.position - JCCCJEAEHCB.position), MNGFCGIAJII) * JCCCJEAEHCB.rotation;
		Vector3 normalized = (OJDHCJHCAAJ.position - JCCCJEAEHCB.position).normalized;
		Vector3 normalized2 = (FHDBLHCPBDL.position - OJDHCJHCAAJ.position).normalized;
		Vector3 cJAAAFNEDEI = -Vector3.Cross(normalized, normalized2);
		float num = Vector3.Angle(normalized, normalized2);
		bool flag = Mathf.Abs(Vector3.Dot(normalized, IIHMKDNGOAA.up)) > 0.5f;
		float num2 = (flag ? 100f : 1f);
		if (num < 0.01f * num2)
		{
			if (flag)
			{
				cJAAAFNEDEI = ((Vector3.Dot(normalized, IIHMKDNGOAA.up) > 0f) ? IIHMKDNGOAA.right : (-IIHMKDNGOAA.right));
			}
			else
			{
				cJAAAFNEDEI = ((Vector3.Dot(normalized, IIHMKDNGOAA.right) > 0f) ? IIHMKDNGOAA.up : (-IIHMKDNGOAA.up));
			}
		}
		RagdollCreator.KHFNBOPAMGP(new FIPEBGEBNIE(JCCCJEAEHCB.GetComponent<Rigidbody>(), PNIELJMJDDF.GetComponent<Rigidbody>(), OJDHCJHCAAJ, cJAAAFNEDEI, CIMFDKFBINK, EKMFIAIGHAF));
		RagdollCreator.KHFNBOPAMGP(new FIPEBGEBNIE(OJDHCJHCAAJ.GetComponent<Rigidbody>(), JCCCJEAEHCB.GetComponent<Rigidbody>(), FHDBLHCPBDL, cJAAAFNEDEI, new FIPEBGEBNIE.OCEBNNDAFOH(EHNGFCIHKHI.DDMLAKHFFGG - num, EHNGFCIHKHI.OAAEOBJFKEG - num, EHNGFCIHKHI.BOAMNHMMGNJ, EHNGFCIHKHI.LBMPANLEOEP), EKMFIAIGHAF));
		if (FHDBLHCPBDL.GetComponent<Rigidbody>() != null)
		{
			RagdollCreator.KHFNBOPAMGP(new FIPEBGEBNIE(FHDBLHCPBDL.GetComponent<Rigidbody>(), OJDHCJHCAAJ.GetComponent<Rigidbody>(), null, cJAAAFNEDEI, KDDJLJCAEEO, EKMFIAIGHAF));
		}
		JCCCJEAEHCB.localRotation = localRotation;
	}

	private static Vector3 NBMGJODFFCP(BipedRagdollReferences JEOBKKJDPFE)
	{
		return Vector3.Lerp(BMFGMFEHAGO(JEOBKKJDPFE), JEOBKKJDPFE.head.position, 0.5f);
	}

	private void IAJOOEPBCPK()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/page1.html");
	}

	private static void LIIMFGPGBAP(Transform EPHLMOAEEOJ, Transform PKIBLOHFPFO, Transform DNNCNJDEJHC, Transform IIHMKDNGOAA, Options EGDBNFCGDDA)
	{
		float magnitude = (DNNCNJDEJHC.position - EPHLMOAEEOJ.position).magnitude;
		Vector3 onNormal = EPHLMOAEEOJ.TransformVector(GKNJDNFJFOM.KFMCCLDMGFN(EPHLMOAEEOJ, LADFEDJDNOD(EPHLMOAEEOJ, EPHLMOAEEOJ.position + IIHMKDNGOAA.forward) + IIHMKDNGOAA.forward * magnitude * 0.2f));
		Vector3 vector = EPHLMOAEEOJ.position + IIHMKDNGOAA.forward * magnitude * 0.25f;
		vector = EPHLMOAEEOJ.position + Vector3.Project(vector - EPHLMOAEEOJ.position, onNormal).normalized * (vector - EPHLMOAEEOJ.position).magnitude;
		float num = Vector3.Distance(vector, EPHLMOAEEOJ.position) * 0.5f;
		Vector3 position = EPHLMOAEEOJ.position;
		Vector3 vector2 = ((Vector3.Dot(IIHMKDNGOAA.up, EPHLMOAEEOJ.position - IIHMKDNGOAA.position) < 0f) ? Vector3.zero : Vector3.Project(position - IIHMKDNGOAA.up * num * 0.5f - IIHMKDNGOAA.position, IIHMKDNGOAA.up));
		Vector3 vector3 = vector - position;
		position -= vector3 * 0.2f;
		RagdollCreator.IDBOODGIGAB(EPHLMOAEEOJ, position - vector2, vector - vector2, EGDBNFCGDDA.footColliders, EGDBNFCGDDA.colliderLengthOverlap, num);
	}

	private static void EJBINGLJFID(BipedRagdollReferences JEOBKKJDPFE, Options BPHHALPPCME)
	{
		if (JEOBKKJDPFE.spine == null)
		{
			BPHHALPPCME.spine = false;
		}
		if (JEOBKKJDPFE.chest == null)
		{
			BPHHALPPCME.chest = false;
		}
		float dDMLAKHFFGG = -30f * BPHHALPPCME.jointRange;
		float oAAEOBJFKEG = 10f * BPHHALPPCME.jointRange;
		float bOAMNHMMGNJ = 25f * BPHHALPPCME.jointRange;
		float lBMPANLEOEP = 25f * BPHHALPPCME.jointRange;
		Rigidbody component = JEOBKKJDPFE.hips.GetComponent<Rigidbody>();
		Transform iIFNEBFEMAN;
		if (BPHHALPPCME.spine)
		{
			iIFNEBFEMAN = JEOBKKJDPFE.spine;
		}
		else
		{
			iIFNEBFEMAN = (BPHHALPPCME.chest ? JEOBKKJDPFE.chest : JEOBKKJDPFE.head);
		}
		RagdollCreator.KHFNBOPAMGP(new FIPEBGEBNIE(component, null, iIFNEBFEMAN, JEOBKKJDPFE.root.right, new FIPEBGEBNIE.OCEBNNDAFOH(0f, 0f, 0f, 0f), BPHHALPPCME.joints));
		if (BPHHALPPCME.spine)
		{
			RagdollCreator.KHFNBOPAMGP(new FIPEBGEBNIE(JEOBKKJDPFE.spine.GetComponent<Rigidbody>(), JEOBKKJDPFE.hips.GetComponent<Rigidbody>(), BPHHALPPCME.chest ? JEOBKKJDPFE.chest : JEOBKKJDPFE.head, JEOBKKJDPFE.root.right, new FIPEBGEBNIE.OCEBNNDAFOH(dDMLAKHFFGG, oAAEOBJFKEG, bOAMNHMMGNJ, lBMPANLEOEP), BPHHALPPCME.joints));
		}
		if (BPHHALPPCME.chest)
		{
			RagdollCreator.KHFNBOPAMGP(new FIPEBGEBNIE(JEOBKKJDPFE.chest.GetComponent<Rigidbody>(), BPHHALPPCME.spine ? JEOBKKJDPFE.spine.GetComponent<Rigidbody>() : JEOBKKJDPFE.hips.GetComponent<Rigidbody>(), JEOBKKJDPFE.head, JEOBKKJDPFE.root.right, new FIPEBGEBNIE.OCEBNNDAFOH(dDMLAKHFFGG, oAAEOBJFKEG, bOAMNHMMGNJ, lBMPANLEOEP), BPHHALPPCME.joints));
		}
		Transform transform;
		if (BPHHALPPCME.chest)
		{
			transform = JEOBKKJDPFE.chest;
		}
		else
		{
			transform = (BPHHALPPCME.spine ? JEOBKKJDPFE.spine : JEOBKKJDPFE.hips);
		}
		RagdollCreator.KHFNBOPAMGP(new FIPEBGEBNIE(JEOBKKJDPFE.head.GetComponent<Rigidbody>(), transform.GetComponent<Rigidbody>(), null, JEOBKKJDPFE.root.right, new FIPEBGEBNIE.OCEBNNDAFOH(-30f, 30f, 30f, 85f), BPHHALPPCME.joints));
		FIPEBGEBNIE.OCEBNNDAFOH cIMFDKFBINK = new FIPEBGEBNIE.OCEBNNDAFOH(-35f * BPHHALPPCME.jointRange, 120f * BPHHALPPCME.jointRange, 85f * BPHHALPPCME.jointRange, 45f * BPHHALPPCME.jointRange);
		FIPEBGEBNIE.OCEBNNDAFOH eHNGFCIHKHI = new FIPEBGEBNIE.OCEBNNDAFOH(0f, 140f * BPHHALPPCME.jointRange, 10f * BPHHALPPCME.jointRange, 45f * BPHHALPPCME.jointRange);
		FIPEBGEBNIE.OCEBNNDAFOH kDDJLJCAEEO = new FIPEBGEBNIE.OCEBNNDAFOH(-50f * BPHHALPPCME.jointRange, 50f * BPHHALPPCME.jointRange, 50f * BPHHALPPCME.jointRange, 25f * BPHHALPPCME.jointRange);
		MKGDKOADDEB(transform, JEOBKKJDPFE.leftUpperArm, JEOBKKJDPFE.leftLowerArm, JEOBKKJDPFE.leftHand, JEOBKKJDPFE.root, -JEOBKKJDPFE.root.right, BPHHALPPCME.joints, cIMFDKFBINK, eHNGFCIHKHI, kDDJLJCAEEO);
		MKGDKOADDEB(transform, JEOBKKJDPFE.rightUpperArm, JEOBKKJDPFE.rightLowerArm, JEOBKKJDPFE.rightHand, JEOBKKJDPFE.root, JEOBKKJDPFE.root.right, BPHHALPPCME.joints, cIMFDKFBINK, eHNGFCIHKHI, kDDJLJCAEEO);
		FIPEBGEBNIE.OCEBNNDAFOH cIMFDKFBINK2 = new FIPEBGEBNIE.OCEBNNDAFOH(-120f * BPHHALPPCME.jointRange, 35f * BPHHALPPCME.jointRange, 85f * BPHHALPPCME.jointRange, 45f * BPHHALPPCME.jointRange);
		FIPEBGEBNIE.OCEBNNDAFOH eHNGFCIHKHI2 = new FIPEBGEBNIE.OCEBNNDAFOH(0f, 140f * BPHHALPPCME.jointRange, 10f * BPHHALPPCME.jointRange, 45f * BPHHALPPCME.jointRange);
		FIPEBGEBNIE.OCEBNNDAFOH kDDJLJCAEEO2 = new FIPEBGEBNIE.OCEBNNDAFOH(-50f * BPHHALPPCME.jointRange, 50f * BPHHALPPCME.jointRange, 50f * BPHHALPPCME.jointRange, 25f * BPHHALPPCME.jointRange);
		MKGDKOADDEB(JEOBKKJDPFE.hips, JEOBKKJDPFE.leftUpperLeg, JEOBKKJDPFE.leftLowerLeg, JEOBKKJDPFE.leftFoot, JEOBKKJDPFE.root, -JEOBKKJDPFE.root.up, BPHHALPPCME.joints, cIMFDKFBINK2, eHNGFCIHKHI2, kDDJLJCAEEO2);
		MKGDKOADDEB(JEOBKKJDPFE.hips, JEOBKKJDPFE.rightUpperLeg, JEOBKKJDPFE.rightLowerLeg, JEOBKKJDPFE.rightFoot, JEOBKKJDPFE.root, -JEOBKKJDPFE.root.up, BPHHALPPCME.joints, cIMFDKFBINK2, eHNGFCIHKHI2, kDDJLJCAEEO2);
	}

	public static bool BGNIJOBOMCD(BipedRagdollReferences JEOBKKJDPFE)
	{
		Transform[] array = JEOBKKJDPFE.PMFKGJNLHIG();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].GetComponent<Rigidbody>() != null)
			{
				return false;
			}
		}
		return true;
	}

	public static void BIJKPIJGFAA(BipedRagdollReferences JEOBKKJDPFE)
	{
		Transform[] array = JEOBKKJDPFE.PMFKGJNLHIG();
		for (int i = 0; i < array.Length; i++)
		{
			RagdollCreator.CDIKDHBJBCJ(array[i]);
		}
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/class_root_motion_1_1_dynamics_1_1_biped_ragdoll_creator.html#details");
	}

	public static void CPHAJOBJLKL(BipedRagdollReferences JEOBKKJDPFE, Options EGDBNFCGDDA)
	{
		string IHIJNGMLPPK = string.Empty;
		if (!JEOBKKJDPFE.AFFJPPPMDLD(ref IHIJNGMLPPK))
		{
			Debug.LogWarning(IHIJNGMLPPK);
			return;
		}
		RagdollCreator.KGMHJINBNED(JEOBKKJDPFE.root);
		ECCKPOGADFJ(JEOBKKJDPFE, EGDBNFCGDDA);
		FOOKJBHOEFG(JEOBKKJDPFE, EGDBNFCGDDA);
		EJBINGLJFID(JEOBKKJDPFE, EGDBNFCGDDA);
	}

	private static Vector3 LADFEDJDNOD(Transform GIANBBJADPH, Vector3 HHENFOPAKGD)
	{
		if (GIANBBJADPH.childCount == 0)
		{
			return HHENFOPAKGD;
		}
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < GIANBBJADPH.childCount; i++)
		{
			zero += GIANBBJADPH.GetChild(i).position;
		}
		return zero / GIANBBJADPH.childCount;
	}
}
