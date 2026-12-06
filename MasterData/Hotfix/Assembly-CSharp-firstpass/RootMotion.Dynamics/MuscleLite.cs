using System;
using UnityEngine;

namespace RootMotion.Dynamics;

[Serializable]
public class MuscleLite
{
	[HideInInspector]
	public string name;

	public ConfigurableJoint joint;

	public Transform target;

	public float pinWeightMlp = 1f;

	public float muscleWeightMlp = 1f;

	public float muscleDamperMlp = 1f;

	public float mappingWeightMlp = 1f;

	private JointDrive slerpDrive;

	private Quaternion defaultLocalRotation = Quaternion.identity;

	private Quaternion toJointSpaceInverse = Quaternion.identity;

	private Quaternion toJointSpaceDefault = Quaternion.identity;

	private Quaternion targetAnimatedRotation = Quaternion.identity;

	private Quaternion defaultTargetLocalRotation = Quaternion.identity;

	private Quaternion toParentSpace = Quaternion.identity;

	private Quaternion targetAnimatedWorldRotation = Quaternion.identity;

	private Quaternion defaultRotation = Quaternion.identity;

	private Vector3 defaultPosition;

	private Vector3 defaultTargetLocalPosition;

	private float lastJointDriveRotationWeight;

	private float lastRotationDamper;

	private bool initiated;

	private Transform connectedBodyTarget;

	private Transform connectedBodyTransform;

	private Transform targetParent;

	private bool directTargetParent;

	private Vector3 targetVelocity;

	private Vector3 targetAnimatedCenterOfMass;

	public Transform transform { get; private set; }

	public Rigidbody rigidbody { get; private set; }

	public Vector3 positionOffset { get; private set; }

	public int index { get; private set; }

	private Quaternion localRotation => Quaternion.Inverse(parentRotation) * transform.rotation;

	private Quaternion targetLocalRotation => Quaternion.Inverse(targetParentRotation * toParentSpace) * target.rotation;

	private Quaternion parentRotation
	{
		get
		{
			if (joint.connectedBody != null)
			{
				return joint.connectedBody.rotation;
			}
			if (transform.parent == null)
			{
				return Quaternion.identity;
			}
			return transform.parent.rotation;
		}
	}

	private Quaternion targetParentRotation
	{
		get
		{
			if (targetParent == null)
			{
				return Quaternion.identity;
			}
			return targetParent.rotation;
		}
	}

	public void PAGKNMNPGJP()
	{
		rigidbody.velocity = Vector3.zero;
		rigidbody.angularVelocity = Vector3.zero;
		targetVelocity = Vector3.zero;
		targetAnimatedCenterOfMass = GABLKEBLHNF.IGGMJMCCCGA(target, rigidbody.centerOfMass);
	}

	private void OLNBMENDCCF(float PBAOGNNEENA, float APBKAILOLNJ, float EPBLGIIMHLC, bool NBHFEHDBOMC)
	{
		positionOffset = targetAnimatedCenterOfMass - rigidbody.worldCenterOfMass;
		if (float.IsNaN(positionOffset.x))
		{
			positionOffset = Vector3.zero;
		}
		float num = PBAOGNNEENA * pinWeightMlp;
		if (!(num <= 0f))
		{
			num = Mathf.Pow(num, APBKAILOLNJ);
			if (Time.deltaTime > 0f)
			{
				positionOffset /= Time.deltaTime;
			}
			Vector3 force = -rigidbody.velocity + targetVelocity + positionOffset;
			force *= num;
			if (EPBLGIIMHLC > 0f)
			{
				force /= 1f + positionOffset.sqrMagnitude * EPBLGIIMHLC;
			}
			rigidbody.AddForce(force, ForceMode.VelocityChange);
			if (NBHFEHDBOMC)
			{
				Vector3 torque = LJHCMLAOBEO.KEHBMHANFIM(rigidbody.rotation, targetAnimatedWorldRotation);
				torque -= rigidbody.angularVelocity;
				torque *= num;
				rigidbody.AddTorque(torque, ForceMode.VelocityChange);
			}
		}
	}

	private Quaternion DGPFONOELBE(Quaternion GOKLEPHMCJB)
	{
		return toJointSpaceInverse * Quaternion.Inverse(GOKLEPHMCJB) * toJointSpaceDefault;
	}

	public void PGOHLNEPLMB(bool HFGEJJHGNJN)
	{
		if (!(joint.connectedBody == null) && !(connectedBodyTarget == null) && (!directTargetParent || HFGEJJHGNJN))
		{
			Vector3 vector = (joint.connectedAnchor = JEGNEDAKLLC(connectedBodyTarget.position, connectedBodyTarget.rotation * toParentSpace, target.position));
			Vector3 vector3 = vector;
			float num = 1f / connectedBodyTransform.lossyScale.x;
			joint.connectedAnchor = vector3 * num;
		}
	}

	public void MIJIAMFGIAD()
	{
		if (initiated)
		{
			transform.SetPositionAndRotation(target.position, target.rotation);
			rigidbody.MovePosition(transform.position);
			rigidbody.MoveRotation(transform.rotation);
		}
	}

	private static Vector3 JEGNEDAKLLC(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, Vector3 PLBJLNMMDCI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0012: Read out of bounds.*/;
	}

