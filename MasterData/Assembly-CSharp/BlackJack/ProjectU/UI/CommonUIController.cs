using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CommonUIController : UIControllerBase
{
	private FadeStyle m_hideFadeStye = FadeStyle.Black;

	private float m_fadeInTime = m_defaultFadeInTime;

	private DebugGUI m_debugGui;

	private static float mfBackCD = 0f;

	private static bool m_isRunningMessageBoxAndQuitApp = false;

	public ScreenFade m_screenFade = new ScreenFade();

	private bool m_hideFadeOutLoadingFadeIn = true;

	private static float m_defaultFadeOutTime = 0.2f;

	private static float m_defaultFadeInTime = 0.1f;

	private List<Rect> m_debugTouchRectList = new List<Rect>();

	private NoticeUIController m_noticeCtrl;

	public TeamLevelUpUIController m_levelUpCtrl;

	private ScreenRecorderUI m_screenRecorder;

	[AutoBind("./Notice", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noticeGameObject;

	[AutoBind("./DebugTouchMask", AutoBindAttribute.InitState.NotInit, false)]
	public GameObjectPool m_debugTouchMaskPool;

	[AutoBind("./Fade", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fadeImage;

	[AutoBind("./UILoading", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_loadingStateCtrl;

	[AutoBind("./Recorder", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_screenRecorderGameObject;

	[AutoBind("./HeroValueUpUI", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_heroValueUpUI;

	[AutoBind("./CommonSkip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCommonSkip;

	[AutoBind("./CommonSkip/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSkip;

	public bool IsOpenDebugGUI { get; private set; }

	private void FadeIn(float _1, Color _1, Action _1 = null)
	{
		m_screenFade.FadeIn(_1, _1, _1);
	}

	private void FadeOut(float _1, Color _1, Action _1 = null)
	{
		m_screenFade.FadeOut(_1, _1, _1);
	}

	public bool IsFading()
	{
		return m_fadeImage.gameObject.activeSelf;
	}

	public void ShowFade(bool _1)
	{
		m_fadeImage.gameObject.SetActiveSafely(_1);
		m_fadeImage.color = Color.black;
	}

	public IEnumerator ShowFadeOutLoadingFadeIn(Action _1, FadeStyle _1, float _1, float _1)
	{
		m_hideFadeOutLoadingFadeIn = false;
		m_hideFadeStye = _1;
		if (_1 < 0f)
		{
			_1 = m_defaultFadeOutTime;
		}
		m_fadeInTime = _1;
		if (m_fadeInTime < 0f)
		{
			m_fadeInTime = m_defaultFadeInTime;
		}
		Color fadeColor = Color.black;
		if (_1 == FadeStyle.White)
		{
			fadeColor = Color.white;
		}
		bool isEnd = false;
		FadeOut(_1, fadeColor, () =>
		{
			isEnd = true;
		});
		yield return new WaitUntil(() => isEnd);
		if (_1 != null)
		{
			_1();
			_1 = null;
		}
		if (!m_hideFadeOutLoadingFadeIn)
		{
			ShowFadeLoading(_1);
			yield return new WaitUntil(() => m_hideFadeOutLoadingFadeIn);
		}
		HideFadeLoading();
		isEnd = false;
		FadeIn(m_fadeInTime, fadeColor, () =>
		{
			isEnd = true;
		});
		yield return new WaitUntil(() => isEnd);
	}

	public void HideFadeOutLoadingFadeIn()
	{
		m_hideFadeOutLoadingFadeIn = true;
	}

	public bool IsFadeOutLoadingFadeInActive()
	{
		if (m_hideFadeOutLoadingFadeIn)
		{
			return IsFading();
		}
		return true;
	}

	public IEnumerator WaitFadingOver(Action _1)
	{
		if (!m_hideFadeOutLoadingFadeIn)
		{
			yield return new WaitUntil(() => m_hideFadeOutLoadingFadeIn);
			yield return null;
		}
		_1?.Invoke();
	}

	private void ShowFadeLoading(FadeStyle _1)
	{
		m_loadingStateCtrl.SetActiveSafely(_1: true);
		m_loadingStateCtrl.SetToUIStateExtra((_1 == FadeStyle.Black) ? "Black" : "White");
	}

	private void HideFadeLoading()
	{
		m_loadingStateCtrl.SetActiveSafely(_1: false);
	}

	public void ShowLevelUp(Action _1)
	{
		if (m_levelUpCtrl != null)
		{
			m_levelUpCtrl.UpdateView(_1);
		}
	}

	private void OnLevelBinder()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_teamLevelUpUIResPath);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			m_levelUpCtrl = GameObjectUtility.AddControllerToGameObject<TeamLevelUpUIController>(gameObject);
			gameObject.SetActiveSafely(_1: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_noticeCtrl = GameObjectUtility.AddControllerToGameObject<NoticeUIController>(m_noticeGameObject);
		m_screenRecorder = GameObjectUtility.AddControllerToGameObject<ScreenRecorderUI>(m_screenRecorderGameObject);
		m_debugTouchMaskPool.Init();
		m_screenRecorder.Init(_1: false);
		if (LocalConfig.Instance.Data.ScreenRecordOn)
		{
			bool flag = Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.WindowsEditor;
			EnableScreenRecordFunction(flag && LocalConfig.Instance.Data.ScreenRecordOn);
		}
		else
		{
			EnableScreenRecordFunction(_1: false);
		}
		OnLevelBinder();
		m_screenFade.Setup(m_fadeImage);
	}

	public void OpenDebugGUI(bool _1)
	{
		if (_1)
		{
			if (m_debugGui == null)
			{
				m_debugGui = m_debugTouchMaskPool.gameObject.AddComponent<DebugGUI>();
			}
			m_debugGui.enabled = true;
			IsOpenDebugGUI = true;
			return;
		}
		if (m_debugGui != null)
		{
			m_debugGui.enabled = false;
		}
		m_debugTouchRectList.Clear();
		m_debugTouchMaskPool.ReleaseAll();
		IsOpenDebugGUI = false;
	}

	public void OnApplicationPause(bool _1)
	{
		if (_1 && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.FlushPlayerContextPersistenceData();
		}
	}

	private void Update()
	{
		if (m_debugGui == null || !m_debugGui.enabled)
		{
			return;
		}
		bool flag = false;
		if (m_debugTouchRectList.Count != DebugGUI.touchRectList.Count)
		{
			flag = true;
		}
		else
		{
			for (int i = 0; i < m_debugTouchRectList.Count; i++)
			{
				if (m_debugTouchRectList.get_Item(i) != DebugGUI.touchRectList.get_Item(i))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		m_debugTouchRectList.Clear();
		m_debugTouchRectList.AddRange(DebugGUI.touchRectList);
		m_debugTouchMaskPool.ReleaseAll();
		foreach (Rect debugTouchRect in m_debugTouchRectList)
		{
			RectTransform rectTransform = m_debugTouchMaskPool.FetchComponent<RectTransform>();
			RectTransform rect = rectTransform.parent as RectTransform;
			Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, Vector2.zero, uiSceneGroup1Camera, out var localPoint);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, new Vector2(debugTouchRect.width, debugTouchRect.height), uiSceneGroup1Camera, out var localPoint2);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, new Vector2(debugTouchRect.x, debugTouchRect.y), uiSceneGroup1Camera, out var localPoint3);
			rectTransform.anchoredPosition = localPoint3;
			rectTransform.sizeDelta = localPoint2 - localPoint;
		}
	}

	public void ShowMarquee(string _1, bool _1 = false)
	{
		if (m_noticeCtrl != null)
		{
			m_noticeCtrl.ShowMarquee(_1, _1);
		}
	}

	public void ShowChatNotice(string _1)
	{
		if (m_noticeCtrl != null)
		{
			m_noticeCtrl.ShowChatNotice(_1);
		}
	}

	public void ClearChatNotice()
	{
		if (m_noticeCtrl != null)
		{
			m_noticeCtrl.ClearChatNotice();
		}
	}

	public static void StaticLateUpdate()
	{
		if (AndroidBackEventListener.m_hasFinishAndroidBackEvent)
		{
			AndroidBackEventListener.m_hasFinishAndroidBackEvent = false;
		}
		else if (Input.GetKeyDown(KeyCode.Escape) && !Singleton<BattleManager>.HasInstance && (!Singleton<GuideManager>.HasInstance || !Singleton<GuideManager>.Instance.isGuiding) && mfBackCD < Time.unscaledTime)
		{
			OnAndroidBackKeyUp();
			mfBackCD = Time.unscaledTime + 1f;
		}
	}

	public static void OnAndroidBackKeyUp()
	{
		Debug.Log("[OnAndroidBackKeyUp]");
		ShowComfirmDialogAndQuitApp();
	}

	private static void ShowComfirmDialogAndQuitApp()
	{
		Debug.Log("[ComfirmAndQuitApp]");
		if (!UIManager.Instance.IsGlobalUIInputEnable() || LockUITask.IsLockUI() || (CommonUITask.Instance != null && CommonUITask.Instance.IsFading()))
		{
			return;
		}
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name);
		if (uITaskBase == null || uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(MessageBoxUITask).Name);
			if (uITaskBase == null || uITaskBase.State != Task.TaskState.Running)
			{
				PDSDK.Instance.StartCoroutine(MessageBoxAndQuitApp());
			}
		}
	}

	private static IEnumerator MessageBoxAndQuitApp()
	{
		Debug.Log("[MessageBoxAndQuitApp] QuitAppFunction Start");
		if (m_isRunningMessageBoxAndQuitApp)
		{
			yield break;
		}
		m_isRunningMessageBoxAndQuitApp = true;
		if (Singleton<SDKProxy>.Instance.IsInit)
		{
			float timeoutTime = Time.unscaledTime + 1f;
			bool isTimeout = false;
			Singleton<SDKProxy>.Instance.Exit();
			yield return new WaitUntil(() =>
			{
				if (Singleton<SDKProxy>.Instance.IsExitSuccess)
				{
					return true;
				}
				if (timeoutTime < Time.unscaledTime)
				{
					isTimeout = true;
					return true;
				}
				return false;
			});
			if (isTimeout)
			{
				m_isRunningMessageBoxAndQuitApp = false;
				yield break;
			}
		}
		Debug.Log("[MessageBoxAndQuitApp] PDSDK quit finish");
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_QConfirmToQuitGame), Application.Quit, null);
		Debug.Log("[MessageBoxAndQuitApp] QuitAppFunction End");
		m_isRunningMessageBoxAndQuitApp = false;
	}

	public void EnableScreenRecordFunction(bool _1)
	{
		m_screenRecorderGameObject.SetActiveSafely(_1);
	}
}
