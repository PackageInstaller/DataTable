using DG.Tweening;
using UnityEngine;

public class FadeMaterialStateMachine : StateMachineBehaviour
{
	public float mfStartTime;

	public float mfDuration;

	public float mfEndValue;

	public Ease meEase;

	public override void OnStateEnter(Animator p1, AnimatorStateInfo p2, int p3)
	{
		FadeMaterialComp component = p1.gameObject.GetComponent<FadeMaterialComp>();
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

	public override void OnStateUpdate(Animator p1, AnimatorStateInfo p2, int p3)
	{
	}

	public override void OnStateExit(Animator p1, AnimatorStateInfo p2, int p3)
	{
	}

	public override void OnStateMove(Animator p1, AnimatorStateInfo p2, int p3)
	{
	}

	public override void OnStateIK(Animator p1, AnimatorStateInfo p2, int p3)
	{
	}
}
