using AK.Wwise;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class ModuleMusicGameLagSetting : UIModule
{
	private const string TXT_TITLE = "txtTitle";

	private const string BTN_CLOSE = "btnClose";

	private const string BTN_CANCEL = "btnCancel";

	private const string BTN_CONFIRM = "btnConfirm";

	private const string TXT_CANCEL = "txtCancel";

	private const string TXT_CONFIRM = "txtConfirm";

	private const string TXT_HINT = "txtHint";

	private const string BTN_SFX_ON_OFF = "btnSFXOnOff";

	private const string SFX_STATE_ON = "sfxStateOn";

	private const string SFX_STATE_OFF = "sfxStateOff";

	private const string TXT_OFF_IS_OFF = "txtOffIsOff";

	private const string TXT_OFF_IS_ON = "txtOffIsOn";

	private const string TXT_ON_IS_OFF = "txtOnIsOff";

	private const string TXT_ON_IS_ON = "txtOnIsOn";

	private const string BTN_LAG_LEFT = "btnLagLeft";

	private const string BTN_LAG_RIGHT = "btnLagRight";

	private const string TXT_CURRENT_LAG = "txtCurrentLag";

	private const string TXT_LABEL_PLAY_SFX = "txtLabelPlaySFX";

	private const string TXT_LABEL_PLAY_SFX_OFF_OFF = "txtLabelPlaySFXOffOff";

	private const string TXT_LABEL_PLAY_SFX_OFF_ON = "txtLabelPlaySFXOffOn";

	private const string TXT_LABEL_PLAY_SFX_ON_OFF = "txtLabelPlaySFXOnOff";

	private const string TXT_LABEL_PLAY_SFX_ON_ON = "txtLabelPlaySFXOnOn";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LButtonBinderWrap<UnityAction> m_btnCancel;

	private LButtonBinderWrap<UnityAction> m_btnConfirm;

	private LTextMeshProUGUIBinderWrap<string> m_txtCancel;

	private LTextMeshProUGUIBinderWrap<string> m_txtConfirm;

	private LTextMeshProUGUIBinderWrap<string> m_txtHint;

	private LButtonBinderWrap<UnityAction> m_btnSFXOnOff;

	private GameObjectBinderWrapBool m_sfxStateOn;

	private GameObjectBinderWrapBool m_sfxStateOff;

	private GameObjectBinderWrapBool m_txtOffIsOff;

	private GameObjectBinderWrapBool m_txtOffIsOn;

	private GameObjectBinderWrapBool m_txtOnIsOff;

	private GameObjectBinderWrapBool m_txtOnIsOn;

	private LButtonBinderWrap<UnityAction> m_btnLagLeft;

	private LButtonBinderWrap<UnityAction> m_btnLagRight;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurrentLag;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPlaySFX;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPlaySFXOffOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPlaySFXOffOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPlaySFXOnOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPlaySFXOnOn;

	private const string LAG_LINE = "lagLine";

	private const string IMGLAG_CIRCLE = "imglagCircle";

	private const string LAG_CIRCLE = "lagCircle";

	private const string LAG_LINE_START = "lagLineStart";

	private const string LAG_LINE_END = "lagLineEnd";

	private const string LAG_CIRCLE_ANIM = "lagCircleAnim";

	private RectTransform m_lagLine;

	private LImage m_imglagCircle;

	private RectTransform m_lagCircle;

	private RectTransform m_lagLineStart;

	private RectTransform m_lagLineEnd;

	private Animation m_lagCircleAnim;

	private const float LAG_CIRCLE_LIGHTUP_PRE = 0.066f;

	private const string LAG_CIRCLE_LIGHTUP_ANIM = "anim_musicgame_setting_active";

	private int m_OriginalLagLevel;

	private int m_CurrentLagLevel;

	private float m_LagAdjustPerLevel;

	private int m_MaxLagLevel;

	private AudioSourceWrap m_Audio;

	private bool m_IsAudioPlayed;

	private string m_AudioName;

	private float m_MaxLagAdjust;

	private float m_DurationPerPlay;

	private bool m_IsUpdating;

	private float m_Timer;

	private bool m_IsSFXOn = true;

	private float m_CircleLightUpTime;

	private float m_RealLagTime;

	private UnityAction m_CancelCallback;

	private UnityAction m_ConfirmCallback;

	private bool m_IsLightUped;

	private const string MUSIC_GAME_LAG_SETTING_PLAY_SFX = "music_game_lag_setting_play_sfx";

	private const string MUSIC_GAME_LAG_SETTING_OFF = "music_game_lag_setting_off";

	private const string MUSIC_GAME_LAG_SETTING_ON = "music_game_lag_setting_on";

	private const string MUSIC_GAME_LAG_SETTING_TITLE = "music_game_lag_setting_title";

	private const string MUSIC_GAME_LAG_SETTING_CONFIRM = "music_game_lag_setting_confirm";

	private const string MUSIC_GAME_LAG_SETTING_CANCEL = "music_game_lag_setting_cancel";

	public bool IsOpen => gameObject.activeSelf;

	public override void BindComponent()
	{
		base.BindComponent();
		m_lagLine = bind.GetComponent<RectTransform>("lagLine");
		m_imglagCircle = bind.GetComponent<LImage>("imglagCircle");
		m_lagCircle = bind.GetComponent<RectTransform>("lagCircle");
		m_lagLineStart = bind.GetComponent<RectTransform>("lagLineStart");
		m_lagLineEnd = bind.GetComponent<RectTransform>("lagLineEnd");
		m_lagCircleAnim = bind.GetComponent<Animation>("lagCircleAnim");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btnClose", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btnCancel", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btnConfirm", bind);
		m_txtCancel = new LTextMeshProUGUIBinderWrap<string>("txtCancel", bind);
		m_txtConfirm = new LTextMeshProUGUIBinderWrap<string>("txtConfirm", bind);
		m_txtHint = new LTextMeshProUGUIBinderWrap<string>("txtHint", bind);
		m_btnSFXOnOff = new LButtonBinderWrap<UnityAction>("btnSFXOnOff", bind);
		m_sfxStateOn = new GameObjectBinderWrapBool("sfxStateOn", bind);
		m_sfxStateOff = new GameObjectBinderWrapBool("sfxStateOff", bind);
		m_txtOffIsOff = new GameObjectBinderWrapBool("txtOffIsOff", bind);
		m_txtOffIsOn = new GameObjectBinderWrapBool("txtOffIsOn", bind);
		m_txtOnIsOff = new GameObjectBinderWrapBool("txtOnIsOff", bind);
		m_txtOnIsOn = new GameObjectBinderWrapBool("txtOnIsOn", bind);
		m_btnLagLeft = new LButtonBinderWrap<UnityAction>("btnLagLeft", bind);
		m_btnLagRight = new LButtonBinderWrap<UnityAction>("btnLagRight", bind);
		m_txtCurrentLag = new LTextMeshProUGUIBinderWrap<string>("txtCurrentLag", bind);
		m_txtLabelPlaySFX = new LTextMeshProUGUIBinderWrap<string>("txtLabelPlaySFX", bind);
		m_txtLabelPlaySFXOffOff = new LTextMeshProUGUIBinderWrap<string>("txtLabelPlaySFXOffOff", bind);
		m_txtLabelPlaySFXOffOn = new LTextMeshProUGUIBinderWrap<string>("txtLabelPlaySFXOffOn", bind);
		m_txtLabelPlaySFXOnOff = new LTextMeshProUGUIBinderWrap<string>("txtLabelPlaySFXOnOff", bind);
		m_txtLabelPlaySFXOnOn = new LTextMeshProUGUIBinderWrap<string>("txtLabelPlaySFXOnOn", bind);
	}

	public override void Created()
	{
		InitWordsText();
		Init();
	}

	private void Init()
	{
		m_AudioName = AzurWorld.MusicGameMgr.LagAdjustmentSfxName;
		m_LagAdjustPerLevel = AzurWorld.MusicGameMgr.LagAdjustmentPerLevel;
		m_MaxLagLevel = AzurWorld.MusicGameMgr.LagAdjustmentLevelCount;
		m_MaxLagAdjust = (float)m_MaxLagLevel * m_LagAdjustPerLevel;
		m_DurationPerPlay = m_MaxLagAdjust * 2f + 1f;
		m_btnClose.Add = Cancel;
		m_btnCancel.Add = Cancel;
		m_btnConfirm.Add = Confirm;
		m_btnLagLeft.Add = SubLagLevel;
		m_btnLagRight.Add = AddLagLevel;
		m_btnSFXOnOff.Add = SwitchLagAdjustSFX;
		string lagAdjustmentHintTextKey = AzurWorld.MusicGameMgr.LagAdjustmentHintTextKey;
		if (!string.IsNullOrEmpty(lagAdjustmentHintTextKey))
		{
			m_txtHint.Value = TDWordsTable.GetValue(lagAdjustmentHintTextKey);
		}
	}

	public void SetCallbacks(UnityAction cancel, UnityAction confirm)
	{
		m_CancelCallback = cancel;
		m_ConfirmCallback = confirm;
	}

	public void Open()
	{
		gameObject.SetActive(value: true);
		m_OriginalLagLevel = AzurWorld.MusicGameMgr.GetLagAdjustmentLevel();
		m_CurrentLagLevel = m_OriginalLagLevel;
		SetCircleData();
		m_IsUpdating = true;
		RefreshLagAdjustSFXSwitchView();
	}

	public void Close()
	{
		m_IsUpdating = false;
		gameObject.SetActive(value: false);
	}

	private void Cancel()
	{
		m_CancelCallback?.Invoke();
	}

	private void Confirm()
	{
		AzurWorld.MusicGameMgr.SetLagAdjustment(m_CurrentLagLevel);
		m_ConfirmCallback?.Invoke();
	}

	public void Update(float dt)
	{
		if (!m_IsUpdating)
		{
			return;
		}
		UpdateLinePos(dt);
		UpdateKeyboardInput();
		if (m_Timer > m_DurationPerPlay)
		{
			m_Timer = 0f - m_MaxLagAdjust;
			m_IsLightUped = false;
			m_IsAudioPlayed = false;
		}
		if (!m_IsAudioPlayed && m_Timer >= 0f)
		{
			if (m_IsSFXOn)
			{
				m_Audio = AudioManager.Play(m_AudioName);
			}
			m_IsAudioPlayed = true;
		}
		if (!m_IsLightUped && m_Timer >= m_CircleLightUpTime)
		{
			LightUpCircle();
		}
		m_Timer += dt;
	}

	private void SetCircleData()
	{
		m_CircleLightUpTime = (float)m_CurrentLagLevel * m_LagAdjustPerLevel - 0.066f;
		m_RealLagTime = (float)m_CurrentLagLevel * m_LagAdjustPerLevel;
		float num = (float)m_CurrentLagLevel / (float)m_MaxLagLevel;
		num = (num + 1f) * 0.5f;
		num = Mathf.Clamp01(num);
		m_lagCircle.localPosition = Vector3.Lerp(m_lagLineStart.localPosition, m_lagLineEnd.localPosition, num);
		m_txtCurrentLag.Value = ZString.Format("{0:F0}", m_RealLagTime * 1000f);
	}

	private void UpdateLinePos(float dt)
	{
		float num = m_Timer / m_MaxLagAdjust;
		num = (num + 1f) * 0.5f;
		num = Mathf.Clamp01(num);
		m_lagLine.localPosition = Vector3.Lerp(m_lagLineStart.localPosition, m_lagLineEnd.localPosition, num);
	}

	private void AddLagLevel()
	{
		m_CurrentLagLevel = Mathf.Min(m_CurrentLagLevel + 1, m_MaxLagLevel);
		SetCircleData();
	}

	private void SubLagLevel()
	{
		m_CurrentLagLevel = Mathf.Max(m_CurrentLagLevel - 1, -m_MaxLagLevel);
		SetCircleData();
	}

	private void SwitchLagAdjustSFX()
	{
		m_IsSFXOn = !m_IsSFXOn;
		RefreshLagAdjustSFXSwitchView();
	}

	private void RefreshLagAdjustSFXSwitchView()
	{
		if (m_IsSFXOn)
		{
			m_sfxStateOff.Value = false;
			m_sfxStateOn.Value = true;
			m_txtOffIsOff.Value = false;
			m_txtOnIsOff.Value = false;
			m_txtOffIsOn.Value = true;
			m_txtOnIsOn.Value = true;
		}
		else
		{
			m_sfxStateOff.Value = true;
			m_sfxStateOn.Value = false;
			m_txtOffIsOff.Value = true;
			m_txtOnIsOff.Value = true;
			m_txtOffIsOn.Value = false;
			m_txtOnIsOn.Value = false;
		}
	}

	private void UpdateKeyboardInput()
	{
		if (Input.GetKeyDown(KeyCode.A))
		{
			SubLagLevel();
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			AddLagLevel();
		}
	}

	private void LightUpCircle()
	{
		m_lagCircleAnim.Stop();
		m_lagCircleAnim.Play("anim_musicgame_setting_active");
		m_IsLightUped = true;
	}

	private void InitWordsText()
	{
		SetTextInternal(m_txtTitle, "music_game_lag_setting_title");
		SetTextInternal(m_txtConfirm, "music_game_lag_setting_confirm");
		SetTextInternal(m_txtCancel, "music_game_lag_setting_cancel");
		SetTextInternal(m_txtLabelPlaySFX, "music_game_lag_setting_play_sfx");
		SetTextInternal(m_txtLabelPlaySFXOffOff, "music_game_lag_setting_off");
		SetTextInternal(m_txtLabelPlaySFXOffOn, "music_game_lag_setting_off");
		SetTextInternal(m_txtLabelPlaySFXOnOff, "music_game_lag_setting_on");
		SetTextInternal(m_txtLabelPlaySFXOnOn, "music_game_lag_setting_on");
	}

	private void SetTextInternal(LTextMeshProUGUIBinderWrap<string> text, string key)
	{
		string value = TDWordsTable.Get(key);
		if (!string.IsNullOrEmpty(value))
		{
			text.Value = value;
		}
	}
}
