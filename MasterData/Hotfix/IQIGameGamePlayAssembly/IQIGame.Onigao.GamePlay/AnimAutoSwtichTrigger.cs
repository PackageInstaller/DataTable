using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class AnimAutoSwtichTrigger : StateMachineBehaviour
{
	[SerializeField]
	public bool autoSwitch;

	[SerializeField]
	public string autoTriggerName;

	[SerializeField]
	public Vector2 autoSwitchInterval;

	[SerializeField]
	public AnimSwitchResetType resetType;

	public string resetParameterName;

	private float _nextTimer;

	private float _nextSwitchTime;

	private int _enterStateCount;

	public bool enterState
	{
		get
		{
			return _enterStateCount > 0;
		}
		set
		{
			_enterStateCount += (value ? 1 : (-1));
		}
	}

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		enterState = true;
		if (autoSwitch)
		{
			RandomNextSwitchTime();
		}
	}

	private void RandomNextSwitchTime()
	{
		_nextTimer = 0f;
		_nextSwitchTime = Random.Range(autoSwitchInterval.x, autoSwitchInterval.y);
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (enterState && autoSwitch)
		{
			bool flag = true;
			if (resetType == AnimSwitchResetType.SpeedGreatZero && (double)Mathf.Abs(animator.GetFloat(resetParameterName)) >= 0.001)
			{
				_nextTimer = 0f;
				flag = false;
			}
			if (flag)
			{
				_nextTimer += Time.deltaTime;
			}
			if (_nextTimer >= _nextSwitchTime)
			{
				animator.SetTrigger(autoTriggerName);
				_nextTimer = 0f;
			}
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		enterState = false;
	}
}
