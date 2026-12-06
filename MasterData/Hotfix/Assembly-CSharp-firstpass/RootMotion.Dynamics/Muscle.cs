using System;
using UnityEngine;

namespace RootMotion.Dynamics;

[Serializable]
public class Muscle
{
	[Serializable]
	public enum Group
	{
		Hips,
		Spine,
		Head,
		Arm,
		Hand,
		Leg,
		Foot,
		Tail,
		Prop
	}

	[Serializable]
	public class InternalCollisionIgnoreSettings
	{
		[Tooltip("If true, internal collisions between this muscle and all other muscles will be ingored.")]
		public bool ignoreAll;

		[Tooltip("Ignore internal collisions with all muscles in this array.")]
		public ConfigurableJoint[] muscles = new ConfigurableJoint[0];

		[Tooltip("Ignore internal collisions with all these groups.")]
		public Group[] groups = new Group[0];
	}

	[Serializable]
	public class Props
	{
		[Tooltip("Which body part does this muscle belong to?")]
		public Group group;

		[Tooltip("The weight (multiplier) of mapping this muscle's target to the muscle.")]
		[Range(0f, 1f)]
		public float mappingWeight = 1f;

		[Tooltip("The weight (multiplier) of pinning this muscle to its target's position using a simple AddForce command.")]
		[Range(0f, 1f)]
		public float pinWeight = 1f;

		[Range(0f, 1f)]
		[Tooltip("The muscle strength (multiplier).")]
		public float muscleWeight = 1f;

		[Range(0f, 1f)]
		[Tooltip("Multiplier of the positionDamper of the ConfigurableJoints' Slerp Drive.")]
		public float muscleDamper = 1f;

		[Tooltip("Defines which muscles or muscle groups internal collisions are always ignored with.")]
		public InternalCollisionIgnoreSettings internalCollisionIgnores = new InternalCollisionIgnoreSettings();

		[Tooltip("List of animated bones parented to this muscle's Target, except for the bones that are targets or target children of any child muscles. This is used for stopping animation on those bones when the muscle has been disconnected using PuppetMaster.DisconnectMuscleRecursive().For example if you disconnected the spine02 muscle, you would want to have spine03 and clavicles in this list to stop them from animating.")]
		public Transform[] animatedTargetChildren = new Transform[0];

		public bool mapPosition
		{
			get
			{
				return true;
			}
			set
			{
				Debug.LogWarning("Setting Muscle.mapPosition is deprecated. MapPosition is forced to enabled since PuppetMaster v1.0");
			}
		}

		public void LACLIAFNBKE()
		{
			mappingWeight = Mathf.Clamp(mappingWeight, 0f, 1f);
			pinWeight = Mathf.Clamp(pinWeight, 0f, 1f);
			muscleWeight = Mathf.Clamp(muscleWeight, 0f, 1f);
			muscleDamper = Mathf.Clamp(muscleDamper, 0f, 1f);
		}

		public Props()
		{
			mappingWeight = 1f;
			pinWeight = 1f;
			muscleWeight = 1f;
			muscleDamper = 1f;
		}

		public Props(float ONCGNBEENBD, float LLPIHEOHEFM, float HLLGOLNILBG, float LNAOMDAFBNM, Group NLNIODAMACF = Group.Hips)
		{
			pinWeight = ONCGNBEENBD;
			muscleWeight = LLPIHEOHEFM;
			mappingWeight = HLLGOLNILBG;
			muscleDamper = LNAOMDAFBNM;
			group = NLNIODAMACF;
		}
	}

	public struct DIJFAKIAMMJ
	{
		public float KGJIDPEBCLK;

		public float NKBIPFFAAFI;

		public float IKEEMGOLNHB;

		public float CEPBEACNMEN;

		public float MBGALDIPGEM;

		public float PADGFNOEJIF;

		public float JBHOAACNMCL;

		public float FOAAPBEMMGH;

		public Vector3 BIMLBBMNGDF;

		public Vector3 KIHMIFMLIAF;

		public bool OKOMGEOFHIP;

		public bool KKLJMHPIGBK;

		public static DIJFAKIAMMJ KFEPNBEHGIC => new DIJFAKIAMMJ
		{
			KGJIDPEBCLK = 1f,
			NKBIPFFAAFI = 1f,
			IKEEMGOLNHB = 1f,
			MBGALDIPGEM = 1f,
			PADGFNOEJIF = 0f,
			CEPBEACNMEN = 1f,
			JBHOAACNMCL = 0f,
			FOAAPBEMMGH = 1f,
			OKOMGEOFHIP = false
		};

