using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Utility;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Framework.UI;

[DefaultExecutionOrder(10)]
public class LBlendDefinition : MonoBehaviour
{
	[Serializable]
	public class PlatformStylePair
	{
		public EPlatform platform;

		[SerializeReference]
		public BlendStyle style;
	}

	public enum EBlendStyle
	{
		open,
		close,
		show,
		hide
	}

	[Serializable]
	public class BlendStyle
	{
		public enum EBlendStyle
		{
			None,
			Alpha,
			Animation,
			DOTweenAnimation
		}

		public bool rewind;

		public string clipName;

		public Animation animation;

		public EBlendStyle blendStyle;

		public CanvasGroup canvasGroup;

		public LDOTweenList ldoTweenList;

		public bool useCustomDuration;

		public float duration = 0.5f;

		public float startValue;

		public float endValue = 1f;

		private float a;

		private Tween m_curTween;

		private LAnimation m_lAnimation;

		private int m_playTaskId;

		private float m_LastRealTime;

		private float m_ProgressTime;

		private bool m_IsCustomPlaying;

		private bool m_IgnoreTimeScale;

		public GameObject go;

		public void SetIgnoreTimeScale(bool value)
		{
			m_IgnoreTimeScale = value;
		}

		public void SetBlendStyle(int style)
		{
			blendStyle = (EBlendStyle)style;
		}

		private void EnsureLAnimation()
		{
			if (m_lAnimation == null && animation != null)
			{
				animation.TryGetComponent<LAnimation>(out m_lAnimation);
			}
		}

		public void Play(Action callback, bool isBack = false, float modifyDuration = float.NaN)
		{
			Complete();
			float num = duration;
			if (!float.IsNaN(modifyDuration))
			{
				num = modifyDuration;
			}
			if (blendStyle == EBlendStyle.Alpha)
			{
				if (canvasGroup != null)
				{
					if (num <= 0f)
					{
						canvasGroup.alpha = endValue;
						callback?.Invoke();
						return;
					}
					if (m_IgnoreTimeScale)
					{
						m_LastRealTime = Time.realtimeSinceStartup;
						m_ProgressTime = 0f;
						m_IsCustomPlaying = true;
						m_curTween = DOTween.To(() => (!canvasGroup) ? 0f : canvasGroup.alpha, (float x) =>
						{
							if ((bool)canvasGroup)
							{
								canvasGroup.alpha = x;
							}
						}, endValue, num).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true)
							.OnComplete(() =>
							{
								m_curTween = null;
								callback?.Invoke();
							});
						return;
					}
					m_curTween = DOTween.To(() => (!canvasGroup) ? 0f : canvasGroup.alpha, (float x) =>
					{
						if ((bool)canvasGroup)
						{
							canvasGroup.alpha = x;
						}
					}, endValue, num).SetAutoKill(autoKillOnCompletion: true).OnComplete(() =>
					{
						m_curTween = null;
						callback?.Invoke();
					});
				}
				else
				{
					callback?.Invoke();
					Debug.LogError("Dont has CanvasGroup Component");
				}
			}
			else if (blendStyle == EBlendStyle.Animation)
			{
				EnsureLAnimation();
				AnimationClip animationClip = null;
				if ((bool)animation)
				{
					animationClip = ((!string.IsNullOrEmpty(clipName)) ? animation.GetClip(clipName) : animation.clip);
				}
				if ((bool)animationClip)
				{
					string name = animationClip.name;
					AnimationState animationState = animation.get_Item(name);
					float num2;
					if (!float.IsNaN(modifyDuration))
					{
						num2 = ((!(num > 0f)) ? 99999f : (animationClip.length / num));
					}
					else
					{
						if (!useCustomDuration)
						{
							num = animationClip.length;
						}
						num2 = 1f;
					}
					if (num2 > 1000f)
					{
						if (rewind)
						{
							animationState.time = 0f;
						}
						else
						{
							animationState.time = animationClip.length;
						}
						animation.Play(name);
						animation.Sample();
						animation.Stop();
						callback?.Invoke();
						return;
					}
					if (m_lAnimation != null && m_lAnimation.ignoreTimeScale)
					{
						float speed = (rewind ? (0f - num2) : num2);
						m_playTaskId = m_lAnimation.AddPlayTask(name, speed);
						m_lAnimation.onEnd.AddListener((string animName) =>
						{
							if (animName == name)
							{
								callback?.Invoke();
							}
						});
						return;
					}
					animationState.speed = (rewind ? (0f - num2) : num2);
					animationState.time = (rewind ? animationClip.length : 0f);
					animation.Play(name);
					m_curTween = DOTween.To(() => a, (float x) =>
					{
						a = x;
					}, 1f, num).SetUpdate(m_IgnoreTimeScale);
					m_curTween.onComplete = () =>
					{
						callback?.Invoke();
					};
				}
				else
				{
					callback?.Invoke();
				}
			}
			else if (blendStyle == EBlendStyle.DOTweenAnimation)
			{
				if (!(ldoTweenList != null))
				{
					return;
				}
				int num3 = -1;
				float num4 = 0f;
				for (int num5 = 0; num5 < ldoTweenList.doTweenAnimations.Count; num5++)
				{
					if (num > num4 && ldoTweenList.doTweenAnimations.get_Item(num5).onComplete != null)
					{
						num4 = num;
						num3 = num5;
					}
					if (isBack)
					{
						ldoTweenList.doTweenAnimations.get_Item(num5).DOPlayBackwards();
					}
					else
					{
						ldoTweenList.doTweenAnimations.get_Item(num5).DOPlayForward();
					}
				}
				if (num3 == -1)
				{
					return;
				}
				DOTweenAnimation dOTweenAnimation = ldoTweenList.doTweenAnimations.get_Item(num3);
				if (m_IgnoreTimeScale)
				{
					Tween tween = dOTweenAnimation.tween;
					if (tween != null)
					{
						tween.SetUpdate(isIndependentUpdate: true);
					}
				}
				if (isBack)
				{
					if (dOTweenAnimation.onRewind == null)
					{
						Debug.LogError("倒放必须勾选OnRewind");
						return;
					}
					dOTweenAnimation.onRewind.AddListener(() =>
					{
						callback?.Invoke();
					});
				}
				else if (dOTweenAnimation.onComplete == null)
				{
					Debug.LogError("倒放必须勾选OnRewind");
				}
				else
				{
					dOTweenAnimation.onComplete.AddListener(() =>
					{
						callback?.Invoke();
					});
				}
			}
			else if (!float.IsNaN(modifyDuration))
			{
				TimerMgr.instance.Once((float t) =>
				{
					callback?.Invoke();
				}, modifyDuration, "LBlendDefinition.Play");
			}
			else
			{
				callback?.Invoke();
			}
		}