	public void DIJEBFFMCGA(MuscleLite[] AMLCKBLFBEC)
	{
		name = joint.name;
		transform = joint.transform;
		rigidbody = joint.GetComponent<Rigidbody>();
		if (joint.connectedBody != null)
		{
			for (int i = 0; i < AMLCKBLFBEC.Length; i++)
			{
				if (AMLCKBLFBEC[i].joint.GetComponent<Rigidbody>() == joint.connectedBody)
				{
					connectedBodyTarget = AMLCKBLFBEC[i].target;
				}
				if (AMLCKBLFBEC[i] == this)
				{
					index = i;
				}
			}
			joint.autoConfigureConnectedAnchor = false;
			connectedBodyTransform = joint.connectedBody.transform;
			directTargetParent = target.parent == connectedBodyTarget;
		}
		targetParent = ((connectedBodyTarget != null) ? connectedBodyTarget : target.parent);
		toParentSpace = Quaternion.Inverse(targetParentRotation) * parentRotation;
		Vector3 normalized = Vector3.Cross(joint.axis, joint.secondaryAxis).normalized;
		Vector3 normalized2 = Vector3.Cross(normalized, joint.axis).normalized;
		defaultLocalRotation = localRotation;
		Quaternion quaternion = Quaternion.LookRotation(normalized, normalized2);
		toJointSpaceInverse = Quaternion.Inverse(quaternion);
		toJointSpaceDefault = defaultLocalRotation * quaternion;
		joint.rotationDriveMode = RotationDriveMode.Slerp;
		joint.configuredInWorldSpace = false;
		defaultTargetLocalPosition = target.localPosition;
		defaultTargetLocalRotation = target.localRotation;
		targetAnimatedCenterOfMass = GABLKEBLHNF.IGGMJMCCCGA(target, rigidbody.centerOfMass);
		if (joint.connectedBody == null)
		{
			defaultPosition = transform.localPosition;
			defaultRotation = transform.localRotation;
		}
		else
		{
			defaultPosition = joint.connectedBody.transform.InverseTransformPoint(transform.position);
			defaultRotation = Quaternion.Inverse(joint.connectedBody.transform.rotation) * transform.rotation;
		}
		rigidbody.isKinematic = false;
		DIIELFEDCEA();
		initiated = true;
	}

	private void NGJDJEDDAMG(float KACPOIDPBMJ, float NIGGPCOLPOF, float LNAOMDAFBNM)
	{
		float num = KACPOIDPBMJ * NIGGPCOLPOF * muscleWeightMlp * 10f;
		if (joint.connectedBody == null)
		{
			num = 0f;
		}
		else if (num > 0f)
		{
			joint.targetRotation = DGPFONOELBE(targetAnimatedRotation);
		}
		float num2 = LNAOMDAFBNM * muscleDamperMlp;
		if (num != lastJointDriveRotationWeight || num2 != lastRotationDamper)
		{
			lastJointDriveRotationWeight = num;
			lastRotationDamper = num2;
			slerpDrive.positionSpring = num;
			slerpDrive.maximumForce = Mathf.Max(num, num2);
			slerpDrive.positionDamper = num2;
			joint.slerpDrive = slerpDrive;
		}
	}

	public void DIIELFEDCEA()
	{
		Vector3 vector = GABLKEBLHNF.IGGMJMCCCGA(target, rigidbody.centerOfMass);
		targetVelocity = (vector - targetAnimatedCenterOfMass) / Time.deltaTime;
		targetAnimatedCenterOfMass = vector;
		if (joint.connectedBody != null)
		{
			targetAnimatedRotation = targetLocalRotation;
		}
		targetAnimatedWorldRotation = target.rotation;
	}

	public void FFAHJOPCPBL(float FLIHMLHPCFB)
	{
		float num = FLIHMLHPCFB * mappingWeightMlp;
		if (num <= 0f)
		{
			return;
		}
		Quaternion rotation = transform.rotation;
		Vector3 position = transform.position;
		if (num >= 1f)
		{
			if (connectedBodyTransform != null)
			{
				Vector3 position2 = connectedBodyTransform.InverseTransformPoint(transform.position);
				position = connectedBodyTarget.TransformPoint(position2);
			}
			target.SetPositionAndRotation(position, rotation);
			return;
		}
		rotation = Quaternion.Lerp(target.rotation, rotation, num);
		if (connectedBodyTransform != null)
		{
			Vector3 position3 = connectedBodyTransform.InverseTransformPoint(transform.position);
			position = Vector3.Lerp(target.position, connectedBodyTarget.TransformPoint(position3), num);
		}
		else
		{
			position = Vector3.Lerp(target.position, transform.position, num);
		}
		target.SetPositionAndRotation(position, rotation);
	}

	public void Update(float PBAOGNNEENA, float KACPOIDPBMJ, float NIGGPCOLPOF, float LNAOMDAFBNM, bool NBHFEHDBOMC)
	{
		OLNBMENDCCF(PBAOGNNEENA, 4f, 0f, NBHFEHDBOMC);
		NGJDJEDDAMG(KACPOIDPBMJ, NIGGPCOLPOF, LNAOMDAFBNM);
	}

	public void FEJDMCIHAPA()
	{
		if (initiated)
		{
			target.localRotation = defaultTargetLocalRotation;
			target.localPosition = defaultTargetLocalPosition;
		}
	}

	public void GGMBBFPLMHH()
	{
		if (initiated && !(joint == null))
		{
			if (joint.connectedBody == null)
			{
				transform.localPosition = defaultPosition;
				transform.localRotation = defaultRotation;
			}
			else
			{
				transform.position = joint.connectedBody.transform.TransformPoint(defaultPosition);
				transform.rotation = joint.connectedBody.transform.rotation * defaultRotation;
			}
			lastRotationDamper = -1f;
		}
	}
}
