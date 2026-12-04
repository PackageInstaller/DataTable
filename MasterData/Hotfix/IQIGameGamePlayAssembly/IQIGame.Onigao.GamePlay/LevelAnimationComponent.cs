namespace IQIGame.Onigao.GamePlay;

public class LevelAnimationComponent : EntityAnimationComponent
{
	public LevelPlayRealityEntity entity => _entity as LevelPlayRealityEntity;

	public override uint MaxStore => 100u;

	public void PlayAttack()
	{
		if (animator != null)
		{
			animator.CrossFade(AnimationConst.Name_Attact, 0f);
		}
	}

	public void PlayJumpStart(float crocssTime)
	{
		if (animator != null)
		{
			animator.CrossFade(AnimationConst.Name_JumpStart, crocssTime);
		}
	}

	public void PlayJumpStartTrigger()
	{
		if (animator != null)
		{
			animator.SetTrigger(AnimationConst.Param_JumpStart);
		}
	}

	public void TriggerJumpEnd()
	{
		if (animator != null)
		{
			animator.SetTrigger(AnimationConst.Param_JumpEnd);
		}
	}

	public void PlayStateOpenClose(bool isOpen, float normalizedDuration = 0.1f)
	{
		if (animator == null)
		{
			return;
		}
		if (isOpen)
		{
			if (animator.HasState(0, AnimationConst.Name_State_Open1))
			{
				if (normalizedDuration > 0f)
				{
					animator.CrossFade(AnimationConst.Name_State_Open1, normalizedDuration);
				}
				else
				{
					animator.Play(AnimationConst.Name_State_Open1);
				}
			}
		}
		else if (animator.HasState(0, AnimationConst.Name_State_Close2))
		{
			if (normalizedDuration > 0f)
			{
				animator.CrossFade(AnimationConst.Name_State_Close2, normalizedDuration);
			}
			else
			{
				animator.Play(AnimationConst.Name_State_Close2);
			}
		}
	}

	public void PlayStateOpenCloseEnd(bool isOpen)
	{
		if (animator != null)
		{
			int num = (isOpen ? AnimationConst.Name_State_Open1 : AnimationConst.Name_State_Close2);
			if (animator.HasState(0, num))
			{
				animator.CrossFade(num, 0f, 0, 1f);
			}
		}
	}

	public void PlayWarn()
	{
		if (animator != null)
		{
			animator.CrossFade(AnimationConst.Name_Warn, 0f);
		}
	}

	public void PlayHit()
	{
		if (animator != null)
		{
			animator.CrossFade(AnimationConst.Name_Hit, 0f);
		}
	}
}
