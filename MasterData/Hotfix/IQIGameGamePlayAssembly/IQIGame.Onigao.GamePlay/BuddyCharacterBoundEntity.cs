using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BuddyCharacterBoundEntity : BaseBuddyEntity
{
	private int _lastMasterStateHash;

	public override BuddyType type => BuddyType.CharacterBound;

	public override void OnPoolReset()
	{
		base.OnPoolReset();
		_lastMasterStateHash = 0;
	}

	public override AnimatorAgent GetAnimator()
	{
		AnimatorAgent animator = base.GetAnimator();
		AnimAutoSwtichTrigger behaviour = animator.animator.GetBehaviour<AnimAutoSwtichTrigger>();
		if (behaviour != null)
		{
			behaviour.autoSwitch = false;
		}
		return animator;
	}

	protected override void UpdateByMasterAnimState()
	{
		base.UpdateByMasterAnimState();
		Animator animator = _master?.GetAnimator()?.animator;
		if (!(animator == null))
		{
			int shortNameHash = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
			bool flag = false;
			int lastMasterStateHash = _lastMasterStateHash;
			if (lastMasterStateHash != shortNameHash)
			{
				flag = true;
			}
			_lastMasterStateHash = shortNameHash;
			if (flag)
			{
				OnMasterStateChanged(lastMasterStateHash, shortNameHash);
			}
		}
	}

	private void OnMasterStateChanged(int lastStateNameHash, int curStateNameHash)
	{
		if (curStateNameHash == AnimationConst.Name_LongIdle)
		{
			transform.position = _master.transform.position;
			_animator.SetTrigger(AnimationConst.Name_Stand2Idle);
		}
		else if (lastStateNameHash == AnimationConst.Name_LongIdle)
		{
			transform.position = GetFollowPoint();
		}
	}
}
