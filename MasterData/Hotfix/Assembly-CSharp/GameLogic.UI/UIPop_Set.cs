using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_Set : UIBase
{
	[Header("画质设定")]
	public UISlider _sliderQuality;

	public UIController[] uictrl_qualityItems;

	public Transform trans_recommend;

	public UIController uictrl_resolutionRatio;

	public UIController uictrl_effectLevel;

	public UIController uictrl_MSAA_Level;

	public DEffect_Toggle frameRateToggle;

	public DEffect_Toggle hdrToggle;

	public DEffect_Toggle antiAliasingToggle;

	[Header("操作设定")]
	public Transform[] _operateTickList = new Transform[3];

	public Transform[] _operateUntickList = new Transform[3];

	[Header("背景音")]
	public UISlider _sliderBgmVoice;

	public Transform transBgmOff;

	public Transform transBgmOn;

	[Header("效果音")]
	public UISlider _sliderEffectVoice;

	public Transform transEffectOff;

	public Transform transEffectOn;

	[Header("语音")]
	public GameObject uiObj_voiceChannel;

	public UISlider _sliderVoiceChannelVoice;

	public Transform transVoiceChannelOff;

	public Transform transVoiceChannelOn;

	[Header("自动闪避")]
	public Transform transMissOff;

	public Transform transMissOn;

	[Header("自动出场技")]
	public Transform transEntranceOff;

	public Transform transEntranceOn;

	[Header("自动奥义")]
	public Transform transOugiOff;

	public Transform transOugiOn;

	[Header("自动特技")]
	public Transform transSpecialOff;

	public Transform transSpecialOn;

	[Header("自动蓄力")]
	public Transform transCastOff;

	public Transform transCastOn;

	[Header("手动锁定")]
	public Transform transLockOff;

	public Transform transLockOn;

	public UILabel label_lockDesc;

	[Header("伤害数字")]
	public Transform transDamageNormal;

	public Transform transDamageSmall;

	public Transform transDamageClose;

	public UIWidget[] uiwidgeList = new UIWidget[3];

	public DEffect_Toggle _deffectToggle;

	public UIGrid uiGrid_toggle;

	public GameObject uiObj_toggleLanguage;

	[Header("本地化")]
	public UINode_wordSet uiNode_wordInst;

	public UINode_voiceSet uiNode_voiceInst;

	public UIGrid uiGrd_localize;

	public Transform uiTrans_titleWord;

	public Transform uiTrans_titleVoice;

	private Ctrl_Set _ctrlSet;

	private List<UINode_wordSet> _listWords = new List<UINode_wordSet>();

	private List<UINode_voiceSet> _listVoices = new List<UINode_voiceSet>();

	private bool isBgmVolMute;

	private bool isEffectVolMute;

	private bool isVoiceVolMute;

	public override void Init()
	{
		base.Init();
		GLMisc.SetActive(uiObj_toggleLanguage, GLMisc.InCity());
		uiGrid_toggle.Reposition();
		_deffectToggle.ResetSliderPos();
		_ctrlSet = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Set>();
		_ctrlSet.RP_InitDatas();
		InitQualitySetting();
		InitBgmSetting();
		InitEffectVoiceSetting();
		InitVoiceChannelSetting();
		InitOperateSetting();
		InitAutoMissSetting();
		InitAutoEntranceSetting();
		InitAutoOugiSetting();
		InitAutoSpecialSetting();
		InitAutoCastSetting();
		InitHandLockSetting();
		InitDamageSetting();
		InitWord();
		InstVoice();
		RepositionLanguage();
		ShowPanel(0);
		string key = "performanceModeNotice";
		if (!PlayerPrefs.HasKey(key))
		{
			PlayerPrefs.SetInt(key, 1);
			CommonUI.ShowConfirmTips(GLMisc.StringText("Code_PerformanceMode"), Localization.Get("Code_UI_PopConfirm__title"));
		}
		_deffectToggle.SwitchTo(0, null, noSlideAnim: true);
		Singleton<SignalManager>.Get().Subscribe<Signal_Set_SwitchPage>(OnSwitchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Set_SwitchVoiceSuccess>(RefreshVoiceState);
	}

	public override void Term()
	{
		base.Term();
		_ctrlSet.ApplyGraphicSetting();
		Singleton<GameSettingManager>.Get().Save();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Set_SwitchPage>(OnSwitchPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Set_SwitchVoiceSuccess>(RefreshVoiceState);
		ClearWordNode();
		ClearVoiceNode();
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		_sliderQuality.onChange.Add(new EventDelegate(OnQualityChanged));
		_sliderBgmVoice.onChange.Add(new EventDelegate(OnBgmSliderValueChange));
		_sliderEffectVoice.onChange.Add(new EventDelegate(OnEffectVoiceSliderValueChange));
		_sliderVoiceChannelVoice.onChange.Add(new EventDelegate(OnVoiceChannelSliderValueChange));
	}

	public void CallBack_ClickButton1()
	{
		_deffectToggle.SwitchTo(0, () =>
		{
			ShowPanel(0);
		});
	}

	public void CallBack_ClickButton2()
	{
		_deffectToggle.SwitchTo(1, () =>
		{
			ShowPanel(1);
		});
	}

	public void CallBack_ClickButton3()
	{
		_deffectToggle.SwitchTo(2, () =>
		{
			ShowPanel(2);
		});
	}

	public void CallBack_ClickButton4()
	{
		_deffectToggle.SwitchTo(3, () =>
		{
			ShowPanel(3);
		});
	}

	public void ShowPanel(int panelIndex)
	{
		for (int i = 0; i < uiwidgeList.Length; i++)
		{
			uiwidgeList[i].gameObject.SetActive(i == panelIndex);
		}
	}

	private void OnSwitchPage(int page)
	{
		if (page == 1)
		{
			CallBack_ClickButton1();
		}
		if (page == 2)
		{
			CallBack_ClickButton2();
		}
		if (page == 3)
		{
			CallBack_ClickButton3();
		}
		if (page == 4)
		{
			CallBack_ClickButton4();
		}
	}

	public void InitQualitySetting()
	{
		ShowRecommend(_ctrlSet.RecommendGraphicIndex);
		_sliderQuality.numberOfSteps = uictrl_qualityItems.Length;
		float num = 1f / (float)(uictrl_qualityItems.Length - 1);
		_sliderQuality.value = (float)_ctrlSet.ShowIndex * num;
		OnQualityChanged();
	}

	private void ShowRecommend(int index)
	{
		if (index > 0 && uictrl_qualityItems.Length > index)
		{
			trans_recommend.gameObject.SetActive(value: true);
			Vector3 localPosition = trans_recommend.localPosition;
			trans_recommend.SetParent(uictrl_qualityItems[index].transform);
			trans_recommend.localPosition = localPosition;
		}
		else
		{
			trans_recommend.gameObject.SetActive(value: false);
		}
	}

	private void OnQualityChanged()
	{
		float num = 1f / (float)(uictrl_qualityItems.Length - 1);
		float num2 = num / 2f;
		for (int i = 0; i < uictrl_qualityItems.Length; i++)
		{
			bool flag = Math.Abs(_sliderQuality.value - num * (float)i) < num2;
			uictrl_qualityItems[i].Switch(flag ? 1 : 0);
			if (flag)
			{
				_ctrlSet.ChangeGraphicLevel(i);
				ShowGraphicSetData(_ctrlSet.GetGraphicSetData());
			}
		}
	}

	private void ShowGraphicSetData(GraphicProfile.QualitySetting data)
	{
		uictrl_resolutionRatio.Switch((int)data.resolution);
		uictrl_effectLevel.Switch((int)data.effectLevel);
		uictrl_MSAA_Level.Switch((int)data.msaa);
		SwitchToggle(antiAliasingToggle, data.paa);
		SwitchToggle(hdrToggle, data.hdr);
		SwitchToggle(frameRateToggle, data.highFrameRate);
	}

	public void CallBack_ClickResolutionRatioLow()
	{
		ChangeResolutionRatio(GraphicProfile.CommonLevel.Low);
	}

	public void CallBack_ClickResolutionRatioMid()
	{
		ChangeResolutionRatio(GraphicProfile.CommonLevel.Middle);
	}

	public void CallBack_ClickResolutionRatioHigh()
	{
		ChangeResolutionRatio(GraphicProfile.CommonLevel.High);
	}

	private void ChangeResolutionRatio(GraphicProfile.CommonLevel level)
	{
		if (_ctrlSet.GetGraphicSetData().resolution != level)
		{
			_ctrlSet.CoverCustomData().resolution = level;
			_sliderQuality.value = 1f;
			OnQualityChanged();
		}
	}

	public void CallBack_ClickEffectLow()
	{
		ChangeEffect(GraphicProfile.CommonLevel.Low);
	}

	public void CallBack_ClickEffectMid()
	{
		ChangeEffect(GraphicProfile.CommonLevel.Middle);
	}

	public void CallBack_ClickEffectHigh()
	{
		ChangeEffect(GraphicProfile.CommonLevel.High);
	}

	private void ChangeEffect(GraphicProfile.CommonLevel level)
	{
		if (_ctrlSet.GetGraphicSetData().effectLevel != level)
		{
			_ctrlSet.CoverCustomData().effectLevel = level;
			_sliderQuality.value = 1f;
			OnQualityChanged();
		}
	}

	public void CallBack_ClickMsaaClose()
	{
		ChangeMsaa(GraphicProfile.CommonLevel.Low);
	}

	public void CallBack_ClickMsaa2X()
	{
		ChangeMsaa(GraphicProfile.CommonLevel.Middle);
	}

	public void CallBack_ClickMsaa4X()
	{
		ChangeMsaa(GraphicProfile.CommonLevel.High);
	}

	private void ChangeMsaa(GraphicProfile.CommonLevel level)
	{
		if (_ctrlSet.GetGraphicSetData().msaa != level)
		{
			_ctrlSet.CoverCustomData().msaa = level;
			_sliderQuality.value = 1f;
			OnQualityChanged();
		}
	}

	public void CallBack_ClickSwitchFrameRate()
	{
		GraphicProfile.QualitySetting qualitySetting = _ctrlSet.CoverCustomData();
		qualitySetting.highFrameRate = !qualitySetting.highFrameRate;
		_sliderQuality.value = 1f;
		OnQualityChanged();
	}

	public void CallBack_ClickSwitchHDR()
	{
		GraphicProfile.QualitySetting qualitySetting = _ctrlSet.CoverCustomData();
		qualitySetting.hdr = !qualitySetting.hdr;
		_sliderQuality.value = 1f;
		OnQualityChanged();
	}

	public void CallBack_ClickSwitchAliasing()
	{
		GraphicProfile.QualitySetting qualitySetting = _ctrlSet.CoverCustomData();
		qualitySetting.paa = !qualitySetting.paa;
		_sliderQuality.value = 1f;
		OnQualityChanged();
	}

	private void SwitchToggle(DEffect_Toggle toggle, bool open, Action action = null)
	{
		if (open)
		{
			toggle.SwitchTo(1, action);
			toggle.slider.GetComponent<UI2DSprite>().color = CommonColor.C_FF8560;
		}
		else
		{
			toggle.SwitchTo(0, action);
			toggle.slider.GetComponent<UI2DSprite>().color = Color.white;
		}
	}

	public void InitBgmSetting()
	{
		float bGMVol = Singleton<GameSettingManager>.Get().BGMVol;
		isBgmVolMute = Singleton<GameSettingManager>.Get().BGMVolMute;
		if (isBgmVolMute)
		{
			_sliderBgmVoice.Set(0f, notify: false);
		}
		else
		{
			_sliderBgmVoice.Set(bGMVol, notify: false);
		}
		GLMisc.SetActive(transBgmOff, isBgmVolMute);
		GLMisc.SetActive(transBgmOn, !isBgmVolMute);
	}

	public void OnBgmSliderValueChange()
	{
		if (!isBgmVolMute)
		{
			_ctrlSet.RP_SetVoiceData(SetVoiceType.BGM, _sliderBgmVoice.value);
			return;
		}
		CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText157"));
		_sliderBgmVoice.Set(0f, notify: false);
	}

	public void CallBack_ClickBgmVolMute()
	{
		bool bGMVolMute = Singleton<GameSettingManager>.Get().BGMVolMute;
		isBgmVolMute = !bGMVolMute;
		Singleton<SignalManager>.Get().Find<Signal_Setting__BGMVolMute>()?.Invoke(isBgmVolMute);
		InitBgmSetting();
	}

	public void InitEffectVoiceSetting()
	{
		float normalChannelVol = Singleton<GameSettingManager>.Get().NormalChannelVol;
		isEffectVolMute = Singleton<GameSettingManager>.Get().NormalChannelVolMute;
		if (isEffectVolMute)
		{
			_sliderEffectVoice.Set(0f, notify: false);
		}
		else
		{
			_sliderEffectVoice.Set(normalChannelVol, notify: false);
		}
		GLMisc.SetActive(transEffectOff, isEffectVolMute);
		GLMisc.SetActive(transEffectOn, !isEffectVolMute);
	}

	public void OnEffectVoiceSliderValueChange()
	{
		if (!isEffectVolMute)
		{
			_ctrlSet.RP_SetVoiceData(SetVoiceType.NormalVol, _sliderEffectVoice.value);
			return;
		}
		CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText157"));
		_sliderEffectVoice.Set(0f, notify: false);
	}

	public void CallBack_ClickEffectVolMute()
	{
		bool normalChannelVolMute = Singleton<GameSettingManager>.Get().NormalChannelVolMute;
		isEffectVolMute = !normalChannelVolMute;
		Singleton<SignalManager>.Get().Find<Signal_Setting__NormalVolMute>()?.Invoke(isEffectVolMute);
		InitEffectVoiceSetting();
	}

	public void InitVoiceChannelSetting()
	{
		float voiceChannelVol = Singleton<GameSettingManager>.Get().VoiceChannelVol;
		isVoiceVolMute = Singleton<GameSettingManager>.Get().VoiceChannelVolMute;
		if (isVoiceVolMute)
		{
			_sliderVoiceChannelVoice.Set(0f, notify: false);
		}
		else
		{
			_sliderVoiceChannelVoice.Set(voiceChannelVol, notify: false);
		}
		GLMisc.SetActive(transVoiceChannelOff, isVoiceVolMute);
		GLMisc.SetActive(transVoiceChannelOn, !isVoiceVolMute);
	}

	public void OnVoiceChannelSliderValueChange()
	{
		if (!isVoiceVolMute)
		{
			_ctrlSet.RP_SetVoiceData(SetVoiceType.Cv, _sliderVoiceChannelVoice.value);
			return;
		}
		CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText157"));
		_sliderVoiceChannelVoice.Set(0f, notify: false);
	}

	public void CallBack_ClickVoiceVolMute()
	{
		bool voiceChannelVolMute = Singleton<GameSettingManager>.Get().VoiceChannelVolMute;
		isVoiceVolMute = !voiceChannelVolMute;
		Singleton<SignalManager>.Get().Find<Signal_Setting__VoiceVolMute>()?.Invoke(isVoiceVolMute);
		InitVoiceChannelSetting();
	}

	public void InitOperateSetting()
	{
		int handMode = Singleton<GameSettingManager>.Get().HandMode;
		RefreshOperateSettingTick(handMode);
	}

	public void RefreshOperateSettingTick(int _handMode)
	{
		for (int i = 0; i < _operateTickList.Length; i++)
		{
			GLMisc.SetActive(_operateTickList[i], _handMode == i);
			GLMisc.SetActive(_operateUntickList[i], _handMode != i);
		}
	}

	private void SetOperateHandMode(int _handMode)
	{
		Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchHandMode>()?.Invoke((HandMode)_handMode);
		_ctrlSet.SetControlData(_handMode);
	}

	public void CallBack_ClickSperate1()
	{
		SetOperateHandMode(0);
		RefreshOperateSettingTick(0);
	}

	public void CallBack_ClickSperate2()
	{
		SetOperateHandMode(1);
		RefreshOperateSettingTick(1);
	}

	public void CallBack_ClickSperate3()
	{
		SetOperateHandMode(2);
		RefreshOperateSettingTick(2);
	}

	public void InitAutoMissSetting()
	{
		bool autoMiss = Singleton<GameSettingManager>.Get().AutoMiss;
		GLMisc.SetActive(transMissOff, !autoMiss);
		GLMisc.SetActive(transMissOn, autoMiss);
	}

	public void CallBack_ClickMissOn()
	{
		SetAutoMissSetting(isAuto: true);
	}

	public void CallBack_ClickMissOff()
	{
		SetAutoMissSetting(isAuto: false);
	}

	public void SetAutoMissSetting(bool isAuto)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoMissSet>()?.Invoke(isAuto);
		InitAutoMissSetting();
	}

	public void InitAutoEntranceSetting()
	{
		bool autoEntrance = Singleton<GameSettingManager>.Get().AutoEntrance;
		GLMisc.SetActive(transEntranceOff, !autoEntrance);
		GLMisc.SetActive(transEntranceOn, autoEntrance);
	}

	public void CallBack_ClickEntrancOn()
	{
		SetAutoEntrancSetting(isAuto: true);
	}

	public void CallBack_ClickEntrancOff()
	{
		SetAutoEntrancSetting(isAuto: false);
	}

	public void SetAutoEntrancSetting(bool isAuto)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoEntranceSet>()?.Invoke(isAuto);
		InitAutoEntranceSetting();
	}

	public void InitAutoOugiSetting()
	{
		bool autoOugi = Singleton<GameSettingManager>.Get().AutoOugi;
		GLMisc.SetActive(transOugiOff, !autoOugi);
		GLMisc.SetActive(transOugiOn, autoOugi);
	}

	public void CallBack_ClickOugiOn()
	{
		SetAutoOugiSetting(isAuto: true);
	}

	public void CallBack_ClickOugiOff()
	{
		SetAutoOugiSetting(isAuto: false);
	}

	public void SetAutoOugiSetting(bool isAuto)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoOugiSet>()?.Invoke(isAuto);
		InitAutoOugiSetting();
	}

	public void InitAutoSpecialSetting()
	{
		bool autoSpecial = Singleton<GameSettingManager>.Get().AutoSpecial;
		GLMisc.SetActive(transSpecialOff, !autoSpecial);
		GLMisc.SetActive(transSpecialOn, autoSpecial);
	}

	public void CallBack_ClickSpecialOn()
	{
		SetAutoSpecialSetting(isAuto: true);
	}

	public void CallBack_ClickSpecialOff()
	{
		SetAutoSpecialSetting(isAuto: false);
	}

	public void SetAutoSpecialSetting(bool isAuto)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoSpecialSet>()?.Invoke(isAuto);
		InitAutoSpecialSetting();
	}

	public void InitAutoCastSetting()
	{
		bool autoCast = Singleton<GameSettingManager>.Get().AutoCast;
		GLMisc.SetActive(transCastOff, !autoCast);
		GLMisc.SetActive(transCastOn, autoCast);
	}

	public void CallBack_ClickCastOn()
	{
		SetAutoCastSetting(isAuto: true);
	}

	public void CallBack_ClickCastOff()
	{
		SetAutoCastSetting(isAuto: false);
	}

	public void SetAutoCastSetting(bool isAuto)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoCastSet>()?.Invoke(isAuto);
		InitAutoCastSetting();
	}

	public void InitHandLockSetting()
	{
		bool useHandLock = Singleton<GameSettingManager>.Get().UseHandLock;
		GLMisc.SetActive(transLockOff, !useHandLock);
		GLMisc.SetActive(transLockOn, useHandLock);
		if (useHandLock)
		{
			GLMisc.SetText(label_lockDesc, GLMisc.StringText("UIPop_Set_Text37"));
		}
		else
		{
			GLMisc.SetText(label_lockDesc, GLMisc.StringText("UIPop_Set_Text37_1"));
		}
	}

	public void CallBack_ClickHandLockOn()
	{
		SetHandLockSetting(isUse: true);
	}

	public void CallBack_ClickHandLockOff()
	{
		SetHandLockSetting(isUse: false);
	}

	public void SetHandLockSetting(bool isUse)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__UseHandLock>()?.Invoke(isUse);
		InitHandLockSetting();
	}

	public void InitDamageSetting()
	{
		int damageTextModel = Singleton<GameSettingManager>.Get().DamageTextModel;
		GLMisc.SetActive(transDamageNormal, damageTextModel == 0);
		GLMisc.SetActive(transDamageSmall, damageTextModel == 1);
		GLMisc.SetActive(transDamageClose, damageTextModel == 2);
	}

	public void CallBack_ClickDamageNormal()
	{
		SetDamageTextModel(0);
	}

	public void CallBack_ClickDamageSmall()
	{
		SetDamageTextModel(1);
	}

	public void CallBack_ClickDamageClose()
	{
		SetDamageTextModel(2);
	}

	public void SetDamageTextModel(int model)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__SetDamageModel>()?.Invoke(model);
		InitDamageSetting();
	}

	private void InitWord()
	{
		ClearWordNode();
		string[] languages = Singleton<LocalizationManager>.Get().Languages;
		if (languages != null)
		{
			for (int i = 0; i < languages.Length; i++)
			{
				if (!string.IsNullOrEmpty(languages[i]))
				{
					UINode_wordSet uINode_wordSet = UnityEngine.Object.Instantiate(uiNode_wordInst, uiGrd_localize.transform);
					GLMisc.SetActive(uINode_wordSet.gameObject, in_enable: true);
					uINode_wordSet.RefreshData(languages[i]);
					_listWords.Add(uINode_wordSet);
				}
			}
		}
		RefreshWordState();
	}

	private void RefreshWordState()
	{
		string language = Singleton<LocalizationManager>.Get().Language;
		for (int i = 0; i < _listWords.Count; i++)
		{
			_listWords.get_Item(i).RefreshState(_listWords.get_Item(i).Key == language);
		}
	}

	private void ClearWordNode()
	{
		for (int i = 0; i < _listWords.Count; i++)
		{
			UnityEngine.Object.Destroy(_listWords.get_Item(i).gameObject);
		}
		_listWords.Clear();
	}

	private void InstVoice()
	{
		ClearVoiceNode();
		string[] voices = Singleton<LocalizationManager>.Get().Voices;
		if (voices != null)
		{
			for (int i = 0; i < voices.Length; i++)
			{
				if (!string.IsNullOrEmpty(voices[i]))
				{
					WwiseAudioMgr.AudioLanguageData languageData = MonoSingleton<WwiseAudioMgr>.Get().GetLanguageData(voices[i]);
					if (languageData != null)
					{
						UINode_voiceSet uINode_voiceSet = UnityEngine.Object.Instantiate(uiNode_voiceInst, uiGrd_localize.transform);
						GLMisc.SetActive(uINode_voiceSet.gameObject, in_enable: true);
						uINode_voiceSet.RefreshData(languageData);
						_listVoices.Add(uINode_voiceSet);
					}
				}
			}
		}
		RefreshVoiceState();
	}

	private void RefreshVoiceState()
	{
		string voice = Singleton<LocalizationManager>.Get().Voice;
		for (int i = 0; i < _listVoices.Count; i++)
		{
			_listVoices.get_Item(i).RefreshState(_listVoices.get_Item(i).Key == voice);
		}
		GLMisc.SetActive(uiObj_voiceChannel, voice != "None");
		_ctrlSet.RP_SetVoiceData(SetVoiceType.Cv, _sliderVoiceChannelVoice.value);
	}

	private void ClearVoiceNode()
	{
		for (int i = 0; i < _listVoices.Count; i++)
		{
			UnityEngine.Object.Destroy(_listVoices.get_Item(i).gameObject);
		}
		_listVoices.Clear();
	}

	private void RepositionLanguage()
	{
		uiTrans_titleWord.SetAsLastSibling();
		for (int i = 0; i < _listWords.Count; i++)
		{
			_listWords.get_Item(i).transform.SetAsLastSibling();
		}
		uiTrans_titleVoice.SetAsLastSibling();
		for (int j = 0; j < _listVoices.Count; j++)
		{
			_listVoices.get_Item(j).transform.SetAsLastSibling();
		}
		uiGrd_localize.Reposition();
	}

	public void CB_ClickGotoCustom()
	{
		_ctrlSet.RP_SetCustomKeyConfig();
	}

	public void CB_ClickUserAgreement()
	{
	}

	public void CB_ClickAgreementPolicy()
	{
	}

	public void CB_back()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
