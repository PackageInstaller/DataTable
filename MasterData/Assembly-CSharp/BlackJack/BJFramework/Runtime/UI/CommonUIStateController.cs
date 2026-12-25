using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

public class CommonUIStateController : MonoBehaviour
{
	public List<UIStateDesc> UIStateDescList = new List<UIStateDesc>();

	public List<ColorSetDesc> UIStateColorSetList = new List<ColorSetDesc>();

	public List<ButtonEx> UIRelateButtonList = new List<ButtonEx>();

	public Animator AnimationController;

	public bool useFixedDeltaTime;

	[Header("在gameObject被隐藏掉后再次被打开是否需要保留界面显示状态")]
	[SerializeField]
	private bool m_keepStateOnDisable = true;

	private List<GameObject> m_showObjList = new List<GameObject>();

	[HideInInspector]
	public int LastStateIndex;

	private bool m_isGathered;

	private UIStateDesc m_currUIState;

	private int m_animatorTriggerNameId;

	private List<TweenMain> m_allTweens = new List<TweenMain>();

	private Dictionary<UIStateDesc, List<GameObject>> m_disableGoListByTweenAlpha = new Dictionary<UIStateDesc, List<GameObject>>();

	private bool m_isDuringState;

	private bool m_isStateCancel;

	private bool m_isPaused;

	private Action<bool> m_actionOnFinished;

	private List<TweenMain> m_onceTweenList = new List<TweenMain>();

	private List<TweenMain> m_loopTweenList = new List<TweenMain>();

	private float m_scaledTime;

	private float m_unscaledTime;

	private float m_scaledLoopTime;

	private float m_unscaledLoopTime;

	private int m_waitTickStart;

	private int m_waitTickFinish;

	private static IWwiseAudioManager WwiseAudioManager
	{
		get
		{
			if (GameManager.Instance == null || AudioManager4Wwise.Instance == null)
			{
				return null;
			}
			return AudioManager4Wwise.Instance;
		}
	}

	public static event Action<CommonUIStateController, string> EventOnSetStateEnd;

	private void OnDisable()
	{
		StopStateChanging(p1: true, p2: false);
	}

	private void OnDestroy()
	{
		StopStateChanging(p1: true, p2: false);
	}

	private void Start()
	{
		if (AnimationController != null)
		{
			AnimationController.keepAnimatorStateOnDisable = m_keepStateOnDisable;
		}
	}

