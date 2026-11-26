using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.MusicGame;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class ModuleMusicGameSettings : UIModule
{
	private const string BTN_EXIT = "btn_exit";

	private const string BTN_RESTART = "btn_restart";

	private const string BTN_CONTINUE = "btn_continue";

	private const string TXT_LABEL_BLUE_BUTTON_SFX = "txt_label_blue_button_sfx";

	private const string TXT_LABEL_PINK_BUTTON_SFX = "txt_label_pink_button_sfx";

	private const string TXT_LABEL_PURPLE_BUTTON_SFX = "txt_label_purple_button_sfx";

	private const string TXT_LABEL_NOTE_SFX_VOLUME = "txt_label_note_sfx_volume";

	private const string TXT_LABEL_LAG_ADJUST = "txt_label_lag_adjust";

	private const string TXT_BTN_TO_LAG_ADJUST = "txt_btn_to_lag_adjust";

	private const string TXT_BTN_BACK_TO_WORLD = "txt_btn_back_to_world";

	private const string TXT_BTN_RESTART = "txt_btn_restart";

	private const string TXT_BTN_BACK_TO_GAME = "txt_btn_back_to_game";

	private LButtonBinderWrap<UnityAction> m_btnExit;

	private LButtonBinderWrap<UnityAction> m_btnRestart;

	private LButtonBinderWrap<UnityAction> m_btnContinue;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelBlueButtonSfx;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPinkButtonSfx;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelPurpleButtonSfx;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelNoteSfxVolume;

	private LTextMeshProUGUIBinderWrap<string> m_txtLabelLagAdjust;

	private LTextMeshProUGUIBinderWrap<string> m_txtBtnToLagAdjust;

	private LTextMeshProUGUIBinderWrap<string> m_txtBtnBackToWorld;

	private LTextMeshProUGUIBinderWrap<string> m_txtBtnRestart;

	private LTextMeshProUGUIBinderWrap<string> m_txtBtnBackToGame;

	private const string LEFT_NOTE_SFX = "leftNoteSFX";

	private const string RIGHT_NOTE_SFX = "rightNoteSFX";

	private const string BOTH_NOTE_SFX = "bothNoteSFX";

	private const string NOTE_SFX_VOLUME = "noteSFXVolume";

	private const string LAG_SETTING = "lagSetting";

	private const string MODULE_MUSIC_GAME_LAG_SETTING = "moduleMusicGameLagSetting";

	private RectTransform m_leftNoteSFX;

	private RectTransform m_rightNoteSFX;

	private RectTransform m_bothNoteSFX;

	private RectTransform m_noteSFXVolume;

	private RectTransform m_lagSetting;

	private RectTransform m_moduleMusicGameLagSetting;

	private CellMusicGameSetting m_leftNoteSFXSetting;

	private CellMusicGameSetting m_rightNoteSFXSetting;

	private CellMusicGameSetting m_bothNoteSFXSetting;

	private CellMusicGameSetting m_noteSFXVolumeSetting;

	private CellMusicGameSetting m_lagSettingSetting;

	private ModuleMusicGameLagSetting m_musicGameLagSetting;

	private UnityAction m_RestartGame;

	private int m_SelectedSettingIndex;

	private int m_MaxSettingIndex = 3;

	private UnityAction m_NavigationStateChanged;

	private bool m_IsGamepadInputEnabled;

	private const string MUSIC_GAME_SETTING_BLUE_BUTTON_SFX = "music_game_setting_blue_button_sfx";

	private const string MUSIC_GAME_SETTING_PINK_BUTTON_SFX = "music_game_setting_pink_button_sfx";

	private const string MUSIC_GAME_SETTING_PURPLE_BUTTON_SFX = "music_game_setting_purple_button_sfx";

	private const string MUSIC_GAME_SETTING_BUTTON_VOLUME = "music_game_setting_button_volume";

	private const string MUSIC_GAME_SETTING_LAG_ADJUST = "music_game_setting_lag_adjust";

	private const string MUSIC_GAME_SETTING_TO_LAG_ADJUST = "music_game_setting_to_lag_adjust";

	private const string MUSIC_GAME_SETTING_BACK_TO_WORLD = "music_game_setting_back_to_world";

	private const string MUSIC_GAME_SETTING_RESTART = "music_game_setting_restart";

	private const string MUSIC_GAME_SETTING_BACK_TO_GAME = "music_game_setting_back_to_game";

	public bool IsGamepadInputEnabled
	{
		get
		{
			return m_IsGamepadInputEnabled;
		}
		set
		{
			m_IsGamepadInputEnabled = value;
			m_leftNoteSFXSetting.IsGamepadInputEnabled = m_IsGamepadInputEnabled;
			m_rightNoteSFXSetting.IsGamepadInputEnabled = m_IsGamepadInputEnabled;
			m_bothNoteSFXSetting.IsGamepadInputEnabled = m_IsGamepadInputEnabled;
			m_noteSFXVolumeSetting.IsGamepadInputEnabled = m_IsGamepadInputEnabled;
			m_lagSettingSetting.IsGamepadInputEnabled = m_IsGamepadInputEnabled;
		}
	}

	public bool IsOpen => gameObject.activeSelf;

	public ModuleMusicGameLagSetting LagSetting => m_musicGameLagSetting;

	public override void BindComponent()
	{
		base.BindComponent();
		m_leftNoteSFX = bind.GetComponent<RectTransform>("leftNoteSFX");
		m_rightNoteSFX = bind.GetComponent<RectTransform>("rightNoteSFX");
		m_bothNoteSFX = bind.GetComponent<RectTransform>("bothNoteSFX");
		m_noteSFXVolume = bind.GetComponent<RectTransform>("noteSFXVolume");
		m_lagSetting = bind.GetComponent<RectTransform>("lagSetting");
		m_moduleMusicGameLagSetting = bind.GetComponent<RectTransform>("moduleMusicGameLagSetting");
		m_btnExit = new LButtonBinderWrap<UnityAction>("btn_exit", bind);
		m_btnRestart = new LButtonBinderWrap<UnityAction>("btn_restart", bind);
		m_btnContinue = new LButtonBinderWrap<UnityAction>("btn_continue", bind);
		m_txtLabelBlueButtonSfx = new LTextMeshProUGUIBinderWrap<string>("txt_label_blue_button_sfx", bind);
		m_txtLabelPinkButtonSfx = new LTextMeshProUGUIBinderWrap<string>("txt_label_pink_button_sfx", bind);
		m_txtLabelPurpleButtonSfx = new LTextMeshProUGUIBinderWrap<string>("txt_label_purple_button_sfx", bind);
		m_txtLabelNoteSfxVolume = new LTextMeshProUGUIBinderWrap<string>("txt_label_note_sfx_volume", bind);
		m_txtLabelLagAdjust = new LTextMeshProUGUIBinderWrap<string>("txt_label_lag_adjust", bind);
		m_txtBtnToLagAdjust = new LTextMeshProUGUIBinderWrap<string>("txt_btn_to_lag_adjust", bind);
		m_txtBtnBackToWorld = new LTextMeshProUGUIBinderWrap<string>("txt_btn_back_to_world", bind);
		m_txtBtnRestart = new LTextMeshProUGUIBinderWrap<string>("txt_btn_restart", bind);
		m_txtBtnBackToGame = new LTextMeshProUGUIBinderWrap<string>("txt_btn_back_to_game", bind);
	}

	public override void Created()
	{
		InitCells();
		InitLagAdjust();
		InitListeners();
		InitWordsText();
		InitGamepad();
	}

	public void Open()
	{
		gameObject.SetActive(value: true);
		m_NavigationStateChanged?.Invoke();
		CellMusicGameSetting currentSelectedSetting = GetCurrentSelectedSetting();
		if (currentSelectedSetting != null)
		{
			currentSelectedSetting.IsSelected = true;
		}
	}

	public void Close()
	{
		gameObject.SetActive(value: false);
		m_NavigationStateChanged?.Invoke();
	}

	public void Update(float dt)
	{
		m_musicGameLagSetting?.Update(dt);
	}

	private void InitCells()
	{
		m_leftNoteSFXSetting = UIEntityRegistry.CreateAndAddEntity<CellMusicGameSetting, GameObject>(m_leftNoteSFX.gameObject, this);
		m_rightNoteSFXSetting = UIEntityRegistry.CreateAndAddEntity<CellMusicGameSetting, GameObject>(m_rightNoteSFX.gameObject, this);
		m_bothNoteSFXSetting = UIEntityRegistry.CreateAndAddEntity<CellMusicGameSetting, GameObject>(m_bothNoteSFX.gameObject, this);
		m_noteSFXVolumeSetting = UIEntityRegistry.CreateAndAddEntity<CellMusicGameSetting, GameObject>(m_noteSFXVolume.gameObject, this);
		m_lagSettingSetting = UIEntityRegistry.CreateAndAddEntity<CellMusicGameSetting, GameObject>(m_lagSetting.gameObject, this);
	}

	private void InitListeners()
	{
		List<string> result = AzurCollectionPool<List<string>, string>.Get();
		result.Clear();
		int noteSFX = AzurWorld.MusicGameMgr.GetNoteSFX(EMusicGameNoteType.Left);
		AzurWorld.MusicGameMgr.GetInputSoundNames(EMusicGameNoteType.Left, ref result);
		m_leftNoteSFXSetting.InitType2(noteSFX, result, SetLeftNoteSfx);
		result.Clear();
		int noteSFX2 = AzurWorld.MusicGameMgr.GetNoteSFX(EMusicGameNoteType.Right);
		AzurWorld.MusicGameMgr.GetInputSoundNames(EMusicGameNoteType.Right, ref result);
		m_rightNoteSFXSetting.InitType2(noteSFX2, result, SetRightNoteSfx);
		result.Clear();
		int noteSFX3 = AzurWorld.MusicGameMgr.GetNoteSFX(EMusicGameNoteType.Both);
		AzurWorld.MusicGameMgr.GetInputSoundNames(EMusicGameNoteType.Both, ref result);
		m_bothNoteSFXSetting.InitType2(noteSFX3, result, SetBothNoteSfx);
		float noteSFXVolume = AzurWorld.MusicGameMgr.GetNoteSFXVolume();
		m_noteSFXVolumeSetting.InitType1(SetNoteSFXVolume, noteSFXVolume);
		m_lagSettingSetting.InitType3(OpenLagAdjust);
		AzurCollectionPool<List<string>, string>.Release(result);
	}

	private void SetLeftNoteSfx(int index)
	{
		AzurWorld.MusicGameMgr.SetNoteSFX(EMusicGameNoteType.Left, index);
		AzurWorld.MusicGameMgr.PlayInputSound(EMusicGameNoteType.Left, EMusicGameInputType.Down);
	}

	private void SetRightNoteSfx(int index)
	{
		AzurWorld.MusicGameMgr.SetNoteSFX(EMusicGameNoteType.Right, index);
		AzurWorld.MusicGameMgr.PlayInputSound(EMusicGameNoteType.Right, EMusicGameInputType.Down);
	}

	private void SetBothNoteSfx(int index)
	{
		AzurWorld.MusicGameMgr.SetNoteSFX(EMusicGameNoteType.Both, index);
		AzurWorld.MusicGameMgr.PlayInputSound(EMusicGameNoteType.Both, EMusicGameInputType.Down);
	}

	private void SetNoteSFXVolume(float volume)
	{
		AzurWorld.MusicGameMgr.SetNoteSFXVolume(volume);
	}

	public void SetButtons(UnityAction exit, UnityAction restart, UnityAction back2Game)
	{
		m_btnExit.Add = exit;
		m_btnRestart.Add = restart;
		m_btnContinue.Add = back2Game;
		m_RestartGame = restart;
	}

	private void InitLagAdjust()
	{
		m_musicGameLagSetting = UIEntityRegistry.CreateAndAddEntity<ModuleMusicGameLagSetting, GameObject>(m_moduleMusicGameLagSetting.gameObject, this);
		m_musicGameLagSetting.Close();
		m_musicGameLagSetting.SetCallbacks(CancelLagAdjust, ConfirmLagAdjust);
	}

	private void OpenLagAdjust()
	{
		m_musicGameLagSetting.Open();
		m_NavigationStateChanged?.Invoke();
	}

	private void ConfirmLagAdjust()
	{
		m_musicGameLagSetting.Close();
		m_RestartGame?.Invoke();
	}

	private void CancelLagAdjust()
	{
		m_musicGameLagSetting.Close();
		m_NavigationStateChanged?.Invoke();
	}

	private void InitWordsText()
	{
		SetTextInternal(m_txtLabelBlueButtonSfx, "music_game_setting_blue_button_sfx");
		SetTextInternal(m_txtLabelPinkButtonSfx, "music_game_setting_pink_button_sfx");
		SetTextInternal(m_txtLabelPurpleButtonSfx, "music_game_setting_purple_button_sfx");
		SetTextInternal(m_txtLabelNoteSfxVolume, "music_game_setting_button_volume");
		SetTextInternal(m_txtLabelLagAdjust, "music_game_setting_lag_adjust");
		SetTextInternal(m_txtBtnToLagAdjust, "music_game_setting_to_lag_adjust");
		SetTextInternal(m_txtBtnBackToWorld, "music_game_setting_back_to_world");
		SetTextInternal(m_txtBtnRestart, "music_game_setting_restart");
		SetTextInternal(m_txtBtnBackToGame, "music_game_setting_back_to_game");
	}

	private void SetTextInternal(LTextMeshProUGUIBinderWrap<string> text, string key)
	{
		string value = TDWordsTable.Get(key);
		if (!string.IsNullOrEmpty(value))
		{
			text.Value = value;
		}
	}

	private void InitGamepad()
	{
		IsGamepadInputEnabled = false;
	}

	public void SetNavigationCallback(UnityAction lagAdjustOpenClose)
	{
		m_NavigationStateChanged = lagAdjustOpenClose;
	}

	public void RegisterGamepadInput()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateUp, OnGamepadNavigateUp);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateDown, OnGamepadNavigateDown);
		m_leftNoteSFXSetting.RegisterGamepadInput();
		m_rightNoteSFXSetting.RegisterGamepadInput();
		m_bothNoteSFXSetting.RegisterGamepadInput();
		m_noteSFXVolumeSetting.RegisterGamepadInput();
		m_lagSettingSetting.RegisterGamepadInput();
	}

	public void UnregisterGamepadInput()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateUp, OnGamepadNavigateUp);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateDown, OnGamepadNavigateDown);
		m_leftNoteSFXSetting.UnregisterGamepadInput();
		m_rightNoteSFXSetting.UnregisterGamepadInput();
		m_bothNoteSFXSetting.UnregisterGamepadInput();
		m_noteSFXVolumeSetting.UnregisterGamepadInput();
		m_lagSettingSetting.UnregisterGamepadInput();
	}

	private CellMusicGameSetting GetCurrentSelectedSetting()
	{
		return GetSettingByIndex(m_SelectedSettingIndex);
	}

	private CellMusicGameSetting GetSettingByIndex(int index)
	{
		return index switch
		{
			0 => m_leftNoteSFXSetting, 
			1 => m_rightNoteSFXSetting, 
			2 => m_bothNoteSFXSetting, 
			3 => m_noteSFXVolumeSetting, 
			4 => m_lagSettingSetting, 
			_ => null, 
		};
	}

	private void OnGamepadNavigateUp(bool isPress)
	{
		if (IsGamepadInputEnabled)
		{
			int selectedSettingIndex = m_SelectedSettingIndex;
			selectedSettingIndex--;
			if (selectedSettingIndex < 0)
			{
				selectedSettingIndex = m_MaxSettingIndex;
			}
			GetSettingByIndex(m_SelectedSettingIndex).IsSelected = false;
			m_SelectedSettingIndex = selectedSettingIndex;
			GetSettingByIndex(m_SelectedSettingIndex).IsSelected = true;
		}
	}

	private void OnGamepadNavigateDown(bool isPress)
	{
		if (IsGamepadInputEnabled)
		{
			int selectedSettingIndex = m_SelectedSettingIndex;
			selectedSettingIndex++;
			if (selectedSettingIndex > m_MaxSettingIndex)
			{
				selectedSettingIndex = 0;
			}
			GetSettingByIndex(m_SelectedSettingIndex).IsSelected = false;
			m_SelectedSettingIndex = selectedSettingIndex;
			GetSettingByIndex(selectedSettingIndex).IsSelected = true;
		}
	}
}
