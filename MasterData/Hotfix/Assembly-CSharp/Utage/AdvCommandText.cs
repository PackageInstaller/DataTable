using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Utage;

public class AdvCommandText : AdvCommand, IAdvInitOnCreateEntity
{
	private string noGrayOutLabels;

	private string viceSpeakerLabels;

	private List<string> viceSpeakerList;

	public bool IsNew { get; private set; }

	public bool IsPageEnd { get; private set; }

	public bool IsNextBr { get; private set; }

	public string ShowLabel { get; private set; }

	public string CharacterLabel { get; private set; }

	public List<string> NoGrayOutLabels => noGrayOutLabels.Split(',').ToList();

	public List<string> ViceSpeakerLabels => viceSpeakerList;

	public float FadeOutTime { get; private set; }

	public float TextFadeTime { get; private set; }

	public AdvPageControllerType PageCtrlType { get; private set; }

	public AssetFile VoiceFile { get; private set; }

	private AdvScenarioPageData PageData { get; set; }

	private int IndexPageData { get; set; }

	public AdvCommandText(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		InitVoiceFile(dataManager);
		if (!string.IsNullOrEmpty(ParseCellOptional(AdvColumnName.Command, "")))
		{
			ShowLabel = ParseCellOptional(AdvColumnName.Arg1, "");
			CharacterLabel = ParseCellOptional(AdvColumnName.Arg2, "");
			noGrayOutLabels = ParseCellOptional(AdvColumnName.Arg3, "");
			viceSpeakerLabels = ParseCellOptional(AdvColumnName.Arg4, "");
			if (!string.IsNullOrWhiteSpace(viceSpeakerLabels))
			{
				viceSpeakerList = viceSpeakerLabels.Split(',').ToList();
			}
			IsNew = true;
		}
		else
		{
			IsNew = false;
		}
		PageCtrlType = ParseCellOptional(AdvColumnName.PageCtrl, AdvPageControllerType.InputBrPage);
		IsNextBr = AdvPageController.IsBrType(PageCtrlType);
		IsPageEnd = AdvPageController.IsPageEndType(PageCtrlType);
		FadeOutTime = ParseCellOptional(AdvColumnName.Arg7, 0.5f);
		TextFadeTime = ParseCellOptional(AdvColumnName.Arg8, FadeOutTime - 0.2f);
		if (AdvCommand.IsEditorErrorCheck)
		{
			TextData textData = new TextData(ParseCellLocalizedText());
			if (!string.IsNullOrEmpty(textData.ErrorMsg))
			{
				Debug.LogError(ToErrorString(textData.ErrorMsg));
			}
		}
	}

	public override void InitFromPageData(AdvScenarioPageData pageData)
	{
		PageData = pageData;
		IndexPageData = PageData.TextDataList.Count;
		PageData.AddTextData(this);
		PageData.InitMessageWindowName(this, ParseCellOptional(AdvColumnName.WindowType, ""));
	}

	public void InitOnCreateEntity(AdvCommand original)
	{
		AdvCommandText advCommandText = original as AdvCommandText;
		PageData = advCommandText.PageData;
		PageData.ChangeTextDataOnCreateEntity(advCommandText.IndexPageData, this);
	}

	public override void DoCommand(AdvEngine engine)
	{
		string showLabel = ShowLabel;
		if (long.TryParse(ShowLabel, out var result))
		{
			LLFBLBLFAAI dataById = LKPKEOCIFAI.AENIHOLPBII.GetDataById(result, ignoreEmpty: true);
			if (dataById != null)
			{
				if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1 && !string.IsNullOrEmpty(dataById.GHNHBKIJIMM.EFBNCCHMFCE.Trim()))
				{
					ShowLabel = dataById.GHNHBKIJIMM.EFBNCCHMFCE;
				}
				else
				{
					ShowLabel = dataById.HNDLKEIBMHO.EFBNCCHMFCE;
				}
			}
		}
		if (IsEmptyCell(AdvColumnName.Arg1))
		{
			engine.Page.CharacterInfo = null;
		}
		else if (engine.Page.CharacterInfo != null && engine.Page.CharacterInfo.Label != showLabel && !string.IsNullOrEmpty(CharacterLabel) && engine.Page.CharacterInfo.Label != CharacterLabel)
		{
			engine.Page.CharacterInfo = null;
		}
		if (VoiceFile != null && (!engine.Page.CheckSkip() || !engine.Config.SkipVoiceAndSe))
		{
			engine.SoundManager.PlayVoice(CharacterLabel, VoiceFile, 0f, FadeOutTime);
			engine.SoundManager.SetVoiceOtherSpeaker(CharacterLabel, viceSpeakerList);
		}
		engine.Page.UpdatePageTextData(this);
		if (!string.IsNullOrWhiteSpace(viceSpeakerLabels))
		{
			LoggerHelper.Info("viceSpeakerLabels=" + viceSpeakerLabels + " viceSpeakerList=[" + string.Join(",", viceSpeakerList) + "]");
		}
	}

	public override bool Wait(AdvEngine engine)
	{
		engine.SoundManager.IsPlayingVoice(CharacterLabel);
		if (engine.Config.IsAutoBrPage)
		{
			if (!engine.SoundManager.IsPlayingVoice(CharacterLabel))
			{
				return engine.Page.IsWaitTextCommand;
			}
			return true;
		}
		return engine.Page.IsWaitTextCommand;
	}

	public override void OnChangeLanguage(AdvEngine engine)
	{
		if (!LanguageManagerBase.Instance.IgnoreLocalizeVoice)
		{
			InitVoiceFile(engine.DataManager.SettingDataManager);
		}
	}

	protected virtual void InitVoiceFile(AdvSettingDataManager dataManager)
	{
		string text = ParseCellOptional(AdvColumnName.Voice, "");
		if (!string.IsNullOrEmpty(text))
		{
			VoiceFile = ParseVoiceSub(dataManager, text);
		}
	}

	public override bool IsTypePage()
	{
		return true;
	}

	public override bool IsTypePageEnd()
	{
		return IsPageEnd;
	}
}
