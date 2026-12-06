using System;
using UnityEngine;

namespace RootMotion.Dynamics;

public abstract class RagdollCreator : MonoBehaviour
{
	[Serializable]
	public enum ColliderType
	{
		Box,
		Capsule
	}

	[Serializable]
	public enum JointType
	{
		Configurable,
		Character
	}

	[Serializable]
	public enum Direction
	{
		X,
		Y,
		Z
	}

	public struct FIPEBGEBNIE(Rigidbody BJGFAKLLEGD, Rigidbody FEKMEMEBNDK, Transform IIFNEBFEMAN, Vector3 CJAAAFNEDEI, FIPEBGEBNIE.OCEBNNDAFOH LCJLMKKNLKN, JointType PAPJDGEPNMB)
	{
		public struct OCEBNNDAFOH(float DDMLAKHFFGG, float OAAEOBJFKEG, float BOAMNHMMGNJ, float LBMPANLEOEP)
		{
			public float DDMLAKHFFGG = DDMLAKHFFGG;

			public float OAAEOBJFKEG = OAAEOBJFKEG;

			public float BOAMNHMMGNJ = BOAMNHMMGNJ;

			public float LBMPANLEOEP = LBMPANLEOEP;
		}

		public Rigidbody BJGFAKLLEGD = BJGFAKLLEGD;

		public Rigidbody FEKMEMEBNDK = FEKMEMEBNDK;

		public Transform IIFNEBFEMAN = IIFNEBFEMAN;

		public Vector3 CJAAAFNEDEI = CJAAAFNEDEI;

		public OCEBNNDAFOH LCJLMKKNLKN = LCJLMKKNLKN;

		public JointType PAPJDGEPNMB = PAPJDGEPNMB;
	}

	protected static Vector3 AHJBAEMPFDJ(Transform PPJGFEAOAKE, Vector3 NPGHEPHNCFE)
	{
		NPGHEPHNCFE = NPGHEPHNCFE.normalized;
		float f = Vector3.Dot(NPGHEPHNCFE, PPJGFEAOAKE.right);
		float f2 = Vector3.Dot(NPGHEPHNCFE, PPJGFEAOAKE.up);
		float f3 = Vector3.Dot(NPGHEPHNCFE, PPJGFEAOAKE.forward);
		float num = Mathf.Abs(f);
		float num2 = Mathf.Abs(f2);
		float num3 = Mathf.Abs(f3);
		Vector3 vector = Vector3.right;
		if (num2 > num && num2 > num3)
		{
			vector = Vector3.up;
		}
		if (num3 > num && num3 > num2)
		{
			vector = Vector3.forward;
		}
		if (Vector3.Dot(NPGHEPHNCFE, PPJGFEAOAKE.rotation * vector) < 0f)
		{
			vector = -vector;
		}
		return vector;
	}

