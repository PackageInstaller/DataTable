using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaseBannerUICtrl : UIControllerBase
{
	public bool mbIsPause;

	public Action<int> OnPreviewChr;

	public float CurAnimationFactor;

	private float NextAnimationFactor;

	private Animator m_factorAnimation;

	private Text mtxtChanceBase;

	private Text mtxtChanceAdd;

	public float Width
	{
		get
		{
			LayoutElement component = GetComponent<LayoutElement>();
			if (component != null && component.preferredWidth > 0f)
			{
				return component.preferredWidth;
			}
			return (transform as RectTransform).rect.width;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_factorAnimation = GetComponent<Animator>();
		if (m_factorAnimation != null)
		{
			m_factorAnimation.updateMode = AnimatorUpdateMode.UnscaledTime;
			m_factorAnimation.enabled = false;
		}
		Transform transform = base.transform.Find("ChangeGroup/ChanceBaseTxt");
		if (transform != null)
		{
			mtxtChanceBase = transform.GetComponent<Text>();
		}
		Transform transform2 = base.transform.Find("ChangeGroup/ChanceAddTxt");
		if (transform2 != null)
		{
			mtxtChanceAdd = transform2.GetComponent<Text>();
		}
	}

	public void SetChance(float _1)
	{
		if (mtxtChanceAdd != null)
		{
			mtxtChanceAdd.text = $"+{_1:N1}%";
		}
	}

	public void ClearChance()
	{
		if (mtxtChanceBase != null)
		{
			mtxtChanceBase.text = "";
		}
		if (mtxtChanceAdd != null)
		{
			mtxtChanceAdd.text = "";
		}
	}

	public void SetAnimationFactor(float _1, bool _1 = false)
	{
		if (m_factorAnimation == null)
		{
			return;
		}
		AnimationClip[] animationClips = m_factorAnimation.runtimeAnimatorController.animationClips;
		if (animationClips != null && animationClips.Length != 0)
		{
			float nextAnimationFactor = Mathf.Clamp01(_1);
			NextAnimationFactor = nextAnimationFactor;
			if (_1)
			{
				CurAnimationFactor = NextAnimationFactor;
				animationClips[0].SampleAnimation(gameObject, animationClips[0].length * CurAnimationFactor);
			}
		}
	}

	public virtual void Init(int _1)
	{
		if (_1 == 0)
		{
			SetAnimationFactor(0.5f, _1: true);
		}
		else
		{
			SetAnimationFactor(1.5f, _1: true);
		}
	}

	private void Update()
	{
		if (m_factorAnimation != null && !Mathf.Approximately(NextAnimationFactor, CurAnimationFactor))
		{
			if (Math.Abs(NextAnimationFactor - CurAnimationFactor) < 0.01f)
			{
				CurAnimationFactor = NextAnimationFactor;
			}
			else
			{
				CurAnimationFactor = Mathf.Lerp(CurAnimationFactor, NextAnimationFactor, 10f * Time.unscaledDeltaTime);
			}
			AnimationClip[] animationClips = m_factorAnimation.runtimeAnimatorController.animationClips;
			if (animationClips != null && animationClips.Length != 0)
			{
				animationClips[0].SampleAnimation(gameObject, animationClips[0].length * CurAnimationFactor);
			}
		}
	}

	public virtual void OnAdd(RectTransform _1)
	{
		LayoutElement layoutElement = GetComponent<LayoutElement>();
		if (layoutElement == null)
		{
			layoutElement = gameObject.AddComponent<LayoutElement>();
		}
		layoutElement.preferredWidth = _1.rect.width;
	}

	public virtual void OnPreFocus()
	{
	}

	public virtual void OnPreLostFocus()
	{
	}

	public virtual void OnFocus()
	{
	}

	public virtual void OnLostFocus()
	{
	}

	public virtual void OnStart()
	{
		mbIsPause = false;
	}

	public virtual void OnPause()
	{
		mbIsPause = true;
	}

	public virtual bool IsPlayEnd()
	{
		return false;
	}

	public virtual void EnableWatch(bool _1)
	{
	}
}
