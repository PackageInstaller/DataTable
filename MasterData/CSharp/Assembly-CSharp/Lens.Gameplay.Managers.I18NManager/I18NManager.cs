using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.I18NManager.LangFinalizeRule;
using UnityEngine;
using Vuplex.WebView;

namespace Lens.Gameplay.Managers.I18NManager;

public class I18NManager : Singleton<I18NManager>
{
	private static readonly List<I18NConst.ELanguage> s_SupportedLanguages = new List<I18NConst.ELanguage>();

	private static bool s_SupportMultipleLanguages = true;

	private const string LangAssetDir = "Assets/ResourcesLang/{0}/";

	public const string LangAssetManifestPath = "Config/LangAssetManifest.bytes";

	private static Dictionary<string, string> m_ImageAtlasMap = new Dictionary<string, string>();

	private static EventAdapter<EI18NEvent> s_EventAdapter;

	private static string[] s_AssetPaths;

	private static Dictionary<string, string> s_LangAssetPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static string s_LangAssetRoot = "";

	private static HashSet<II18NTranslator> s_Translators = new HashSet<II18NTranslator>(2048);

	private static Action s_LuaConfigRefreshAction;

	public const string HXAssetManifestPath = "Config/HXAssetManifest.bytes";

	private const string HXLangAssetDir = "{0}/";

	private const string HXResourceDir = "Assets/ResourcesAssetsHX/";

	private static string s_HXLangAssetRoot = "";

	private static HXAssetManifest s_HXAssetManifest;

	private static Dictionary<string, string> s_HXPathCache;

	private bool m_initAntiHX;

	private const string AntiHXFileName = "localization.txt";

	private const string AntiHXDefaultContent = "localization = false";

	private const string AntiHXPath = "Assets/ResourcesAssetsHX/hx.txt";

	private static readonly Dictionary<HXAssetManifest.EHXFolder, string> s_hxFolderMap = new Dictionary<HXAssetManifest.EHXFolder, string>();

	private static readonly string[] s_HXLogicalPathRoots = new string[12]
	{
		"Assets/ArtsHX/", "Assets/Arts/", "ArtsHX/", "Arts/", "Assets/ResourcesAssetsHX/", "Assets/ResourcesAssets/", "ResourcesAssetsHX/", "ResourcesAssets/", "Assets/ResourcesLangHX/", "Assets/ResourcesLang/",
		"ResourcesLangHX/", "ResourcesLang/"
	};

	private static readonly string[] s_HXPhysicalPathRoots = new string[6] { "Assets/ArtsHX/", "Assets/ResourcesAssetsHX/", "Assets/ResourcesLangHX/", "ArtsHX/", "ResourcesAssetsHX/", "ResourcesLangHX/" };

	public static I18NConst.ERegion Region { get; private set; }

	public static I18NConst.ELanguage DefaultLanguage { get; private set; }

	public static I18NConst.ELanguage CurLanguage { get; private set; }

	public static string CurLanguageTag => I18NConst.LanguageEnum2Tag.get_Item(CurLanguage);

	public static IReadOnlyList<I18NConst.ELanguage> SupportedLanguages => s_SupportedLanguages;

	public static bool SupportMultipleLanguages => s_SupportMultipleLanguages;

	public static I18NConst.ELanguage CurAudioLanguage { get; private set; }

	public static string CurAudioLanguageTag => I18NConst.LanguageEnum2Tag.get_Item(CurAudioLanguage);

	public static bool AntiHXEnabled { get; private set; }

	public static void SetLanguage(I18NConst.ELanguage language)
	{
		if (CurLanguage != language)
		{
			string language2 = I18NConst.LanguageEnum2Tag.get_Item(language);
			InfoManager.SetLanguage(language2);
			Define.language = language2;
			CurLanguage = language;
			s_LangAssetRoot = $"Assets/ResourcesLang/{CurLanguageTag}/";
			s_HXLangAssetRoot = $"{CurLanguageTag}/";
			OnLanguageChange();
		}
	}

