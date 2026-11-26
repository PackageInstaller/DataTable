using System;
using System.Collections;
using System.Collections.Generic;
using Azur;
using Azur.Gameplay.Log;
using CriWare;
using UnityEngine;
using UnityEngine.Events;
using YooAsset;

namespace Lens.Gameplay.UI;

public class LSplashScreenController : MonoBehaviour
{
	[Serializable]
	public class SplashScreen
	{
		public CanvasGroup canvasGroup;

		public SplashScreenView view;

		public float initialDelay;

		public float fadeInDuration;

		public float displayDuration;

		public float fadeOutDuration;
	}

	private class TimedAction
	{
		public float triggerTime;

		public Action action;

		public bool executed;
	}

	[SerializeField]
	private Canvas m_rootCanvas;

	[SerializeField]
	private CanvasGroup m_rootCanvasGroup;

	[Tooltip("Auto play splash screen sequence")]
	public bool autoPlay = true;

	[Tooltip("Skip all splash screens when playing in UnityEditor")]
	public bool skipInEditor;

	[Tooltip("If enabled will jump right to splash screen sequence completed on ESC key")]
	public bool enableEsc;

	[Tooltip("Destroy splash screen sequence object after completion")]
	public bool destroyAfterCompletion = true;

	[Tooltip("Upon completion of splash screens fade out background (Seconds)")]
	public float fadeOutBackgroundTime = 0.5f;

	[Tooltip("Setup splash screens")]
	[SerializeField]
	private List<SplashScreen> m_screens;

	private int m_currentSplashScreenIndex;

	private float m_initialDelayCTR;

	private float m_fadeInCTR;

	private float m_displayCTR;

	private float m_fadeOutCTR;

	private float m_finishedSplashScreensCTR;

	private float m_currentScreenElapsed;

	private const float c_disabledCTR = -114514f;

	private const float c_disabledCTR4Compare = -114513f;

	public UnityEvent<int, SplashScreen> onSplashScreenDisplay;

	public UnityEvent<int, SplashScreen> onSplashScreenEnd;

	public UnityEvent onAllComplete;

	private InstantiateHandle m_loadHandle;

	private readonly Dictionary<int, List<TimedAction>> _timedActions = new Dictionary<int, List<TimedAction>>();

	private CriManaMovieControllerForUI[] m_movieControllers;

	private void Awake()
	{
		if (m_screens == null)
		{
			m_screens = new List<SplashScreen>();
		}
		m_currentSplashScreenIndex = 0;
		if ((object)m_rootCanvas == null)
		{
			m_rootCanvas = GetComponent<Canvas>();
		}
		if ((bool)m_rootCanvas)
		{
			m_rootCanvas.sortingOrder = 32767;
		}
		if ((object)m_rootCanvasGroup == null)
		{
			m_rootCanvasGroup = GetComponent<CanvasGroup>();
		}
		if ((bool)m_rootCanvasGroup)
		{
			m_rootCanvasGroup.alpha = 0f;
		}
		m_initialDelayCTR = -114514f;
		m_fadeInCTR = -114514f;
		m_displayCTR = -114514f;
		m_fadeOutCTR = -114514f;
		m_finishedSplashScreensCTR = -114514f;
		m_movieControllers = gameObject.GetComponentsInChildren<CriManaMovieControllerForUI>();
	}

	private void Start()
	{
		if (autoPlay)
		{
			InternalStartSplashScreens();
		}
	}

