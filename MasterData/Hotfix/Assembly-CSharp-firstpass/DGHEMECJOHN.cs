using UnityEngine;

public static class DGHEMECJOHN
{
	private static SoftJointLimit PGBMIEEDPLI(JointLimits IKFIGPANENK, JointSpring LJMHCGOEGBG, bool NOPJAMHJILO)
	{
		return new SoftJointLimit
		{
			limit = 0f - IKFIGPANENK.min,
			bounciness = IKFIGPANENK.bounciness
		};
	}

	private static void KGEFGKOABFP(ref ConfigurableJoint NDPOONIEMHK, Joint IKFIGPANENK)
	{
		NDPOONIEMHK.anchor = IKFIGPANENK.anchor;
		NDPOONIEMHK.autoConfigureConnectedAnchor = IKFIGPANENK.autoConfigureConnectedAnchor;
		NDPOONIEMHK.axis = IKFIGPANENK.axis;
		NDPOONIEMHK.breakForce = IKFIGPANENK.breakForce;
		NDPOONIEMHK.breakTorque = IKFIGPANENK.breakTorque;
		NDPOONIEMHK.connectedAnchor = IKFIGPANENK.connectedAnchor;
		NDPOONIEMHK.connectedBody = IKFIGPANENK.connectedBody;
		NDPOONIEMHK.enableCollision = IKFIGPANENK.enableCollision;
	}

	private static SoftJointLimit CCBJDOMAGHF(JointLimits IKFIGPANENK, JointSpring LJMHCGOEGBG, bool NOPJAMHJILO)
	{
		return new SoftJointLimit
		{
			limit = 0f - IKFIGPANENK.max,
			bounciness = IKFIGPANENK.bounciness
		};
	}

	private static SoftJointLimit PFLNNBGEEGG(SoftJointLimit IKFIGPANENK)
	{
		return new SoftJointLimit
		{
			limit = IKFIGPANENK.limit,
			bounciness = IKFIGPANENK.bounciness
		};
	}

	public static void JMJEDPNGHOC(SpringJoint IKFIGPANENK)
	{
		ConfigurableJoint NDPOONIEMHK = IKFIGPANENK.gameObject.AddComponent<ConfigurableJoint>();
		KGEFGKOABFP(ref NDPOONIEMHK, IKFIGPANENK);
		NDPOONIEMHK.xMotion = ConfigurableJointMotion.Limited;
		NDPOONIEMHK.yMotion = ConfigurableJointMotion.Limited;
		NDPOONIEMHK.zMotion = ConfigurableJointMotion.Limited;
		NDPOONIEMHK.angularXMotion = ConfigurableJointMotion.Free;
		NDPOONIEMHK.angularYMotion = ConfigurableJointMotion.Free;
		NDPOONIEMHK.angularZMotion = ConfigurableJointMotion.Free;
		SoftJointLimit linearLimit = new SoftJointLimit
		{
			bounciness = 0f,
			limit = IKFIGPANENK.maxDistance
		};
		NDPOONIEMHK.linearLimit = linearLimit;
		SoftJointLimitSpring linearLimitSpring = new SoftJointLimitSpring
		{
			damper = IKFIGPANENK.damper,
			spring = IKFIGPANENK.spring
		};
		NDPOONIEMHK.linearLimitSpring = linearLimitSpring;
		Object.DestroyImmediate(IKFIGPANENK);
	}

