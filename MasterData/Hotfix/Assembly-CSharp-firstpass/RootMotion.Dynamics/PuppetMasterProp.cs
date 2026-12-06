using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

public class PuppetMasterProp : MonoBehaviour
{
	[Tooltip("Mesh Root will be parented to Prop Muscle's target when this prop is picked up. To make sure the mesh and the colliders match up, Mesh Root's localPosition/Rotation must be zero.")]
	public Transform meshRoot;

	[Tooltip("The muscle properties that will be applied to the Prop Muscle when this prop is picked up.")]
	public Muscle.Props muscleProps;

	[Tooltip("If true, this prop's layer will be forced to PuppetMaster layer and target's layer forced to PuppetMaster's Target Root's layer when the prop is picked up.")]
	public bool forceLayers = true;

	[Tooltip("Mass of the prop while picked up. When dropped, mass of the original Rigidbody will be used.")]
	public float mass = 1f;

	[Tooltip("This has no other purpose but helping you distinguish props by PropMuscle.currentProp.propType.")]
	public int propType;

	[Tooltip("If assigned, sets prop colliders to this PhysicMaterial when picked up. If no material assigned, will maintain the original PhysicMaterial (unless otherwise controlled by BehaviourPuppet's Group Overrides).")]
	[PCJDMNDKGFL("Materials")]
	public PhysicMaterial pickedUpMaterial;

	[Tooltip("Adds this to Prop Muscle's 'Additional Pin Offset' when this prop is picked up.")]
	[PCJDMNDKGFL("Additional Pin")]
	public Vector3 additionalPinOffsetAdd;

	[Tooltip("The pin weight multiplier of the additional pin. Increasing this weight will make the prop follow animation better, but will increase jitter when colliding with objects.")]
	[Range(0f, 1f)]
	public float additionalPinWeight = 1f;

	[Tooltip("Multiplies the mass of the additional pin by this value when this prop is picked up. The Rigidbody on this prop will be destroyed on pick-up and reattached on drop, so its mass is not used while picked up.")]
	public float additionalPinMass = 1f;

	[CompilerGenerated]
	private bool MCDADMPCAHM__BackingField;

	[CompilerGenerated]
	private Vector3 IAHIOEJPGHM__BackingField;

	[CompilerGenerated]
	private Vector3 NGOAHLMDNOF__BackingField;

	[CompilerGenerated]
	private Muscle EIGBJOKPGDF__BackingField;

	private int ENLFKOICPKG;

	private Transform BCDPINDKJNF;

	private Collider[] HCPEGCJLEOB = new Collider[0];

	private PhysicMaterial[] JPAOOKHIAMH = new PhysicMaterial[0];

	private Rigidbody JEOBKKJDPFE;

	private float MKIGLGKJBGA;

	private float FDNJBFLDJFD;

	private float NJOIFOMAOKO;

	private bool LDIFHOOKBMG;

	private bool JAJAENHLNAI;

	private RigidbodyInterpolation INKGMCCMDKF;

	private CollisionDetectionMode OKNJDDKFPIE;

	private RigidbodyConstraints IGLBNMLFMAE;

	private Collider[] MCJPOBANBNI = new Collider[0];

	public bool NFMNKGGMPNL
	{
		[CompilerGenerated]
		get
		{
			return MCDADMPCAHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCDADMPCAHM__BackingField = value;
		}
	}

	public Vector3 DCNCBGELFAM
	{
		[CompilerGenerated]
		get
		{
			return IAHIOEJPGHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IAHIOEJPGHM__BackingField = value;
		}
	}

	public Vector3 JFKHECHPGFK
	{
		[CompilerGenerated]
		get
		{
			return NGOAHLMDNOF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGOAHLMDNOF__BackingField = value;
		}
	}

	protected Muscle PBCLALJMAII
	{
		[CompilerGenerated]
		get
		{
			return EIGBJOKPGDF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIGBJOKPGDF__BackingField = value;
		}
	}

