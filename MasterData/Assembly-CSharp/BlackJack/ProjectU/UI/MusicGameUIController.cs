using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MusicGameUIController : UIControllerBase
{
	private IEnumerator m_doLoopPlayMusicGameMusic;

	private IEnumerator m_doPlayReadyProcess;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelDetail1;

	[AutoBind("./Detail1/Top", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topStateGroup;

	[AutoBind("./Detail1/Top/Easy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topEasyIcon;

	[AutoBind("./Detail1/Top/EasyBestScore/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_topEasyBestEvaluateIcon;

	[AutoBind("./Detail1/Top/EasyBestScore/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topEasyBestScore;

	[AutoBind("./Detail1/Top/EasyBestScore/NonText", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_topEasyBestScoreEmpty;

	[AutoBind("./Detail1/Top/Hard", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topHardIcon;

	[AutoBind("./Detail1/Top/HardBestScore/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_topHardBestEvaluateIcon;

	[AutoBind("./Detail1/Top/HardBestScore/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topHardBestScore;

	[AutoBind("./Detail1/Top/HardBestScore/NonText", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_topHardBestScoreEmpty;

	[AutoBind("./Detail1/Top/None/NonText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTopUnlockTime;

	[AutoBind("./Detail1/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	[AutoBind("./Detail1/AchievementButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_achievementButtonRedPoint;

	[AutoBind("./Detail1/Bottom/EasyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_easyButton;

	[AutoBind("./Detail1/Bottom/HardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hardButton;

	[AutoBind("./Detail1/Fog", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_hardDifficultyFog;

	[AutoBind("./Detail1/EnhanceScrollview", AutoBindAttribute.InitState.NotInit, false)]
	public EnhanceScrollView m_enhanceScrollView;

	[AutoBind("./Detail1/EnhanceScrollview/EnhanceItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabCard;

	[AutoBind("./Detail2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelDetail2;

	[AutoBind("./Detail2/Music/InnerCircle", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_innerCircle;

	[AutoBind("./Detail2/Music/OuterCircle", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_outerCircle;

	[AutoBind("./Detail2/Music/StateGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_evaluateStateGroup;

	[AutoBind("./Detail2/Music/SerialLittle", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_hitClickCountStateGroup;

	[AutoBind("./Detail2/Music/Pathway", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_pathway;

	[AutoBind("./Detail2/Music/Pathway/LeftSpawnPoint", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_leftSpawnPoint;

	[AutoBind("./Detail2/Music/Pathway/RightSpawnPoint", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rightSpawnPoint;

	[AutoBind("./Detail2/Music/Pathway/Green", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabGreen;

	[AutoBind("./Detail2/Music/Pathway/Red", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabRed;

	[AutoBind("./Detail2/Music/Pathway/Blue", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabBlue;

	[AutoBind("./Detail2/Music/Pathway/Burst", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabCombo;

	[AutoBind("./Detail2/Music/Pathway/LeftLong", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabLeftLong;

	[AutoBind("./Detail2/Music/Pathway/RightLong", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabRightLong;

	[AutoBind("./Detail2/Music/SerialBigAni", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_combStateGroup;

	[AutoBind("./Detail2/Music/SerialBigAni/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCombo;

	[AutoBind("./Detail2/Music/SerialState", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_serialStateGroup;

	[AutoBind("./Detail2/Music/SerialState/LizeRed", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_serialStateGroupLizeRed;

	[AutoBind("./Detail2/Music/SerialState/LizeBlue", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_serialStateGroupLizeBlue;

	[AutoBind("./Detail2/Music/SerialState/Lize", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_serialStateGroupLize;

	[AutoBind("./Detail2/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_sliderProgress;

	[AutoBind("./Detail2/Bottom/SSR/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExcellent;

	[AutoBind("./Detail2/Bottom/SR/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPerfect;

	[AutoBind("./Detail2/Bottom/R/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtGood;

	[AutoBind("./Detail2/Bottom/Miss/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMiss;

	[AutoBind("./Detail2/Bottom/Score/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtScore;

	[AutoBind("./Detail2/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyStateGroup;

	[AutoBind("./Detail2/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSongName;

	[AutoBind("./Detail2/ButtonGroup", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_areaButtonGroup;

	[AutoBind("./Detail2/ButtonGroup/ButtonLeft", AutoBindAttribute.InitState.Active, false)]
	public ButtonEx m_btnLeftArea;

	[AutoBind("./Detail2/ButtonGroup/ButtonRight", AutoBindAttribute.InitState.Active, false)]
	public ButtonEx m_btnRightArea;

	[AutoBind("./PanelTitle/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtTitle1;

	[AutoBind("./PanelTitle/TitleText2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtTitle2;

	[AutoBind("./PanelTitle/TitleText3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtTitle3;

	[AutoBind("./PanelTitle/TitleText4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtTitle4;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./RoundGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_readyCountDown;

	[Header("连击特效：显示数目文字的条件")]
	[Range(1f, 50f)]
	public int m_conditionForShowComboText = 3;

	[Header("连打音符：最大Scale值")]
	[Range(1f, 5f)]
	public float m_hitMaxScale = 2f;

	[Header("连打音符：达到最大Scale值所需打击次数")]
	[Range(1f, 50f)]
	public int m_hitMaxScaleReachCount = 10;

	[Header("连打音符：Scale动画时长")]
	[Range(0.01f, 1f)]
	public float m_hitScaleAnimDuration = 0.2f;

	[Header("反应时间")]
	[Range(0f, 0.3f)]
	public float m_reaction = 0.215f;

	[Header("是否启用自定义速度")]
	public bool m_enableEditorSpeed;

	[Header("自定义速度数值")]
	[Range(0f, 1000f)]
	public float m_editorSpeed = 100f;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public GameObjectPool<SpringMusicCardController> CardPool { get; private set; }

	public Dictionary<MusicalNoteType, GameObjectPool<MusicalNoteView>> MusicalNotePools { get; private set; }

	public CommonUIStateControllerPool EvaluateTipsPool { get; private set; }

	public CommonUIStateControllerPool HitClickCountTipsPool { get; private set; }

	public List<CommonUIStateControllerPoolObj> SerialStatePool { get; private set; }

	public UIProcess CreateSwitchPanelProcess(eMusicGamePanelType _1, eMusicGamePanelType _1)
	{
		string text = ((_1 == eMusicGamePanelType.SelectionPanel) ? "ShowDetail1" : "ShowDetail2");
		if (_1 == eMusicGamePanelType.GamePanel && _1 == eMusicGamePanelType.SelectionPanel)
		{
			text = "HideDetail";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, text, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetTitleText(string _1)
	{
		GameObject[] array = new GameObject[4] { m_txtTitle1, m_txtTitle2, m_txtTitle3, m_txtTitle4 };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject obj = array[i];
			UITextLocalizationHelper component = obj.GetComponent<UITextLocalizationHelper>();
			if (component != null)
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
			Text component2 = obj.GetComponent<Text>();
			if (component2 != null)
			{
				if (_1 != null && _1.Length > i)
				{
					component2.text = _1.get_Chars(i).ToString();
				}
				else
				{
					component2.text = string.Empty;
				}
			}
		}
	}

	public void PlayReadyProcess(Action _1)
	{
		StopReadyProcess();
		if (m_doPlayReadyProcess == null)
		{
			m_doPlayReadyProcess = DoPlayReadyProcess(_1);
			StartCoroutine(m_doPlayReadyProcess);
		}
	}

	private IEnumerator DoPlayReadyProcess(Action _1)
	{
		yield return new WaitForSeconds(0.5f);
		bool isEnd = false;
		m_readyCountDown.gameObject.SetActiveSafely(_1: true);
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_readyCountDown, "Round", false, true)).Start(delegate
		{
			isEnd = true;
		});
		yield return new WaitUntil(() => isEnd);
		m_readyCountDown.gameObject.SetActiveSafely(_1: false);
		yield return null;
		_1?.Invoke();
	}

	public void StopReadyProcess()
	{
		if (m_doPlayReadyProcess != null)
		{
			StopCoroutine(m_doPlayReadyProcess);
			m_doPlayReadyProcess = null;
		}
		m_readyCountDown.gameObject.SetActiveSafely(_1: false);
	}

	public void SwitchDifficultyButtonStyle(MusicalDifficultyType _1)
	{
		bool flag = _1 == MusicalDifficultyType.MusicalDifficultyType_Easy;
		m_easyButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Normal" : "Grey");
		m_hardButton.GetComponent<CommonUIStateController>().SetToUIStateExtra((!flag) ? "Normal" : "Grey");
	}

	public void SwitchTopStyle(bool _1)
	{
		m_topStateGroup.SetToUIStateExtra(_1 ? "Normal" : "None");
	}

	public void SetEasyBestScore(int _1, MusicalEvaluateType _1)
	{
		m_topEasyBestScore.text = _1.ToString();
		m_topEasyBestScore.gameObject.SetActiveSafely(_1 > 0);
		m_topEasyBestScoreEmpty.gameObject.SetActiveSafely(_1 <= 0);
		m_topEasyBestEvaluateIcon.gameObject.SetActiveSafely(_1 > 0);
		if (_1 > 0)
		{
			MusicGameUIUtils.SetSongEvaluateIcon(m_topEasyBestEvaluateIcon, _1);
		}
	}

	public void SetHardBestScore(int _1, MusicalEvaluateType _1)
	{
		m_topHardBestScore.text = _1.ToString();
		m_topHardBestScore.gameObject.SetActiveSafely(_1 > 0);
		m_topHardBestScoreEmpty.gameObject.SetActiveSafely(_1 <= 0);
		m_topHardBestEvaluateIcon.gameObject.SetActiveSafely(_1 > 0);
		if (_1 > 0)
		{
			MusicGameUIUtils.SetSongEvaluateIcon(m_topHardBestEvaluateIcon, _1);
		}
	}

	public void SetScoreText(int _1, int _1)
	{
		SetScoreText(_1);
	}

	public void SetScoreText(int _1)
	{
		m_txtScore.text = _1.ToString();
	}

	public void SetEvaluateText(MusicalEvaluateType _1, MusicalNoteType _1, int _1, int _1)
	{
		SetEvaluateText(_1, _1);
	}

	public void SetEvaluateText(MusicalEvaluateType _1, int _1)
	{
		switch (_1)
		{
		case MusicalEvaluateType.MusicalEvaluateType_Excellent:
			m_txtExcellent.text = _1.ToString();
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Perfect:
			m_txtPerfect.text = _1.ToString();
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Good:
			m_txtGood.text = _1.ToString();
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Miss:
			m_txtMiss.text = _1.ToString();
			break;
		}
	}

	public void TryShowComboTips(int _1, int _1)
	{
		int conditionForShowComboText = m_conditionForShowComboText;
		if (_1 >= conditionForShowComboText)
		{
			m_txtCombo.text = _1.ToString();
			m_combStateGroup.gameObject.SetActiveSafely(_1: true);
			m_combStateGroup.SetToUIStateExtra((_1 > conditionForShowComboText) ? "Contain" : "Serial");
		}
		else if (_1 >= conditionForShowComboText && _1 == 0)
		{
			UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_combStateGroup, "Disappear", false, true)).Start(delegate
			{
				HideComboTips();
			});
		}
	}

	public void HideComboTips()
	{
		m_combStateGroup.gameObject.SetActiveSafely(_1: false);
		m_txtCombo.text = string.Empty;
	}

	public void ShowHitClickCountTips(int _1)
	{
		if (_1 > 0)
		{
			CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = HitClickCountTipsPool.Pop();
			commonUIStateControllerPoolObj.StateCtrl.gameObject.SetActiveSafely(_1: true);
			commonUIStateControllerPoolObj.StateCtrl.transform.Find("Text2").GetComponent<Text>().text = $"{_1}！";
			commonUIStateControllerPoolObj.PlayState("Ani");
		}
	}

	public void HideHitClickCountTips(CommonUIStateController _1)
	{
		_1.gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("Text2").GetComponent<Text>().text = "0";
	}

	public void ShowEvaluateTips(MusicalEvaluateType _1)
	{
		CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = EvaluateTipsPool.Pop();
		CommonUIStateController stateCtrl = commonUIStateControllerPoolObj.StateCtrl;
		stateCtrl.transform.SetAsLastSibling();
		stateCtrl.gameObject.SetActiveSafely(_1: true);
		List<ParticleSystem> list = new List<ParticleSystem>();
		Transform transform = null;
		string text = string.Empty;
		switch (_1)
		{
		case MusicalEvaluateType.MusicalEvaluateType_Excellent:
			text = "SSR";
			transform = stateCtrl.transform.Find("Fx/SSR");
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Perfect:
			text = "SR";
			transform = stateCtrl.transform.Find("Fx/SR");
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Good:
			text = "R";
			transform = stateCtrl.transform.Find("Fx/R");
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Miss:
			text = "Miss";
			transform = stateCtrl.transform.Find("Fx/MissFx");
			break;
		}
		transform.GetComponentsInChildren(includeInactive: true, list);
		transform.gameObject.SetActiveSafely(_1: true);
		foreach (ParticleSystem item in list)
		{
			item.SetParticlePlayOnAwake(_1: true);
		}
		commonUIStateControllerPoolObj.PlayState(text);
	}

	public void HideEvaluateTips(CommonUIStateController _1)
	{
		_1.gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("SSR").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("SR").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("R").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("Miss").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("Fx/R").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("Fx/SR").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("Fx/SSR").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("Fx/MissFx").gameObject.SetActiveSafely(_1: false);
		List<ParticleSystem> list = new List<ParticleSystem>();
		_1.transform.GetComponentsInChildren(includeInactive: true, list);
		foreach (ParticleSystem item in list)
		{
			item.SetParticlePlayOnAwake(_1: false);
		}
	}

	public void InitHitMusicalNoteView(RectTransform _1)
	{
		if ((bool)_1)
		{
			Transform transform = _1.Find("ImgBurst");
			transform.GetComponent<CanvasGroup>().alpha = 1f;
			transform.gameObject.SetActiveSafely(_1: true);
			Transform transform2 = _1.Find("Lize");
			ParticleSystem[] componentsInChildren = transform2.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetParticlePlayOnAwake(_1: false);
			}
			transform2.gameObject.SetActive(value: false);
			SetHitMusicalNoteScale(_1, 1f);
		}
	}

	public void SetHitMusicalNoteScale(RectTransform _1, float _1)
	{
		if ((bool)_1)
		{
			Transform transform = _1.Find("ImgBurst");
			if ((bool)transform)
			{
				transform.localScale = Vector3.one * Mathf.Min(_1, m_hitMaxScale);
			}
		}
	}

	public void IncreaseHitMusicalNoteScale(RectTransform _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		int hitMaxScaleReachCount = m_hitMaxScaleReachCount;
		if (_1 <= hitMaxScaleReachCount && (bool)_1)
		{
			Transform transform = _1.Find("ImgBurst");
			if ((bool)transform)
			{
				TweenScale orAddComponent = transform.gameObject.GetOrAddComponent<TweenScale>();
				float num = 1f;
				float num2 = 1f * (m_hitMaxScale - num) / (float)hitMaxScaleReachCount;
				float num3 = num2 * (float)_1 + num;
				orAddComponent.enabled = true;
				orAddComponent.fromOffset = false;
				orAddComponent.toOffset = false;
				orAddComponent.from = new Vector3(num3 - num2, num3 - num2, 1f);
				orAddComponent.to = new Vector3(num3, num3, 1f);
				orAddComponent.duration = m_hitScaleAnimDuration;
				orAddComponent.Init();
				orAddComponent.ResetToBeginning();
				orAddComponent.Play();
			}
		}
	}

	public void PlayHitMusicalNoteBurstAnim(RectTransform _1)
	{
		if (!_1)
		{
			return;
		}
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if (!component)
		{
			_1.gameObject.SetActive(value: false);
			return;
		}
		string text = "BurstAni";
		Transform transform = _1.Find("Lize");
		ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetParticlePlayOnAwake(_1: true);
		}
		transform.gameObject.SetActive(value: true);
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(component, text, false, true)).Start(delegate
		{
			StartCoroutine(WaitForBurstToHide(_1, 1f));
		});
	}

	private IEnumerator WaitForBurstToHide(RectTransform _1, float _1)
	{
		yield return new WaitForSeconds(_1);
		_1.gameObject.SetActive(value: false);
	}

	private void ResetSerialEffect(CommonUIStateController _1)
	{
		_1.gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("LizeRed").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("LizeBlue").gameObject.SetActiveSafely(_1: false);
		_1.transform.Find("Lize").gameObject.SetActiveSafely(_1: false);
	}

	public void ResetAllSerialEffects()
	{
		SerialStatePool.ForEach((CommonUIStateControllerPoolObj commonUIStateControllerPoolObj) =>
		{
			commonUIStateControllerPoolObj.Reset();
		});
	}

	private CommonUIStateControllerPoolObj GetFreeSerialEffect()
	{
		CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = SerialStatePool.Find((CommonUIStateControllerPoolObj commonUIStateControllerPoolObj2) => commonUIStateControllerPoolObj2.IsFree);
		if (commonUIStateControllerPoolObj == null)
		{
			CommonUIStateController commonUIStateController = UnityEngine.Object.Instantiate(m_serialStateGroup, m_serialStateGroup.transform.parent);
			commonUIStateController.name = $"{m_serialStateGroup.name}(pool)";
			commonUIStateControllerPoolObj = new CommonUIStateControllerPoolObj(commonUIStateController, ResetSerialEffect);
			SerialStatePool.Add(commonUIStateControllerPoolObj);
		}
		return commonUIStateControllerPoolObj;
	}

	public CommonUIStateControllerPoolObj ShowSerialEffect(MusicalNoteType _1)
	{
		switch (_1)
		{
		case MusicalNoteType.MusicalNoteType_LeftLong:
		{
			CommonUIStateControllerPoolObj freeSerialEffect3 = GetFreeSerialEffect();
			freeSerialEffect3.StateCtrl.gameObject.SetActive(value: true);
			freeSerialEffect3.StateCtrl.transform.Find("LizeRed").gameObject.SetActiveSafely(_1: false);
			freeSerialEffect3.StateCtrl.transform.Find("LizeBlue").gameObject.SetActiveSafely(_1: true);
			freeSerialEffect3.StateCtrl.transform.Find("Lize").gameObject.SetActiveSafely(_1: false);
			freeSerialEffect3.PlayStateRaw("Blue");
			return freeSerialEffect3;
		}
		case MusicalNoteType.MusicalNoteType_RightLong:
		{
			CommonUIStateControllerPoolObj freeSerialEffect2 = GetFreeSerialEffect();
			freeSerialEffect2.StateCtrl.gameObject.SetActive(value: true);
			freeSerialEffect2.StateCtrl.transform.Find("LizeRed").gameObject.SetActiveSafely(_1: true);
			freeSerialEffect2.StateCtrl.transform.Find("LizeBlue").gameObject.SetActiveSafely(_1: false);
			freeSerialEffect2.StateCtrl.transform.Find("Lize").gameObject.SetActiveSafely(_1: false);
			freeSerialEffect2.PlayStateRaw("Red");
			return freeSerialEffect2;
		}
		case MusicalNoteType.MusicalNoteType_ComboLeft:
		case MusicalNoteType.MusicalNoteType_ComboRight:
		{
			CommonUIStateControllerPoolObj freeSerialEffect = GetFreeSerialEffect();
			freeSerialEffect.StateCtrl.gameObject.SetActive(value: true);
			freeSerialEffect.StateCtrl.transform.Find("LizeRed").gameObject.SetActiveSafely(_1: false);
			freeSerialEffect.StateCtrl.transform.Find("LizeBlue").gameObject.SetActiveSafely(_1: false);
			freeSerialEffect.StateCtrl.transform.Find("Lize").gameObject.SetActiveSafely(_1: true);
			freeSerialEffect.PlayStateRaw("Black");
			StartCoroutine(AutoReleaseSerialEffect(freeSerialEffect));
			return freeSerialEffect;
		}
		default:
			throw new Exception();
		}
	}

	private IEnumerator AutoReleaseSerialEffect(CommonUIStateControllerPoolObj _1)
	{
		yield return new WaitForSeconds(0.45f);
		_1.Reset();
	}

	public void FitSpawnPoint()
	{
		m_leftSpawnPoint.anchorMin = Vector2.one * 0.5f;
		m_leftSpawnPoint.anchorMax = Vector2.one * 0.5f;
		m_leftSpawnPoint.pivot = new Vector2(1f, 0.5f);
		m_rightSpawnPoint.anchorMin = Vector2.one * 0.5f;
		m_rightSpawnPoint.anchorMax = Vector2.one * 0.5f;
		m_rightSpawnPoint.pivot = new Vector2(0f, 0.5f);
		float width = m_pathway.rect.width;
		m_leftSpawnPoint.anchoredPosition = new Vector2((0f - width) * 0.5f, m_leftSpawnPoint.anchoredPosition.y);
		m_rightSpawnPoint.anchoredPosition = new Vector2(0f - m_leftSpawnPoint.anchoredPosition.x, m_leftSpawnPoint.anchoredPosition.y);
	}

	public void LoopPlayMusicGameMusic(ConfigDataMusicalSongInfo _1)
	{
		StopLoopPlayMusicGameMusic();
		m_doLoopPlayMusicGameMusic = DoLoopPlayMusicGameMusic(_1);
		StartCoroutine(m_doLoopPlayMusicGameMusic);
	}

	private IEnumerator DoLoopPlayMusicGameMusic(ConfigDataMusicalSongInfo _1)
	{
		string musicRes = _1.MusicRes;
		float duration = _1.GetSongDuration();
		if (string.IsNullOrEmpty(musicRes) || duration <= 0f)
		{
			AudioPlayUtility.StopMusicGameMusic();
			BaseMusicGameUITask.Log($"无法播放曲目：{musicRes}，时长：{duration}s", _1: true);
			yield break;
		}
		float wait = duration + 0.5f;
		while (true)
		{
			uint num = AudioPlayUtility.PlayMusicGameMusic(musicRes, null);
			BaseMusicGameUITask.Log($"播放曲目：{musicRes}，时长：{duration}s，playId：{num}", num == 0);
			yield return new WaitForSeconds(wait);
		}
	}

	public void StopLoopPlayMusicGameMusic()
	{
		if (m_doLoopPlayMusicGameMusic != null)
		{
			StopCoroutine(m_doLoopPlayMusicGameMusic);
			m_doLoopPlayMusicGameMusic = null;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_sliderProgress != null)
		{
			m_sliderProgress.interactable = false;
			m_sliderProgress.transition = Selectable.Transition.None;
			m_sliderProgress.minValue = 0f;
			m_sliderProgress.maxValue = 1f;
			m_sliderProgress.wholeNumbers = false;
		}
		if (m_topEasyIcon != null)
		{
			Button component = m_topEasyIcon.GetComponent<Button>();
			component.interactable = false;
			component.transition = Selectable.Transition.None;
		}
		if (m_topHardIcon != null)
		{
			Button component2 = m_topHardIcon.GetComponent<Button>();
			component2.interactable = false;
			component2.transition = Selectable.Transition.None;
		}
		if (m_txtTopUnlockTime != null)
		{
			m_txtTopUnlockTime.text = string.Empty;
		}
		if (m_txtCombo != null)
		{
			m_txtCombo.text = string.Empty;
		}
		if (m_btnLeftArea != null)
		{
			m_btnLeftArea.interactable = true;
			if (!string.IsNullOrEmpty(m_btnLeftArea.PressedAudioName))
			{
				m_btnLeftArea.PressedAudioName = string.Empty;
				m_btnLeftArea.ProhibitAudio = true;
				Debug.Log("<color=#5F27CD>m_btnLeftArea's PressedAudioName is cleared, because BaseMusicGameUITask plays the audio and supports keyboard and touch screen.</color>");
			}
		}
		if (m_btnRightArea != null)
		{
			m_btnRightArea.interactable = true;
			if (!string.IsNullOrEmpty(m_btnRightArea.PressedAudioName))
			{
				m_btnRightArea.PressedAudioName = string.Empty;
				m_btnRightArea.ProhibitAudio = true;
				Debug.Log("<color=#5F27CD>m_btnRightArea's PressedAudioName is cleared, because BaseMusicGameUITask plays the audio and supports keyboard and touch screen.</color>");
			}
		}
		if (m_prefabCombo != null)
		{
			InitHitMusicalNoteView(m_prefabCombo.transform as RectTransform);
		}
		FitSpawnPoint();
		CardPool = new GameObjectPool<SpringMusicCardController>();
		CardPool.Setup(m_prefabCard, m_enhanceScrollView.gameObject);
		m_prefabCard.SetActiveSafely(_1: false);
		MusicalNotePools = new Dictionary<MusicalNoteType, GameObjectPool<MusicalNoteView>>(7);
		MusicalNotePools.set_Item(MusicalNoteType.MusicalNoteType_Left, new GameObjectPool<MusicalNoteView>());
		MusicalNotePools.get_Item(MusicalNoteType.MusicalNoteType_Left).Setup(m_prefabBlue, m_pathway.gameObject);
		MusicalNotePools.set_Item(MusicalNoteType.MusicalNoteType_Right, new GameObjectPool<MusicalNoteView>());
		MusicalNotePools.get_Item(MusicalNoteType.MusicalNoteType_Right).Setup(m_prefabRed, m_pathway.gameObject);
		MusicalNotePools.set_Item(MusicalNoteType.MusicalNoteType_Pair, new GameObjectPool<MusicalNoteView>());
		MusicalNotePools.get_Item(MusicalNoteType.MusicalNoteType_Pair).Setup(m_prefabGreen, m_pathway.gameObject);
		MusicalNotePools.set_Item(MusicalNoteType.MusicalNoteType_ComboLeft, new GameObjectPool<MusicalNoteView>());
		MusicalNotePools.get_Item(MusicalNoteType.MusicalNoteType_ComboLeft).Setup(m_prefabCombo, m_pathway.gameObject);
		MusicalNotePools.set_Item(MusicalNoteType.MusicalNoteType_ComboRight, new GameObjectPool<MusicalNoteView>());
		MusicalNotePools.get_Item(MusicalNoteType.MusicalNoteType_ComboRight).Setup(m_prefabCombo, m_pathway.gameObject);
		MusicalNotePools.set_Item(MusicalNoteType.MusicalNoteType_LeftLong, new GameObjectPool<MusicalNoteView>());
		MusicalNotePools.get_Item(MusicalNoteType.MusicalNoteType_LeftLong).Setup(m_prefabLeftLong, m_pathway.gameObject);
		MusicalNotePools.set_Item(MusicalNoteType.MusicalNoteType_RightLong, new GameObjectPool<MusicalNoteView>());
		MusicalNotePools.get_Item(MusicalNoteType.MusicalNoteType_RightLong).Setup(m_prefabRightLong, m_pathway.gameObject);
		EvaluateTipsPool = new CommonUIStateControllerPool(m_evaluateStateGroup, m_evaluateStateGroup.transform.parent, HideEvaluateTips);
		HitClickCountTipsPool = new CommonUIStateControllerPool(m_hitClickCountStateGroup, m_hitClickCountStateGroup.transform.parent, HideHitClickCountTips, 16);
		CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = new CommonUIStateControllerPoolObj(m_serialStateGroup, ResetSerialEffect);
		commonUIStateControllerPoolObj.Reset();
		SerialStatePool = new List<CommonUIStateControllerPoolObj>(16) { commonUIStateControllerPoolObj };
	}
}