	public static void NBIGECMJJMG(GameObject IIHMKDNGOAA)
	{
		int num = 0;
		CharacterJoint[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<CharacterJoint>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			JKGEDGLPPOI(componentsInChildren[i]);
			num++;
		}
		HingeJoint[] componentsInChildren2 = IIHMKDNGOAA.GetComponentsInChildren<HingeJoint>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			JKJLFAAKNIM(componentsInChildren2[j]);
			num++;
		}
		FixedJoint[] componentsInChildren3 = IIHMKDNGOAA.GetComponentsInChildren<FixedJoint>();
		for (int k = 0; k < componentsInChildren3.Length; k++)
		{
			IBPCAICOMBC(componentsInChildren3[k]);
			num++;
		}
		SpringJoint[] componentsInChildren4 = IIHMKDNGOAA.GetComponentsInChildren<SpringJoint>();
		for (int l = 0; l < componentsInChildren4.Length; l++)
		{
			JMJEDPNGHOC(componentsInChildren4[l]);
			num++;
		}
		if (num > 0)
		{
			Debug.Log(num + " joints were successfully converted to ConfigurableJoints.");
		}
		else
		{
			Debug.Log("No joints found in the children of " + IIHMKDNGOAA.name + " to convert to ConfigurableJoints.");
		}
	}

	public static void JKJLFAAKNIM(HingeJoint IKFIGPANENK)
	{
		ConfigurableJoint NDPOONIEMHK = IKFIGPANENK.gameObject.AddComponent<ConfigurableJoint>();
		KGEFGKOABFP(ref NDPOONIEMHK, IKFIGPANENK);
		NDPOONIEMHK.secondaryAxis = Vector3.zero;
		NDPOONIEMHK.xMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.yMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.zMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.angularXMotion = (IKFIGPANENK.useLimits ? ConfigurableJointMotion.Limited : ConfigurableJointMotion.Free);
		NDPOONIEMHK.angularYMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.angularZMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.highAngularXLimit = CCBJDOMAGHF(IKFIGPANENK.limits, IKFIGPANENK.spring, IKFIGPANENK.useSpring);
		NDPOONIEMHK.angularXLimitSpring = ODGDGDFJFBJ(IKFIGPANENK.limits, IKFIGPANENK.spring, IKFIGPANENK.useSpring);
		NDPOONIEMHK.lowAngularXLimit = PGBMIEEDPLI(IKFIGPANENK.limits, IKFIGPANENK.spring, IKFIGPANENK.useSpring);
		if (IKFIGPANENK.useMotor)
		{
			Debug.LogWarning("Can not convert HingeJoint Motor to ConfigurableJoint.");
		}
		Object.DestroyImmediate(IKFIGPANENK);
	}

	public static void IBPCAICOMBC(FixedJoint IKFIGPANENK)
	{
		ConfigurableJoint NDPOONIEMHK = IKFIGPANENK.gameObject.AddComponent<ConfigurableJoint>();
		KGEFGKOABFP(ref NDPOONIEMHK, IKFIGPANENK);
		NDPOONIEMHK.secondaryAxis = Vector3.zero;
		NDPOONIEMHK.xMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.yMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.zMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.angularXMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.angularYMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.angularZMotion = ConfigurableJointMotion.Locked;
		Object.DestroyImmediate(IKFIGPANENK);
	}

	public static void JKGEDGLPPOI(CharacterJoint IKFIGPANENK)
	{
		ConfigurableJoint NDPOONIEMHK = IKFIGPANENK.gameObject.AddComponent<ConfigurableJoint>();
		KGEFGKOABFP(ref NDPOONIEMHK, IKFIGPANENK);
		NDPOONIEMHK.secondaryAxis = IKFIGPANENK.swingAxis;
		NDPOONIEMHK.xMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.yMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.zMotion = ConfigurableJointMotion.Locked;
		NDPOONIEMHK.angularXMotion = ConfigurableJointMotion.Limited;
		NDPOONIEMHK.angularYMotion = ConfigurableJointMotion.Limited;
		NDPOONIEMHK.angularZMotion = ConfigurableJointMotion.Limited;
		NDPOONIEMHK.highAngularXLimit = PFLNNBGEEGG(IKFIGPANENK.highTwistLimit);
		NDPOONIEMHK.lowAngularXLimit = PFLNNBGEEGG(IKFIGPANENK.lowTwistLimit);
		NDPOONIEMHK.angularYLimit = PFLNNBGEEGG(IKFIGPANENK.swing1Limit);
		NDPOONIEMHK.angularZLimit = PFLNNBGEEGG(IKFIGPANENK.swing2Limit);
		NDPOONIEMHK.angularXLimitSpring = ODEECENPINK(IKFIGPANENK.twistLimitSpring);
		NDPOONIEMHK.angularYZLimitSpring = ODEECENPINK(IKFIGPANENK.swingLimitSpring);
		NDPOONIEMHK.enableCollision = IKFIGPANENK.enableCollision;
		NDPOONIEMHK.projectionMode = (IKFIGPANENK.enableProjection ? JointProjectionMode.PositionAndRotation : JointProjectionMode.None);
		NDPOONIEMHK.projectionAngle = IKFIGPANENK.projectionAngle;
		NDPOONIEMHK.projectionDistance = IKFIGPANENK.projectionDistance;
		Object.DestroyImmediate(IKFIGPANENK);
	}

	private static SoftJointLimitSpring ODEECENPINK(SoftJointLimitSpring IKFIGPANENK)
	{
		return new SoftJointLimitSpring
		{
			damper = IKFIGPANENK.damper,
			spring = IKFIGPANENK.spring
		};
	}

	private static SoftJointLimitSpring ODGDGDFJFBJ(JointLimits IKFIGPANENK, JointSpring LJMHCGOEGBG, bool NOPJAMHJILO)
	{
		return new SoftJointLimitSpring
		{
			damper = (NOPJAMHJILO ? LJMHCGOEGBG.damper : 0f),
			spring = (NOPJAMHJILO ? LJMHCGOEGBG.spring : 0f)
		};
	}
}
