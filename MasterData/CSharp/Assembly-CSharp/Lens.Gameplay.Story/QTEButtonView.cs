using System.Collections;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.QTE;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.Story;

public class QTEButtonView : QTEPresentationViewBase
{
	private sealed class ProgressHeadBinding
	{
		public Transform head;

		public LImage fillImage;
	}

	public const float RED_THRESHOLD = 0.25f;

	private const string EnterAnimationName = "anim_QTE_in";

	private const string CompleteAnimationKey = "complete";

	private const string TimeoutAnimationKey = "timeout";

	private const string ProgressBarNodeName = "img_ProgressBar";

	private const string ProgressBarGlowNodeName = "img_ProgressBar_glow";

	private const string ProgressHeadNodeName = "vx_bar_parhead";

	private const float ComboProgressFillMin = 0.17f;

	private const float ComboProgressFillMax = 0.81f;

	private const float ComboProgressHeadStartAngle = 115f;

	private const float ComboProgressHeadEndAngle = -115f;

	private const float ComboProgressHeadAngleOffset = 2f;

	private const int ButtonAnimatorLayer = 0;

	private const string ButtonPressedStatePath = "Base Layer.Pressed";

	private const string ButtonNormalStatePath = "Base Layer.Normal";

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

	private Coroutine m_InputFeedbackRoutine;

	private Transform m_BlueFeedbackTarget;

	private Transform m_RedFeedbackTarget;

	private Vector3 m_BlueFeedbackBaseScale = Vector3.one;

	private Vector3 m_RedFeedbackBaseScale = Vector3.one;

	private readonly List<LImage> m_BlueProgressFillTargets = new List<LImage>();

	private readonly List<LImage> m_RedProgressFillTargets = new List<LImage>();

	private readonly List<ProgressHeadBinding> m_BlueProgressHeadBindings = new List<ProgressHeadBinding>();

	private readonly List<ProgressHeadBinding> m_RedProgressHeadBindings = new List<ProgressHeadBinding>();

	private Animation m_RootAnimation;

	private string m_CompleteAnimationName;

	private string m_TimeoutAnimationName;

	private float m_CompleteAnimationLength;

	private float m_TimeoutAnimationLength;

	private float m_CompleteEffectLength;

	private float m_TimeoutPresentationLength;

	private bool m_UseComboProgressPresentation;

	protected override float GetCompleteFinishDelaySeconds()
	{
		return Mathf.Max(completeFinishDelaySeconds, m_CompleteAnimationLength, m_CompleteEffectLength);
	}

	protected override float GetTimeoutFinishDelaySeconds()
	{
		return Mathf.Max(m_TimeoutAnimationLength, m_TimeoutPresentationLength);
	}

