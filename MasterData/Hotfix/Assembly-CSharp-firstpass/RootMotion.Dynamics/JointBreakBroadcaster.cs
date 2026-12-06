using UnityEngine;

namespace RootMotion.Dynamics;

public class JointBreakBroadcaster : MonoBehaviour
{
	[HideInInspector]
	public PuppetMaster puppetMaster;

	[HideInInspector]
	public int muscleIndex;

	private void OnJointBreak()
	{
		if (enabled)
		{
			puppetMaster.FKDIINGDGJM(puppetMaster.muscles[muscleIndex].joint, HLLJKAGFILA: true, OPOLGJJIKPL: true, MuscleRemoveMode.Numb);
		}
	}
}
