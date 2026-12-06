using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

public class PropMuscle : MonoBehaviour
{
	public delegate void BLMDIIAHIKA(PuppetMasterProp PDEEOEDOEGA);

	[HideInInspector]
	public PuppetMaster puppetMaster;

	[Tooltip("The PuppetMasterProp currently held by this Prop Muscle. To pick up a prop, just assign it as propMuscle.currentProp. To drop, set propMuscle.currentProp to null. Replacing this value with another prop drops any previously held props.")]
	public PuppetMasterProp currentProp;

	[Tooltip("Offset of the additional pin from this Prop Muscle in local space.")]
	[PCJDMNDKGFL("Additional Pin")]
	public Vector3 additionalPinOffset = Vector3.forward;

	[CompilerGenerated]
	private PuppetMasterProp PMODEEPLOPC__BackingField;

	public BLMDIIAHIKA OnPickUpProp;

	public BLMDIIAHIKA OnDropProp;

	private Muscle OPLMCELBNPA;

	private PuppetMasterProp FJEHBAONFAJ;

	private Vector3 NHKIPMCPLCP;

	public Muscle DOMHJPOHDJA
	{
		get
		{
			if (OPLMCELBNPA == null)
			{
				OPLMCELBNPA = puppetMaster.PCOEAHJLFBM(GetComponent<ConfigurableJoint>());
			}
			return OPLMCELBNPA;
		}
	}

	public PuppetMasterProp GNFFOHDIKID
	{
		[CompilerGenerated]
		get
		{
			return PMODEEPLOPC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PMODEEPLOPC__BackingField = value;
		}
	}

	public void DFFODAOPDON()
	{
		DOMHJPOHDJA.isPropMuscle = true;
		if (currentProp == null && GNFFOHDIKID == null)
		{
			puppetMaster.DDPHAOJFGPN(DOMHJPOHDJA.index, MuscleDisconnectMode.Sever, GBEHJBBJGCJ: true);
		}
	}

	public void LKOLLIOIEBI()
	{
		if (currentProp != FJEHBAONFAJ && !puppetMaster.PJNLIPDOHKK(DOMHJPOHDJA.index) && !puppetMaster.MBOFMMALBLE(DOMHJPOHDJA.index))
		{
			if (FJEHBAONFAJ != null)
			{
				FJEHBAONFAJ.OJAKCAPLHAF(puppetMaster, DOMHJPOHDJA.index);
				GNFFOHDIKID = null;
				if (OnDropProp != null)
				{
					OnDropProp(FJEHBAONFAJ);
				}
			}
			if (currentProp != null)
			{
				PropMuscle[] propMuscles = puppetMaster.propMuscles;
				foreach (PropMuscle propMuscle in propMuscles)
				{
					if (propMuscle != this && propMuscle.currentProp == currentProp)
					{
						propMuscle.KFDGFAMLKFC();
					}
				}
				if (DOMHJPOHDJA.state.OKOMGEOFHIP)
				{
					puppetMaster.EKPABBJCAKC(DOMHJPOHDJA.index);
				}
				currentProp.HCMFPKEGPIA(puppetMaster, DOMHJPOHDJA.index);
				DOMHJPOHDJA.rigidbody.centerOfMass = currentProp.JFKHECHPGFK;
				DOMHJPOHDJA.rigidbody.inertiaTensor = currentProp.DCNCBGELFAM;
				GNFFOHDIKID = currentProp;
				if (OnPickUpProp != null)
				{
					OnPickUpProp(currentProp);
				}
			}
			else
			{
				puppetMaster.DDPHAOJFGPN(DOMHJPOHDJA.index, MuscleDisconnectMode.Sever, GBEHJBBJGCJ: true);
			}
			FJEHBAONFAJ = currentProp;
		}
		if (!(currentProp != null))
		{
			return;
		}
		DOMHJPOHDJA.rigidbody.mass = currentProp.mass;
		if (DOMHJPOHDJA.additionalPin != null)
		{
			DOMHJPOHDJA.additionalPinWeight = currentProp.additionalPinWeight;
			DOMHJPOHDJA.additionalRigidbody.mass = currentProp.additionalPinMass;
			DOMHJPOHDJA.additionalRigidbody.drag = DOMHJPOHDJA.rigidbody.drag;
			DOMHJPOHDJA.additionalRigidbody.angularDrag = DOMHJPOHDJA.rigidbody.angularDrag;
			DOMHJPOHDJA.additionalRigidbody.useGravity = DOMHJPOHDJA.rigidbody.useGravity;
			DOMHJPOHDJA.additionalRigidbody.inertiaTensor = Vector3.one * 1E-05f;
			Vector3 vector = additionalPinOffset + currentProp.additionalPinOffsetAdd;
			if (NHKIPMCPLCP != vector)
			{
				DOMHJPOHDJA.additionalPinTarget.localPosition = vector;
				DOMHJPOHDJA.additionalPin.connectedAnchor = vector;
				NHKIPMCPLCP = vector;
			}
		}
	}

