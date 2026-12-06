using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace App.GameLogic.Controller;

public class Ctrl_Set : UIController<EmptyModel>
{
	private Dictionary<GraphicProfile.QualityLevel, GraphicProfile.QualitySetting> graphicSetDataDic = new Dictionary<GraphicProfile.QualityLevel, GraphicProfile.QualitySetting>();

	private GraphicProfile.QualityLevel _targetGraphicLevel;

	private readonly List<GraphicProfile.QualityLevel> ShowLevelList = new List<GraphicProfile.QualityLevel>
	{
		GraphicProfile.QualityLevel.Eco,
		GraphicProfile.QualityLevel.Low,
		GraphicProfile.QualityLevel.Middle,
		GraphicProfile.QualityLevel.High,
		GraphicProfile.QualityLevel.Custom
	};

	private readonly List<GraphicProfile.QualityLevel> RecommendLevelList = new List<GraphicProfile.QualityLevel>
	{
		GraphicProfile.QualityLevel.Eco,
		GraphicProfile.QualityLevel.Low,
		GraphicProfile.QualityLevel.Middle,
		GraphicProfile.QualityLevel.High
	};

	public GraphicProfile.QualityLevel GraphicLevel => _targetGraphicLevel;

	public int ShowIndex => ShowLevelList.IndexOf(GraphicLevel);