	protected static void IDBOODGIGAB(Transform GIANBBJADPH, Vector3 JNLDMJGCKEP, Vector3 EGOOMCHELHO, ColliderType PGIEENGDCNI, float EGKCDEEFCDF, float FGCMPAFPBJP, float NOHMKLIMAOP, Vector3 KDLKCPPGNFK)
	{
		if (PGIEENGDCNI == ColliderType.Capsule)
		{
			IDBOODGIGAB(GIANBBJADPH, JNLDMJGCKEP, EGOOMCHELHO, PGIEENGDCNI, EGKCDEEFCDF, FGCMPAFPBJP * NOHMKLIMAOP);
			return;
		}
		Vector3 mAFGBGEHLBJ = EGOOMCHELHO - JNLDMJGCKEP;
		float num = mAFGBGEHLBJ.magnitude * (1f + EGKCDEEFCDF);
		Vector3 vector = GKNJDNFJFOM.FGEIKKHLOJJ(GIANBBJADPH, mAFGBGEHLBJ);
		Vector3 vector2 = GKNJDNFJFOM.FGEIKKHLOJJ(GIANBBJADPH, KDLKCPPGNFK);
		if (vector2 == vector)
		{
			Debug.LogWarning("Width axis = height axis on " + GIANBBJADPH.name, GIANBBJADPH);
			vector2 = new Vector3(vector.y, vector.z, vector.x);
		}
		GIANBBJADPH.gameObject.AddComponent<Rigidbody>();
		Vector3 vector3 = Vector3.Scale(vector, new Vector3(num, num, num));
		Vector3 vector4 = Vector3.Scale(vector2, new Vector3(FGCMPAFPBJP, FGCMPAFPBJP, FGCMPAFPBJP));
		Vector3 vector5 = vector3 + vector4;
		if (vector5.x == 0f)
		{
			vector5.x = FGCMPAFPBJP * NOHMKLIMAOP;
		}
		if (vector5.y == 0f)
		{
			vector5.y = FGCMPAFPBJP * NOHMKLIMAOP;
		}
		if (vector5.z == 0f)
		{
			vector5.z = FGCMPAFPBJP * NOHMKLIMAOP;
		}
		BoxCollider boxCollider = GIANBBJADPH.gameObject.AddComponent<BoxCollider>();
		boxCollider.size = vector5 / HHFNJMEMPFF(GIANBBJADPH);
		boxCollider.center = GIANBBJADPH.InverseTransformPoint(Vector3.Lerp(JNLDMJGCKEP, EGOOMCHELHO, 0.5f));
	}