	public static void SetLanguage(string language)
	{
		if (I18NConst.LanguageTag2Enum.TryGetValue(language, out var value))
		{
			SetLanguage(value);
		}
		else
		{
			MJLog.LogError("Valid language to SetLanguage: '{0}'", language, ELogModule.I18N);
		}
	}

	public static void SetAudioLanguage(I18NConst.ELanguage language)
	{
		if (CurAudioLanguage != language)
		{
			CurAudioLanguage = language;
			PlayerPrefsUtility.SetInt(I18NConst.AudioLangPrefsKey_Region, (int)language);
			AudioManager.SetAudioLanguage(Define.audio_language = I18NConst.LanguageEnum2Tag.get_Item(language));
		}
	}

	public static void SetAudioLanguage(string language)
	{
		if (I18NConst.LanguageTag2Enum.TryGetValue(language, out var value))
		{
			SetAudioLanguage(value);
		}
		else
		{
			MJLog.LogError("Valid language to SetAudioLanguage: '{0}'", language, ELogModule.I18N);
		}
	}

	public static void SetCanvasWebViewLanguage(I18NConst.ELanguage language)
	{
		SetCanvasWebViewLanguageAsync(language).Forget();
	}

	private static async UniTaskVoid SetCanvasWebViewLanguageAsync(I18NConst.ELanguage language)
	{
		_ = 1;
		try
		{
			Task terminationTask = StandaloneWebView.TerminateBrowserProcess();
			Task timeoutTask = Task.Delay(1000);
			if (await Task.WhenAny(terminationTask, timeoutTask) != timeoutTask)
			{
				await terminationTask;
			}
		}
		catch (Exception)
		{
		}
		string commandLineArguments = "--lang=zh";
		switch (language)
		{
		case I18NConst.ELanguage.Chs:
			commandLineArguments = "--lang=zh";
			break;
		case I18NConst.ELanguage.Cht:
			commandLineArguments = "--lang=zh-HK";
			break;
		case I18NConst.ELanguage.En:
			commandLineArguments = "--lang=en";
			break;
		case I18NConst.ELanguage.Jp:
			commandLineArguments = "--lang=ja";
			break;
		case I18NConst.ELanguage.Kr:
			commandLineArguments = "--lang=ko";
			break;
		}
		StandaloneWebView.SetCommandLineArguments(commandLineArguments);
	}

	public static bool IsSupport(I18NConst.ELanguage language)
	{
		return s_SupportedLanguages.Contains(language);
	}

	public static bool IsLangAsset(string assetPath)
	{
		return ConvertAssetPath(assetPath) != assetPath;
	}

	public static string GetImageAtlasName(string assetPath)
	{
		if (m_ImageAtlasMap.TryGetValue(assetPath, out var value))
		{
			return value;
		}
		return "";
	}

	public static bool IsLangSpriteAtlas(string assetPath)
	{
		if (m_ImageAtlasMap.TryGetValue(assetPath, out var _))
		{
			return true;
		}
		return false;
	}

	public static bool TryGetI18NSpriteAtlas(string assetPath, out string atlasName)
	{
		if (_TryGetHXSpriteAtlas(assetPath, out atlasName))
		{
			return true;
		}
		bool flag = m_ImageAtlasMap.TryGetValue(assetPath, out atlasName);
		if (!flag)
		{
			flag = m_ImageAtlasMap.TryGetValue(_NormalizeHXLogicalPath(assetPath), out atlasName);
		}
		return flag;
	}

	public static string ConvertAssetPath(string assetPath)
	{
		if (string.IsNullOrEmpty(assetPath))
		{
			return assetPath;
		}
		if (_IsHXPhysicalPath(assetPath))
		{
			return assetPath;
		}
		if (s_LangAssetPaths.TryGetValue(assetPath, out var value))
		{
			if (string.IsNullOrEmpty(value))
			{
				if (_TryGetHXPath(s_HXLangAssetRoot + assetPath, out var path))
				{
					s_LangAssetPaths.set_Item(assetPath, path);
					value = path;
				}
				else
				{
					value = s_LangAssetRoot + assetPath;
					s_LangAssetPaths.set_Item(assetPath, value);
				}
			}
			return value;
		}
		if (_TryGetHXPath(assetPath, out var path2))
		{
			return path2;
		}
		return assetPath;
	}