	public bool ONNAJOPJIDO()
	{
		if (!puppetMaster.JOHCLJKEGLP)
		{
			Debug.LogError("Can not call RemoveAdditionalPin on an uninitiated PuppetMaster.", transform);
			return false;
		}
		if (DOMHJPOHDJA.additionalPin == null)
		{
			return false;
		}
		Object.Destroy(DOMHJPOHDJA.additionalPin.gameObject);
		Object.Destroy(DOMHJPOHDJA.additionalPinTarget.gameObject);
		DOMHJPOHDJA.additionalPin = null;
		DOMHJPOHDJA.additionalPinTarget = null;
		return true;
	}

	public bool AJBDDOJGNMJ()
	{
		if (!puppetMaster.JOHCLJKEGLP)
		{
			Debug.LogError("Can not call AddAdditionalPin on an uninitiated PuppetMaster.", transform);
			return false;
		}
		if (DOMHJPOHDJA.additionalPin != null)
		{
			return false;
		}
		GameObject gameObject = new GameObject("Additional Pin");
		gameObject.gameObject.layer = base.gameObject.layer;
		gameObject.transform.parent = transform;
		gameObject.transform.localPosition = additionalPinOffset;
		gameObject.transform.localRotation = Quaternion.identity;
		NHKIPMCPLCP = additionalPinOffset;
		gameObject.AddComponent<Rigidbody>();
		ConfigurableJoint configurableJoint = gameObject.AddComponent<ConfigurableJoint>();
		configurableJoint.connectedBody = DOMHJPOHDJA.joint.GetComponent<Rigidbody>();
		configurableJoint.autoConfigureConnectedAnchor = false;
		configurableJoint.connectedAnchor = additionalPinOffset;
		configurableJoint.xMotion = ConfigurableJointMotion.Locked;
		configurableJoint.yMotion = ConfigurableJointMotion.Locked;
		configurableJoint.zMotion = ConfigurableJointMotion.Locked;
		configurableJoint.angularXMotion = ConfigurableJointMotion.Locked;
		configurableJoint.angularYMotion = ConfigurableJointMotion.Locked;
		configurableJoint.angularZMotion = ConfigurableJointMotion.Locked;
		GameObject gameObject2 = new GameObject("Additional Pin Target");
		gameObject2.layer = DOMHJPOHDJA.target.gameObject.layer;
		gameObject2.transform.parent = DOMHJPOHDJA.target;
		gameObject2.transform.position = gameObject.transform.position;
		gameObject2.transform.rotation = gameObject.transform.rotation;
		DOMHJPOHDJA.additionalPin = configurableJoint;
		DOMHJPOHDJA.additionalPinTarget = gameObject2.transform;
		DOMHJPOHDJA.OKDKKKIAJOH();
		return true;
	}

	private void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying && !(DOMHJPOHDJA.target == null))
		{
			DOMHJPOHDJA.target.position = transform.position;
			DOMHJPOHDJA.target.rotation = transform.rotation;
			if (DOMHJPOHDJA.additionalPin != null && DOMHJPOHDJA.additionalPinTarget != null)
			{
				DOMHJPOHDJA.additionalPin.transform.localPosition = additionalPinOffset;
				DOMHJPOHDJA.additionalPin.transform.localRotation = Quaternion.identity;
				DOMHJPOHDJA.additionalPinTarget.position = DOMHJPOHDJA.additionalPin.transform.position;
				DOMHJPOHDJA.additionalPinTarget.rotation = DOMHJPOHDJA.additionalPin.transform.rotation;
			}
		}
	}

	public void KFDGFAMLKFC()
	{
		currentProp = null;
		FJEHBAONFAJ = null;
		GNFFOHDIKID = null;
		puppetMaster.DDPHAOJFGPN(DOMHJPOHDJA.index, MuscleDisconnectMode.Sever, GBEHJBBJGCJ: true);
	}
}