		public void LACLIAFNBKE()
		{
			KGJIDPEBCLK = Mathf.Clamp(KGJIDPEBCLK, 0f, 1f);
			NKBIPFFAAFI = Mathf.Clamp(NKBIPFFAAFI, 0f, 1f);
			IKEEMGOLNHB = Mathf.Clamp(IKEEMGOLNHB, 0f, IKEEMGOLNHB);
			JBHOAACNMCL = Mathf.Clamp(JBHOAACNMCL, 0f, 1f);
			FOAAPBEMMGH = Mathf.Max(FOAAPBEMMGH, 0f);
		}
	}

	public class KGHANDAJJBA
	{
		public Transform GIANBBJADPH;

		public Vector3 NCJFDEMCOCB;

		public Quaternion IMCNHHKAKLE = Quaternion.identity;

		public void FFAHJOPCPBL()
		{
			GIANBBJADPH.localPosition = NCJFDEMCOCB;
			GIANBBJADPH.localRotation = IMCNHHKAKLE;
		}

		public KGHANDAJJBA(Transform GIANBBJADPH)
		{
			this.GIANBBJADPH = GIANBBJADPH;
			NCJFDEMCOCB = GIANBBJADPH.localPosition;
			IMCNHHKAKLE = GIANBBJADPH.localRotation;
		}
	}

	[HideInInspector]
	public string name;

	public ConfigurableJoint joint;

	public Transform target;

	public Props props = new Props();

	public DIJFAKIAMMJ state = DIJFAKIAMMJ.KFEPNBEHGIC;

	[HideInInspector]
	public int[] parentIndexes = new int[0];

	[HideInInspector]
	public int[] childIndexes = new int[0];

	[HideInInspector]
	public bool[] childFlags = new bool[0];

	[HideInInspector]
	public int[] kinshipDegrees = new int[0];

	[HideInInspector]
	public MuscleCollisionBroadcaster broadcaster;

	[HideInInspector]
	public JointBreakBroadcaster jointBreakBroadcaster;

	[HideInInspector]
	public Vector3 positionOffset;

	[HideInInspector]
	public ConfigurableJoint additionalPin;

	[HideInInspector]
	public Transform additionalPinTarget;

	[HideInInspector]
	public float additionalPinWeight;

	[HideInInspector]
	public Vector3 mappedVelocity;

	[HideInInspector]
	public Vector3 mappedAngularVelocity;

	[HideInInspector]
	public bool isPropMuscle;

	[HideInInspector]
	public int index = -1;

	private Transform rebuildParent;

	private Vector3 rebuildPosition;

	private Quaternion rebuildRotation = Quaternion.identity;

	private Vector3 rebuildTargetPosition;

	private Quaternion rebuildTargetRotation = Quaternion.identity;

	private ConfigurableJointMotion rebuildAngularXMotion;

	private ConfigurableJointMotion rebuildAngularYMotion;

	private ConfigurableJointMotion rebuildAngularZMotion;

	[HideInInspector]
	public bool ignoreTargetVelocity;

	[HideInInspector]
	public Vector3 targetMappedPosition;

	[HideInInspector]
	public Quaternion targetMappedRotation = Quaternion.identity;

	[HideInInspector]
	public Vector3 targetSampledPosition;

	[HideInInspector]
	public Quaternion targetSampledRotation = Quaternion.identity;

	private JointDrive slerpDrive;

	private float lastJointDriveRotationWeight = -1f;

	private float lastRotationDamper = -1f;

	private Vector3 defaultPosition;

	private Vector3 defaultTargetLocalPosition;

	private Vector3 lastMappedPosition;

	private Quaternion defaultLocalRotation;

	private Quaternion localRotationConvert;

	private Quaternion toParentSpace;

	private Quaternion toJointSpaceInverse;

	private Quaternion toJointSpaceDefault;

	private Quaternion targetAnimatedRotation;

	private Quaternion defaultRotation;

	private Quaternion rotationRelativeToTarget;

	private Quaternion defaultTargetLocalRotation;

	private Quaternion lastMappedRotation;

	private Transform targetParent;

	private Transform connectedBodyTransform;

	private ConfigurableJointMotion angularXMotionDefault;

	private ConfigurableJointMotion angularYMotionDefault;

	private ConfigurableJointMotion angularZMotionDefault;

	private bool directTargetParent;

