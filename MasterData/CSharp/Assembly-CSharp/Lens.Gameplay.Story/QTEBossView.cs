using System;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.QTE;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Story;

public class QTEBossView : QTEPresentationViewBase
{
	public const float RED_THRESHOLD = 0.25f;

	private const string EnterAnimationKey = "_in";

	private const string ClickAnimationKey = "_click";

	private const string SuccessAnimationKey = "_success";

	private const string FailedAnimationKey = "_failed";

	private const float ProgressFillMin = 0.166f;

	private const float ProgressFillMax = 0.832f;

	[SerializeField]
	private GameObject blueStateRoot;

	[SerializeField]
	private GameObject redStateRoot;

	[SerializeField]
	private LImage progressBarBlue;

	[SerializeField]
	private LImage progressBarRed;

	[SerializeField]
	private LButton buttonBlue;

	[SerializeField]
	private LButton buttonRed;

	[SerializeField]
	private LTextMeshProUGUI pcKeyText;

	[SerializeField]
	private LImage pcKeyIcon;

	[SerializeField]
	private GameObject completeClickEffect;

	[SerializeField]
	private GameObject pcGameObject;

	[SerializeField]
	[Tooltip("成功点击后播放完成态表现，再回调 Timeline 成功前的等待（秒）")]
	private float completeFinishDelaySeconds = 0.2f;

	private bool m_IsRed;

	private bool m_ShowProgressFill = true;

	private Animation m_RootAnimation;

	private string m_EnterAnimationName;

	private string m_ClickAnimationName;

	private string m_SuccessAnimationName;

	private string m_FailedAnimationName;

	private float m_SuccessAnimationLength;

	private float m_FailedAnimationLength;

	private float m_CompleteEffectLength;

	private float m_TimeoutPresentationLength;

	protected override float GetCompleteFinishDelaySeconds()
	{
		return Mathf.Max(completeFinishDelaySeconds, m_SuccessAnimationLength, m_CompleteEffectLength);
	}

	protected override float GetTimeoutFinishDelaySeconds()
	{
		return Mathf.Max(m_FailedAnimationLength, m_TimeoutPresentationLength);
	}

	public override void SetProgressFillVisible(bool visible)
	{
		m_ShowProgressFill = visible;
		SetProgressFillVisible(progressBarBlue, visible);
		SetProgressFillVisible(progressBarRed, visible);
	}

	public override void RegisterClick(UnityAction handler)
	{
		if (buttonBlue != null)
		{
			buttonBlue.onClick.AddListener(handler);
		}
		if (buttonRed != null && buttonRed != buttonBlue)
		{
			buttonRed.onClick.AddListener(handler);
		}
	}

	public override void UnregisterClick(UnityAction handler)
	{
		if (buttonBlue != null)
		{
			buttonBlue.onClick.RemoveListener(handler);
		}
		if (buttonRed != null && buttonRed != buttonBlue)
		{
			buttonRed.onClick.RemoveListener(handler);
		}
	}

