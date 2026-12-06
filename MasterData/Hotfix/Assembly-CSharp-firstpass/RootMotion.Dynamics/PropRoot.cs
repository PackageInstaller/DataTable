using UnityEngine;

namespace RootMotion.Dynamics;

[HelpURL("http://root-motion.com/puppetmasterdox/html/page6.html")]
[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/Prop Root")]
public class PropRoot : MonoBehaviour
{
	[Tooltip("Reference to the PuppetMaster component.")]
	public PuppetMaster puppetMaster;

	[Tooltip("If a prop is connected, what will its joint be connected to?")]
	public Rigidbody connectTo;

	[Tooltip("Is there a Prop connected to this PropRoot? Simply assign this value to connect, replace or drop props.")]
	public Prop currentProp;

	private Prop FJEHBAONFAJ;

	private bool OPBDEGIICGB;

	private void Awake()
	{
		Debug.LogWarning("PropRoot and Prop system is deprecated. Please see the 'Prop' demo to learn about the new easier and much more performance-efficient PropMuscle and PuppetMasterProp system.", transform);
		if (currentProp != null)
		{
			currentProp.BHAELENCJPC(this);
		}
	}

	public void KJEDJMLGGJK()
	{
		if (!(FJEHBAONFAJ == null))
		{
			puppetMaster.FKDIINGDGJM(FJEHBAONFAJ.muscle, HLLJKAGFILA: true);
			FJEHBAONFAJ.OJAKCAPLHAF();
			currentProp = null;
			FJEHBAONFAJ = null;
		}
	}

	private void FixedUpdate()
	{
		OPBDEGIICGB = true;
		if (!(currentProp == FJEHBAONFAJ) && (!(currentProp != null) || currentProp.JOHCLJKEGLP))
		{
			if (currentProp == null)
			{
				puppetMaster.FKDIINGDGJM(FJEHBAONFAJ.muscle, HLLJKAGFILA: true);
				FJEHBAONFAJ.OJAKCAPLHAF();
			}
			if (FJEHBAONFAJ == null)
			{
				DEMNJMAABAB(currentProp);
			}
			if (FJEHBAONFAJ != null && currentProp != null)
			{
				puppetMaster.FKDIINGDGJM(FJEHBAONFAJ.muscle, HLLJKAGFILA: true);
				DEMNJMAABAB(currentProp);
			}
			FJEHBAONFAJ = currentProp;
		}
	}

	private void Update()
	{
		if (OPBDEGIICGB && currentProp != null && FJEHBAONFAJ == currentProp && currentProp.muscle.connectedBody == null)
		{
			currentProp.OJAKCAPLHAF();
			currentProp = null;
			FJEHBAONFAJ = null;
		}
	}

	private void DEMNJMAABAB(Prop PDEEOEDOEGA)
	{
		PDEEOEDOEGA.transform.position = transform.position;
		PDEEOEDOEGA.transform.rotation = transform.rotation;
		PDEEOEDOEGA.HCMFPKEGPIA(this);
		puppetMaster.KAAKOAIBGLP(PDEEOEDOEGA.muscle, PDEEOEDOEGA.transform, connectTo, transform, PDEEOEDOEGA.muscleProps, PGBDFPDNOGO: false, PDEEOEDOEGA.forceLayers);
		if (PDEEOEDOEGA.additionalPin != null && PDEEOEDOEGA.additionalPinTarget != null)
		{
			puppetMaster.KAAKOAIBGLP(PDEEOEDOEGA.additionalPin, PDEEOEDOEGA.additionalPinTarget, PDEEOEDOEGA.muscle.GetComponent<Rigidbody>(), PDEEOEDOEGA.transform, new Muscle.Props(PDEEOEDOEGA.additionalPinWeight, 0f, 0f, 0f, Muscle.Group.Prop), PGBDFPDNOGO: true, PDEEOEDOEGA.forceLayers);
		}
	}

	private void IAJOOEPBCPK()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/page6.html");
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/class_root_motion_1_1_dynamics_1_1_prop_root.html");
	}
}