	private bool initiated;

	private Collider[] _colliders = new Collider[0];

	private float lastReadTime;

	private float lastWriteTime;

	private bool[] disabledColliders = new bool[0];

	private KGHANDAJJBA[] targetChildren = new KGHANDAJJBA[0];

	private Vector3 additionalTargetVelocity;

	private Vector3 targetAnimatedCenterOfMass;

	private Vector3 additionalPinTargetAnimatedCenterOfMass;

	private Quaternion defaultTargetRotRelToMuscleInverse = Quaternion.identity;

	public Transform transform { get; private set; }

	public Rigidbody rigidbody { get; private set; }

	public Transform connectedBodyTarget { get; private set; }

	public Vector3 targetAnimatedPosition { get; private set; }

	public Quaternion targetAnimatedWorldRotation { get; private set; }

	public Collider[] colliders
	{
		get
		{
			return _colliders;
		}
		set
		{
			_colliders = value;
		}
	}

	public Vector3 targetVelocity { get; private set; }

	public Rigidbody additionalRigidbody { get; private set; }

	public Quaternion targetRotationRelative { get; private set; }

	public Rigidbody rebuildConnectedBody { get; private set; }

	public Transform rebuildTargetParent { get; private set; }

	public Vector3 defaultTargetPosRelToMuscle { get; private set; }

	public Quaternion defaultTargetRotRelToMuscle { get; private set; }

	public Quaternion defaultMuscleRotRelToTarget { get; private set; }

	private Quaternion localRotation => Quaternion.Inverse(parentRotation) * transform.rotation;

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

	private Quaternion targetLocalRotation => Quaternion.Inverse(targetParentRotation * toParentSpace) * target.rotation;

	public void LNJFCJEGIAF(bool EEMBCJOEPCI)
	{
		if (initiated)
		{
			joint.angularXMotion = (EEMBCJOEPCI ? ConfigurableJointMotion.Free : angularXMotionDefault);
			joint.angularYMotion = (EEMBCJOEPCI ? ConfigurableJointMotion.Free : angularYMotionDefault);
			joint.angularZMotion = (EEMBCJOEPCI ? ConfigurableJointMotion.Free : angularZMotionDefault);
		}
	}

	public void FEJDMCIHAPA()
	{
		if (initiated)
		{
			target.localPosition = defaultTargetLocalPosition;
			target.localRotation = defaultTargetLocalRotation;
		}
	}

