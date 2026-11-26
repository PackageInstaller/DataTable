using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

public class MountItemVisibilityFader : MonoBehaviour
{
	private const float MinEffectFadeDuration = 1f / 60f;

	private FadeClipComponent m_FadeClip;

	private ItemModelControl m_ItemModelControl;

	private bool m_IsFading;

	private bool m_TargetVisible = true;

	private bool m_IsEffectFading;

	private bool m_EffectTargetVisible = true;

	private float m_EffectFadeDuration;

	private float m_EffectFadeElapsed;

	public bool SetVisible(bool visible, float duration)
	{
		if (m_IsFading && m_TargetVisible == visible)
		{
			return false;
		}
		if (!m_IsFading && gameObject.activeSelf == visible)
		{
			return false;
		}
		m_TargetVisible = visible;
		if (visible)
		{
			gameObject.SetActive(value: true);
		}
		if (duration <= 0f)
		{
			ResetFade();
			gameObject.SetActive(visible);
			return true;
		}
		m_FadeClip = gameObject.GetOrAddComponent<FadeClipComponent>();
		m_FadeClip.InitFadeComponent(null, duration);
		m_FadeClip.StartFade(visible ? EFadeMode.FadeIn : EFadeMode.FadeOut, duration);
		m_IsFading = m_FadeClip.isFading;
		if (m_IsFading)
		{
			StartEffectFade(visible, duration);
		}
		else
		{
			ResetEffectFade();
			if (!visible)
			{
				gameObject.SetActive(value: false);
			}
		}
		return true;
	}

	public void StartEffectFadeOut(float duration)
	{
		StartEffectFade(visible: false, duration);
	}

	public void ResetToVisible()
	{
		m_TargetVisible = true;
		ResetFade();
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
	}

	public bool TryPrepareFade(float duration)
	{
		if (duration <= 0f)
		{
			return false;
		}
		m_FadeClip = gameObject.GetOrAddComponent<FadeClipComponent>();
		m_FadeClip.InitFadeComponent(null, duration);
		m_FadeClip.StartFade(EFadeMode.FadeOut, duration);
		bool isFading = m_FadeClip.isFading;
		ResetFade();
		return isFading;
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		UpdateEffectFade(deltaTime);
		if (!m_IsFading || m_FadeClip == null)
		{
			return;
		}
		m_FadeClip.OnUpdate(deltaTime);
		if (!m_FadeClip.isFading)
		{
			m_IsFading = false;
			if (!m_TargetVisible)
			{
				gameObject.SetActive(value: false);
			}
		}
	}

	private void ResetFade()
	{
		m_IsFading = false;
		ResetEffectFade();
		if (m_FadeClip != null)
		{
			m_FadeClip.ClearFade();
			m_FadeClip.FastSetFadeEnable(enable: true);
		}
	}

	private void StartEffectFade(bool visible, float duration)
	{
		if (TryCacheItemModelControl())
		{
			float num = (visible ? 0f : 1f);
			if (m_IsEffectFading && m_EffectFadeDuration > 0f)
			{
				float num2 = Mathf.Clamp01(m_EffectFadeElapsed / m_EffectFadeDuration);
				num = (m_EffectTargetVisible ? num2 : (1f - num2));
			}
			m_EffectTargetVisible = visible;
			m_EffectFadeDuration = Mathf.Max(1f / 60f, duration);
			m_EffectFadeElapsed = (visible ? (num * m_EffectFadeDuration) : ((1f - num) * m_EffectFadeDuration));
			m_IsEffectFading = true;
			ApplyEffectFadeSample();
		}
	}

	private void UpdateEffectFade(float deltaTime)
	{
		if (m_IsEffectFading)
		{
			m_EffectFadeElapsed = Mathf.Min(m_EffectFadeElapsed + deltaTime, m_EffectFadeDuration);
			ApplyEffectFadeSample();
			if (m_EffectFadeElapsed >= m_EffectFadeDuration)
			{
				m_IsEffectFading = false;
			}
		}
	}

	private void ResetEffectFade()
	{
		m_IsEffectFading = false;
		m_EffectTargetVisible = true;
		m_EffectFadeDuration = 1f / 60f;
		m_EffectFadeElapsed = m_EffectFadeDuration;
		ApplyEffectFadeSample();
	}

	private void ApplyEffectFadeSample()
	{
		if (!TryCacheItemModelControl())
		{
			return;
		}
		float fadeElapsedSeconds = (m_EffectTargetVisible ? (m_EffectFadeDuration - m_EffectFadeElapsed) : m_EffectFadeElapsed);
		List<ItemEffectControl> itemEffectControls = m_ItemModelControl.itemEffectControls;
		if (itemEffectControls != null)
		{
			for (int i = 0; i < itemEffectControls.Count; i++)
			{
				ItemEffectControl itemEffectControl = itemEffectControls.get_Item(i);
				if (itemEffectControl != null)
				{
					itemEffectControl.PlayFadeOut(m_EffectFadeDuration, fadeElapsedSeconds);
				}
			}
		}
		List<EffectControl> effectControls = m_ItemModelControl.effectControls;
		if (effectControls == null)
		{
			return;
		}
		for (int j = 0; j < effectControls.Count; j++)
		{
			EffectControl effectControl = effectControls.get_Item(j);
			if (effectControl != null)
			{
				effectControl.PlayFadeOut(m_EffectFadeDuration, fadeElapsedSeconds);
			}
		}
	}

	private bool TryCacheItemModelControl()
	{
		if (m_ItemModelControl == null)
		{
			m_ItemModelControl = GetComponent<ItemModelControl>();
		}
		return m_ItemModelControl != null;
	}
}
