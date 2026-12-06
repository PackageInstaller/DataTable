using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class GameSettingCtrl : WMBaseDialog
{
	public GameSettingTagsCtrl SoundTag;

	public GameSettingTagsCtrl GameTag;

	public GameSettingTagsCtrl CDKTag;

	public GameSettingTagsCtrl AccountTag;

	public GameObject SoundContent;

	public GameObject GameContent;

	public GameObject CDKContent;

	public GameObject AccountContent;

	public GameObject CDKInputField;

	public GameSettingAudioUICtrl MusicSet;

	public GameSettingAudioUICtrl AudioSet;

	public GameSettingAudioUICtrl VoiceSet;

	public GameSettingPictureBtnCtrl LowQuality;

	public GameSettingPictureBtnCtrl NormalQuality;

	public GameSettingPictureBtnCtrl HighQuality;

	public GameSettingPictureBtnCtrl SuperHighQuality;

	public WMSliderWithEndDrag UIAdaptationSlider;

	public Text UIAdaptationHandleText;

	public GameObject btnUsercenter;

	public GameObject btnCompact;

	public GameObject btnService;

	public GameObject collectedList;

	public GameObject thirdPartyList;

	public GameObject privacyPolicy;

	public Transform RPUserCenterAnchor;

	public Transform RpAccount;

	public Text LevelText;

	public Text NameText;

	public Text UIDText;

	public RawImage BG;

	public RawImage Face;

	public InputField CDKText;

	public Text DeleteText;

	private GameObject _rpUserCenter;

	private GameObject _rpAccount;

	private static GameSettingCtrl _inst;

	private CallbackVoid _callbackHide;

	private bool _haveSetCaret;

	private static bool disableCompactBtn;

	private string _payUUID;

	private static Coroutine _waitingCoroutine;

	public static GameSettingCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public static GameSettingCtrl Show(CallbackVoid callbackHide)
	{
		GameSettingCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/GameSetting/GameSetting", -1, string.Empty, isSetSizeZero: true).GetHotComponent<GameSettingCtrl>();
		hotComponent.Init(callbackHide);
		_inst = hotComponent;
		return hotComponent;
	}

	private void Init(CallbackVoid callbackHide)
	{
		RefreshFace();
		_callbackHide = callbackHide;
		float value = float.Parse(Cookie.GetPublic("UIAdaptation", "0"));
		EffectUtils.ShowBlurEffect(gameObject, BG, () =>
		{
			RectTransform component = BG.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.offsetMin = new Vector2((0f - value) * 100f, 0f);
			component.offsetMax = new Vector2(value * 100f, 0f);
		});
		SoundTag.Init(OnSoundTagChange);
		GameTag.Init(OnGameTagChange);
		CDKTag.Init(OnCDKTagChange);
		AccountTag.Init(OnAccountTagChange);
		SoundTag.BtnToggle.isOn = true;
		SoundTag.OnValueChange(isOn: true);
		MusicSet.Init(OnMusic, OnMusicVolume, "MusicSet", "MusicVolume");
		AudioSet.Init(OnAudio, OnAudioVolume, "AudioSet", "AudioVolume");
		VoiceSet.Init(OnVoice, OnVoiceVolume, "VoiceSet", "VoiceVolume");
		QualityLevel curQualityLevel = HotQualitySetting.CurQualityLevel;
		LowQuality.Init(OnSelectLowQuality, OnDeselectLowQuality, curQualityLevel == QualityLevel.Low);
		NormalQuality.Init(OnSelectNormalQuality, OnDeselectNormalQuality, curQualityLevel == QualityLevel.Mid);
		HighQuality.Init(OnSelectHighQuality, OnDeselectHighQuality, curQualityLevel == QualityLevel.High);
		UIAdaptationSlider.OnEndDragEvent = OnDragUIAdaptationSliderEnd;
		UIAdaptationSlider.onValueChanged.AddListener(OnUIAdaptationSliderChange);
		UIAdaptationSlider.value = value;
		UIAdaptationHandleText.text = ((int)(value * 100f)/*cast due to constrained. prefix*/).ToString();
		PlayerModel model = LocalPlayer.inst.model;
		LevelText.text = model.level.ToString("00");
		NameText.text = model.nickname;
		UIDText.text = model.userID;
		btnUsercenter.SetActive(value: false);
		btnCompact.SetActive(value: false);
		btnService.SetActive(value: false);
		bool active = false;
		collectedList.SetActive(active);
		thirdPartyList.SetActive(active);
		privacyPolicy.SetActive(active);
		string text = LogicCache.DicCommonConfig.get_Item("is_iOSAudit").get_Item("value");
		bool active2 = text.Equals("TRUE") || text.Equals("true");
		CDKTag.gameObject.SetActive(active2);
		if ((!string.IsNullOrEmpty(TraditionalChineseLoginSceneCtrl.deleteTime) && !(TraditionalChineseLoginSceneCtrl.deleteTime == "0")) ? true : false)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(int.Parse(TraditionalChineseLoginSceneCtrl.deleteTime)).ToLocalTime();
			DeleteText.gameObject.SetActive(value: true);
			DeleteText.text = string.Format(HotBehaviour.LANG("2002"), dateTime.ToString("yyyy"), dateTime.ToString("MM"), dateTime.ToString("dd"), dateTime.ToString("HH"), dateTime.ToString("mm"), dateTime.ToString("ss"));
		}
		else
		{
			DeleteText.gameObject.SetActive(value: false);
		}
	}

	private void OnSoundTagChange(bool isOn)
	{
		SoundContent.SetActive(isOn);
	}

	private void OnGameTagChange(bool isOn)
	{
		GameContent.SetActive(isOn);
	}

	private void OnCDKTagChange(bool isOn)
	{
		CDKContent.SetActive(isOn);
		if (!_haveSetCaret && isOn)
		{
			StartCoroutine(DelaySetCaretPos());
		}
	}

	private IEnumerator DelaySetCaretPos()
	{
		yield return new WaitForEndOfFrame();
		GameObject caret = CDKInputField.FindChild(CDKInputField.name + " Input Caret");
		if ((bool)caret)
		{
			RectTransform component = caret.GetComponent<RectTransform>();
			component.localPosition = new Vector2(component.localPosition.x, component.localPosition.y + 7f);
			_haveSetCaret = true;
		}
	}

	private void OnAccountTagChange(bool isOn)
	{
		AccountContent.SetActive(isOn);
	}

	public void OnMusic(bool selected)
	{
		Cookie.SetPublic("MusicSet", selected.ToString());
		if (selected)
		{
			GameAudioManger.Inst.ResumeMusic();
		}
		else
		{
			GameAudioManger.Inst.ShutDownMusic();
		}
	}

	public void OnMusicVolume(float volume)
	{
		GameAudioManger.Inst.SetBGMVolume(volume);
	}

	public void OnAudio(bool selected)
	{
		Cookie.SetPublic("AudioSet", selected.ToString());
		if (selected)
		{
			GameAudioManger.Inst.OpenBattleSoundEffect();
		}
		else
		{
			GameAudioManger.Inst.CloseBattleSoundEffect();
		}
	}

	private void OnAudioVolume(float volume)
	{
		OnAudioVolumeChange(volume);
	}

	private void OnAudioVolumeChange(float volume, bool isRevert = false)
	{
		GameAudioManger.Inst.SetBattleSoundEffectVolume(volume);
		if (!isRevert)
		{
			GameAudioManger.Inst.PlayBattleSoundEffect(BattleSoundEffectType.Click);
		}
	}

	public void OnVoice(bool selected)
	{
		Cookie.SetPublic("VoiceSet", selected.ToString());
		if (selected)
		{
			GameAudioManger.Inst.OpenBattleVoice();
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		GameAudioManger.Inst.CloseBattleVoice();
	}

	public void OnVoiceVolume(float volume)
	{
		GameAudioManger.Inst.SetVoiceVolume(volume);
	}

	private void OnSelectLowQuality()
	{
		HotQualitySetting.SetQualityLevel(QualityLevel.Low);
	}

	private void OnDeselectLowQuality()
	{
	}

	private void OnSelectNormalQuality()
	{
		HotQualitySetting.SetQualityLevel(QualityLevel.Mid);
	}

	private void OnDeselectNormalQuality()
	{
	}

	private void OnSelectHighQuality()
	{
		HotQualitySetting.SetQualityLevel(QualityLevel.High);
	}

	private void OnDeselectHighQuality()
	{
	}

	private void OnSelectSuperHighQuality()
	{
	}

	private void OnDeselectSuperHighQuality()
	{
	}

	public void OnRevert()
	{
		OnMusicVolume(1f);
		MusicSet.SetSliderValue(1f);
		MusicSet.Btn.Init(selected: true);
		OnMusic(selected: true);
		OnAudioVolumeChange(1f, isRevert: true);
		AudioSet.SetSliderValue(1f);
		AudioSet.Btn.Init(selected: true);
		OnAudio(selected: true);
		OnVoiceVolume(1f);
		VoiceSet.SetSliderValue(1f);
		VoiceSet.Btn.Init(selected: true);
		OnVoice(selected: true);
		Cookie.SetPublic("MusicSet", "true");
		Cookie.SetPublic("AudioSet", "true");
		Cookie.SetPublic("VoiceSet", "true");
		Cookie.SetPublic("MusicVolume", "1");
		Cookie.SetPublic("AudioVolume", "1");
		Cookie.SetPublic("VoiceVolume", "1");
		OnUIAdaptationSliderChange(0f);
		UIAdaptationSlider.value = 0f;
		Cookie.SetPublic("UIAdaptation", "0");
		HotQualitySetting.SetQualityLevel(QualityLevel.High);
		LowQuality.OnClick(isSelect: false);
		NormalQuality.OnClick(isSelect: false);
		HighQuality.OnClick(isSelect: true);
		HighQuality.Btn.isOn = true;
	}

	public void OnQuitAccount()
	{
		LoginBase.inst.LogOut3rd();
	}

	public void OpenUserPanel()
	{
		TraditionalChineseLoginSceneCtrl.inst.gameObject.SetActive(value: true);
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentUserCenter);
		ContentUserCenterCtrl.Init();
	}

	public void OnReturn()
	{
		HideDialog();
		if (_callbackHide != null)
		{
			_callbackHide();
		}
		_inst = null;
	}

	public void OnClickUserCenter()
	{
		LoginBase.inst.ShowUserCenter3rd();
	}

	public void OnClickShowCompactView()
	{
		Debug.LogWarning("暂无用户协议");
	}

	private IEnumerator WaitForCheckOrderTimeOut()
	{
		_payUUID = AlertManager.ShowLoading();
		yield return new WaitForSeconds(15f);
		AlertManager.HideLoading(_payUUID);
	}

	public void CloseCoroutine()
	{
		if (_waitingCoroutine != null)
		{
			StopCoroutine(_waitingCoroutine);
			AlertManager.HideLoading(_payUUID);
		}
	}

	public void OnClickShowService()
	{
		CustomerServicePanelCtrl.Show(() =>
		{
		});
	}

	public void OnClickCDK()
	{
		if (CDKText.text == null || CDKText.text == string.Empty)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("802"));
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.set_Item("code", CDKText.text);
		RpcClient.inst.RpcWait("main.logic_gift_code.getGiftCodeAwards", dictionary, (object rst) =>
		{
			if (rst == null)
			{
				Debug.LogError("OnClickCDK: Returned null");
			}
			else
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				string text = dictionary2.get_Item("code").ToString();
				AlertManager.ShowMini(HotBehaviour.LANG("612"));
				string data = dictionary2.get_Item("awards").ToString();
				CommonResSceneCtrl.inst.ShowItems(data, null, isDrawCard: false);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void OnDragUIAdaptationSliderEnd()
	{
		Cookie.SetPublic("UIAdaptation", UIAdaptationSlider.value.ToString());
	}

	private void OnUIAdaptationSliderChange(float value)
	{
		UIAdaptationHandleText.text = ((int)(value * 100f)/*cast due to constrained. prefix*/).ToString();
		UIRootCtrl.inst.SetUIAdaptation(value);
	}

	private void RefreshFace()
	{
		int faceId = LocalPlayer.inst.model.faceId;
		WMResourcesHelper.LoadTextureToRawImage(Face, HomePageCtrl.GetHeadImgPath(faceId), (Texture tex) =>
		{
			Face.SetNativeSize();
		});
	}

	public void RefreshTimeText()
	{
		if ((!string.IsNullOrEmpty(TraditionalChineseLoginSceneCtrl.deleteTime) && !(TraditionalChineseLoginSceneCtrl.deleteTime == "0")) ? true : false)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(int.Parse(TraditionalChineseLoginSceneCtrl.deleteTime)).ToLocalTime();
			DeleteText.gameObject.SetActive(value: true);
			DeleteText.text = string.Format(HotBehaviour.LANG("2002"), dateTime.ToString("yyyy"), dateTime.ToString("MM"), dateTime.ToString("dd"), dateTime.ToString("HH"), dateTime.ToString("mm"), dateTime.ToString("ss"));
		}
		else
		{
			DeleteText.gameObject.SetActive(value: false);
		}
	}
}
