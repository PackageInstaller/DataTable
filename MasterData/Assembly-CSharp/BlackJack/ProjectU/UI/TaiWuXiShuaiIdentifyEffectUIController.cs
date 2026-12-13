using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiIdentifyEffectUIController : UIControllerBase
{
	private const int PoemLineCount = 4;

	private static readonly char[] PoemSeparators = new char[13]
	{
		'\r', '\n', '，', '。', '；', ';', '、', ',', '.', '！',
		'!', '？', '?'
	};

	private readonly List<string> m_poemLineCache = new List<string>(4);

	private Tween m_callingDelayTween;

	private Tween m_callingStopTween;

	private TaiWuXiShuaiCricketInfo m_callingCricket;

	private bool m_isCallingSoundPlaying;

	private TaiWuXiShuaiCricketItemUIController m_cricketItemCtrl;

	private GameObject m_catchPointObject;

	private SpineActor m_catchPointSpineActor;

	private const int CaptureEffectGrade = 8;

	private const string CatchAnimationName = "catch";

	private const float ShowCallingDelay = 2.5f;

	private const float ShowSecondCallingDelay = 0.5f;

	private const float CallingSoundDuration = 1f;

	private const int CallingSoundStopTransition = 600;

	private const int ImmediateCallingSoundStopTransition = 0;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootState;

	[AutoBind("./Root/SecondPanel/Fx", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fx;

	[AutoBind("./Root/SecondPanel/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cricketItemRoot;

	[AutoBind("./Root/SecondPanel/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./Root/SecondPanel/InfoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_infoButton;

	[AutoBind("./Root/SecondPanel/Image/Image/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cricketNameText;

	[AutoBind("./Root/SecondPanel/Image/Image/Quality", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityState;

	[AutoBind("./Root/SecondPanel/Image/Text1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_poemText1;

	[AutoBind("./Root/SecondPanel/Image/Text2/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_poemText2;

	[AutoBind("./Root/SecondPanel/Image/Text3/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_poemText3;

	[AutoBind("./Root/SecondPanel/Image/Text4/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_poemText4;

	[AutoBind("./Root/FirstPanel/Middle/Mask/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_spineDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_cricketItemRoot != null)
		{
			m_cricketItemCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiCricketItemUIController>(m_cricketItemRoot);
		}
	}

	public void Show(TaiWuXiShuaiCricketInfo _1, string _1)
	{
		RefreshCatchPointSpine(_1);
		bool flag = _1 != null;
		m_cricketNameText.SetTextSafely(TaiWuXiShuaiUIUtility.GetCricketName(_1));
		RefreshPoemTexts(GetCricketPoemText(_1));
		SetQualityState(flag ? TaiWuXiShuaiUIUtility.GetCricketQualityStateName(_1.Grade) : string.Empty);
		m_fx.SetActiveSafely(flag && _1.Grade >= 8);
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.Refresh(_1);
			m_cricketItemCtrl.SetInteractable(_1: false);
		}
	}

	private void RefreshCatchPointSpine(string _1)
	{
		ClearCatchPointSpine();
		if (string.IsNullOrEmpty(_1) || m_spineDummy == null)
		{
			return;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		m_catchPointObject = GameObjectUtility.CreateObject(asset, m_spineDummy.transform);
		if (!(m_catchPointObject == null))
		{
			m_catchPointObject.SetLayer(m_spineDummy.layer);
			m_catchPointSpineActor = m_catchPointObject.GetComponentInChildren<SpineActor>(includeInactive: true);
			if (!(m_catchPointSpineActor == null))
			{
				m_catchPointSpineActor.Init();
				m_catchPointSpineActor.Play("catch", 0f, false);
			}
		}
	}

	private void ClearCatchPointSpine()
	{
		if (m_catchPointSpineActor != null && m_catchPointSpineActor.isInitialized)
		{
			m_catchPointSpineActor.Clear();
		}
		if (m_catchPointObject != null)
		{
			m_catchPointObject.SetActiveSafely(_1: false);
			UnityEngine.Object.Destroy(m_catchPointObject);
		}
		m_catchPointSpineActor = null;
		m_catchPointObject = null;
	}

	public void PlayCallingSoundAfterShow(TaiWuXiShuaiCricketInfo _1, bool _1)
	{
		StopCallingSound(_1: true);
		if (_1 != null)
		{
			m_callingCricket = _1;
			m_callingDelayTween = DOVirtual.DelayedCall(_1 ? 0.5f : 2.5f, PlayCallingSound, ignoreTimeScale: false);
		}
	}

	public UIProcess CreateUIProcess(bool _1, bool _1 = false)
	{
		if (m_rootState == null)
		{
			return null;
		}
		string text;
		if (_1)
		{
			text = (_1 ? "ShowSecond" : "Show");
		}
		else
		{
			text = "Close";
		}
		if (m_rootState.GetUIStateDescByName(text) == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_rootState, text, false, true));
	}

	private bool SetQualityState(string _1)
	{
		if (string.IsNullOrEmpty(_1) || m_qualityState == null || m_qualityState.GetUIStateDescByName(_1) == null)
		{
			return false;
		}
		m_qualityState.SetToUIStateExtra(_1);
		return true;
	}

	public void StopCallingSound(bool _1 = false)
	{
		if (m_callingDelayTween != null)
		{
			m_callingDelayTween.Kill();
			m_callingDelayTween = null;
		}
		if (m_callingStopTween != null)
		{
			m_callingStopTween.Kill();
			m_callingStopTween = null;
		}
		m_callingCricket = null;
		if (m_isCallingSoundPlaying || _1)
		{
			AudioPlayUtility.Stop3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", gameObject, (!_1) ? 600 : 0);
			m_isCallingSoundPlaying = false;
		}
	}

	public override void Clear()
	{
		StopCallingSound(_1: true);
		ClearCatchPointSpine();
		m_cricketItemCtrl?.Clear();
		base.Clear();
	}

	private void RefreshPoemTexts(string _1)
	{
		SplitPoemLines(_1, m_poemLineCache);
		RefreshPoemText(m_poemText4, GetPoemLine(0));
		RefreshPoemText(m_poemText3, GetPoemLine(1));
		RefreshPoemText(m_poemText2, GetPoemLine(2));
		RefreshPoemText(m_poemText1, GetPoemLine(3));
	}

	private string GetPoemLine(int _1)
	{
		if (_1 < 0 || _1 >= m_poemLineCache.Count)
		{
			return string.Empty;
		}
		return m_poemLineCache.get_Item(_1);
	}

	private static void RefreshPoemText(Text _1, string _1)
	{
		bool flag = !string.IsNullOrWhiteSpace(_1);
		_1.SetTextSafely(flag ? _1 : string.Empty);
		if (!(_1?.transform?.parent == null))
		{
			_1.transform.parent.gameObject.SetActiveSafely(flag);
		}
	}

	private static string GetCricketPoemText(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		return new TaiWuXiShuaiHandbookDisplayItem(TaiWuXiShuaiHandbookKey.FromCricket(_1)).GetPoemText();
	}

	private void PlayCallingSound()
	{
		m_callingDelayTween = null;
		if (m_callingCricket != null)
		{
			TaiWuXiShuaiUIUtility.RefreshUI3DAudioListener();
			AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Pitch", TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingPitch(m_callingCricket), gameObject);
			AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Volume", TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingWwiseVolume(100, m_callingCricket.Grade), gameObject);
			if (!m_isCallingSoundPlaying)
			{
				AudioPlayUtility.Play3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", gameObject);
				m_isCallingSoundPlaying = true;
				m_callingStopTween = DOVirtual.DelayedCall(1f, StopCallingSoundByTimer, ignoreTimeScale: false);
			}
		}
	}

	private void StopCallingSoundByTimer()
	{
		m_callingStopTween = null;
		StopCallingSound();
	}

	private static void SplitPoemLines(string _1, List<string> _1)
	{
		_1.Clear();
		if (!string.IsNullOrEmpty(_1))
		{
			string[] array = _1.Split(PoemSeparators, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				if (_1.Count >= 4)
				{
					break;
				}
				string text = array[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					_1.Add(text);
				}
			}
		}
		while (_1.Count < 4)
		{
			_1.Add(string.Empty);
		}
	}
}
