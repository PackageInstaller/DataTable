using UnityEngine;

namespace GF2.Battle;

public class EffectCollideTrigger : MonoBehaviour
{
	private Collider GNBGFEDNNOD;

	private Rigidbody GLFHMMOABAH;

	public Collider KBDNICPNPCP => GNBGFEDNNOD;

	public void Awake()
	{
		BoxCollider component = gameObject.GetComponent<BoxCollider>();
		if (!(component == null))
		{
			component.enabled = true;
			component.isTrigger = true;
			if (GLFHMMOABAH == null)
			{
				GLFHMMOABAH = gameObject.AddComponent<Rigidbody>();
				GLFHMMOABAH.isKinematic = false;
				GLFHMMOABAH.useGravity = false;
			}
		}
	}

	public void MHKAGCKDCEL()
	{
		GNBGFEDNNOD = null;
	}

	public EffectCollideTrigger()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnTriggerEnter(Collider KILFPECINGN)
	{
		GNBGFEDNNOD = KILFPECINGN;
	}
}
