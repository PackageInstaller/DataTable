using UnityEngine;

public class AnimatorPause : StateMachineBehaviour
{
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!animator.IsInTransition(layerIndex))
		{
			animator.cullingMode = AnimatorCullingMode.CullCompletely;
		}
	}
}