	protected static void CDIKDHBJBCJ(Transform PPJGFEAOAKE)
	{
		if (PPJGFEAOAKE == null)
		{
			return;
		}
		Collider[] components = PPJGFEAOAKE.GetComponents<Collider>();
		foreach (Collider collider in components)
		{
			if (collider != null && !collider.isTrigger)
			{
				UnityEngine.Object.DestroyImmediate(collider);
			}
		}
		Joint component = PPJGFEAOAKE.GetComponent<Joint>();
		if (component != null)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
		Rigidbody component2 = PPJGFEAOAKE.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			UnityEngine.Object.DestroyImmediate(component2);
		}
	}

	protected static void IDBOODGIGAB(Transform GIANBBJADPH, Vector3 JNLDMJGCKEP, Vector3 EGOOMCHELHO, ColliderType PGIEENGDCNI, float EGKCDEEFCDF, float FGCMPAFPBJP)
	{
		Vector3 mAFGBGEHLBJ = EGOOMCHELHO - JNLDMJGCKEP;
		float num = mAFGBGEHLBJ.magnitude * (1f + EGKCDEEFCDF);
		Vector3 vector = GKNJDNFJFOM.FGEIKKHLOJJ(GIANBBJADPH, mAFGBGEHLBJ);
		GIANBBJADPH.gameObject.AddComponent<Rigidbody>();
		float num2 = HHFNJMEMPFF(GIANBBJADPH);
		switch (PGIEENGDCNI)
		{
		case ColliderType.Capsule:
		{
			CapsuleCollider capsuleCollider = GIANBBJADPH.gameObject.AddComponent<CapsuleCollider>();
			capsuleCollider.height = Mathf.Abs(num / num2);
			capsuleCollider.radius = Mathf.Abs(FGCMPAFPBJP * 0.75f / num2);
			capsuleCollider.direction = IOOAFFGEELO(vector);
			capsuleCollider.center = GIANBBJADPH.InverseTransformPoint(Vector3.Lerp(JNLDMJGCKEP, EGOOMCHELHO, 0.5f));
			break;
		}
		case ColliderType.Box:
		{
			Vector3 vector2 = Vector3.Scale(vector, new Vector3(num, num, num));
			if (vector2.x == 0f)
			{
				vector2.x = FGCMPAFPBJP;
			}
			if (vector2.y == 0f)
			{
				vector2.y = FGCMPAFPBJP;
			}
			if (vector2.z == 0f)
			{
				vector2.z = FGCMPAFPBJP;
			}
			BoxCollider boxCollider = GIANBBJADPH.gameObject.AddComponent<BoxCollider>();
			boxCollider.size = vector2 / num2;
			boxCollider.size = new Vector3(Mathf.Abs(boxCollider.size.x), Mathf.Abs(boxCollider.size.y), Mathf.Abs(boxCollider.size.z));
			boxCollider.center = GIANBBJADPH.InverseTransformPoint(Vector3.Lerp(JNLDMJGCKEP, EGOOMCHELHO, 0.5f));
			break;
		}
		}
	}

	private static SoftJointLimit DAJNBNEDBFM(float ADMFKLMEHJJ)
	{
		return new SoftJointLimit
		{
			limit = ADMFKLMEHJJ
		};
	}

	protected static int IOOAFFGEELO(Vector3 ACCPPFCJFKG)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if ((long)/*Error near IL_0005: Stack underflow*/ >= checked((long)/*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Invalid branch target*/;
			}
			/*Error near IL_003e: Invalid branch target*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_001e: ldloc 105 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ < /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ >= /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002b: Stack underflow*/ >= /*Error near IL_002b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002f: Stack underflow*/ >= /*Error near IL_002b: ldloc 95 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0034: Stack underflow*/ < /*Error near IL_0034: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0036: Stack underflow*/ >= /*Error near IL_0036: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0036: Invalid branch target*/;
	}

	protected static Rigidbody ELEBOFLABGC(Transform AJLOLMHNIPN, ref Transform[] MNDEJEILIJC)
	{
		if (AJLOLMHNIPN.parent == null)
		{
			return null;
		}
		Transform[] array = MNDEJEILIJC;
		foreach (Transform transform in array)
		{
			if (AJLOLMHNIPN.parent == transform && transform.GetComponent<Rigidbody>() != null)
			{
				return transform.GetComponent<Rigidbody>();
			}
		}
		return ELEBOFLABGC(AJLOLMHNIPN.parent, ref MNDEJEILIJC);
	}

	protected static void KHFNBOPAMGP(FIPEBGEBNIE PDHMIFOADMN)
	{
		Vector3 vector = AHJBAEMPFDJ(PDHMIFOADMN.BJGFAKLLEGD.transform, PDHMIFOADMN.CJAAAFNEDEI);
		Vector3 rhs = Vector3.forward;
		if (PDHMIFOADMN.IIFNEBFEMAN != null)
		{
			rhs = AHJBAEMPFDJ(PDHMIFOADMN.BJGFAKLLEGD.transform, PDHMIFOADMN.IIFNEBFEMAN.position - PDHMIFOADMN.BJGFAKLLEGD.transform.position);
		}
		else if (PDHMIFOADMN.FEKMEMEBNDK != null)
		{
			rhs = AHJBAEMPFDJ(PDHMIFOADMN.BJGFAKLLEGD.transform, PDHMIFOADMN.BJGFAKLLEGD.transform.position - PDHMIFOADMN.FEKMEMEBNDK.transform.position);
		}
		Vector3 vector2 = Vector3.Cross(vector, rhs);
		if (PDHMIFOADMN.PAPJDGEPNMB == JointType.Configurable)
		{
			ConfigurableJoint configurableJoint = PDHMIFOADMN.BJGFAKLLEGD.gameObject.AddComponent<ConfigurableJoint>();
			configurableJoint.connectedBody = PDHMIFOADMN.FEKMEMEBNDK;
			ConfigurableJointMotion configurableJointMotion = ((!(PDHMIFOADMN.FEKMEMEBNDK != null)) ? ConfigurableJointMotion.Free : ConfigurableJointMotion.Locked);
			ConfigurableJointMotion configurableJointMotion2 = ((PDHMIFOADMN.FEKMEMEBNDK != null) ? ConfigurableJointMotion.Limited : ConfigurableJointMotion.Free);
			configurableJoint.xMotion = configurableJointMotion;
			configurableJoint.yMotion = configurableJointMotion;
			configurableJoint.zMotion = configurableJointMotion;
			configurableJoint.angularXMotion = configurableJointMotion2;
			configurableJoint.angularYMotion = configurableJointMotion2;
			configurableJoint.angularZMotion = configurableJointMotion2;
			if (PDHMIFOADMN.FEKMEMEBNDK != null)
			{
				configurableJoint.axis = vector;
				configurableJoint.secondaryAxis = vector2;
				configurableJoint.lowAngularXLimit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.DDMLAKHFFGG);
				configurableJoint.highAngularXLimit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.OAAEOBJFKEG);
				configurableJoint.angularYLimit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.BOAMNHMMGNJ);
				configurableJoint.angularZLimit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.LBMPANLEOEP);
			}
			configurableJoint.anchor = Vector3.zero;
		}
		else if (!(PDHMIFOADMN.FEKMEMEBNDK == null))
		{
			CharacterJoint characterJoint = PDHMIFOADMN.BJGFAKLLEGD.gameObject.AddComponent<CharacterJoint>();
			characterJoint.connectedBody = PDHMIFOADMN.FEKMEMEBNDK;
			characterJoint.axis = vector;
			characterJoint.swingAxis = vector2;
			characterJoint.lowTwistLimit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.DDMLAKHFFGG);
			characterJoint.highTwistLimit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.OAAEOBJFKEG);
			characterJoint.swing1Limit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.BOAMNHMMGNJ);
			characterJoint.swing2Limit = DAJNBNEDBFM(PDHMIFOADMN.LCJLMKKNLKN.LBMPANLEOEP);
			characterJoint.anchor = Vector3.zero;
		}
	}

	protected static Vector3 GILFOBPFLDA(Vector3 NECKPKCEBJM)
	{
		LAPBJPCLPNB(ref NECKPKCEBJM);
		return NECKPKCEBJM;
	}

	protected static Vector3 KFCBPOMNOFL(Direction ACCPPFCJFKG)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid branch target*/;
	}

	public static void KGMHJINBNED(Transform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA == null)
		{
			return;
		}
		Transform transform = IIHMKDNGOAA;
		Animator componentInChildren = IIHMKDNGOAA.GetComponentInChildren<Animator>();
		if (componentInChildren != null && componentInChildren.isHuman)
		{
			Transform boneTransform = componentInChildren.GetBoneTransform(HumanBodyBones.Hips);
			if (boneTransform != null && boneTransform.GetComponentsInChildren<Transform>().Length > 2)
			{
				transform = boneTransform;
			}
		}
		Transform[] componentsInChildren = transform.GetComponentsInChildren<Transform>();
		if (componentsInChildren.Length >= 2)
		{
			for (int i = ((!(componentInChildren != null) || !componentInChildren.isHuman) ? 1 : 0); i < componentsInChildren.Length; i++)
			{
				CDIKDHBJBCJ(componentsInChildren[i]);
			}
		}
	}

	protected static Vector3 NDEALKLLAEA(int ACCPPFCJFKG)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid branch target*/;
	}

	protected static void LAPBJPCLPNB(ref Vector3 NECKPKCEBJM)
	{
		NECKPKCEBJM.x = Mathf.Abs(NECKPKCEBJM.x);
		NECKPKCEBJM.y = Mathf.Abs(NECKPKCEBJM.y);
		NECKPKCEBJM.z = Mathf.Abs(NECKPKCEBJM.z);
	}

	protected static float HHFNJMEMPFF(Transform GIANBBJADPH)
	{
		Vector3 lossyScale = GIANBBJADPH.lossyScale;
		return (lossyScale.x + lossyScale.y + lossyScale.z) / 3f;
	}
}