	private bool JLEBCNAJNPP(Muscle GOPGIAAGPFE)
	{
		if (state.OKOMGEOFHIP)
		{
			return false;
		}
		if (GOPGIAAGPFE.state.OKOMGEOFHIP)
		{
			return false;
		}
		if (props.internalCollisionIgnores.ignoreAll || GOPGIAAGPFE.props.internalCollisionIgnores.ignoreAll)
		{
			return true;
		}
		ConfigurableJoint[] muscles = props.internalCollisionIgnores.muscles;
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i] == GOPGIAAGPFE.joint)
			{
				return true;
			}
		}
		Group[] groups = props.internalCollisionIgnores.groups;
		for (int i = 0; i < groups.Length; i++)
		{
			if (groups[i] == GOPGIAAGPFE.props.group)
			{
				return true;
			}
		}
		muscles = GOPGIAAGPFE.props.internalCollisionIgnores.muscles;
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i] == joint)
			{
				return true;
			}
		}
		groups = GOPGIAAGPFE.props.internalCollisionIgnores.groups;
		for (int i = 0; i < groups.Length; i++)
		{
			if (groups[i] == props.group)
			{
				return true;
			}
		}
		return false;
	}

	public void OBNJMHCDLAO(bool BHPNAHLMIHE)
	{
		if (BHPNAHLMIHE)
		{
			rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		}
		rigidbody.isKinematic = BHPNAHLMIHE;
		if (additionalPin != null)
		{
			additionalRigidbody.isKinematic = BHPNAHLMIHE;
		}
	}

	private void NGJDJEDDAMG(float KACPOIDPBMJ, float NIGGPCOLPOF, float LNAOMDAFBNM)
	{
		float num = KACPOIDPBMJ * props.muscleWeight * NIGGPCOLPOF * state.IKEEMGOLNHB * 10f;
		if (joint.connectedBody == null)
		{
			num = 0f;
		}
		else if (num > 0f)
		{
			joint.targetRotation = DGPFONOELBE(targetAnimatedRotation);
		}
		float num2 = props.muscleDamper * LNAOMDAFBNM * state.MBGALDIPGEM + state.PADGFNOEJIF;
		if (num != lastJointDriveRotationWeight || num2 != lastRotationDamper)
		{
			lastJointDriveRotationWeight = num;
			lastRotationDamper = num2;
			slerpDrive.positionSpring = num;
			slerpDrive.maximumForce = Mathf.Max(num, num2) * state.CEPBEACNMEN;
			slerpDrive.positionDamper = num2;
			joint.slerpDrive = slerpDrive;
		}
	}

	public void PAGKNMNPGJP()
	{
		targetVelocity = Vector3.zero;
		mappedVelocity = Vector3.zero;
		mappedAngularVelocity = Vector3.zero;
		additionalTargetVelocity = Vector3.zero;
		targetAnimatedCenterOfMass = GABLKEBLHNF.IGGMJMCCCGA(target, rigidbody.centerOfMass);
		targetAnimatedPosition = target.position;
		targetAnimatedWorldRotation = target.rotation;
		lastMappedPosition = target.position;
		lastMappedRotation = target.rotation;
		if (additionalPin != null)
		{
			additionalPinTargetAnimatedCenterOfMass = GABLKEBLHNF.IGGMJMCCCGA(additionalPinTarget, additionalRigidbody.centerOfMass);
		}
	}

	public void PIOOADOCPGJ(float KACPOIDPBMJ, float NIGGPCOLPOF, float LNAOMDAFBNM)
	{
		float num = KACPOIDPBMJ * props.muscleWeight * NIGGPCOLPOF * 10f;
		if (joint.connectedBody == null)
		{
			num = 0f;
		}
		else if (num > 0f)
		{
			joint.targetRotation = DGPFONOELBE(targetAnimatedRotation);
		}
		float num2 = props.muscleDamper * LNAOMDAFBNM;
		slerpDrive.positionSpring = num;
		slerpDrive.maximumForce = Mathf.Max(num, num2);
		slerpDrive.positionDamper = num2;
		joint.slerpDrive = slerpDrive;
	}

	public void FFAHJOPCPBL(float AHBBIJKFOIF)
	{
		float num = props.mappingWeight * AHBBIJKFOIF * state.KGJIDPEBCLK;
		if (num <= 0f)
		{
			return;
		}
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		Vector3 vector = position;
		Quaternion quaternion = rotation;
		if (num >= 1f)
		{
			quaternion = rotation * targetRotationRelative;
			vector = position;
			if (connectedBodyTransform != null)
			{
				Vector3 vector2 = JEGNEDAKLLC(connectedBodyTransform.position, connectedBodyTransform.rotation, position);
				vector = connectedBodyTarget.position + connectedBodyTarget.rotation * vector2;
			}
			target.SetPositionAndRotation(vector, quaternion);
		}
		else
		{
			quaternion = Quaternion.Lerp(target.rotation, rotation * targetRotationRelative, num);
			if (connectedBodyTransform != null)
			{
				Vector3 vector3 = JEGNEDAKLLC(connectedBodyTransform.position, connectedBodyTransform.rotation, position);
				vector = Vector3.Lerp(target.position, connectedBodyTarget.position + connectedBodyTarget.rotation * vector3, num);
			}
			else
			{
				vector = Vector3.Lerp(target.position, position, num);
			}
			target.SetPositionAndRotation(vector, quaternion);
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

	public bool AFFJPPPMDLD(bool GFNKLLBLKLK)
	{
		if (joint == null)
		{
			if (GFNKLLBLKLK)
			{
				Debug.LogError("Muscle joint is null");
			}
			return false;
		}
		if (target == null)
		{
			if (GFNKLLBLKLK)
			{
				Debug.LogError("Muscle " + joint.name + " target is null, please remove the muscle from PuppetMaster or disable PuppetMaster before destroying a muscle's target.");
			}
			return false;
		}
		if (props == null && GFNKLLBLKLK)
		{
			Debug.LogError("Muscle " + joint.name + " props is null");
		}
		return true;
	}

	public void GGMBBFPLMHH()
	{
		if (initiated && !(joint == null) && !state.OKOMGEOFHIP)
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

	private void OLNBMENDCCF(Rigidbody JEOBKKJDPFE, Vector3 LECFINBNEIO, Vector3 PLJAHAOEJBP, float IEPEBCKJHKF, float EPBLGIIMHLC, float PHLIBECGKMO)
	{
		Vector3 vector = LECFINBNEIO;
		if (PHLIBECGKMO > 0f)
		{
			vector /= PHLIBECGKMO;
		}
		if (ignoreTargetVelocity)
		{
			PLJAHAOEJBP = Vector3.zero;
		}
		Vector3 force = -JEOBKKJDPFE.velocity + PLJAHAOEJBP + vector;
		if (JEOBKKJDPFE.useGravity)
		{
			force -= Physics.gravity * PHLIBECGKMO;
		}
		force *= IEPEBCKJHKF;
		if (EPBLGIIMHLC > 0f)
		{
			force /= 1f + LECFINBNEIO.sqrMagnitude * EPBLGIIMHLC;
		}
		JEOBKKJDPFE.AddForce(force, ForceMode.VelocityChange);
	}

	public void DBBHABGFMCL(Muscle GGJHPICOAOI, bool HKEDOGKOAGN)
	{
		if (GGJHPICOAOI == this)
		{
			return;
		}
		bool flag = HKEDOGKOAGN && JLEBCNAJNPP(GGJHPICOAOI);
		Collider[] array = colliders;
		foreach (Collider collider in array)
		{
			Collider[] array2 = GGJHPICOAOI.colliders;
			foreach (Collider collider2 in array2)
			{
				if (collider != null && collider2 != null && collider.enabled && collider2.enabled && collider.gameObject.activeInHierarchy && collider2.gameObject.activeInHierarchy)
				{
					if (!flag)
					{
						Physics.IgnoreCollision(collider, collider2, ignore: false);
					}
					else
					{
						Physics.IgnoreCollision(collider, collider2, ignore: true);
					}
				}
			}
		}
	}

	public void DIIELFEDCEA()
	{
		if (state.OKOMGEOFHIP)
		{
			return;
		}
		float num = Time.time - lastReadTime;
		lastReadTime = Time.time;
		Vector3 vector = GABLKEBLHNF.IGGMJMCCCGA(target, defaultTargetRotRelToMuscleInverse * rigidbody.centerOfMass);
		if (num > 0f && !ignoreTargetVelocity)
		{
			targetVelocity = (vector - targetAnimatedCenterOfMass) / num;
		}
		targetAnimatedCenterOfMass = vector;
		targetAnimatedPosition = target.position;
		targetAnimatedWorldRotation = target.rotation;
		if (additionalPin != null)
		{
			Vector3 vector2 = GABLKEBLHNF.IGGMJMCCCGA(additionalPinTarget, additionalRigidbody.centerOfMass);
			if (num > 0f && !ignoreTargetVelocity)
			{
				additionalTargetVelocity = (vector2 - additionalPinTargetAnimatedCenterOfMass) / num;
			}
			additionalPinTargetAnimatedCenterOfMass = vector2;
		}
		if (joint.connectedBody != null)
		{
			targetAnimatedRotation = targetLocalRotation * localRotationConvert;
		}
	}

	private void EENKNEKELCK(Transform GIANBBJADPH, ref Collider[] BFGJOGCONKD, bool BMMNBNOKDLC)
	{
		Collider[] components = GIANBBJADPH.GetComponents<Collider>();
		int num = 0;
		Collider[] array = components;
		foreach (Collider obj in array)
		{
			bool flag = obj is MeshCollider;
			if (!obj.isTrigger && (!BMMNBNOKDLC || !flag))
			{
				num++;
			}
		}
		if (num == 0)
		{
			return;
		}
		int num2 = BFGJOGCONKD.Length;
		Array.Resize(ref BFGJOGCONKD, num2 + num);
		int num3 = 0;
		for (int j = 0; j < components.Length; j++)
		{
			bool flag2 = components[j] is MeshCollider;
			if (!components[j].isTrigger && (!BMMNBNOKDLC || !flag2))
			{
				BFGJOGCONKD[num2 + num3] = components[j];
				num3++;
			}
		}
	}

	public void PGOHLNEPLMB(bool HFGEJJHGNJN)
	{
		if (!(joint.connectedBody == null) && !(connectedBodyTarget == null) && (!directTargetParent || HFGEJJHGNJN) && !state.OKOMGEOFHIP)
		{
			Vector3 vector = (joint.connectedAnchor = JEGNEDAKLLC(connectedBodyTarget.position, connectedBodyTarget.rotation * toParentSpace, target.position));
			Vector3 vector3 = vector;
			float num = 1f / connectedBodyTransform.lossyScale.x;
			joint.connectedAnchor = vector3 * num;
		}
	}

	public void JKIHEAGLCAF()
	{
		target.localPosition = defaultTargetLocalPosition;
	}

	public void MDCMPICCIDM()
	{
		for (int i = 0; i < colliders.Length; i++)
		{
			if (disabledColliders[i])
			{
				return;
			}
		}
		for (int j = 0; j < _colliders.Length; j++)
		{
			disabledColliders[j] = _colliders[j].enabled;
			_colliders[j].enabled = false;
		}
	}

	public void FDCHEKJPFDJ()
	{
		joint.transform.parent = rebuildParent;
		target.parent = rebuildTargetParent;
		joint.transform.position = rebuildPosition;
		joint.transform.rotation = rebuildRotation;
		target.position = rebuildTargetPosition;
		target.rotation = rebuildTargetRotation;
		joint.angularXMotion = rebuildAngularXMotion;
		joint.angularYMotion = rebuildAngularYMotion;
		joint.angularZMotion = rebuildAngularZMotion;
		state = DIJFAKIAMMJ.KFEPNBEHGIC;
	}

	public void KMAPGLGKCGF()
	{
		targetMappedRotation = target.rotation;
	}

	public void KDKBOLIJDJI()
	{
		float num = Time.time - lastWriteTime;
		if (num > 0f)
		{
			mappedVelocity = (target.position - lastMappedPosition) / num;
			mappedAngularVelocity = LJHCMLAOBEO.PBBDBCDGDIN(lastMappedRotation, target.rotation, num);
			lastWriteTime = Time.time;
		}
		lastMappedPosition = target.position;
		lastMappedRotation = target.rotation;
	}

	public void ELKAKJBPDFD()
	{
		for (int i = 0; i < _colliders.Length; i++)
		{
			if (disabledColliders[i])
			{
				_colliders[i].enabled = true;
			}
			disabledColliders[i] = false;
		}
	}

	public void OKDKKKIAJOH()
	{
		if (additionalPin != null)
		{
			additionalRigidbody = additionalPin.GetComponent<Rigidbody>();
			additionalPinTargetAnimatedCenterOfMass = additionalRigidbody.worldCenterOfMass;
			additionalRigidbody.inertiaTensor = LJHCMLAOBEO.PKAOBJMMAJM(Vector3.one * 0.1f, additionalRigidbody.mass);
		}
	}

	public void MIJIAMFGIAD()
	{
		if (initiated && !state.OKOMGEOFHIP)
		{
			Vector3 position = target.position;
			Quaternion quaternion = target.rotation * rotationRelativeToTarget;
			transform.SetPositionAndRotation(position, quaternion);
			rigidbody.MovePosition(position);
			rigidbody.MoveRotation(quaternion);
			positionOffset = Vector3.zero;
			if (additionalPin != null)
			{
				additionalPin.transform.position = additionalPinTarget.position;
			}
		}
	}

	public virtual void DIJEBFFMCGA(Muscle[] AMLCKBLFBEC)
	{
		initiated = false;
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return;
		}
		name = joint.name;
		state = DIJFAKIAMMJ.KFEPNBEHGIC;
		if (joint.connectedBody != null)
		{
			for (int i = 0; i < AMLCKBLFBEC.Length; i++)
			{
				if (AMLCKBLFBEC[i].joint.GetComponent<Rigidbody>() == joint.connectedBody)
				{
					connectedBodyTarget = AMLCKBLFBEC[i].target;
				}
			}
		}
		transform = joint.transform;
		rigidbody = transform.GetComponent<Rigidbody>();
		OKDKKKIAJOH();
		OBNJMHCDLAO(BHPNAHLMIHE: false);
		JKFMGBIILGJ();
		if (_colliders.Length == 0)
		{
			Vector3 mICLJJNHJEA = Vector3.one * 0.1f;
			Renderer component = transform.GetComponent<Renderer>();
			if (component != null)
			{
				mICLJJNHJEA = component.bounds.size;
			}
			rigidbody.inertiaTensor = LJHCMLAOBEO.PKAOBJMMAJM(mICLJJNHJEA, rigidbody.mass);
		}
		targetParent = ((connectedBodyTarget != null) ? connectedBodyTarget : target.parent);
		rebuildConnectedBody = joint.connectedBody;
		rebuildTargetParent = target.parent;
		rebuildParent = joint.transform.parent;
		rebuildPosition = joint.transform.position;
		rebuildRotation = joint.transform.rotation;
		rebuildTargetPosition = target.position;
		rebuildTargetRotation = target.rotation;
		rebuildAngularXMotion = joint.angularXMotion;
		rebuildAngularYMotion = joint.angularYMotion;
		rebuildAngularZMotion = joint.angularZMotion;
		defaultLocalRotation = localRotation;
		Vector3 normalized = Vector3.Cross(joint.axis, joint.secondaryAxis).normalized;
		Vector3 normalized2 = Vector3.Cross(normalized, joint.axis).normalized;
		if (normalized == normalized2)
		{
			Debug.LogError("Joint " + joint.name + " secondaryAxis is in the exact same direction as its axis. Please make sure they are not aligned.");
			return;
		}
		rotationRelativeToTarget = Quaternion.Inverse(target.rotation) * transform.rotation;
		defaultTargetPosRelToMuscle = transform.InverseTransformPoint(target.position);
		defaultTargetRotRelToMuscle = Quaternion.Inverse(transform.rotation) * target.rotation;
		defaultTargetRotRelToMuscleInverse = Quaternion.Inverse(defaultTargetRotRelToMuscle);
		defaultMuscleRotRelToTarget = KHMMPHLJJLJ.BOBLJGPKCMG(target.rotation, transform.rotation);
		Quaternion quaternion = Quaternion.LookRotation(normalized, normalized2);
		toJointSpaceInverse = Quaternion.Inverse(quaternion);
		toJointSpaceDefault = defaultLocalRotation * quaternion;
		toParentSpace = Quaternion.Inverse(targetParentRotation) * parentRotation;
		localRotationConvert = Quaternion.Inverse(targetLocalRotation) * localRotation;
		if (joint.connectedBody != null)
		{
			joint.autoConfigureConnectedAnchor = false;
			connectedBodyTransform = joint.connectedBody.transform;
			directTargetParent = target.parent == connectedBodyTarget;
		}
		angularXMotionDefault = joint.angularXMotion;
		angularYMotionDefault = joint.angularYMotion;
		angularZMotionDefault = joint.angularZMotion;
		targetRotationRelative = Quaternion.Inverse(rigidbody.transform.rotation) * target.rotation;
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
		defaultTargetLocalPosition = target.localPosition;
		defaultTargetLocalRotation = target.localRotation;
		joint.rotationDriveMode = RotationDriveMode.Slerp;
		if (!joint.gameObject.activeInHierarchy)
		{
			Debug.LogError("Can not initiate a puppet that has deactivated muscles.", joint.transform);
			return;
		}
		joint.configuredInWorldSpace = false;
		joint.projectionMode = JointProjectionMode.None;
		if (joint.anchor != Vector3.zero)
		{
			Debug.LogError("PuppetMaster joint anchors need to be Vector3.zero. Joint axis on " + transform.name + " is " + joint.anchor, transform);
			return;
		}
		targetAnimatedPosition = target.position;
		targetAnimatedCenterOfMass = rigidbody.worldCenterOfMass;
		targetAnimatedWorldRotation = target.rotation;
		targetAnimatedRotation = targetLocalRotation * localRotationConvert;
		DIIELFEDCEA();
		lastReadTime = Time.time;
		lastWriteTime = Time.time;
		lastMappedPosition = target.position;
		lastMappedRotation = target.rotation;
		targetChildren = new KGHANDAJJBA[props.animatedTargetChildren.Length];
		for (int j = 0; j < targetChildren.Length; j++)
		{
			targetChildren[j] = new KGHANDAJJBA(props.animatedTargetChildren[j]);
		}
		initiated = true;
	}

	public void CNFHLCMEMOJ(Muscle GGJHPICOAOI)
	{
		if (GGJHPICOAOI == this || state.OKOMGEOFHIP || GGJHPICOAOI.state.OKOMGEOFHIP)
		{
			return;
		}
		Collider[] array = colliders;
		foreach (Collider collider in array)
		{
			Collider[] array2 = GGJHPICOAOI.colliders;
			foreach (Collider collider2 in array2)
			{
				if (collider != null && collider2 != null && collider.enabled && collider2.enabled && collider.gameObject.activeInHierarchy && collider2.gameObject.activeInHierarchy)
				{
					Physics.IgnoreCollision(collider, collider2);
				}
			}
		}
	}

	public virtual void Update(float PBAOGNNEENA, float KACPOIDPBMJ, float NIGGPCOLPOF, float LNAOMDAFBNM, float APBKAILOLNJ, float EPBLGIIMHLC, bool OGHNHCLGGFL, bool NBHFEHDBOMC, float PHLIBECGKMO)
	{
		state.BIMLBBMNGDF = rigidbody.velocity;
		state.KIHMIFMLIAF = rigidbody.angularVelocity;
		if (state.OKOMGEOFHIP)
		{
			state.NKBIPFFAAFI = 0f;
			state.IKEEMGOLNHB = 0f;
			state.PADGFNOEJIF = 0f;
			state.MBGALDIPGEM = 0f;
			state.KGJIDPEBCLK = 0f;
			state.CEPBEACNMEN = 0f;
			state.JBHOAACNMCL = 0f;
			state.FOAAPBEMMGH = 1f;
		}
		props.LACLIAFNBKE();
		state.LACLIAFNBKE();
		OLNBMENDCCF(PBAOGNNEENA, APBKAILOLNJ, EPBLGIIMHLC, NBHFEHDBOMC, PHLIBECGKMO);
		if (OGHNHCLGGFL)
		{
			NGJDJEDDAMG(KACPOIDPBMJ, NIGGPCOLPOF, LNAOMDAFBNM);
		}
	}

	private Quaternion DGPFONOELBE(Quaternion GOKLEPHMCJB)
	{
		return toJointSpaceInverse * Quaternion.Inverse(GOKLEPHMCJB) * toJointSpaceDefault;
	}

	private void OLNBMENDCCF(float PBAOGNNEENA, float APBKAILOLNJ, float EPBLGIIMHLC, bool NBHFEHDBOMC, float PHLIBECGKMO)
	{
		positionOffset = targetAnimatedCenterOfMass - rigidbody.worldCenterOfMass;
		if (float.IsNaN(positionOffset.x))
		{
			positionOffset = Vector3.zero;
		}
		float num = PBAOGNNEENA * props.pinWeight * state.NKBIPFFAAFI;
		if (num <= 0f)
		{
			return;
		}
		num = Mathf.Pow(num, APBKAILOLNJ);
		OLNBMENDCCF(rigidbody, positionOffset, targetVelocity, num, EPBLGIIMHLC, PHLIBECGKMO);
		if (NBHFEHDBOMC)
		{
			Vector3 torque = LJHCMLAOBEO.KEHBMHANFIM(rigidbody.rotation, defaultMuscleRotRelToTarget * targetAnimatedWorldRotation);
			torque -= rigidbody.angularVelocity;
			torque *= num;
			rigidbody.AddTorque(torque, ForceMode.VelocityChange);
		}
		if (additionalPin != null)
		{
			Vector3 zero = Vector3.zero;
			zero = additionalPinTargetAnimatedCenterOfMass - additionalRigidbody.worldCenterOfMass;
			if (float.IsNaN(zero.x))
			{
				zero = Vector3.zero;
			}
			OLNBMENDCCF(additionalRigidbody, zero, additionalTargetVelocity, num * additionalPinWeight, EPBLGIIMHLC, PHLIBECGKMO);
		}
	}

	public void KIIKCAMJMHC()
	{
		targetMappedPosition = target.position;
	}

	public void JKFMGBIILGJ()
	{
		_colliders = new Collider[0];
		EENKNEKELCK(joint.transform, ref _colliders, BMMNBNOKDLC: true);
		int childCount = joint.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			BFAECMOHLBJ(joint.transform.GetChild(i), ref _colliders);
		}
		disabledColliders = new bool[_colliders.Length];
	}

	private void BFAECMOHLBJ(Transform GIANBBJADPH, ref Collider[] HCPEGCJLEOB)
	{
		if (!(GIANBBJADPH.GetComponent<Rigidbody>() != null))
		{
			EENKNEKELCK(GIANBBJADPH, ref HCPEGCJLEOB, BMMNBNOKDLC: false);
			int childCount = GIANBBJADPH.childCount;
			for (int i = 0; i < childCount; i++)
			{
				BFAECMOHLBJ(GIANBBJADPH.GetChild(i), ref HCPEGCJLEOB);
			}
		}
	}

	public void JNPEAPINJBJ()
	{
		if (state.OKOMGEOFHIP && !isPropMuscle)
		{
			target.position = transform.TransformPoint(defaultTargetPosRelToMuscle);
			target.rotation = transform.rotation * defaultTargetRotRelToMuscle;
			KGHANDAJJBA[] array = targetChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FFAHJOPCPBL();
			}
		}
	}
}