	public override void Init(float initialProgressNormalized, string pcKeyDisplayStr, EInputKeyType keyType)
	{
		CacheRootAnimations();
		CacheCompleteEffectLength();
		CacheTimeoutPresentationLength();
		m_IsRed = false;
		if (blueStateRoot != null)
		{
			blueStateRoot.SetActive(value: true);
		}
		if (redStateRoot != null)
		{
			redStateRoot.SetActive(value: false);
		}
		SetProgress(initialProgressNormalized);
		if (pcKeyText != null && Application.isPlaying)
		{
			pcKeyText.SetActive(_active: true);
			pcKeyText.text = pcKeyDisplayStr ?? string.Empty;
		}
		if (pcGameObject != null && GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
		{
			if (pcKeyText != null)
			{
				pcKeyText.SetActive(_active: false);
			}
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)pcGameObject, value, 5, pcGameObject.transform as RectTransform, Vector3.zero, 1f, LuaCallMode.Self);
		}
		HideCompleteClickEffect();
		SetQteInputElementsVisible(visible: true);
		SetQteButtonsInteractable(interactable: true);
		PlayRootAnimation(m_EnterAnimationName);
	}

	public override void SetKeyDisplayText(string text)
	{
		if (Application.isPlaying && pcKeyText != null)
		{
			pcKeyText.text = text ?? string.Empty;
		}
	}

	public override void Tick(float timeRemainingNormalized, float inputProgressNormalized)
	{
		bool flag = timeRemainingNormalized <= 0.25f;
		if (flag != m_IsRed)
		{
			m_IsRed = flag;
			if (blueStateRoot != null)
			{
				blueStateRoot.SetActive(!m_IsRed);
			}
			if (redStateRoot != null)
			{
				redStateRoot.SetActive(m_IsRed);
			}
		}
		if (m_ShowProgressFill)
		{
			SetProgress(inputProgressNormalized);
		}
	}

	public override void PlayInputFeedback()
	{
		PlayRootAnimation(m_ClickAnimationName);
	}

	protected override void OnBeginSuccessPresentation()
	{
		SampleClickAnimationEndIfPlaying();
		StopCompleteClickEffectParticles();
		PlayRootAnimation(m_SuccessAnimationName);
		if (completeClickEffect != null)
		{
			completeClickEffect.SetActive(value: true);
		}
		SetQteButtonsInteractable(interactable: false);
		if (pcGameObject != null)
		{
			pcGameObject.SetActive(value: false);
		}
	}

	protected override void OnBeginTimeoutPresentation()
	{
		SampleClickAnimationEndIfPlaying();
		StopCompleteClickEffectParticles();
		if (completeClickEffect != null)
		{
			completeClickEffect.SetActive(value: true);
		}
		PlayRootAnimation(m_FailedAnimationName);
		SetQteButtonsInteractable(interactable: false);
		if (pcGameObject != null)
		{
			pcGameObject.SetActive(value: false);
		}
	}

	protected override void OnPresentationCleanup()
	{
		StopRootAnimation();
		StopAndClearParticles(transform);
		m_IsRed = false;
		SetProgressFillVisible(visible: true);
		SetProgress(0f);
		if (blueStateRoot != null)
		{
			blueStateRoot.SetActive(value: true);
		}
		if (redStateRoot != null)
		{
			redStateRoot.SetActive(value: false);
		}
		HideCompleteClickEffect();
		SetQteInputElementsVisible(visible: true);
		SetQteButtonsInteractable(interactable: true);
	}

	private void SetProgress(float normalized)
	{
		normalized = Mathf.Clamp01(normalized);
		float fillAmount = Mathf.Lerp(0.166f, 0.832f, normalized);
		if (progressBarBlue != null)
		{
			progressBarBlue.fillAmount = fillAmount;
		}
		if (progressBarRed != null)
		{
			progressBarRed.fillAmount = fillAmount;
		}
	}

	private static void SetProgressFillVisible(LImage progressBar, bool visible)
	{
		if (progressBar != null)
		{
			progressBar.gameObject.SetActive(visible);
		}
	}

	private void SetQteInputElementsVisible(bool visible)
	{
		if (buttonBlue != null)
		{
			buttonBlue.gameObject.SetActive(visible);
		}
		if (buttonRed != null)
		{
			buttonRed.gameObject.SetActive(visible);
		}
		if (pcGameObject != null)
		{
			pcGameObject.SetActive(visible);
		}
	}

	private void SetQteButtonsInteractable(bool interactable)
	{
		if (buttonBlue != null)
		{
			buttonBlue.interactable = interactable;
		}
		if (buttonRed != null)
		{
			buttonRed.interactable = interactable;
		}
	}

	private void HideCompleteClickEffect()
	{
		if (!(completeClickEffect == null))
		{
			StopCompleteClickEffectParticles();
			completeClickEffect.SetActive(value: false);
		}
	}

	private void StopCompleteClickEffectParticles()
	{
		if (completeClickEffect != null)
		{
			StopAndClearParticles(completeClickEffect.transform);
		}
	}

	private static void StopAndClearParticles(Transform root)
	{
		if (root == null)
		{
			return;
		}
		ParticleSystem[] componentsInChildren = root.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
		}
	}

	private void CacheRootAnimations()
	{
		if (m_RootAnimation == null)
		{
			m_RootAnimation = GetComponent<Animation>();
		}
		m_EnterAnimationName = ResolveAnimationName("_in", out var length);
		m_ClickAnimationName = ResolveAnimationName("_click", out length);
		m_SuccessAnimationName = ResolveAnimationName("_success", out m_SuccessAnimationLength);
		m_FailedAnimationName = ResolveAnimationName("_failed", out m_FailedAnimationLength);
	}

	private string ResolveAnimationName(string key, out float length)
	{
		length = 0f;
		if (m_RootAnimation == null || string.IsNullOrEmpty(key))
		{
			return null;
		}
		foreach (AnimationState item in m_RootAnimation)
		{
			if (!(item == null) && !string.IsNullOrEmpty(item.name) && item.name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				item.wrapMode = WrapMode.Once;
				length = item.length;
				return item.name;
			}
		}
		return null;
	}

	private void SampleClickAnimationEndIfPlaying()
	{
		if (!(m_RootAnimation == null) && !string.IsNullOrEmpty(m_ClickAnimationName) && m_RootAnimation.IsPlaying(m_ClickAnimationName))
		{
			AnimationState animationState = m_RootAnimation.get_Item(m_ClickAnimationName);
			if (!(animationState == null))
			{
				animationState.time = animationState.length;
				m_RootAnimation.Sample();
			}
		}
	}

	private void PlayRootAnimation(string animationName)
	{
		if (Application.isPlaying && !(m_RootAnimation == null) && !string.IsNullOrEmpty(animationName))
		{
			AnimationState animationState = m_RootAnimation.get_Item(animationName);
			if (!(animationState == null))
			{
				animationState.wrapMode = WrapMode.Once;
				m_RootAnimation.Stop();
				m_RootAnimation.Play(animationName, PlayMode.StopAll);
			}
		}
	}

	private void StopRootAnimation()
	{
		if (m_RootAnimation != null)
		{
			m_RootAnimation.Stop();
		}
	}

	private void CacheCompleteEffectLength()
	{
		m_CompleteEffectLength = 0f;
		if (completeClickEffect == null)
		{
			return;
		}
		Transform effectRoot = completeClickEffect.transform;
		ParticleSystem[] componentsInChildren = completeClickEffect.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (!(particleSystem == null) && IsActiveInEffectTemplate(particleSystem.transform, effectRoot))
			{
				ParticleSystem.MainModule main = particleSystem.main;
				float num = main.startDelay.constantMax + main.duration + main.startLifetime.constantMax;
				if (num > m_CompleteEffectLength)
				{
					m_CompleteEffectLength = num;
				}
			}
		}
	}

	private void CacheTimeoutPresentationLength()
	{
		m_TimeoutPresentationLength = 0f;
		if (!(redStateRoot == null))
		{
			Transform redRoot = redStateRoot.transform;
			CacheTimeoutAnimationLength(redRoot);
			CacheTimeoutParticleLength(redRoot);
		}
	}

	private void CacheTimeoutAnimationLength(Transform redRoot)
	{
		Animation[] componentsInChildren = redRoot.GetComponentsInChildren<Animation>(includeInactive: true);
		foreach (Animation animation in componentsInChildren)
		{
			if (animation == null || !IsActiveInEffectTemplate(animation.transform, redRoot))
			{
				continue;
			}
			foreach (AnimationState item in animation)
			{
				if (item != null && item.length > m_TimeoutPresentationLength)
				{
					m_TimeoutPresentationLength = item.length;
				}
			}
		}
	}

	private void CacheTimeoutParticleLength(Transform redRoot)
	{
		ParticleSystem[] componentsInChildren = redRoot.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (!(particleSystem == null) && IsActiveInEffectTemplate(particleSystem.transform, redRoot))
			{
				ParticleSystem.MainModule main = particleSystem.main;
				float num = main.startDelay.constantMax + main.duration + main.startLifetime.constantMax;
				if (num > m_TimeoutPresentationLength)
				{
					m_TimeoutPresentationLength = num;
				}
			}
		}
	}

	private static bool IsActiveInEffectTemplate(Transform target, Transform effectRoot)
	{
		Transform transform = target;
		while (transform != null && transform != effectRoot)
		{
			if (!transform.gameObject.activeSelf)
			{
				return false;
			}
			transform = transform.parent;
		}
		return true;
	}
}
