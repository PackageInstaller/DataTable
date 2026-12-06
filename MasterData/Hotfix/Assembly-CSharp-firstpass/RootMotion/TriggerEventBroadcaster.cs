using UnityEngine;

namespace RootMotion;

public class TriggerEventBroadcaster : MonoBehaviour
{
	public GameObject target;

	private void OnTriggerEnter(Collider KILFPECINGN)
	{
		if (target != null)
		{
			target.SendMessage("OnTriggerEnter", KILFPECINGN, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void OnTriggerStay(Collider KILFPECINGN)
	{
		if (target != null)
		{
			target.SendMessage("OnTriggerStay", KILFPECINGN, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void OnTriggerExit(Collider KILFPECINGN)
	{
		if (target != null)
		{
			target.SendMessage("OnTriggerExit", KILFPECINGN, SendMessageOptions.DontRequireReceiver);
		}
	}
}