		public float GetDuration()
		{
			if (blendStyle == EBlendStyle.None)
			{
				return 0f;
			}
			float result = duration;
			if (blendStyle == EBlendStyle.Animation)
			{
				AnimationClip animationClip = null;
				if ((bool)animation)
				{
					animationClip = ((!string.IsNullOrEmpty(clipName)) ? animation.GetClip(clipName) : animation.clip);
				}
				if ((bool)animationClip)
				{
					if (!useCustomDuration)
					{
						result = animationClip.length;
					}
				}
				else
				{
					result = 0f;
				}
			}
			return result;
		}

		public void Complete()
		{
			if (m_curTween != null && m_curTween.IsActive())
			{
				m_curTween.Complete();
				m_curTween = null;
			}
			if (blendStyle == EBlendStyle.Alpha)
			{
				return;
			}
			if (blendStyle == EBlendStyle.Animation)
			{
				if (m_lAnimation != null)
				{
					m_lAnimation.Stop();
				}
				else if ((bool)animation && animation.isPlaying)
				{
					animation.Stop();
				}
			}
			else
			{
				if (blendStyle != EBlendStyle.DOTweenAnimation || !(ldoTweenList != null))
				{
					return;
				}
				foreach (DOTweenAnimation doTweenAnimation in ldoTweenList.doTweenAnimations)
				{
					if (doTweenAnimation != null && doTweenAnimation.isActive)
					{
						doTweenAnimation.DOComplete();
					}
				}
			}
		}

		public void Reset()
		{
			if (blendStyle == EBlendStyle.Alpha)
			{
				if (canvasGroup != null)
				{
					canvasGroup.alpha = startValue;
				}
			}
			else if (blendStyle == EBlendStyle.Animation)
			{
				SetToAnimationBeginning();
			}
			else
			{
				_ = blendStyle;
				_ = 3;
			}
		}

