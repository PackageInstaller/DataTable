using UnityEngine;

[RequireComponent(typeof(Animator))]
public class TimelineAnimator : MonoBehaviour
{
	private Animator mAnim;

	private void Start()
	{
		TryGetAnimator();
	}

	public void PlayAnimator(string p1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.Play(p1);
		}
	}

	public void PlayAnimatorWithFade(string p1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			int num = 0;
			if (!mAnim.GetCurrentAnimatorStateInfo(num).IsName(p1))
			{
				mAnim.CrossFadeInFixedTime(p1, 0.2f, num, 0f);
				mAnim.Update(0f);
				AnimatorStateInfo nextAnimatorStateInfo = mAnim.GetNextAnimatorStateInfo(num);
			}
			else
			{
				mAnim.Play(p1, num);
				mAnim.Update(0f);
				AnimatorStateInfo nextAnimatorStateInfo = mAnim.GetCurrentAnimatorStateInfo(num);
			}
		}
	}

	public void SetTransition(string p1, bool p2)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetBool(p1, p2);
		}
	}

	public void SetTransitionTrue(string p1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetBool(p1, value: true);
		}
	}

	public void SetTransitionFalse(string p1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetBool(p1, value: false);
		}
	}

	public void SetTrigger(string p1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetTrigger(p1);
		}
	}

	private void TryGetAnimator()
	{
		if (mAnim == null)
		{
			mAnim = gameObject.GetComponent<Animator>();
		}
	}
}