	private void Update()
	{
		if (m_isPaused)
		{
			return;
		}
		if (m_waitTickStart > 0)
		{
			m_waitTickStart--;
			return;
		}
		bool flag = true;
		if (useFixedDeltaTime && Application.targetFrameRate > 0)
		{
			float num = 1f / (float)Application.targetFrameRate;
			m_scaledTime += num * Time.timeScale;
			m_unscaledTime += num;
			m_scaledLoopTime += num * Time.timeScale;
			m_unscaledLoopTime += num;
		}
		else
		{
			m_scaledTime += Time.deltaTime;
			m_unscaledTime += Time.unscaledDeltaTime;
			m_scaledLoopTime += Time.deltaTime;
			m_unscaledLoopTime += Time.unscaledDeltaTime;
		}
		foreach (TweenMain loopTween in m_loopTweenList)
		{
			if (!loopTween.isFinished)
			{
				loopTween.TickDelta(m_scaledLoopTime, m_unscaledLoopTime);
			}
		}
		if (!m_isDuringState)
		{
			return;
		}
		foreach (TweenMain onceTween in m_onceTweenList)
		{
			if (!onceTween.isFinished)
			{
				onceTween.TickDelta(m_scaledTime, m_unscaledTime);
				if (onceTween.style == TweenMain.Style.Once && !onceTween.isFinished)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			if (m_waitTickFinish > 0)
			{
				m_waitTickFinish--;
			}
			else
			{
				OnAllUIStateTweensFinished();
			}
		}
	}

	public void GetLoopTime(out float p1, out float p2)
	{
		p1 = m_scaledLoopTime;
		p2 = m_unscaledLoopTime;
	}

	public void SetLoopTime(float p1, float p2)
	{
		m_scaledLoopTime = p1;
		m_unscaledLoopTime = p2;
	}

	public void SetToUIStateExtra(string p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		if (m_isDuringState)
		{
			StopStateChanging(p1: false);
		}
		UIStateDesc uIStateDescByName = GetUIStateDescByName(p1);
		if (uIStateDescByName == null)
		{
			Debug.LogError($"CommonUIStateController::SetToUIState UIState Find Fail:  GoName:{gameObject.name}  stateName:{p1}");
			return;
		}
		ReGatherAll();
		m_actionOnFinished = p4;
		if (uIStateDescByName == m_currUIState && !p3)
		{
			OnAllUIStateFinished();
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActiveSafely(p2: true);
		}
		if (transform.parent != null && transform.parent.gameObject.activeSelf && transform.parent.gameObject.activeInHierarchy && !gameObject.activeInHierarchy && gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		m_currUIState = uIStateDescByName;
		m_isDuringState = true;
		m_isPaused = false;
		PlayState(m_currUIState, p2);
	}

	private void PlayState(UIStateDesc p1, bool p2)
	{
		m_scaledTime = 0f;
		m_unscaledTime = 0f;
		m_scaledLoopTime = 0f;
		m_unscaledLoopTime = 0f;
		m_waitTickStart = 2;
		m_waitTickFinish = 1;
		p1.TweenFinished = false;
		p1.AnimationFinished = false;
		DisableAllTween();
		if (!p2 && !string.IsNullOrEmpty(p1.m_enterStateSound))
		{
			PlayStateSound(p1.m_enterStateSound);
		}
		foreach (GameObject showObj in m_showObjList)
		{
			bool flag = p1.SetToShowGameObjectList.Contains(showObj);
			if (showObj.activeSelf != flag)
			{
				showObj.SetActive(flag);
			}
		}
		SetColorChanging(p1);
		if (p1.StateColorSetIndex >= 0 && UIStateColorSetList.Count > 0 && p1.StateColorSetIndex < UIStateColorSetList.Count)
		{
			ColorSetDesc colorSetDesc = UIStateColorSetList.get_Item(p1.StateColorSetIndex);
			SetGraphicColor(colorSetDesc.UIStateColorDescList);
			NotifyColorChanged(colorSetDesc.UIStateColorDescList);
		}
		m_loopTweenList.Clear();
		if (AnimationController == null)
		{
			OnStateExit(m_currUIState.StateName);
		}
		if (p1.TweenAnimationList.Count == 0)
		{
			OnAllUIStateTweensFinished();
		}
		else
		{
			foreach (TweenMain tweenAnimation in p1.TweenAnimationList)
			{
				if (!(tweenAnimation == null))
				{
					if (!tweenAnimation.gameObject.activeSelf && tweenAnimation.activeOnPlay)
					{
						tweenAnimation.gameObject.SetActiveSafely(p2: true);
					}
					if (tweenAnimation.style == TweenMain.Style.Once)
					{
						m_onceTweenList.Add(tweenAnimation);
					}
					else
					{
						m_loopTweenList.Add(tweenAnimation);
					}
				}
			}
			if (p2)
			{
				foreach (TweenMain onceTween in m_onceTweenList)
				{
					onceTween.ResetToBeginning();
					onceTween.Play(localPlay: false);
					onceTween.SetToFinish();
				}
				foreach (TweenMain loopTween in m_loopTweenList)
				{
					loopTween.ResetToBeginning();
					loopTween.Play(localPlay: false);
				}
				OnAllUIStateTweensFinished();
			}
			else
			{
				foreach (TweenMain onceTween2 in m_onceTweenList)
				{
					onceTween2.ResetToBeginning();
					onceTween2.Play(localPlay: false);
				}
				foreach (TweenMain loopTween2 in m_loopTweenList)
				{
					loopTween2.ResetToBeginning();
					loopTween2.Play(localPlay: false);
				}
			}
		}
		if (AnimationController != null)
		{
			if (m_animatorTriggerNameId != 0 && AnimationController.gameObject.activeSelf && AnimationController.gameObject.activeInHierarchy)
			{
				AnimationController.ResetTrigger(m_animatorTriggerNameId);
			}
			bool flag2 = HasParameter(p1.StateName, AnimationController);
			m_animatorTriggerNameId = (flag2 ? Animator.StringToHash(p1.StateName) : 0);
			if (flag2)
			{
				if (p2)
				{
					AnimationController.Play(m_animatorTriggerNameId, -1, 1f);
				}
				else
				{
					AnimationController.SetTrigger(m_animatorTriggerNameId);
					AnimationController.Update(0f);
				}
				if (GetComponent<Animator>() == null || !HasEvent(p1.StateName, AnimationController))
				{
					OnAnimationFinished();
				}
			}
			else
			{
				OnAnimationFinished();
			}
		}
		else
		{
			OnAnimationFinished();
		}
	}

	public static bool HasParameter(string p1, Animator p2)
	{
		if (p2 == null || !p2.gameObject.activeSelf || !p2.gameObject.activeInHierarchy || p2.parameters == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = p2.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == p1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasEvent(string p1, Animator p2)
	{
		AnimatorClipInfo[] currentAnimatorClipInfo = p2.GetCurrentAnimatorClipInfo(0);
		if (currentAnimatorClipInfo != null && currentAnimatorClipInfo.Length != 0)
		{
			AnimatorClipInfo[] array = currentAnimatorClipInfo;
			foreach (AnimatorClipInfo animatorClipInfo in array)
			{
				AnimationEvent[] events = animatorClipInfo.clip.events;
				foreach (AnimationEvent animationEvent in events)
				{
					if (p1 == animationEvent.stringParameter)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void StopStateChanging(bool p1, bool p2 = true)
	{
		if (!m_isDuringState)
		{
			return;
		}
		m_isStateCancel = p1;
		foreach (TweenMain onceTween in m_onceTweenList)
		{
			if ((!onceTween.gameObject.activeSelf && onceTween.activeOnPlay) & p2)
			{
				onceTween.gameObject.SetActive(value: true);
			}
			onceTween.SetToFinish();
		}
		if (!string.IsNullOrEmpty(m_currUIState.m_enterStateSound) && m_currUIState.m_soundAutoStop)
		{
			StopStateSound(m_currUIState.m_enterStateSound);
		}
		OnAllUIStateTweensFinished();
		if (AnimationController != null)
		{
			if (AnimationController.gameObject.activeInHierarchy)
			{
				AnimationController.SetTrigger(m_animatorTriggerNameId);
				AnimationController.Update(0f);
				AnimationController.Play(0, 0, 1f);
				AnimationController.Update(0f);
			}
			OnAnimationFinished();
		}
	}

	private void NotifyColorChanged(List<UIStateColorDesc> p1)
	{
		Dictionary<GameObject, Color> dictionary = new Dictionary<GameObject, Color>();
		foreach (UIStateColorDesc item in p1)
		{
			if (item != null && !(item.ChangeColorGo == null))
			{
				dictionary.set_Item(item.ChangeColorGo, item.TargetColor);
			}
		}
		foreach (ButtonEx uIRelateButton in UIRelateButtonList)
		{
			uIRelateButton.SetBaseColorList(dictionary);
		}
	}

	public void DisableAllTween()
	{
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			if (uIStateDesc == null)
			{
				break;
			}
			foreach (TweenMain tweenAnimation in uIStateDesc.TweenAnimationList)
			{
				if (!(tweenAnimation == null) && tweenAnimation.style == TweenMain.Style.Once)
				{
					tweenAnimation.enabled = false;
				}
			}
		}
	}

	public void ShowNextState()
	{
		if (UIStateDescList.Count > 0)
		{
			LastStateIndex++;
			if (LastStateIndex >= UIStateDescList.Count)
			{
				LastStateIndex = 0;
			}
			string stateName = UIStateDescList.get_Item(LastStateIndex).StateName;
			SetToUIStateExtra(stateName);
		}
	}

	public void OnStateExit(string p1)
	{
		UIStateDesc uIStateDescByName = GetUIStateDescByName(p1);
		if (uIStateDescByName == null)
		{
			Debug.LogError($"OnStateExit() receive a unknown stateName: {p1}.");
		}
		else if (m_currUIState != uIStateDescByName)
		{
			Debug.LogError($"Current state is not: {p1}.");
		}
		else
		{
			uIStateDescByName.AnimationFinished = true;
		}
	}

	public UIStateDesc GetUIStateDescByName(string p1)
	{
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			if (uIStateDesc.StateName == p1)
			{
				return uIStateDesc;
			}
		}
		return null;
	}

	public UIStateDesc GetCurrentUIState()
	{
		return m_currUIState;
	}

	public bool CheckCurrentUIStatePlaying(string p1 = null)
	{
		if (string.IsNullOrEmpty(p1) || m_currUIState == null)
		{
			return m_isDuringState;
		}
		if (m_currUIState.StateName == p1)
		{
			return m_isDuringState;
		}
		return false;
	}

	public bool CheckCurrentUIState(string p1)
	{
		UIStateDesc uIStateDescByName = GetUIStateDescByName(p1);
		if (uIStateDescByName == null)
		{
			return false;
		}
		return uIStateDescByName == m_currUIState;
	}

	public float GetMaxTweenDurationByUIState(string p1)
	{
		float num = 0f;
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			if (uIStateDesc.StateName != p1)
			{
				continue;
			}
			foreach (TweenMain tweenAnimation in uIStateDesc.TweenAnimationList)
			{
				if (!(tweenAnimation == null) && tweenAnimation.style == TweenMain.Style.Once && tweenAnimation.duration + tweenAnimation.delay > num)
				{
					num = tweenAnimation.duration + tweenAnimation.delay;
				}
			}
		}
		return num;
	}

	public GameObject GetMaxTweenDurationObjByUIState(string p1)
	{
		float num = 0f;
		GameObject result = null;
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			if (uIStateDesc.StateName != p1)
			{
				continue;
			}
			foreach (TweenMain tweenAnimation in uIStateDesc.TweenAnimationList)
			{
				if (!(tweenAnimation == null) && tweenAnimation.style == TweenMain.Style.Once && tweenAnimation.duration + tweenAnimation.delay > num)
				{
					num = tweenAnimation.duration + tweenAnimation.delay;
					result = tweenAnimation.gameObject;
				}
			}
		}
		return result;
	}

	private void OnAllUIStateTweensFinished()
	{
		m_currUIState.TweenFinished = true;
	}

	private void OnAllUIStateFinished()
	{
		m_isDuringState = false;
		m_onceTweenList.Clear();
		UIStateDesc currUIState = m_currUIState;
		DisableGoListByTweenAlpha(currUIState);
		bool isStateCancel = m_isStateCancel;
		m_isStateCancel = false;
		if (m_actionOnFinished != null)
		{
			Action<bool> actionOnFinished = m_actionOnFinished;
			m_actionOnFinished = null;
			actionOnFinished(!isStateCancel);
		}
		if (EventOnSetStateEnd != null)
		{
			EventOnSetStateEnd(this, currUIState.StateName);
		}
	}

	private void OnAnimationFinished()
	{
		m_currUIState.AnimationFinished = true;
	}

	public void Pause()
	{
		m_isPaused = true;
	}

	public void Resume()
	{
		m_isPaused = false;
	}

	public void ReGatherAll()
	{
		if (Application.isPlaying && m_isGathered)
		{
			return;
		}
		m_isGathered = true;
		ReGatherShowObj();
		ReGatherTween();
		ReGatherGraphic();
		ReGatherTweenAlpha();
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			uIStateDesc.m_eventFinished = OnAllUIStateFinished;
		}
	}

	private void ReGatherShowObj()
	{
		m_showObjList.Clear();
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			foreach (GameObject setToShowGameObject in uIStateDesc.SetToShowGameObjectList)
			{
				if (setToShowGameObject != null && !m_showObjList.Contains(setToShowGameObject))
				{
					m_showObjList.Add(setToShowGameObject);
				}
			}
		}
	}

	private void ReGatherTween()
	{
		m_allTweens.Clear();
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			foreach (TweenMain tweenAnimation in uIStateDesc.TweenAnimationList)
			{
				if (tweenAnimation != null && !m_allTweens.Contains(tweenAnimation))
				{
					tweenAnimation.Init();
					m_allTweens.Add(tweenAnimation);
				}
			}
		}
	}

	private void ReGatherGraphic()
	{
		foreach (ColorSetDesc uIStateColorSet in UIStateColorSetList)
		{
			foreach (UIStateColorDesc uIStateColorDesc in uIStateColorSet.UIStateColorDescList)
			{
				uIStateColorDesc.ChangeColorImageList.Clear();
				uIStateColorDesc.ChangeColorTextList.Clear();
				if (uIStateColorDesc.ChangeColorGo == null)
				{
					continue;
				}
				Graphic[] components = uIStateColorDesc.ChangeColorGo.GetComponents<Graphic>();
				foreach (Graphic graphic in components)
				{
					if (graphic is Image)
					{
						uIStateColorDesc.ChangeColorImageList.Add(graphic as Image);
					}
					else if (graphic is Text)
					{
						uIStateColorDesc.ChangeColorTextList.Add(graphic as Text);
					}
				}
			}
		}
	}

	private void ReGatherTweenAlpha()
	{
		m_disableGoListByTweenAlpha.Clear();
		foreach (UIStateDesc uIStateDesc in UIStateDescList)
		{
			foreach (TweenMain tweenAnimation in uIStateDesc.TweenAnimationList)
			{
				if (tweenAnimation == null || tweenAnimation.style != TweenMain.Style.Once)
				{
					continue;
				}
				TweenAlpha tweenAlpha = tweenAnimation as TweenAlpha;
				TweenCGAlpha tweenCGAlpha = tweenAnimation as TweenCGAlpha;
				if (tweenCGAlpha != null)
				{
					if ((double)tweenCGAlpha.to < 0.0001)
					{
						CollectTweenAlpha(tweenAnimation, uIStateDesc);
					}
				}
				else if (tweenAlpha != null && (double)tweenAlpha.to < 0.0001)
				{
					CollectTweenAlpha(tweenAnimation, uIStateDesc);
				}
			}
		}
	}

	private void CollectTweenAlpha(TweenMain p1, UIStateDesc p2)
	{
		if (!m_disableGoListByTweenAlpha.TryGetValue(p2, out var value))
		{
			value = new List<GameObject>();
			m_disableGoListByTweenAlpha.Add(p2, value);
		}
		if (!value.Contains(p1.gameObject))
		{
			value.Add(p1.gameObject);
		}
	}

	private void DisableGoListByTweenAlpha(UIStateDesc p1)
	{
		if (!m_disableGoListByTweenAlpha.TryGetValue(p1, out var value))
		{
			return;
		}
		foreach (GameObject item in value)
		{
			if (item.activeSelf)
			{
				item.SetActive(value: false);
			}
		}
	}

	private void SetGraphicColor(List<UIStateColorDesc> p1)
	{
		foreach (UIStateColorDesc item in p1)
		{
			foreach (Image changeColorImage in item.ChangeColorImageList)
			{
				changeColorImage.color = item.TargetColor;
			}
			foreach (Text changeColorText in item.ChangeColorTextList)
			{
				changeColorText.color = item.TargetColor;
			}
		}
	}

	private void SetColorChanging(UIStateDesc p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (UIStateGradientColorDesc gradientDesc in p1.GradientDescList)
		{
			if (gradientDesc.GradientComptent != null)
			{
				gradientDesc.GradientComptent.enabled = false;
				gradientDesc.GradientComptent.m_color1 = gradientDesc.Color1;
				gradientDesc.GradientComptent.m_color2 = gradientDesc.Color2;
				gradientDesc.GradientComptent.enabled = true;
			}
		}
		foreach (UIStateShadowColorDesc shadowColorDesc in p1.ShadowColorDescList)
		{
			if (shadowColorDesc.ShadowComptent != null && shadowColorDesc.ShadowComptent.enabled)
			{
				shadowColorDesc.ShadowComptent.enabled = false;
				shadowColorDesc.ShadowComptent.effectColor = shadowColorDesc.Color;
				shadowColorDesc.ShadowComptent.enabled = true;
			}
		}
	}

	private void PlayStateSound(string p1)
	{
		if (WwiseAudioManager != null)
		{
			WwiseAudioManager.PlayUISound(p1, gameObject);
		}
	}

	private void StopStateSound(string p1)
	{
		if (WwiseAudioManager != null)
		{
			WwiseAudioManager.StopSound(p1, gameObject);
		}
	}
}
