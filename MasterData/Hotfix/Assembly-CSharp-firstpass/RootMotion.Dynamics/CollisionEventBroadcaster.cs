using UnityEngine;

namespace RootMotion.Dynamics;

public class CollisionEventBroadcaster : MonoBehaviour
{
	public CHNEBJENGEA listener;

	public MuscleLite muscle;

	private void OnCollisionEnter(Collision BMALJDGNHOM)
	{
		if (listener != null)
		{
			listener.LDBDEBDOGPF(BMALJDGNHOM, this);
		}
	}

	private void OnCollisionStay(Collision BMALJDGNHOM)
	{
		if (listener != null)
		{
			listener.ILHCJBDFPDL(BMALJDGNHOM, this);
		}
	}

	private void OnCollisionExit(Collision BMALJDGNHOM)
	{
		if (listener != null)
		{
			listener.CAJPKBHDLNG(BMALJDGNHOM, this);
		}
	}
}
