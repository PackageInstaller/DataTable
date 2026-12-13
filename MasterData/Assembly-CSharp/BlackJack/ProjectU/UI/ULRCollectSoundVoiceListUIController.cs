using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectSoundVoiceListUIController : UIControllerBase
{
	private int m_playVoiceId;

	private float m_playTime;

	private float m_totalTime;

	private bool m_isProcessButtonDragging;

	private GameObjectPool<UIRCollectSoundVoiceItemUIController> m_pool = new GameObjectPool<UIRCollectSoundVoiceItemUIController>();

	[AutoBind("./Root/NameRollViewMask/NameRollView", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_rollScrollView;

	[AutoBind("./Root/Prefabs/MusicNameGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_voiceItemObj;

	[AutoBind("./Root/DiscGroup/CDLibrary/Image1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_discPackImage;

	[AutoBind("./Root/DiscGroup/CDLibrary/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/ControlGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curTimeText;

	[AutoBind("./Root/ControlGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalTimeText;

	[AutoBind("./Root/ControlGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public ULRVoiceSlider m_processSlider;

	[AutoBind("./Root/ControlGroup/PreviousButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_preVoiceButton;

	[AutoBind("./Root/ControlGroup/NextButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextVoidButton;

	[AutoBind("./Root/ControlGroup/ListButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_discListButton;

	[AutoBind("./Root/ControlGroup/PauseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pauseOrResumeButton;

	[AutoBind("./Root/ControlGroup/PauseButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pauseOrResumeStateCtrl;

	[AutoBind("./Root/ControlGroup/Slider/Handle Slide Area/Handle/Lizi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_liziObj;

	public event Action<int> EventOnVoiceItemClick;

	public event Action<float> EventOnSeekTo;

	public event Action EventOnVoicePlayEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<UIRCollectSoundVoiceItemUIController>(m_voiceItemObj);
		m_pool.Setup(m_voiceItemObj, m_rollScrollView.gameObject);
		m_processSlider.EventOnPointDown += OnSliderPointDown;
		m_processSlider.EventOnPointUp += OnSliderPointUp;
	}

	public void UpdatePanel(int _1)
	{
		m_pool.Deactive();
		m_rollScrollView.Clear();
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(_1);
		int num = 0;
		foreach (int cDContent in configDataULRBoxInfo.CDContents)
		{
			bool _2 = false;
			UIRCollectSoundVoiceItemUIController uIRCollectSoundVoiceItemUIController = m_pool.Allocate(out _2);
			if (_2)
			{
				uIRCollectSoundVoiceItemUIController.Init();
				uIRCollectSoundVoiceItemUIController.EventOnVoiceItemClick += OnVoiceItemClick;
			}
			uIRCollectSoundVoiceItemUIController.UpdateItem(cDContent, num);
			m_rollScrollView.m_listRollItems.Add(uIRCollectSoundVoiceItemUIController);
			num++;
		}
		m_rollScrollView.Initlize(0);
		m_discPackImage.sprite = AssetUtility.GetSprite(configDataULRBoxInfo.CDPackResPath);
		m_titleText.SetTextSafely(configDataULRBoxInfo.CDTitle1);
	}

	public void OnVoicePlay(int _1, float _1)
	{
		m_playVoiceId = _1;
		ConfigDataULRBoxCDVoiceInfo configDataULRBoxCDVoiceInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(m_playVoiceId);
		if (configDataULRBoxCDVoiceInfo == null || string.IsNullOrEmpty(configDataULRBoxCDVoiceInfo.VoiceAsset))
		{
			m_playTime = 0f;
			m_totalTime = 0f;
			m_totalTimeText.SetTextSafely("--:--");
			m_curTimeText.SetTextSafely("--:--");
			m_processSlider.value = 0f;
		}
		else
		{
			m_playTime = 0f;
			m_totalTime = UIRCollectSoundUtils.GetVoiceLength(_1);
			TimeSpan timeSpan = new TimeSpan(0, 0, (int)m_totalTime);
			m_totalTimeText.SetTextSafely($"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			UpdateVoiceProcess();
		}
		foreach (RollScrollItem listRollItem in m_rollScrollView.m_listRollItems)
		{
			UIRCollectSoundVoiceItemUIController uIRCollectSoundVoiceItemUIController = listRollItem as UIRCollectSoundVoiceItemUIController;
			if (uIRCollectSoundVoiceItemUIController != null)
			{
				uIRCollectSoundVoiceItemUIController.RefreshItem(_1);
				if (uIRCollectSoundVoiceItemUIController.VoiceId == _1)
				{
					m_rollScrollView.SetTargetItemIndex(listRollItem);
				}
			}
		}
	}

	public void OnVoiceSeekTo(float _1)
	{
		m_playTime = _1;
		UpdateVoiceProcess();
	}

	public void OnTick(bool _1, float _1)
	{
		m_pauseOrResumeStateCtrl.SetToUIStateExtra(_1 ? "Play" : "Pause", false, false);
		m_liziObj.SetActiveSafely(_1);
		m_playTime = _1;
		if (_1)
		{
			UpdateVoiceProcess();
		}
	}

	public void LockProcessBar(bool _1)
	{
		m_processSlider.interactable = !_1;
	}

	private void UpdateVoiceProcess()
	{
		if (!m_isProcessButtonDragging)
		{
			TimeSpan timeSpan = new TimeSpan(0, 0, (int)Mathf.Min(m_playTime, m_totalTime));
			m_curTimeText.SetTextSafely($"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			if (m_totalTime != 0f)
			{
				m_processSlider.value = Mathf.Clamp01(m_playTime / m_totalTime);
			}
			else
			{
				m_processSlider.value = 0f;
			}
		}
		else
		{
			float a = m_totalTime * m_processSlider.value;
			TimeSpan timeSpan2 = new TimeSpan(0, 0, (int)Mathf.Min(a, m_totalTime));
			m_curTimeText.SetTextSafely($"{timeSpan2.Minutes:D2}:{timeSpan2.Seconds:D2}");
		}
	}

	private void OnVoiceItemClick(int _1)
	{
		if (EventOnVoiceItemClick != null)
		{
			EventOnVoiceItemClick(_1);
		}
	}

	private void OnSliderPointDown()
	{
		m_isProcessButtonDragging = true;
	}

	private void OnSliderPointUp()
	{
		m_isProcessButtonDragging = false;
		float obj = m_processSlider.value * m_totalTime;
		if (EventOnSeekTo != null)
		{
			EventOnSeekTo(obj);
		}
	}
}