		public void SetToAnimationBeginning()
		{
			if (blendStyle != EBlendStyle.Animation)
			{
				return;
			}
			EnsureLAnimation();
			if (m_lAnimation != null)
			{
				m_lAnimation.SampleAnimation(clipName);
			}
			else
			{
				if (!animation || animation.isPlaying)
				{
					return;
				}
				string text = clipName;
				if (!string.IsNullOrEmpty(text))
				{
					AnimationState animationState = animation.get_Item(text);
					if ((bool)animationState)
					{
						animation.Play(text);
						animationState.time = 0f;
						animation.Sample();
						animation.Stop();
					}
				}
			}
		}
	}

	[SerializeField]
	public BlendStyle m_openStyle = new BlendStyle();

	[SerializeField]
	public BlendStyle m_closeStyle = new BlendStyle();

	[SerializeField]
	public BlendStyle m_showStyle = new BlendStyle();

	[SerializeField]
	public BlendStyle m_hideStyle = new BlendStyle();

	public BlendStyle m_curOpenStyle = new BlendStyle();

	public BlendStyle m_curCloseStyle = new BlendStyle();

	public BlendStyle m_curShowStyle = new BlendStyle();

	public BlendStyle m_curHideStyle = new BlendStyle();

	[SerializeField]
	public List<PlatformStylePair> m_openStyleList = new List<PlatformStylePair>();

	[SerializeField]
	public List<PlatformStylePair> m_closeStyleList = new List<PlatformStylePair>();

	[SerializeField]
	public List<PlatformStylePair> m_showStyleList = new List<PlatformStylePair>();

	[SerializeField]
	public List<PlatformStylePair> m_hideStyleList = new List<PlatformStylePair>();

	public EPlatform m_curPlatform;

	[FormerlySerializedAs("m_useBlurBackground")]
	[SerializeField]
	public bool useBlurBackground;

	private LBlurBackground m_blurBackground;

	[SerializeField]
	public bool setToAnimationBeginningWhenStart = true;

	private bool m_setToAnimationBeginningDone;

	[Tooltip("当启用时，所有动画效果将不受timeScale影响")]
	[SerializeField]
	private bool m_IgnoreTimeScale;

	[SerializeField]
	private bool m_overrideParentBlendDefinition;

	[SerializeField]
	private bool m_includedInParentBlendDefinition;

	private LBlendDefinition m_parentBlendDefinition;

	private Dictionary<int, LBlendDefinition> m_childBlendDefinitionDict = new Dictionary<int, LBlendDefinition>();

	private Dictionary<int, LBlendDefinition> m_childBlendDefinitionNotBindDict = new Dictionary<int, LBlendDefinition>();

	public LBlurBackground blurBackground
	{
		get
		{
			if (useBlurBackground && !m_blurBackground)
			{
				TryGetComponent<LBlurBackground>(out m_blurBackground);
			}
			return m_blurBackground;
		}
	}

	public bool ignoreTimeScale
	{
		get
		{
			return m_IgnoreTimeScale;
		}
		set
		{
			m_IgnoreTimeScale = value;
			m_curOpenStyle?.SetIgnoreTimeScale(value);
			m_curCloseStyle?.SetIgnoreTimeScale(value);
			m_curShowStyle?.SetIgnoreTimeScale(value);
			m_curHideStyle?.SetIgnoreTimeScale(value);
		}
	}

	public bool overrideParentBlendDefinition
	{
		get
		{
			return m_overrideParentBlendDefinition;
		}
		set
		{
			m_overrideParentBlendDefinition = value;
		}
	}

	public bool includedInParentBlendDefinition
	{
		get
		{
			return m_includedInParentBlendDefinition;
		}
		set
		{
			m_includedInParentBlendDefinition = value;
		}
	}

	private void RecoverParentBlendDefinition()
	{
		if (!(m_parentBlendDefinition == null))
		{
			if (includedInParentBlendDefinition)
			{
				AddChildBlendDefinitionNotBind(m_parentBlendDefinition.gameObject.GetInstanceID(), bAdd: true, m_parentBlendDefinition);
			}
			AddChildBlendDefinitionTime(m_parentBlendDefinition.gameObject.GetInstanceID(), bAdd: true, m_parentBlendDefinition);
		}
	}

	public void Reset(bool bResetParent = false)
	{
		UnregisterFromParent();
		if (bResetParent)
		{
			m_parentBlendDefinition = null;
		}
	}

	private void UnregisterFromParent()
	{
		if (!(m_parentBlendDefinition == null))
		{
			int instanceID = gameObject.GetInstanceID();
			m_parentBlendDefinition.AddChildBlendDefinitionTime(instanceID, bAdd: false, this);
			m_parentBlendDefinition.AddChildBlendDefinitionNotBind(instanceID, bAdd: false, this);
		}
	}

	public void SetParentBlendDefinition(LBlendDefinition parentBlendDefinition)
	{
		m_parentBlendDefinition = parentBlendDefinition;
	}

	public void AddChildBlendDefinitionTime(int instanceId, bool bAdd, LBlendDefinition childBlendDefinition)
	{
		if (bAdd)
		{
			if (!m_childBlendDefinitionDict.ContainsKey(instanceId))
			{
				m_childBlendDefinitionDict.Add(instanceId, childBlendDefinition);
			}
			if (m_childBlendDefinitionNotBindDict.ContainsKey(instanceId))
			{
				m_childBlendDefinitionNotBindDict.Remove(instanceId);
			}
		}
		else if (m_childBlendDefinitionDict.ContainsKey(instanceId))
		{
			m_childBlendDefinitionDict.Remove(instanceId);
		}
	}

	public void AddChildBlendDefinitionNotBind(int instanceId, bool bAdd, LBlendDefinition childBlendDefinition)
	{
		if (bAdd)
		{
			if (!m_childBlendDefinitionNotBindDict.ContainsKey(instanceId))
			{
				m_childBlendDefinitionNotBindDict.Add(instanceId, childBlendDefinition);
			}
		}
		else if (m_childBlendDefinitionNotBindDict.ContainsKey(instanceId))
		{
			m_childBlendDefinitionNotBindDict.Remove(instanceId);
		}
	}

	public void PlayChildBlendDefinitionNotBind(EUITransitionType transitionType)
	{
		foreach (KeyValuePair<int, LBlendDefinition> item in m_childBlendDefinitionNotBindDict)
		{
			LBlendDefinition value = item.Value;
			if (!(value == null))
			{
				switch (transitionType)
				{
				case EUITransitionType.Open:
					value.PlayOpen(null);
					break;
				case EUITransitionType.Show:
					value.PlayShow(null);
					break;
				case EUITransitionType.Hide:
					value.PlayHide(null);
					break;
				case EUITransitionType.Close:
					value.PlayClose(null);
					break;
				}
			}
		}
	}

	private void OnEnable()
	{
		m_curOpenStyle = GetStyleByPlatform(EBlendStyle.open);
		m_curOpenStyle = ((m_curOpenStyle == null) ? m_openStyle : m_curOpenStyle);
		m_curCloseStyle = GetStyleByPlatform(EBlendStyle.close);
		m_curCloseStyle = ((m_curCloseStyle == null) ? m_closeStyle : m_curCloseStyle);
		m_curShowStyle = GetStyleByPlatform(EBlendStyle.show);
		m_curShowStyle = ((m_curShowStyle == null) ? m_showStyle : m_curShowStyle);
		m_curHideStyle = GetStyleByPlatform(EBlendStyle.hide);
		m_curHideStyle = ((m_curHideStyle == null) ? m_hideStyle : m_curHideStyle);
		TrySetToAnimationBeginningWhenStart();
		m_curOpenStyle.go = gameObject;
		m_curCloseStyle.go = gameObject;
		m_curShowStyle.go = gameObject;
		m_curHideStyle.go = gameObject;
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		UnregisterFromParent();
		m_parentBlendDefinition = null;
	}

	public void TrySetToAnimationBeginningWhenStart()
	{
		if (setToAnimationBeginningWhenStart && !m_setToAnimationBeginningDone)
		{
			m_setToAnimationBeginningDone = true;
			m_curOpenStyle?.SetToAnimationBeginning();
		}
	}

	public void CompleteAll()
	{
		m_curOpenStyle?.Complete();
		m_curCloseStyle?.Complete();
		m_curShowStyle?.Complete();
		m_curHideStyle?.Complete();
	}

	public void OpenReset()
	{
		m_curOpenStyle?.Reset();
	}

	public void CloseReset()
	{
		m_curCloseStyle?.Reset();
	}

	public void ShowReset()
	{
		m_curShowStyle?.Reset();
	}

	public void HideReset()
	{
		m_curHideStyle?.Reset();
	}

	public float GetLastBlendDefinitionTime(EUITransitionType transitionType)
	{
		float duration = float.NaN;
		duration = AccumulateChildBlendDefinitionTime(m_childBlendDefinitionDict, transitionType, duration);
		duration = AccumulateChildBlendDefinitionTime(m_childBlendDefinitionNotBindDict, transitionType, duration);
		if (float.IsNaN(duration))
		{
			return duration;
		}
		return Mathf.Max(duration, GetBlendDefinitionTime(transitionType));
	}

	private static float AccumulateChildBlendDefinitionTime(Dictionary<int, LBlendDefinition> children, EUITransitionType transitionType, float duration)
	{
		foreach (KeyValuePair<int, LBlendDefinition> child in children)
		{
			LBlendDefinition value = child.Value;
			if (!(value == null) && value.overrideParentBlendDefinition)
			{
				float blendDefinitionTime = value.GetBlendDefinitionTime(transitionType);
				duration = (float.IsNaN(duration) ? blendDefinitionTime : Mathf.Max(duration, blendDefinitionTime));
			}
		}
		return duration;
	}

	public float GetBlendDefinitionTime(EUITransitionType transitionType)
	{
		if (!gameObject.activeInHierarchy)
		{
			return 0f;
		}
		return transitionType switch
		{
			EUITransitionType.Open => m_curOpenStyle.GetDuration(), 
			EUITransitionType.Show => m_curShowStyle.GetDuration(), 
			EUITransitionType.Hide => m_curHideStyle.GetDuration(), 
			EUITransitionType.Close => m_curCloseStyle.GetDuration(), 
			_ => 0f, 
		};
	}

	public void PlayOpen(Action callback, float modifyDuration = float.NaN)
	{
		m_curCloseStyle?.Complete();
		m_curShowStyle?.Complete();
		m_curHideStyle?.Complete();
		TrySetToAnimationBeginningWhenStart();
		m_curOpenStyle?.Play(callback, isBack: false, modifyDuration);
		if (useBlurBackground && (bool)blurBackground && !blurBackground.enabled)
		{
			if (m_IgnoreTimeScale)
			{
				blurBackground.ignoreTimeScale = true;
			}
			blurBackground.enabled = true;
		}
	}

	public void PlayClose(Action callback, float modifyDuration = float.NaN)
	{
		m_curOpenStyle?.Complete();
		m_curShowStyle?.Complete();
		m_curHideStyle?.Complete();
		TrySetToAnimationBeginningWhenStart();
		m_curCloseStyle?.Play(callback, isBack: true, modifyDuration);
		if (useBlurBackground && (bool)blurBackground && blurBackground.enabled)
		{
			if (m_IgnoreTimeScale)
			{
				blurBackground.ignoreTimeScale = true;
			}
			blurBackground.enabled = false;
		}
	}

	public void PlayShow(Action callback, float modifyDuration = float.NaN)
	{
		m_curOpenStyle?.Complete();
		m_curCloseStyle?.Complete();
		m_curHideStyle?.Complete();
		TrySetToAnimationBeginningWhenStart();
		m_curShowStyle?.Play(callback, isBack: false, modifyDuration);
		if (useBlurBackground && (bool)blurBackground && !blurBackground.enabled)
		{
			if (m_IgnoreTimeScale)
			{
				blurBackground.ignoreTimeScale = true;
			}
			blurBackground.enabled = true;
		}
	}

	public void PlayHide(Action callback, float modifyDuration = float.NaN)
	{
		m_curOpenStyle?.Complete();
		m_curCloseStyle?.Complete();
		m_curShowStyle?.Complete();
		TrySetToAnimationBeginningWhenStart();
		m_curHideStyle?.Play(callback, isBack: true, modifyDuration);
		if (useBlurBackground && (bool)blurBackground && blurBackground.enabled)
		{
			if (m_IgnoreTimeScale)
			{
				blurBackground.ignoreTimeScale = true;
			}
			blurBackground.enabled = false;
		}
	}

	private BlendStyle GetStyleByPlatform(EBlendStyle blendStyle)
	{
		BlendStyle result = null;
		switch (blendStyle)
		{
		case EBlendStyle.open:
			result = m_openStyleList.Find((PlatformStylePair _) => _.platform == MultiPlatformMgr.platform)?.style;
			break;
		case EBlendStyle.close:
			result = m_closeStyleList.Find((PlatformStylePair _) => _.platform == MultiPlatformMgr.platform)?.style;
			break;
		case EBlendStyle.show:
			result = m_showStyleList.Find((PlatformStylePair _) => _.platform == MultiPlatformMgr.platform)?.style;
			break;
		case EBlendStyle.hide:
			result = m_hideStyleList.Find((PlatformStylePair _) => _.platform == MultiPlatformMgr.platform)?.style;
			break;
		}
		return result;
	}
}