	public int RecommendGraphicIndex => RecommendLevelList.IndexOf(MonoSingleton<RenderMgr>.Get().RecommendGraphicLevel);

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Set_SwitchLanguage>(CallBack_SwitchLanguage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Set_SwitchVoice>(CallBack_SwitchVoice);
		Singleton<SignalManager>.Get().Subscribe<Signal_Set_DownloadVoice>(CallBack_DownloadVoice);
		InitQualityData();
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Set_SwitchLanguage>(CallBack_SwitchLanguage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Set_SwitchVoice>(CallBack_SwitchVoice);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Set_DownloadVoice>(CallBack_DownloadVoice);
	}

	public void RP_InitDatas()
	{
		RefreshControlData();
		RefreshVoiceData();
	}

	public void ChangeGraphicLevel(int showIndex)
	{
		GraphicProfile.QualityLevel qualityLevel = ShowLevelList.get_Item(showIndex);
		if (qualityLevel != _targetGraphicLevel && graphicSetDataDic.ContainsKey(qualityLevel))
		{
			_targetGraphicLevel = qualityLevel;
		}
	}

	public void ApplyGraphicSetting()
	{
		if (_targetGraphicLevel == GraphicProfile.QualityLevel.Custom)
		{
			GraphicProfile.QualitySetting customQualitySetting = MonoSingleton<RenderMgr>.Get().GetCustomQualitySetting();
			GraphicProfile.QualitySetting graphicSetData = GetGraphicSetData();
			bool flag = _targetGraphicLevel != Singleton<GameSettingManager>.Get().CurrentGraphicQuality;
			if (customQualitySetting.resolution != graphicSetData.resolution)
			{
				customQualitySetting.resolution = graphicSetData.resolution;
				flag = true;
			}
			if (customQualitySetting.effectLevel != graphicSetData.effectLevel)
			{
				customQualitySetting.effectLevel = graphicSetData.effectLevel;
				flag = true;
			}
			if (customQualitySetting.msaa != graphicSetData.msaa)
			{
				customQualitySetting.msaa = graphicSetData.msaa;
				flag = true;
			}
			if (customQualitySetting.paa != graphicSetData.paa)
			{
				customQualitySetting.paa = graphicSetData.paa;
				flag = true;
			}
			if (customQualitySetting.hdr != graphicSetData.hdr)
			{
				customQualitySetting.hdr = graphicSetData.hdr;
				flag = true;
			}
			if (customQualitySetting.highFrameRate != graphicSetData.highFrameRate)
			{
				customQualitySetting.highFrameRate = graphicSetData.highFrameRate;
				flag = true;
			}
			if (!flag)
			{
				return;
			}
		}
		else if (Singleton<GameSettingManager>.Get().CurrentGraphicQuality == _targetGraphicLevel)
		{
			return;
		}
		Singleton<SignalManager>.Get().Find<Signal_Setting__GraphicLevelChange>()?.Invoke(_targetGraphicLevel);
	}

	public GraphicProfile.QualitySetting GetGraphicSetData()
	{
		return graphicSetDataDic.get_Item(GraphicLevel);
	}

	public GraphicProfile.QualitySetting CoverCustomData()
	{
		if (GraphicLevel != GraphicProfile.QualityLevel.Custom)
		{
			GraphicProfile.QualitySetting qualitySetting = graphicSetDataDic.get_Item(GraphicProfile.QualityLevel.Custom);
			GraphicProfile.QualitySetting graphicSetData = GetGraphicSetData();
			qualitySetting.resolution = graphicSetData.resolution;
			qualitySetting.effectLevel = graphicSetData.effectLevel;
			qualitySetting.msaa = graphicSetData.msaa;
			qualitySetting.paa = graphicSetData.paa;
			qualitySetting.hdr = graphicSetData.hdr;
			qualitySetting.highFrameRate = graphicSetData.highFrameRate;
		}
		return graphicSetDataDic.get_Item(GraphicProfile.QualityLevel.Custom);
	}

	private void InitQualityData()
	{
		if (graphicSetDataDic.Count == 0)
		{
			_targetGraphicLevel = Singleton<GameSettingManager>.Get().CurrentGraphicQuality;
			RenderMgr renderMgr = MonoSingleton<RenderMgr>.Get();
			graphicSetDataDic.Add(GraphicProfile.QualityLevel.Eco, renderMgr.GetDefinedQualitySetting(GraphicProfile.QualityLevel.Eco));
			graphicSetDataDic.Add(GraphicProfile.QualityLevel.Low, renderMgr.GetDefinedQualitySetting(GraphicProfile.QualityLevel.Low));
			graphicSetDataDic.Add(GraphicProfile.QualityLevel.Middle, renderMgr.GetDefinedQualitySetting(GraphicProfile.QualityLevel.Middle));
			graphicSetDataDic.Add(GraphicProfile.QualityLevel.High, renderMgr.GetDefinedQualitySetting(GraphicProfile.QualityLevel.High));
			graphicSetDataDic.Add(GraphicProfile.QualityLevel.Custom, new GraphicProfile.QualitySetting(renderMgr.GetCustomQualitySetting()));
		}
	}

	private void RefreshControlData()
	{
		int handMode = Singleton<GameSettingManager>.Get().HandMode;
		Singleton<SignalManager>.Get().Find<Signal_Set_ChangeControlMode>()?.Invoke(handMode);
	}

	public void SetControlData(int ctrlIndex)
	{
		Singleton<SignalManager>.Get().Find<Signal_Setting__HandModeChange>()?.Invoke(ctrlIndex);
	}

	private void RefreshVoiceData()
	{
		GameSettingManager gameSettingManager = Singleton<GameSettingManager>.Get();
		float bGMVol = gameSettingManager.BGMVol;
		float voiceChannelVol = gameSettingManager.VoiceChannelVol;
		float uIChannelVol = gameSettingManager.UIChannelVol;
		float normalChannelVol = gameSettingManager.NormalChannelVol;
		bool mainVolMute = gameSettingManager.MainVolMute;
		Singleton<SignalManager>.Get().Find<Signal_Set_ChangeVoiceMode>()?.Invoke(bGMVol, voiceChannelVol, uIChannelVol, normalChannelVol, mainVolMute);
	}

	public void RP_SetVoiceData(SetVoiceType setVoiceType, float inValue)
	{
		switch (setVoiceType)
		{
		case SetVoiceType.BGM:
			Singleton<SignalManager>.Get().Find<Signal_Setting__BGMVolChange>()?.Invoke(inValue);
			break;
		case SetVoiceType.Cv:
			Singleton<SignalManager>.Get().Find<Signal_Setting__AudioChannelVolChange>()?.Invoke("Bus_Voice", inValue);
			break;
		case SetVoiceType.UIVol:
			Singleton<SignalManager>.Get().Find<Signal_Setting__AudioChannelVolChange>()?.Invoke("Bus_UI", inValue);
			break;
		default:
			Singleton<SignalManager>.Get().Find<Signal_Setting__AudioChannelVolChange>()?.Invoke("Bus_Sound", inValue);
			Singleton<SignalManager>.Get().Find<Signal_Setting__AudioChannelVolChange>()?.Invoke("Bus_UI", inValue);
			break;
		}
	}

	public void RP_SetVoiceSilent()
	{
		bool mainVolMute = Singleton<GameSettingManager>.Get().MainVolMute;
		Singleton<SignalManager>.Get().Find<Signal_Setting__MainVolMute>()?.Invoke(!mainVolMute);
		RefreshVoiceData();
	}

	public void RP_ResetVoiceData()
	{
		if (Singleton<GameSettingManager>.Get().MainVolMute)
		{
			RP_SetVoiceSilent();
		}
		for (int i = 0; i < 4; i++)
		{
			RP_SetVoiceData((SetVoiceType)i, 1f);
		}
		RefreshVoiceData();
	}

	public void RP_SetCustomKeyConfig()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CustomKey });
	}

	private void CallBack_SwitchLanguage(string language)
	{
		if (!(Singleton<LocalizationManager>.Get().Language == language))
		{
			CommonUI.ShowCommonTips(string.Format(Localization.Get("UI_Localize_SwitchTo"), Localization.Get(UINode_wordSet.UI_LOCALIZE_KEY + language)), Localization.Get("UI_LocalizeWord_Switch"), () =>
			{
				Singleton<LocalizationManager>.Get().SwitchLanguage(language);
			}, null, clickSpace: false);
		}
	}

	private void CallBack_SwitchVoice(string voice)
	{
		if (!(Singleton<LocalizationManager>.Get().Voice == voice))
		{
			CommonUI.ShowCommonTips(string.Format(Localization.Get("UI_Localize_SwitchTo"), Localization.Get(UINode_voiceSet.UI_LOCALIZE_KEY + voice)), Localization.Get("UI_LocalizeVoice_Switch"), () =>
			{
				Singleton<LocalizationManager>.Get().SwitchVoice(voice);
			}, null, clickSpace: false);
		}
	}

	private void CallBack_DownloadVoice(string voice, string size)
	{
		CommonUI.ShowCommonTips(string.Format(Localization.Get("UI_Localize_DownloadTip"), Localization.Get(UINode_voiceSet.UI_LOCALIZE_KEY + voice), size), Localization.Get("UI_Localize_Download"), () =>
		{
			CommonUI.ShowDowloadTip(string.Empty, () =>
			{
				MonoSingleton<WwiseAudioMgr>.Get().CancelAudioLanguageUpdate(voice);
			});
			MonoSingleton<WwiseAudioMgr>.Get().DownloadAudioLanguage(voice, (WwiseAudioMgr.AudioLanguageData voiceData) =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DownloadTip });
				Singleton<LocalizationManager>.Get().SwitchVoice(voiceData.Language);
			});
		}, null, clickSpace: false);
	}
}
