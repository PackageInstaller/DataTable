using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class AnimatorVFXPlayer : StateMachineBehaviour
{
	private EntityDriver _driver;

	private float delayTimer;

	public string configGroup;

	public float configDelay;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (_driver == null)
		{
			_driver = animator.transform.parent.GetComponent<EntityDriver>();
		}
		delayTimer = 0f;
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!(_driver == null) && delayTimer != -1f)
		{
			delayTimer += Time.deltaTime;
			if (delayTimer >= configDelay)
			{
				_driver.PlayAnimVFX(this);
				delayTimer = -1f;
			}
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (_driver != null)
		{
			_driver.RestoreAnimVFX(this);
		}
	}
}
