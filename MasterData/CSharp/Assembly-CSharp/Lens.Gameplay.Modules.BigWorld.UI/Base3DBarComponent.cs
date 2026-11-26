using DG.Tweening;
using Gameplay.Utility;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class Base3DBarComponent : CommonBarComponent3D
{
	protected enum AnimationType
	{
		None,
		Add,
		Reduce
	}

	public Image layer1;

	public Image layer2;

	public Image layer3;

	public Animation hurtAnim;

	public string hurtAnimResetName;

	public float animLength = 0.33f;

	public LImage[] bossImageTags;

	public LImage[] smallImageTags;

	protected Tween m_currentTween;

	protected AnimationType m_animationType;

	protected float m_currentHealth = -1f;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		if (bossImageTags != null)
		{
			for (int i = 0; i < bossImageTags.Length; i++)
			{
				bossImageTags[i].enabled = IsBoss();
			}
		}
		if (smallImageTags != null)
		{
			for (int j = 0; j < smallImageTags.Length; j++)
			{
				smallImageTags[j].enabled = !IsBoss();
			}
		}
		if (m_currentTween != null && m_currentTween.active)
		{
			m_currentTween.Kill();
			m_currentTween = null;
		}
	}

	public override void Release()
	{
		base.Release();
		m_currentTween?.Kill();
		m_currentTween = null;
	}

	protected virtual void PlayChangeAnimation(AnimationType animType = AnimationType.None)
	{
		switch (animType)
		{
		case AnimationType.None:
			layer1.fillAmount = m_currentHealth;
			layer2.fillAmount = m_currentHealth;
			HurtAnimReset();
			break;
		case AnimationType.Add:
			layer2.fillAmount = m_currentHealth;
			HurtAnimReset();
			m_currentTween?.Kill();
			if (gameObject != null && !gameObject.IsNull())
			{
				m_currentTween = DOTween.To(() => layer1.fillAmount, (float x) =>
				{
					layer1.fillAmount = x;
				}, m_currentHealth, animLength).SetEase(Ease.InOutCubic);
			}
			break;
		case AnimationType.Reduce:
			layer1.fillAmount = m_currentHealth;
			HurtAnimPlay();
			m_currentTween?.Kill();
			if (gameObject != null && !gameObject.IsNull())
			{
				m_currentTween = DOTween.To(() => layer2.fillAmount, (float x) =>
				{
					layer2.fillAmount = x;
				}, m_currentHealth, animLength).SetEase(Ease.InOutCubic);
			}
			break;
		}
	}

	protected void OnValueChange(float targetValue)
	{
		using (new ProfilerScopeName("OnValueChange"))
		{
			if (!Mathf.Approximately(targetValue, m_currentHealth))
			{
				m_animationType = AnimationType.None;
				if (targetValue > m_currentHealth)
				{
					ResetTween(complete: true);
					m_animationType = AnimationType.Add;
				}
				else if (targetValue < m_currentHealth)
				{
					ResetTween(complete: false);
					m_animationType = AnimationType.Reduce;
				}
				else
				{
					ResetTween(complete: false);
				}
				m_currentHealth = Mathf.Clamp01(targetValue);
				PlayChangeAnimation(m_animationType);
			}
		}
	}

	protected void ResetTween(bool complete)
	{
		Tween currentTween = m_currentTween;
		if (currentTween != null && currentTween.active)
		{
			if (complete)
			{
				m_currentTween.Complete();
			}
			m_currentTween.Kill();
			m_currentTween = null;
		}
	}

	protected void HurtAnimReset()
	{
		if (hurtAnim != null)
		{
			hurtAnim.Stop();
			if (!string.IsNullOrEmpty(hurtAnimResetName))
			{
				hurtAnim.Play(hurtAnimResetName);
			}
		}
	}

	protected void HurtAnimPlay()
	{
		if (hurtAnim != null)
		{
			hurtAnim.Stop();
			hurtAnim.Play();
		}
	}

	protected override void OnDestroy()
	{
		m_currentTween?.Kill();
		base.OnDestroy();
	}
}
