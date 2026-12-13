using DG.Tweening;
using UnityEngine;

public class FadeMaterialStateMachine : StateMachineBehaviour
{
	public float mfStartTime;

	public float mfDuration;

	public float mfEndValue;

	public Ease meEase;

	public override void OnStateEnter(Animator _1, AnimatorStateInfo _1, int _1)
	{
		FadeMaterialComp component = _1.gameObject.GetComponent<FadeMaterialComp>();
		if (!(component != null))
		{
			return;
		}
		foreach (Renderer mFadeMat in component.mFadeMats)
		{
			if (mFadeMat != null)
			{
				mFadeMat.material.DOFade(mfEndValue, mfDuration).SetDelay(mfStartTime).SetEase(meEase);
			}
		}
	}

	public override void OnStateUpdate(Animator _1, AnimatorStateInfo _1, int _1)
	{
	}

	public override void OnStateExit(Animator _1, AnimatorStateInfo _1, int _1)
	{
	}

	public override void OnStateMove(Animator _1, AnimatorStateInfo _1, int _1)
	{
	}

	public override void OnStateIK(Animator _1, AnimatorStateInfo _1, int _1)
	{
	}
}
