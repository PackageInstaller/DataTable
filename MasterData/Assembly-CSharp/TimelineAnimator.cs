using UnityEngine;

[RequireComponent(typeof(Animator))]
public class TimelineAnimator : MonoBehaviour
{
	private Animator mAnim;

	private void Start()
	{
		TryGetAnimator();
	}

	public void PlayAnimator(string _1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.Play(_1);
		}
	}

	public void PlayAnimatorWithFade(string _1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			int num = 0;
			if (!mAnim.GetCurrentAnimatorStateInfo(num).IsName(_1))
			{
				mAnim.CrossFadeInFixedTime(_1, 0.2f, num, 0f);
				mAnim.Update(0f);
				AnimatorStateInfo nextAnimatorStateInfo = mAnim.GetNextAnimatorStateInfo(num);
			}
			else
			{
				mAnim.Play(_1, num);
				mAnim.Update(0f);
				AnimatorStateInfo nextAnimatorStateInfo = mAnim.GetCurrentAnimatorStateInfo(num);
			}
		}
	}

	public void SetTransition(string _1, bool _1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetBool(_1, _1);
		}
	}

	public void SetTransitionTrue(string _1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetBool(_1, value: true);
		}
	}

	public void SetTransitionFalse(string _1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetBool(_1, value: false);
		}
	}

	public void SetTrigger(string _1)
	{
		TryGetAnimator();
		if (mAnim != null)
		{
			mAnim.SetTrigger(_1);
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
