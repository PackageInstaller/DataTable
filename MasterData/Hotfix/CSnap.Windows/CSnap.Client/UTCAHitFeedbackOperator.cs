using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAHitFeedbackOperator : IUTCAMonoOperator<UTCAHitFeedBackParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable
{
	public enum HitAnimState
	{
		None,
		Hold,
		Fade
	}

	public RectTransform hitFeedback;

	public Animation KillAnimation;

	public CanvasGroup KillAnimationCG;

	public CanvasGroup[] WeaknessImgs;

	public CanvasGroup[] hitImgs;

	public bool bKillAnimationWontBeInterruptedByHitAnimation;

	public float hitFeedbackRotateAngle = 45f;

	public Vector2 hitFeedbackScaleRange = new Vector2(0.7f, 1.5f);

	public float hitFeedbackDelay = 1f;

	public float hitFeedbackDuration = 0.5f;

	public Color hitFeedbackWeaknessColor;

	public Color hitFeedbackNormalColor;

	private HitAnimState _animState;

	private float _animationTime;

	private CanvasGroup[] curImgs;

	public void Init()
	{
		ClearColor(WeaknessImgs);
		ClearColor(hitImgs);
	}

	public void OperateMono(UTCAHitFeedBackParam param)
	{
		bool flag = HitTypeMask.HitMaskHasEnum(param.hitInfo.HitTypeMask, EFireColliderHardness.Weak);
		switch (param.HitType)
		{
		case UTCAHitFeedBackParam.FeedBackType.Hit:
			if (flag)
			{
				PlayAnimation_OnBulletHit_DoTween();
			}
			else
			{
				OnBulletHit_Weakness_DoTween();
			}
			break;
		case UTCAHitFeedBackParam.FeedBackType.Kill:
			PlayAnimation_OnBulletKill();
			break;
		case UTCAHitFeedBackParam.FeedBackType.None:
			ClearCache();
			break;
		}
	}

	public void TickProgress()
	{
		switch (_animState)
		{
		case HitAnimState.Hold:
			TickWeaknessHoldTime();
			break;
		case HitAnimState.Fade:
			TickWeaknessFadeTime();
			break;
		case HitAnimState.None:
			break;
		}
	}

	public void ClearCache()
	{
		_animState = HitAnimState.None;
		_animationTime = 0f;
		if ((bool)KillAnimationCG)
		{
			KillAnimationCG.alpha = 0f;
		}
		ClearColor(curImgs);
	}

	private void PlayAnimation_OnBulletHit_DoTween()
	{
		if ((bool)hitFeedback)
		{
			hitFeedback.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f - hitFeedbackRotateAngle, hitFeedbackRotateAngle));
			float num = Random.Range(hitFeedbackScaleRange.x, hitFeedbackScaleRange.y);
			hitFeedback.localScale = new Vector3(num, num, 1f);
		}
		curImgs = hitImgs;
		ClearColor(WeaknessImgs);
		IntoHold();
	}

	private void OnBulletHit_Weakness_DoTween()
	{
		curImgs = WeaknessImgs;
		ClearColor(hitImgs);
		IntoHold();
	}

	private void TickWeaknessHoldTime()
	{
		_animationTime -= Time.deltaTime;
		if (_animationTime < 0f)
		{
			IntoFade();
		}
	}

	private void TickWeaknessFadeTime()
	{
		_animationTime -= Time.deltaTime;
		float weaknessColor = Mathf.Lerp(0f, 1f, _animationTime / hitFeedbackDuration);
		SetWeaknessColor(weaknessColor);
		if (_animationTime < 0f)
		{
			IntoNormal();
		}
	}

	private void IntoHold()
	{
		_animState = HitAnimState.Hold;
		SetWeaknessColor(1f);
		_animationTime = hitFeedbackDelay;
	}

	private void IntoFade()
	{
		_animState = HitAnimState.Fade;
		SetWeaknessColor(1f);
		_animationTime = hitFeedbackDuration;
	}

	private void IntoNormal()
	{
		_animState = HitAnimState.None;
		SetWeaknessColor(0f);
	}

	private void PlayAnimation_OnBulletKill()
	{
		if (!bKillAnimationWontBeInterruptedByHitAnimation || !(KillAnimation != null) || !KillAnimation.isPlaying)
		{
			if ((bool)KillAnimationCG)
			{
				KillAnimationCG.alpha = 1f;
			}
			KillAnimation?.Play();
		}
	}

	private void SetWeaknessColor(float color)
	{
		if (curImgs == null)
		{
			return;
		}
		CanvasGroup[] array = curImgs;
		foreach (CanvasGroup canvasGroup in array)
		{
			if (canvasGroup != null)
			{
				canvasGroup.alpha = color;
			}
		}
	}

	private void ClearColor(CanvasGroup[] imgs)
	{
		if (imgs != null)
		{
			for (int i = 0; i < imgs.Length; i++)
			{
				imgs[i].alpha = 0f;
			}
		}
	}

	public void Dispose()
	{
		if ((bool)hitFeedback)
		{
			hitFeedback.localRotation = Quaternion.identity;
			hitFeedback.localScale = Vector3.one;
			hitFeedback = null;
		}
		KillAnimation?.Stop();
		KillAnimation = null;
		ClearColor(WeaknessImgs);
		ClearColor(hitImgs);
		if ((bool)KillAnimationCG)
		{
			KillAnimationCG.alpha = 0f;
		}
		WeaknessImgs = null;
		hitImgs = null;
		curImgs = null;
		bKillAnimationWontBeInterruptedByHitAnimation = false;
		hitFeedbackRotateAngle = 0f;
		hitFeedbackScaleRange = Vector2.zero;
		hitFeedbackDelay = 0f;
		hitFeedbackDuration = 0f;
		hitFeedbackWeaknessColor = Color.white;
		hitFeedbackNormalColor = Color.white;
		_animState = HitAnimState.None;
		_animationTime = 0f;
	}

	public void Reset()
	{
	}
}