	private void Update()
	{
		if (enableEsc && Input.GetKeyDown(KeyCode.Escape))
		{
			m_initialDelayCTR = -114514f;
			m_fadeInCTR = -114514f;
			m_displayCTR = -114514f;
			m_fadeOutCTR = -114514f;
			m_finishedSplashScreensCTR = fadeOutBackgroundTime;
		}
		if (m_currentSplashScreenIndex < m_screens.Count)
		{
			m_currentScreenElapsed += Time.deltaTime;
		}
		CheckTimedActions();
		if (m_initialDelayCTR > -114513f)
		{
			m_initialDelayCTR -= Time.deltaTime;
			if (m_initialDelayCTR < 0f)
			{
				m_initialDelayCTR = -114514f;
				m_fadeInCTR = m_screens.get_Item(m_currentSplashScreenIndex).fadeInDuration;
				if (m_currentSplashScreenIndex == 0)
				{
					StartupBlankCover.NotifyWarningVisible();
				}
				m_screens.get_Item(m_currentSplashScreenIndex).view.Play();
			}
		}
		if (m_fadeInCTR > -114513f)
		{
			m_fadeInCTR -= Time.deltaTime;
			CanvasGroup canvasGroup = m_screens.get_Item(m_currentSplashScreenIndex).canvasGroup;
			if ((bool)canvasGroup)
			{
				canvasGroup.alpha = Mathf.Clamp01(canvasGroup.alpha + Time.deltaTime / m_screens.get_Item(m_currentSplashScreenIndex).fadeInDuration);
			}
			if (m_fadeInCTR < 0f)
			{
				onSplashScreenDisplay?.Invoke(m_currentSplashScreenIndex, m_screens.get_Item(m_currentSplashScreenIndex));
				m_fadeInCTR = -114514f;
				m_displayCTR = m_screens.get_Item(m_currentSplashScreenIndex).displayDuration;
			}
		}
		if (m_displayCTR > -114513f)
		{
			m_displayCTR -= Time.deltaTime;
			if (m_displayCTR < 0f)
			{
				m_displayCTR = -114514f;
				m_fadeOutCTR = m_screens.get_Item(m_currentSplashScreenIndex).fadeOutDuration;
			}
		}
		if (m_fadeOutCTR > -114513f)
		{
			m_fadeOutCTR -= Time.deltaTime;
			CanvasGroup canvasGroup2 = m_screens.get_Item(m_currentSplashScreenIndex).canvasGroup;
			if ((bool)canvasGroup2)
			{
				canvasGroup2.alpha = Mathf.Clamp01(canvasGroup2.alpha - Time.deltaTime / m_screens.get_Item(m_currentSplashScreenIndex).fadeOutDuration);
			}
			if (m_fadeOutCTR < 0f)
			{
				onSplashScreenEnd?.Invoke(m_currentSplashScreenIndex, m_screens.get_Item(m_currentSplashScreenIndex));
				m_screens.get_Item(m_currentSplashScreenIndex).canvasGroup.gameObject.SetActive(value: false);
				m_fadeOutCTR = -114514f;
				m_currentSplashScreenIndex++;
				if (m_currentSplashScreenIndex > m_screens.Count - 1)
				{
					m_finishedSplashScreensCTR = fadeOutBackgroundTime;
				}
				else
				{
					FireSplashScreen(m_currentSplashScreenIndex);
				}
			}
		}
		if (m_finishedSplashScreensCTR > -114513f)
		{
			m_finishedSplashScreensCTR -= Time.deltaTime;
			m_rootCanvasGroup.alpha = Mathf.Clamp01(m_rootCanvasGroup.alpha - Time.deltaTime / fadeOutBackgroundTime);
			if (m_finishedSplashScreensCTR < 0f)
			{
				m_finishedSplashScreensCTR = -114514f;
				FinishedSplashScreens();
			}
		}
	}

	public void SetLoadHandle(InstantiateHandle loadHandle)
	{
		m_loadHandle = loadHandle;
	}

	public void StartSplashScreens()
	{
		if (autoPlay)
		{
			MJLog.LogError("Manual Start Failed: Auto Play is checked, uncheck to start from script");
		}
		else
		{
			InternalStartSplashScreens();
		}
	}

	private void InternalStartSplashScreens()
	{
		if (skipInEditor && Application.isEditor)
		{
			FinishedSplashScreens();
		}
		else if (m_screens.Count > 0)
		{
			m_rootCanvasGroup.alpha = 1f;
			foreach (SplashScreen screen in m_screens)
			{
				CanvasGroup canvasGroup = screen.canvasGroup;
				if ((bool)canvasGroup)
				{
					canvasGroup.alpha = 0f;
					canvasGroup.gameObject.SetActive(value: false);
				}
			}
			FireSplashScreen(0);
		}
		else
		{
			FinishedSplashScreens();
		}
	}

	private void FireSplashScreen(int n)
	{
		m_currentSplashScreenIndex = n;
		m_currentScreenElapsed = 0f;
		SplashScreen splashScreen = m_screens.get_Item(n);
		if (splashScreen != null)
		{
			m_initialDelayCTR = splashScreen.initialDelay;
			splashScreen.canvasGroup.gameObject.SetActive(value: true);
			splashScreen.canvasGroup.alpha = 0f;
		}
		else
		{
			MJLog.LogError("splash screen at index {0} is null", n);
		}
	}

	private void FinishedSplashScreens()
	{
		if (destroyAfterCompletion)
		{
			StartCoroutine(DelayDestroy());
		}
		else
		{
			m_rootCanvasGroup.alpha = 0f;
			autoPlay = false;
			m_currentSplashScreenIndex = 0;
		}
		onAllComplete?.Invoke();
	}

	private IEnumerator DelayDestroy()
	{
		yield return new WaitForSeconds(0.1f);
		m_loadHandle?.Release();
		UnityEngine.Object.Destroy(gameObject);
	}

	public void RegisterAction(int splashIndex, float time, Action action)
	{
		if (!_timedActions.ContainsKey(splashIndex))
		{
			_timedActions.set_Item(splashIndex, new List<TimedAction>());
		}
		_timedActions.get_Item(splashIndex).Add(new TimedAction
		{
			triggerTime = time,
			action = action,
			executed = false
		});
	}

	private void CheckTimedActions()
	{
		if (!_timedActions.TryGetValue(m_currentSplashScreenIndex, out var value))
		{
			return;
		}
		foreach (TimedAction item in value)
		{
			if (!item.executed && m_currentScreenElapsed >= item.triggerTime)
			{
				item.executed = true;
				item.action?.Invoke();
			}
		}
	}

	public void SetViewInfo(float volume, string region)
	{
		for (int i = 0; i < m_screens.Count; i++)
		{
			m_screens.get_Item(i)?.view?.Init(volume, region);
		}
	}
}
