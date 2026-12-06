using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace Utage;

public abstract class AdvCommand
{
	private static bool isEditorErrorCheck;

	private List<AssetFile> loadFileList;

	public static bool IsEditorErrorCheck
	{
		get
		{
			return isEditorErrorCheck;
		}
		set
		{
			isEditorErrorCheck = value;
		}
	}

	public static bool IsEditorErrorCheckWaitType { get; set; }

	public StringGridRow RowData { get; set; }

	internal AdvEntityData EntityData { get; set; }

	internal string Id { get; set; }

	public bool IsEntityType => EntityData != null;

	public List<AssetFile> LoadFileList => loadFileList;

	public AdvScenarioThread CurrentTread { get; set; }

	public virtual bool IsIfCommand
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected AdvCommand(StringGridRow row)
	{
		RowData = row;
	}

	public virtual string[] GetJumpLabels()
	{
		/*Error: Read out of bounds.*/;
	}

	public bool IsExistLoadFile()
	{
		if (loadFileList != null)
		{
			return loadFileList.Count > 0;
		}
		return false;
	}

	public AssetFile AddLoadFile(string path, IAssetFileSettingData settingData)
	{
		if (IsEntityType)
		{
			return null;
		}
		return AddLoadFileSub(AssetFileManager.GetFileCreateIfMissing(path, settingData));
	}

	public void AddLoadGraphic(AdvGraphicInfoList graphic)
	{
		if (graphic == null)
		{
			Debug.LogError("graphic数据为空，请检查数据配置！");
			return;
		}
		foreach (AdvGraphicInfo info in graphic.InfoList)
		{
			AddLoadGraphic(info);
		}
	}

	public void AddLoadGraphic(AdvGraphicInfo graphic)
	{
		if (graphic == null || IsEntityType)
		{
			return;
		}
		AddLoadFileSub(graphic.File);
		if (graphic.SettingData is AdvCharacterSettingData)
		{
			AdvCharacterSettingData advCharacterSettingData = graphic.SettingData as AdvCharacterSettingData;
			if (advCharacterSettingData.Icon != null && advCharacterSettingData.Icon.File != null)
			{
				AddLoadFileSub(advCharacterSettingData.Icon.File);
			}
		}
	}

	public void AddLoadFile(AssetFile file)
	{
		if (!IsEntityType)
		{
			AddLoadFileSub(file);
		}
	}

	private AssetFile AddLoadFileSub(AssetFile file)
	{
		if (loadFileList == null)
		{
			loadFileList = new List<AssetFile>();
		}
		if (file == null)
		{
			if (!IsEditorErrorCheck)
			{
				Debug.LogError("file is not found");
			}
		}
		else
		{
			loadFileList.Add(file);
		}
		return file;
	}

	public void Download(AdvDataManager dataManager)
	{
		if (loadFileList == null)
		{
			return;
		}
		foreach (AssetFile loadFile in loadFileList)
		{
			AssetFileManager.Download(loadFile);
		}
	}

	public void Load()
	{
		if (loadFileList == null)
		{
			return;
		}
		foreach (AssetFile loadFile in loadFileList)
		{
			AssetFileManager.Load(loadFile, this);
		}
	}

	public bool IsLoadEnd()
	{
		if (loadFileList != null)
		{
			foreach (AssetFile loadFile in loadFileList)
			{
				if (!loadFile.IsLoadEnd)
				{
					return false;
				}
			}
		}
		return true;
	}

	public abstract void DoCommand(AdvEngine engine);