	public static void RegisterI18NEvent(II18NTranslator translator)
	{
		if (SupportMultipleLanguages)
		{
			s_Translators.Add(translator);
		}
	}

	public static void UnregisterI18NEvent(II18NTranslator translator)
	{
		if (SupportMultipleLanguages)
		{
			s_Translators.Remove(translator);
		}
	}

	public static void RegisterI18NEvent(EI18NEvent eventEnum, IEventDispatcher<EI18NEvent>.Listener listener)
	{
		if (SupportMultipleLanguages)
		{
			s_EventAdapter?.RegisterEvent(eventEnum, listener);
		}
	}

	public static void UnregisterI18NEvent(EI18NEvent eventEnum, IEventDispatcher<EI18NEvent>.Listener listener)
	{
		if (SupportMultipleLanguages)
		{
			s_EventAdapter?.UnregisterEvent(eventEnum, listener);
		}
	}

	public static void SetLuaConfigRefreshAction(Action action)
	{
		s_LuaConfigRefreshAction = action;
	}

	private static void OnLanguageChange()
	{
		RefreshLangAssetPaths();
		Singleton<TableMgr>.p_instance?.ReloadLangTables();
		LTextStaticTextHelper.Instance.LoadStaticText();
		s_LuaConfigRefreshAction?.Invoke();
		foreach (II18NTranslator s_Translator in s_Translators)
		{
			s_Translator?.OnLanguageChange(CurLanguage);
		}
		s_EventAdapter?.Dispatch(EI18NEvent.ChangeLanguage);
	}

	public static bool IsI18NAsset(string path)
	{
		if (!IsHXAsset(path))
		{
			return IsLangAsset(path);
		}
		return true;
	}

	public static bool IsI18NSpriteAtlas(string assetPath)
	{
		if (!IsHXSpriteAtlas(assetPath))
		{
			return IsLangSpriteAtlas(assetPath);
		}
		return true;
	}

	public static ILangFinalizeRule CreateFinalizeRule(I18NConst.ELanguage curLanguage)
	{
		if (curLanguage == I18NConst.ELanguage.Kr)
		{
			return Singleton<KrFinalizeRule>.GetInstance();
		}
		return Singleton<NoneFinalizeRule>.GetInstance();
	}

	public static string FinalizeLangText(string formatted)
	{
		return formatted;
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		_InitAntiHXConfig();
		_InitHXAssetManifest();
		s_EventAdapter = EventAdapter<EI18NEvent>.CreateInstance();
		InitRegion();
		InitLanguage();
		InitLangAssetManifest();
		AzurAssets.SetConvertLangLocationFunc(ConvertAssetPath);
		LTextStaticTextHelper.Instance.LoadStaticText();
	}

	private void InitRegion()
	{
		if (I18NConst.RegionName2Enum.TryGetValue(InfoManager.Region, out var value))
		{
			Region = value;
			return;
		}
		Region = I18NConst.ERegion.Chs;
		MJLog.LogError("InfoManager.Region is valid:{0}", InfoManager.Region, ELogModule.I18N);
	}

	private void InitLanguage()
	{
		string[] supportedLanguage = AppConfigManager.SupportedLanguage;
		foreach (string text in supportedLanguage)
		{
			if (I18NConst.LanguageTag2Enum.TryGetValue(text, out var value))
			{
				s_SupportedLanguages.Add(value);
			}
			else
			{
				MJLog.LogError("AppConfigManager.SupportedLanguage is valid:{0}", text, ELogModule.I18N);
			}
		}
		s_SupportMultipleLanguages = s_SupportedLanguages.Count > 1;
		if (I18NConst.LanguageTag2Enum.TryGetValue(AppConfigManager.Language, out var value2))
		{
			DefaultLanguage = value2;
		}
		else
		{
			DefaultLanguage = s_SupportedLanguages.get_Item(0);
			MJLog.LogError("InfoManager.Language is valid:{0}", AppConfigManager.Language, ELogModule.I18N);
		}
		if (I18NConst.LanguageTag2Enum.TryGetValue(InfoManager.Language, out var _))
		{
			CurLanguage = value2;
		}
		else
		{
			CurLanguage = DefaultLanguage;
			MJLog.LogError("InfoManager.Language is valid:{0}", InfoManager.Language, ELogModule.I18N);
		}
		SetCanvasWebViewLanguage(CurLanguage);
		s_LangAssetRoot = $"Assets/ResourcesLang/{CurLanguageTag}/";
		s_HXLangAssetRoot = $"{CurLanguageTag}/";
	}