	private void LKKFMLELGNL()
	{
		if (!(JEOBKKJDPFE != null))
		{
			JEOBKKJDPFE = gameObject.AddComponent<Rigidbody>();
			JEOBKKJDPFE.mass = MKIGLGKJBGA;
			JEOBKKJDPFE.drag = FDNJBFLDJFD;
			JEOBKKJDPFE.angularDrag = NJOIFOMAOKO;
			JEOBKKJDPFE.useGravity = LDIFHOOKBMG;
			JEOBKKJDPFE.isKinematic = JAJAENHLNAI;
			JEOBKKJDPFE.interpolation = INKGMCCMDKF;
			JEOBKKJDPFE.collisionDetectionMode = OKNJDDKFPIE;
			JEOBKKJDPFE.constraints = IGLBNMLFMAE;
		}
	}

	protected virtual void Awake()
	{
		JEOBKKJDPFE = GetComponent<Rigidbody>();
		BCDPINDKJNF = transform.parent;
		HCPEGCJLEOB = GetComponentsInChildren<Collider>();
		JPAOOKHIAMH = new PhysicMaterial[HCPEGCJLEOB.Length];
		for (int i = 0; i < HCPEGCJLEOB.Length; i++)
		{
			JPAOOKHIAMH[i] = HCPEGCJLEOB[i].sharedMaterial;
		}
	}

	public Rigidbody GEOAGBONEMO()
	{
		if (JEOBKKJDPFE != null)
		{
			return JEOBKKJDPFE;
		}
		if (NFMNKGGMPNL)
		{
			return PBCLALJMAII.rigidbody;
		}
		return null;
	}

	public void HCMFPKEGPIA(PuppetMaster IODHGLEDMGI, int PGKKJMFKFHC)
	{
		AJGCHBJLGGK();
		transform.parent = IODHGLEDMGI.muscles[PGKKJMFKFHC].transform;
		transform.position = IODHGLEDMGI.muscles[PGKKJMFKFHC].transform.position;
		transform.rotation = IODHGLEDMGI.muscles[PGKKJMFKFHC].transform.rotation;
		meshRoot.parent = IODHGLEDMGI.muscles[PGKKJMFKFHC].target;
		meshRoot.localPosition = Vector3.zero;
		meshRoot.localRotation = Quaternion.identity;
		IODHGLEDMGI.muscles[PGKKJMFKFHC].props = muscleProps;
		if (pickedUpMaterial != null)
		{
			Collider[] hCPEGCJLEOB = HCPEGCJLEOB;
			for (int i = 0; i < hCPEGCJLEOB.Length; i++)
			{
				hCPEGCJLEOB[i].sharedMaterial = pickedUpMaterial;
			}
		}
		if (forceLayers)
		{
			Collider[] hCPEGCJLEOB = HCPEGCJLEOB;
			foreach (Collider collider in hCPEGCJLEOB)
			{
				if (!collider.isTrigger)
				{
					collider.gameObject.layer = IODHGLEDMGI.muscles[PGKKJMFKFHC].joint.gameObject.layer;
				}
			}
		}
		IODHGLEDMGI.muscles[PGKKJMFKFHC].colliders = HCPEGCJLEOB;
		IODHGLEDMGI.FPGCGNMLMFO(IODHGLEDMGI.muscles[PGKKJMFKFHC]);
		NFMNKGGMPNL = true;
		PBCLALJMAII = IODHGLEDMGI.muscles[PGKKJMFKFHC];
		OPHMNNCJPMH(IODHGLEDMGI, PGKKJMFKFHC);
	}

	protected virtual void Update()
	{
		if (NFMNKGGMPNL)
		{
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
		}
	}

	protected virtual void Start()
	{
		muscleProps.group = Muscle.Group.Prop;
		if (meshRoot == null)
		{
			Debug.LogError("PuppetMasterProp does not have a 'Mesh Root' Transform assigned.", transform);
			enabled = false;
			return;
		}
		if (meshRoot == transform)
		{
			Debug.LogError("PuppetMasterProp's 'Mesh Root' can not be the PuppetMasterProp's own Transform.", transform);
			enabled = false;
			return;
		}
		ENLFKOICPKG = gameObject.layer;
		Collider[] hCPEGCJLEOB = HCPEGCJLEOB;
		foreach (Collider collider in hCPEGCJLEOB)
		{
			if (!collider.isTrigger)
			{
				ENLFKOICPKG = collider.gameObject.layer;
				break;
			}
		}
	}