	public string ParseTextOptional(AdvColumnName name, string defaultVal)
	{
		string text = ParseCellOptional(name, defaultVal);
		if (long.TryParse(text, out var result))
		{
			LLFBLBLFAAI dataById = LKPKEOCIFAI.AENIHOLPBII.GetDataById(result, ignoreEmpty: true);
			if (dataById != null)
			{
				text = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1 || string.IsNullOrEmpty(dataById.GHNHBKIJIMM.EFBNCCHMFCE.Trim())) ? dataById.HNDLKEIBMHO.EFBNCCHMFCE : dataById.GHNHBKIJIMM.EFBNCCHMFCE);
			}
		}
		return text;
	}

	public void Unload()
	{
		if (loadFileList == null)
		{
			return;
		}
		foreach (AssetFile loadFile in loadFileList)
		{
			loadFile.Unuse(this);
		}
	}

	public virtual bool Wait(AdvEngine engine)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual bool IsTypePage()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual bool IsTypePageEnd()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void InitFromPageData(AdvScenarioPageData pageData)
	{
	}

	public virtual string[] GetExtraCommandIdArray(AdvCommand next)
	{
		/*Error: Read out of bounds.*/;
	}

	public virtual void OnChangeLanguage(AdvEngine engine)
	{
	}

	public string ToErrorString(string msg)
	{
		return RowData.ToErrorString(msg);
	}

	public bool IsEmptyCell(AdvColumnName name)
	{
		return IsEmptyCell(name.QuickToString());
	}

	public bool IsEmptyCell(string name)
	{
		return RowData.IsEmptyCell(name);
	}

	public T ParseCell<T>(AdvColumnName name)
	{
		return ParseCell<T>(name.QuickToString());
	}

	public T ParseCell<T>(string name)
	{
		return RowData.ParseCell<T>(name);
	}

	public T ParseCellOptional<T>(AdvColumnName name, T defaultVal)
	{
		return ParseCellOptional(name.QuickToString(), defaultVal);
	}

	public T ParseCellOptional<T>(string name, T defaultVal)
	{
		return RowData.ParseCellOptional(name, defaultVal);
	}

	public bool TryParseCell<T>(AdvColumnName name, out T val)
	{
		return TryParseCell<T>(name.QuickToString(), out val);
	}

	public bool TryParseCell<T>(string name, out T val)
	{
		return RowData.TryParseCell<T>(name, out val);
	}

	public T[] ParseCellArray<T>(AdvColumnName name)
	{
		return ParseCellArray<T>(name.QuickToString());
	}

	public T[] ParseCellArray<T>(string name)
	{
		return RowData.ParseCellArray<T>(name);
	}

	public T[] ParseCellOptionalArray<T>(AdvColumnName name, T[] defaultArray)
	{
		return ParseCellOptionalArray(name.QuickToString(), defaultArray);
	}

	public T[] ParseCellOptionalArray<T>(string name, T[] defaultArray)
	{
		return RowData.ParseCellOptionalArray(name, defaultArray);
	}

	public bool TryParseCellArray<T>(AdvColumnName name, out T[] array)
	{
		return TryParseCellArray<T>(name.QuickToString(), out array);
	}

	public bool TryParseCellArray<T>(string name, out T[] array)
	{
		return RowData.TryParseCellArray<T>(name, out array);
	}

	public T? ParseCellOptionalNull<T>(AdvColumnName name) where T : struct
	{
		return ParseCellOptionalNull<T>(name.QuickToString());
	}

	public T? ParseCellOptionalNull<T>(string name) where T : struct
	{
		if (IsEmptyCell(name))
		{
			return null;
		}
		return RowData.ParseCell<T>(name);
	}

	public string ParseCellLocalizedText()
	{
		string text = ParseCellLocalized(AdvColumnName.Text.QuickToString());
		if (LanguageManagerBase.Instance != null && LanguageManagerBase.Instance.TryLocalizeText(text, out var text2))
		{
			if (Singleton<AccountNetCmdHandler>.Instance != null && Singleton<AccountNetCmdHandler>.Instance.IsLogin())
			{
				return text2.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n");
			}
			return text2.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n");
		}
		return text;
	}

	public string ParseCellContent()
	{
		string text = ParseCellLocalizedText();
		if (long.TryParse(text, out var result))
		{
			LLFBLBLFAAI dataById = LKPKEOCIFAI.AENIHOLPBII.GetDataById(result);
			if (dataById != null)
			{
				text = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1 || string.IsNullOrEmpty(dataById.GHNHBKIJIMM.EFBNCCHMFCE.Trim())) ? dataById.HNDLKEIBMHO.EFBNCCHMFCE : dataById.GHNHBKIJIMM.EFBNCCHMFCE);
			}
		}
		return text;
	}

	public string ParseCellLocalized(string defaultColumnName)
	{
		return AdvParser.ParseCellLocalizedText(RowData, defaultColumnName);
	}

	public bool CheckSkipPage()
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (instance == null)
		{
			return false;
		}
		return instance.CheckSkipPage(RowData, AdvColumnName.Text.QuickToString());
	}

	public bool CheckSkipByLocalize()
	{
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (instance == null)
		{
			return false;
		}
		return instance.CheckSkipByLocalize(RowData, AdvColumnName.Text.QuickToString());
	}

	public virtual string ParseScenarioLabel(AdvColumnName name)
	{
		if (!AdvCommandParser.TryParseScenarioLabel(RowData, name, out var scenarioLabel))
		{
			Debug.LogError(ToErrorString(LanguageAdvErrorMsg.LocalizeTextFormat(AdvErrorMsg.NotScenarioLabel, ParseCell<string>(name))));
		}
		return scenarioLabel;
	}

	protected AssetFile ParseVoiceSub(AdvSettingDataManager dataManager, string voiceName)
	{
		AssetFile result = null;
		if (!AssetFileManager.IsEditorErrorCheck)
		{
			result = AddLoadFile(dataManager.BootSetting.GetLocalizeVoiceFilePath(voiceName), new AdvVoiceSetting(RowData));
		}
		else
		{
			foreach (string allLocalizeVoiceFilePath in dataManager.BootSetting.GetAllLocalizeVoiceFilePathList(voiceName))
			{
				result = AddLoadFile(allLocalizeVoiceFilePath, new AdvVoiceSetting(RowData));
			}
		}
		return result;
	}
}