	public override void SetProgressFillVisible(bool visible)
	{
		m_ShowProgressFill = visible;
		SetProgressFillTargetsVisible(m_BlueProgressFillTargets, visible);
		SetProgressFillTargetsVisible(m_RedProgressFillTargets, visible);
		if (m_UseComboProgressPresentation)
		{
			SetComboProgressHeadsActive(active: false);
		}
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
		StopInputFeedbackRoutine();
		CacheInputFeedbackTargets();
		CacheProgressPresentationTargets();
		CacheRootAnimations();
		CacheCompleteEffectLength();
		CacheTimeoutPresentationLength();
		m_UseComboProgressPresentation = m_BlueProgressHeadBindings.Count > 0 || m_RedProgressHeadBindings.Count > 0;
		m_IsRed = false;
		if (blueStateRoot != null)
		{
			blueStateRoot.SetActive(value: true);
		}
		if (redStateRoot != null)
		{
			redStateRoot.SetActive(value: false);
		}
		SetProgressPresentation(initialProgressNormalized);
		if (pcKeyText != null && Application.isPlaying)
		{
			pcKeyText.text = pcKeyDisplayStr ?? string.Empty;
		}
		if (pcGameObject != null && GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
		{
			pcKeyText.SetActive(_active: false);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)pcGameObject, value, 5, pcGameObject.transform as RectTransform, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
		}
		HideCompleteClickEffect();
		SetQteInputElementsVisible(visible: true);
		SetQteButtonsInteractable(interactable: true);
		PlayRootAnimation("anim_QTE_in");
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
			SetProgressPresentation(inputProgressNormalized);
		}
	}

	public override void PlayInputFeedback()
	{
		LButton lButton = (m_IsRed ? buttonRed : buttonBlue);
		if (lButton == null || !lButton.gameObject.activeInHierarchy)
		{
			lButton = ((buttonBlue != null && buttonBlue.gameObject.activeInHierarchy) ? buttonBlue : buttonRed);
		}
		if (!(lButton == null))
		{
			PlayButtonScaleFeedback(lButton);
		}
	}

	protected override void OnPresentationCleanup()
	{
		ClearShortcutFlags();
		StopInputFeedbackRoutine();
		StopAndClearParticles(transform);
		RestoreInputFeedbackScale(buttonBlue);
		RestoreInputFeedbackScale(buttonRed);
		RestoreButtonAnimator(buttonBlue);
		RestoreButtonAnimator(buttonRed);
		m_IsRed = false;
		SetProgressFillVisible(visible: true);
		SetProgressPresentation(0f);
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

	private void ClearShortcutFlags()
	{
		if (Application.isPlaying && !(pcGameObject == null))
		{
			LuaTable shortCutManager = LuaShitManager.ShortCutManager;
			if (shortCutManager != null)
			{
				shortCutManager.DoAction("clearShortKeyFlag", (object)pcGameObject, LuaCallMode.Self);
			}
		}
	}

	private void OnDestroy()
	{
		ClearShortcutFlags();
	}

	protected override void OnBeginSuccessPresentation()
	{
		StopCompleteClickEffectParticles();
		PlayRootAnimation(m_CompleteAnimationName);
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
		StopCompleteClickEffectParticles();
		if (completeClickEffect != null)
		{
			completeClickEffect.SetActive(value: true);
		}
		PlayRootAnimation(m_TimeoutAnimationName);
		SetQteButtonsInteractable(interactable: false);
		if (pcGameObject != null)
		{
			pcGameObject.SetActive(value: false);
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

	private void CacheInputFeedbackTargets()
	{
		CacheInputFeedbackTarget(buttonBlue, ref m_BlueFeedbackTarget, ref m_BlueFeedbackBaseScale);
		CacheInputFeedbackTarget(buttonRed, ref m_RedFeedbackTarget, ref m_RedFeedbackBaseScale);
	}

	private void CacheProgressPresentationTargets()
	{
		m_BlueProgressFillTargets.Clear();
		m_RedProgressFillTargets.Clear();
		m_BlueProgressHeadBindings.Clear();
		m_RedProgressHeadBindings.Clear();
		AddProgressFillTarget(m_BlueProgressFillTargets, progressBarBlue);
		AddProgressFillTarget(m_RedProgressFillTargets, progressBarRed);
		CacheProgressPresentationTarget(blueStateRoot, m_BlueProgressFillTargets, m_BlueProgressHeadBindings);
		CacheProgressPresentationTarget(redStateRoot, m_RedProgressFillTargets, m_RedProgressHeadBindings);
		BindProgressHeadsToFill(m_BlueProgressHeadBindings, FirstValid(m_BlueProgressFillTargets));
		BindProgressHeadsToFill(m_RedProgressHeadBindings, FirstValid(m_RedProgressFillTargets));
	}

	private static void CacheProgressPresentationTarget(GameObject stateRoot, List<LImage> fillTargets, List<ProgressHeadBinding> headBindings)
	{
		if (stateRoot == null)
		{
			return;
		}
		LImage[] componentsInChildren = stateRoot.GetComponentsInChildren<LImage>(includeInactive: true);
		foreach (LImage lImage in componentsInChildren)
		{
			if (!(lImage == null) && (lImage.name == "img_ProgressBar" || lImage.name == "img_ProgressBar_glow"))
			{
				AddProgressFillTarget(fillTargets, lImage);
			}
		}
		Transform[] componentsInChildren2 = stateRoot.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren2)
		{
			if (transform != null && transform.name == "vx_bar_parhead" && !ContainsProgressHead(headBindings, transform))
			{
				headBindings.Add(new ProgressHeadBinding
				{
					head = transform
				});
				ConfigureProgressHeadParticles(transform);
			}
		}
	}

	private static void ConfigureProgressHeadParticles(Transform head)
	{
		if (!(head == null))
		{
			head.SetAsLastSibling();
		}
	}

	private static void AddProgressFillTarget(List<LImage> targets, LImage image)
	{
		if (image != null && !targets.Contains(image))
		{
			targets.Add(image);
		}
	}

	private static bool ContainsProgressHead(List<ProgressHeadBinding> bindings, Transform head)
	{
		for (int i = 0; i < bindings.Count; i++)
		{
			if (bindings.get_Item(i) != null && bindings.get_Item(i).head == head)
			{
				return true;
			}
		}
		return false;
	}

	private static void BindProgressHeadsToFill(List<ProgressHeadBinding> bindings, LImage fill)
	{
		for (int i = 0; i < bindings.Count; i++)
		{
			if (bindings.get_Item(i) != null)
			{
				bindings.get_Item(i).fillImage = fill;
			}
		}
	}

	private static LImage FirstValid(List<LImage> targets)
	{
		for (int i = 0; i < targets.Count; i++)
		{
			if (targets.get_Item(i) != null)
			{
				return targets.get_Item(i);
			}
		}
		return null;
	}

	private void SetProgressPresentation(float normalized)
	{
		normalized = Mathf.Clamp01(normalized);
		float fill = (m_UseComboProgressPresentation ? Mathf.Lerp(0.17f, 0.81f, normalized) : normalized);
		SetProgressFillTargets(m_BlueProgressFillTargets, fill);
		SetProgressFillTargets(m_RedProgressFillTargets, fill);
		if (m_UseComboProgressPresentation)
		{
			bool active = normalized > 0f && m_ShowProgressFill;
			SetProgressHeads(m_BlueProgressHeadBindings, fill, active);
			SetProgressHeads(m_RedProgressHeadBindings, fill, active);
		}
	}

	private static void SetProgressFillTargets(List<LImage> targets, float fill)
	{
		for (int i = 0; i < targets.Count; i++)
		{
			if (targets.get_Item(i) != null)
			{
				targets.get_Item(i).fillAmount = fill;
			}
		}
	}

	private static void SetProgressFillTargetsVisible(List<LImage> targets, bool visible)
	{
		for (int i = 0; i < targets.Count; i++)
		{
			if (targets.get_Item(i) != null)
			{
				targets.get_Item(i).gameObject.SetActive(visible);
			}
		}
	}

	private static void SetProgressHeads(List<ProgressHeadBinding> bindings, float fill, bool active)
	{
		for (int i = 0; i < bindings.Count; i++)
		{
			ProgressHeadBinding progressHeadBinding = bindings.get_Item(i);
			if (progressHeadBinding != null && !(progressHeadBinding.head == null))
			{
				bool flag = IsProgressFillVisible(progressHeadBinding.fillImage);
				bool flag2 = active & flag;
				if (flag2)
				{
					RotateProgressHead(progressHeadBinding.head, fill);
				}
				SetProgressHeadActive(progressHeadBinding.head, flag2);
			}
		}
	}

	private void SetComboProgressHeadsActive(bool active)
	{
		SetProgressHeadsActive(m_BlueProgressHeadBindings, active);
		SetProgressHeadsActive(m_RedProgressHeadBindings, active);
	}

	private static void SetProgressHeadsActive(List<ProgressHeadBinding> bindings, bool active)
	{
		for (int i = 0; i < bindings.Count; i++)
		{
			ProgressHeadBinding progressHeadBinding = bindings.get_Item(i);
			if (progressHeadBinding != null)
			{
				SetProgressHeadActive(progressHeadBinding.head, active);
			}
		}
	}

	private static bool IsProgressFillVisible(LImage fill)
	{
		if (fill != null && fill.isActiveAndEnabled && fill.gameObject.activeInHierarchy)
		{
			return fill.color.a > 0.001f;
		}
		return false;
	}

	private static void SetProgressHeadActive(Transform head, bool active)
	{
		if (head == null)
		{
			return;
		}
		bool activeSelf = head.gameObject.activeSelf;
		if (active)
		{
			if (!activeSelf)
			{
				StopProgressHeadParticles(head);
				head.SetAsLastSibling();
				head.gameObject.SetActive(value: true);
				PlayProgressHeadParticles(head);
			}
		}
		else if (activeSelf)
		{
			StopProgressHeadParticles(head);
			head.gameObject.SetActive(value: false);
		}
	}

	private static void RotateProgressHead(Transform head, float fill)
	{
		if (!(head == null))
		{
			float t = Mathf.InverseLerp(0.17f, 0.81f, fill);
			float z = Mathf.Lerp(115f, -115f, t) + 2f;
			head.localRotation = Quaternion.Euler(0f, 0f, z);
		}
	}

	private static void StopProgressHeadParticles(Transform head)
	{
		if (head == null)
		{
			return;
		}
		ParticleSystem[] componentsInChildren = head.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
		}
	}

	private static void PlayProgressHeadParticles(Transform head)
	{
		if (head == null)
		{
			return;
		}
		ParticleSystem[] componentsInChildren = head.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].Play(withChildren: true);
			}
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
		if (!(completeClickEffect == null))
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

	private static void CacheInputFeedbackTarget(LButton button, ref Transform target, ref Vector3 baseScale)
	{
		if (button == null)
		{
			target = null;
			baseScale = Vector3.one;
		}
		else
		{
			target = ((button.m_ScaleTweenInfo.scaleTran != null) ? button.m_ScaleTweenInfo.scaleTran : button.transform);
			baseScale = target.localScale;
		}
	}

	private void PlayButtonScaleFeedback(LButton button)
	{
		if (!(button == null) && !TryPlayButtonAnimatorFeedback(button))
		{
			Transform target = ((button.m_ScaleTweenInfo.scaleTran != null) ? button.m_ScaleTweenInfo.scaleTran : button.transform);
			Vector3 baseScale = ResolveInputFeedbackBaseScale(button, target);
			StopInputFeedbackRoutine();
			m_InputFeedbackRoutine = StartCoroutine(CoPlayButtonScaleFeedback(button, target, baseScale));
		}
	}

	private bool TryPlayButtonAnimatorFeedback(LButton button)
	{
		Animator component = button.GetComponent<Animator>();
		if (component == null || component.runtimeAnimatorController == null || !component.isActiveAndEnabled)
		{
			return false;
		}
		int num = Animator.StringToHash("Base Layer.Normal");
		int num2 = Animator.StringToHash("Base Layer.Pressed");
		if (!component.HasState(0, num) || !component.HasState(0, num2))
		{
			return false;
		}
		StopInputFeedbackRoutine();
		component.Play(num, 0, 0f);
		component.Update(0f);
		component.Play(num2, 0, 0f);
		component.Update(0f);
		return true;
	}

	private Vector3 ResolveInputFeedbackBaseScale(LButton button, Transform target)
	{
		if (button == buttonRed && target == m_RedFeedbackTarget)
		{
			return m_RedFeedbackBaseScale;
		}
		if (button == buttonBlue && target == m_BlueFeedbackTarget)
		{
			return m_BlueFeedbackBaseScale;
		}
		return target.localScale;
	}

	private IEnumerator CoPlayButtonScaleFeedback(LButton button, Transform target, Vector3 baseScale)
	{
		LButton.ScaleTweenStateConfig downConfig = button.m_ScaleTweenInfo.downConfig;
		LButton.ScaleTweenStateConfig upConfig = button.m_ScaleTweenInfo.upConfig;
		if (downConfig.enabled)
		{
			yield return CoScaleTo(target, baseScale, downConfig);
		}
		if (upConfig.enabled)
		{
			yield return CoScaleTo(target, baseScale, upConfig);
		}
		m_InputFeedbackRoutine = null;
	}

	private static IEnumerator CoScaleTo(Transform target, Vector3 baseScale, LButton.ScaleTweenStateConfig config)
	{
		if (!(target == null))
		{
			float from = ((baseScale.x > 0f) ? (target.localScale.x / baseScale.x) : 1f);
			float to = config.targetScale;
			float duration = Mathf.Max(config.duration, 0.001f);
			float elapsed = 0f;
			while (elapsed < duration)
			{
				elapsed += Time.unscaledDeltaTime;
				float num = Mathf.Clamp01(elapsed / duration);
				float t = ((config.curve != null && config.curve.length > 0) ? config.curve.Evaluate(num) : num);
				SetInputFeedbackScale(target, baseScale, Mathf.Lerp(from, to, t));
				yield return null;
			}
			SetInputFeedbackScale(target, baseScale, to);
		}
	}

	private static void SetInputFeedbackScale(Transform target, Vector3 baseScale, float scaleFactor)
	{
		if (target != null)
		{
			target.localScale = new Vector3(baseScale.x * scaleFactor, baseScale.y * scaleFactor, baseScale.z);
		}
	}

	private void StopInputFeedbackRoutine()
	{
		if (m_InputFeedbackRoutine != null)
		{
			StopCoroutine(m_InputFeedbackRoutine);
			m_InputFeedbackRoutine = null;
		}
	}

	private void RestoreInputFeedbackScale(LButton button)
	{
		if (button == buttonRed && m_RedFeedbackTarget != null)
		{
			m_RedFeedbackTarget.localScale = m_RedFeedbackBaseScale;
		}
		else if (button == buttonBlue && m_BlueFeedbackTarget != null)
		{
			m_BlueFeedbackTarget.localScale = m_BlueFeedbackBaseScale;
		}
	}

	private static void RestoreButtonAnimator(LButton button)
	{
		if (!(button == null))
		{
			RestoreButtonAnimator(button.GetComponent<Animator>());
		}
	}

	private static void RestoreButtonAnimator(Animator animator)
	{
		if (!(animator == null) && !(animator.runtimeAnimatorController == null) && animator.isActiveAndEnabled)
		{
			int num = Animator.StringToHash("Base Layer.Normal");
			if (animator.HasState(0, num))
			{
				animator.Play(num, 0, 0f);
				animator.Update(0f);
			}
		}
	}

	private void CacheRootAnimations()
	{
		if (m_RootAnimation == null)
		{
			m_RootAnimation = GetComponent<Animation>();
		}
		m_CompleteAnimationName = ResolveAnimationName("complete", out m_CompleteAnimationLength);
		m_TimeoutAnimationName = ResolveAnimationName("timeout", out m_TimeoutAnimationLength);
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

	private string ResolveAnimationName(string key, out float length)
	{
		length = 0f;
		if (m_RootAnimation == null || string.IsNullOrEmpty(key))
		{
			return null;
		}
		foreach (AnimationState item in m_RootAnimation)
		{
			if (!(item == null) && !string.IsNullOrEmpty(item.name) && item.name.ToLowerInvariant().Contains(key))
			{
				length = item.length;
				return item.name;
			}
		}
		return null;
	}

	private void PlayRootAnimation(string animationName)
	{
		if (Application.isPlaying && !(m_RootAnimation == null) && !string.IsNullOrEmpty(animationName) && !(m_RootAnimation.GetClip(animationName) == null))
		{
			m_RootAnimation.Stop();
			m_RootAnimation.Play(animationName, PlayMode.StopAll);
		}
	}
}
