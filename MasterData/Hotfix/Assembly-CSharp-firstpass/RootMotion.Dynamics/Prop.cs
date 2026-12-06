using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

public abstract class Prop : MonoBehaviour
{
	[Tooltip("This has no other purpose but helping you distinguish props by PropRoot.currentProp.propType.")]
	public int propType;

	[Tooltip("The Muscle of this prop.")]
	[PCJDMNDKGFL("Muscle")]
	public ConfigurableJoint muscle;

	[Tooltip("The muscle properties that will be applied to the Muscle on pickup.")]
	public Muscle.Props muscleProps = new Muscle.Props();

	[Tooltip("If true, this prop's layer will be forced to PuppetMaster layer and target's layer forced to PuppetMaster's Target Root's layer when the prop is picked up.")]
	public bool forceLayers = true;

	[Tooltip("Optinal additional pin, useful for long melee weapons that would otherwise require a lot of muscle force and solver iterations to be swinged quickly. Should normally be without any colliders attached. The position of the pin, its mass and the pin weight will effect how the prop will handle.")]
	[PCJDMNDKGFL("Additional Pin")]
	public ConfigurableJoint additionalPin;

	[Tooltip("Target Transform for the additional pin.")]
	public Transform additionalPinTarget;

	[Tooltip("The pin weight of the additional pin. Increasing this weight will make the prop follow animation better, but will increase jitter when colliding with objects.")]
	[Range(0f, 1f)]
	public float additionalPinWeight = 1f;

	[Tooltip("If assigned, sets prop colliders to this PhysicMaterial when picked up.")]
	[PCJDMNDKGFL("Materials")]
	public PhysicMaterial pickedUpMaterial;

	[Tooltip("If assigned, sets prop colliders to this PhysicMaterial when dropped.")]
	public PhysicMaterial droppedMaterial;

	[CompilerGenerated]
	private PropRoot MNKJLCIEOAL__BackingField;

	[CompilerGenerated]
	private bool NCDLAPELBFD__BackingField;

	private ConfigurableJointMotion HOMDALLLCPN;

	private ConfigurableJointMotion KEPPOPIHKLN;

	private ConfigurableJointMotion KDAILMDCMDB;

	private ConfigurableJointMotion NCMNNEADDLM;

	private ConfigurableJointMotion IFEJDHFFBCL;

	private ConfigurableJointMotion HMLKEHBFCCK;

	private Collider[] HCPEGCJLEOB = new Collider[0];

	public bool NFMNKGGMPNL => PMAIMBIDBBL != null;

	public PropRoot PMAIMBIDBBL
	{
		[CompilerGenerated]
		get
		{
			return MNKJLCIEOAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MNKJLCIEOAL__BackingField = value;
		}
	}

	public bool JOHCLJKEGLP
	{
		[CompilerGenerated]
		get
		{
			return NCDLAPELBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCDLAPELBFD__BackingField = value;
		}
	}

	protected virtual void OPHMNNCJPMH(PropRoot PMAIMBIDBBL)
	{
	}

	private void OnDrawGizmos()
	{
		if (!(muscle == null) && !Application.isPlaying)
		{
			transform.position = muscle.transform.position;
			transform.rotation = muscle.transform.rotation;
			if (additionalPinTarget != null && additionalPin != null)
			{
				additionalPinTarget.position = additionalPin.transform.position;
			}
			muscleProps.group = Muscle.Group.Prop;
		}
	}

	protected virtual void HEDCNIKFCDC()
	{
	}

	public void HCMFPKEGPIA(PropRoot PMAIMBIDBBL)
	{
		muscle.xMotion = HOMDALLLCPN;
		muscle.yMotion = KEPPOPIHKLN;
		muscle.zMotion = KDAILMDCMDB;
		muscle.angularXMotion = NCMNNEADDLM;
		muscle.angularYMotion = IFEJDHFFBCL;
		muscle.angularZMotion = HMLKEHBFCCK;
		this.PMAIMBIDBBL = PMAIMBIDBBL;
		muscle.gameObject.layer = PMAIMBIDBBL.puppetMaster.gameObject.layer;
		Collider[] hCPEGCJLEOB = HCPEGCJLEOB;
		foreach (Collider collider in hCPEGCJLEOB)
		{
			if (!collider.isTrigger)
			{
				collider.gameObject.layer = muscle.gameObject.layer;
			}
		}
		MNEKCHKEIJP(pickedUpMaterial);
		OPHMNNCJPMH(PMAIMBIDBBL);
	}

	public void BHAELENCJPC(PropRoot PMAIMBIDBBL)
	{
		this.PMAIMBIDBBL = PMAIMBIDBBL;
	}

	private void IKFDIFMHGFB()
	{
		muscle.connectedBody = null;
		muscle.targetRotation = Quaternion.identity;
		JointDrive slerpDrive = new JointDrive
		{
			positionSpring = 0f
		};
		muscle.slerpDrive = slerpDrive;
		muscle.xMotion = ConfigurableJointMotion.Free;
		muscle.yMotion = ConfigurableJointMotion.Free;
		muscle.zMotion = ConfigurableJointMotion.Free;
		muscle.angularXMotion = ConfigurableJointMotion.Free;
		muscle.angularYMotion = ConfigurableJointMotion.Free;
		muscle.angularZMotion = ConfigurableJointMotion.Free;
	}

	private void Start()
	{
		Debug.LogWarning("PropRoot and Prop system is deprecated. Please see the 'Prop' demo to learn about the new easier and much more performance-efficient PropMuscle and PuppetMasterProp system.", transform);
		if (transform.position != muscle.transform.position)
		{
			Debug.LogError("Prop target position must match exactly with its muscle's position!", transform);
		}
		HOMDALLLCPN = muscle.xMotion;
		KEPPOPIHKLN = muscle.yMotion;
		KDAILMDCMDB = muscle.zMotion;
		NCMNNEADDLM = muscle.angularXMotion;
		IFEJDHFFBCL = muscle.angularYMotion;
		HMLKEHBFCCK = muscle.angularZMotion;
		HCPEGCJLEOB = muscle.GetComponentsInChildren<Collider>();
		if (!NFMNKGGMPNL)
		{
			IKFDIFMHGFB();
		}
		HEDCNIKFCDC();
		JOHCLJKEGLP = true;
	}

	protected virtual void OnDrop()
	{
	}

	public void OJAKCAPLHAF()
	{
		PMAIMBIDBBL = null;
		MNEKCHKEIJP(droppedMaterial);
		OnDrop();
	}

	private void MNEKCHKEIJP(PhysicMaterial GBHHJDCNCLH)
	{
		if (!(GBHHJDCNCLH == null))
		{
			Collider[] hCPEGCJLEOB = HCPEGCJLEOB;
			for (int i = 0; i < hCPEGCJLEOB.Length; i++)
			{
				hCPEGCJLEOB[i].sharedMaterial = GBHHJDCNCLH;
			}
		}
	}
}