	private void InitLangAssetManifest()
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>("Config/LangAssetManifest.bytes", EAssetOperationModule.UI);
		LangAssetManifest langAssetManifest = LangAssetManifest.DeserializeFromBinary(assetOperation.GetAsset<TextAsset>().bytes);
		s_AssetPaths = langAssetManifest.AssetList;
		m_ImageAtlasMap = langAssetManifest.ImageAtlasMap;
		s_LangAssetPaths = new Dictionary<string, string>(langAssetManifest.AssetList.Length, StringComparer.OrdinalIgnoreCase);
		RefreshLangAssetPaths();
		assetOperation.Dispose();
	}

	private static void RefreshLangAssetPaths()
	{
		s_LangAssetPaths.Clear();
		string[] array = s_AssetPaths;
		foreach (string key in array)
		{
			s_LangAssetPaths.Add(key, "");
		}
	}

	public void GMSetLocalizationValue(bool enabled)
	{
	}

	public static bool IsHXAsset(string path)
	{
		string manifestPath;
		HXAssetManifest.EHXFolder folderType;
		return _TryGetHXAssetEntry(path, out manifestPath, out folderType);
	}

	public static bool IsHXSpriteAtlas(string assetPath)
	{
		string atlasName;
		return _TryGetHXSpriteAtlas(assetPath, out atlasName);
	}

	private static bool _TryGetHXSpriteAtlas(string assetPath, out string atlasName)
	{
		atlasName = string.Empty;
		Dictionary<string, string> dictionary = s_HXAssetManifest?.ImageAtlasMap;
		if (string.IsNullOrEmpty(assetPath) || dictionary == null)
		{
			return false;
		}
		string key = _NormalizeHXLogicalPath(assetPath);
		return dictionary.TryGetValue(key, out atlasName);
	}

	private void _InitAntiHXConfig()
	{
		if (m_initAntiHX)
		{
			return;
		}
		try
		{
			AntiHXEnabled = !AzurAssets.IsNeedDownloadFromRemote("Assets/ResourcesAssetsHX/hx.txt");
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex, ELogModule.Asset);
			AntiHXEnabled = false;
		}
		finally
		{
			m_initAntiHX = true;
		}
	}

	private void _InitHXAssetManifest()
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>("Config/HXAssetManifest.bytes", EAssetOperationModule.UI);
		TextAsset asset = assetOperation.GetAsset<TextAsset>();
		if (asset == null)
		{
			s_HXAssetManifest = new HXAssetManifest();
			s_HXPathCache = new Dictionary<string, string>();
			return;
		}
		s_HXAssetManifest = HXAssetManifest.DeserializeFromBinary(asset.bytes);
		s_HXPathCache = new Dictionary<string, string>(s_HXAssetManifest.AssetMap.Count, StringComparer.OrdinalIgnoreCase);
		s_hxFolderMap.Clear();
		s_hxFolderMap.Add(HXAssetManifest.EHXFolder.ArtsHX, "Assets/ArtsHX/");
		s_hxFolderMap.Add(HXAssetManifest.EHXFolder.ResourcesAssetsHX, "Assets/ResourcesAssetsHX/");
		s_hxFolderMap.Add(HXAssetManifest.EHXFolder.ResourcesLangHX, "Assets/ResourcesLangHX/");
		_RefreshHXAssetPaths();
		assetOperation.Dispose();
	}

	private void _RefreshHXAssetPaths()
	{
		s_HXPathCache.Clear();
		foreach (string key in s_HXAssetManifest.AssetMap.Keys)
		{
			s_HXPathCache.Add(key, "");
		}
	}

	private bool _ParseLocalizationValue(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return false;
		}
		string[] array = content.Split('=');
		if (array.Length != 2)
		{
			return false;
		}
		string text = array[0].Trim().ToLower();
		string text2 = array[1].Trim().ToLower();
		if (text != "localization")
		{
			return false;
		}
		return text2 == "true";
	}

	private static bool _TryGetHXPath(string assetPath, out string path)
	{
		if (!AntiHXEnabled || string.IsNullOrEmpty(assetPath) || s_HXAssetManifest == null)
		{
			path = string.Empty;
			return false;
		}
		if (s_HXPathCache.TryGetValue(assetPath, out path) && !string.IsNullOrEmpty(path))
		{
			return true;
		}
		string text = _NormalizeHXLogicalPath(assetPath);
		if (!string.Equals(text, assetPath, StringComparison.OrdinalIgnoreCase) && s_HXPathCache.TryGetValue(text, out path) && !string.IsNullOrEmpty(path))
		{
			s_HXPathCache.set_Item(assetPath, path);
			return true;
		}
		if (!_TryGetHXAssetEntry(assetPath, out var manifestPath, out var folderType))
		{
			return false;
		}
		if (!s_hxFolderMap.TryGetValue(folderType, out var value))
		{
			return false;
		}
		path = value + manifestPath;
		path = (AzurAssets.CheckLocationValid(path) ? path : assetPath);
		s_HXPathCache.set_Item(assetPath, path);
		if (!s_HXPathCache.ContainsKey(manifestPath))
		{
			s_HXPathCache.set_Item(manifestPath, path);
		}
		return true;
	}

	private static bool _TryGetHXAssetEntry(string assetPath, out string manifestPath, out HXAssetManifest.EHXFolder folderType)
	{
		manifestPath = _NormalizeHXLogicalPath(assetPath);
		folderType = (HXAssetManifest.EHXFolder)0;
		if (!string.IsNullOrEmpty(assetPath) && s_HXAssetManifest?.AssetMap != null)
		{
			return s_HXAssetManifest.AssetMap.TryGetValue(manifestPath, out folderType);
		}
		return false;
	}

	private static string _NormalizeHXLogicalPath(string assetPath)
	{
		if (string.IsNullOrEmpty(assetPath))
		{
			return assetPath;
		}
		string text = assetPath.Replace('\\', '/');
		for (int i = 0; i < s_HXLogicalPathRoots.Length; i++)
		{
			string text2 = s_HXLogicalPathRoots[i];
			if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
			{
				return text.Substring(text2.Length);
			}
		}
		return text;
	}

	private static bool _IsHXPhysicalPath(string assetPath)
	{
		string text = assetPath.Replace('\\', '/');
		for (int i = 0; i < s_HXPhysicalPathRoots.Length; i++)
		{
			if (text.StartsWith(s_HXPhysicalPathRoots[i], StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static string _ConvertToHXPath(string assetPath, bool isLang)
	{
		if (!AntiHXEnabled || string.IsNullOrEmpty(assetPath))
		{
			return assetPath;
		}
		if (s_HXPathCache.TryGetValue(assetPath, out var value))
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value;
			}
			string text = _BuildHXPath(assetPath, isLang);
			if (!string.IsNullOrEmpty(text) && AzurAssets.CheckLocationValid(text))
			{
				s_HXPathCache.set_Item(assetPath, text);
				return text;
			}
			text = (isLang ? (s_LangAssetRoot + text) : assetPath);
			s_HXPathCache.set_Item(assetPath, text);
			return text;
		}
		return assetPath;
	}

	private static string _BuildHXPath(string assetPath, bool isLang)
	{
		if (!isLang)
		{
			return "Assets/ResourcesAssetsHX/" + assetPath;
		}
		return s_HXLangAssetRoot + assetPath;
	}
}