	protected virtual void OnDrop(PuppetMaster IODHGLEDMGI, int PGKKJMFKFHC)
	{
	}

	private void AJGCHBJLGGK()
	{
		if (!(JEOBKKJDPFE == null))
		{
			DCNCBGELFAM = JEOBKKJDPFE.inertiaTensor;
			JFKHECHPGFK = JEOBKKJDPFE.centerOfMass;
			MKIGLGKJBGA = JEOBKKJDPFE.mass;
			FDNJBFLDJFD = JEOBKKJDPFE.drag;
			NJOIFOMAOKO = JEOBKKJDPFE.angularDrag;
			LDIFHOOKBMG = JEOBKKJDPFE.useGravity;
			JAJAENHLNAI = JEOBKKJDPFE.isKinematic;
			INKGMCCMDKF = JEOBKKJDPFE.interpolation;
			OKNJDDKFPIE = JEOBKKJDPFE.collisionDetectionMode;
			IGLBNMLFMAE = JEOBKKJDPFE.constraints;
			Object.Destroy(JEOBKKJDPFE);
		}
	}

	protected virtual void OPHMNNCJPMH(PuppetMaster IODHGLEDMGI, int PGKKJMFKFHC)
	{
	}

	private void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying)
		{
			if (muscleProps != null)
			{
				muscleProps.group = Muscle.Group.Prop;
			}
			if (meshRoot != null && meshRoot != transform)
			{
				meshRoot.parent = transform;
				meshRoot.position = transform.position;
				meshRoot.rotation = transform.rotation;
			}
		}
	}

	public void OJAKCAPLHAF(PuppetMaster IODHGLEDMGI, int PGKKJMFKFHC)
	{
		if (!IODHGLEDMGI.muscles[PGKKJMFKFHC].joint.gameObject.activeInHierarchy)
		{
			transform.position = IODHGLEDMGI.muscles[PGKKJMFKFHC].target.position;
			transform.rotation = IODHGLEDMGI.muscles[PGKKJMFKFHC].target.rotation;
		}
		LKKFMLELGNL();
		if (!IODHGLEDMGI.muscles[PGKKJMFKFHC].joint.gameObject.activeInHierarchy || IODHGLEDMGI.muscles[PGKKJMFKFHC].rigidbody.isKinematic)
		{
			JEOBKKJDPFE.velocity = IODHGLEDMGI.muscles[PGKKJMFKFHC].mappedVelocity;
			JEOBKKJDPFE.angularVelocity = IODHGLEDMGI.muscles[PGKKJMFKFHC].mappedAngularVelocity;
		}
		transform.parent = BCDPINDKJNF;
		meshRoot.parent = transform;
		meshRoot.localPosition = Vector3.zero;
		meshRoot.localRotation = Quaternion.identity;
		for (int i = 0; i < HCPEGCJLEOB.Length; i++)
		{
			HCPEGCJLEOB[i].sharedMaterial = JPAOOKHIAMH[i];
		}
		IODHGLEDMGI.DBBHABGFMCL(IODHGLEDMGI.muscles[PGKKJMFKFHC], HKEDOGKOAGN: false);
		IODHGLEDMGI.muscles[PGKKJMFKFHC].colliders = MCJPOBANBNI;
		if (forceLayers)
		{
			Collider[] hCPEGCJLEOB = HCPEGCJLEOB;
			foreach (Collider collider in hCPEGCJLEOB)
			{
				if (!collider.isTrigger)
				{
					collider.gameObject.layer = ENLFKOICPKG;
				}
			}
		}
		NFMNKGGMPNL = false;
		PBCLALJMAII = null;
		OnDrop(IODHGLEDMGI, PGKKJMFKFHC);
	}
}
