using System;
using System.Collections.Generic;
using System.Globalization;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.UI;
using Naninovel;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class LocalizationManager : IDisposable
{
	public static readonly string LOCALIZATION_TEXTURE_PATH = "UI/LocalizeRes/texture/";

	public static readonly string LOCALIZATION_SPRITE_PATH = "UI/LocalizeRes/sprite/";

	private bool _initialized;

	public string Language;

	public string Voice;

	public string[] Languages;

	public string[] Voices;

	public string DefaultLanguage;

	public string DefaultVoice;

	private GameData_Language languageData;

	private string _texturePath = string.Empty;

	private string _spritePath = string.Empty;

	private Dictionary<string, string> _dictLocalizationTexture = new Dictionary<string, string>();

	private Dictionary<string, string> _dictLocalizationSprite = new Dictionary<string, string>();

	public string TexturePath => _texturePath;

	public string SpritePath => _spritePath;

	public Dictionary<string, string> LocalizationTextures => _dictLocalizationTexture;

	public Dictionary<string, string> LocalizationSprites => _dictLocalizationSprite;

	public bool Initialized => _initialized;

	public int LanguageIndex => ArrayUtils.IndexOf(Languages, Language);

	public int VoiceIndex => ArrayUtils.IndexOf(Voices, Voice);

	public bool LanguageValid(string language)
	{
		return Array.IndexOf(Languages, language) >= 0;
	}

	public bool VoiceValid(string Voice)
	{
		return Array.IndexOf(Voices, Voice) >= 0;
	}

	private LocalizationManager()
	{
		string key = "localize_lan";
		string key2 = "localize_voice";
		if (PlayerPrefs.HasKey(key))
		{
			DefaultLanguage = PlayerPrefs.GetString(key);
		}
		else
		{
			DefaultLanguage = CultureInfo.CurrentCulture.Name;
		}
		if (PlayerPrefs.HasKey(key2))
		{
			DefaultVoice = PlayerPrefs.GetString(key2);
		}
		else
		{
			DefaultVoice = CultureInfo.CurrentCulture.Name;
		}
		Language = DefaultLanguage;
		Voice = DefaultVoice;
		Languages = new string[1] { DefaultLanguage };
		Voices = new string[1] { DefaultVoice };
	}

	public void Save()
	{
		PlayerPrefs.SetString("localize_lan", Language);
		PlayerPrefs.SetString("localize_voice", Voice);
	}

	public void Init(int csvId = 0)
	{
		languageData = Singleton<DataHub>.Get().GetData<GameData_Language>(csvId);
		if (languageData == null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_Language> dataList);
			foreach (GameData_Language item in dataList)
			{
				if (item.language_default == DefaultLanguage)
				{
					languageData = item;
					break;
				}
			}
			if (languageData == null)
			{
				languageData = dataList.get_Item(0);
			}
		}
		Languages = languageData.language_range.Split("|");
		Voices = languageData.voice_range.Split("|");
		DefaultLanguage = languageData.language_default;
		DefaultVoice = languageData.voice_default;
		_dictLocalizationTexture.Clear();
		_dictLocalizationSprite.Clear();
		TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>("UI/LocalizeRes/texture/Directory");
		if (textAsset != null)
		{
			string[] array = textAsset.text.Split('\r', '\n', '|');
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					continue;
				}
				string[] array2 = array[i].Split(';');
				if (array2.Length >= 2)
				{
					if (_dictLocalizationTexture.ContainsKey(array2[0]))
					{
						_dictLocalizationTexture.set_Item(array2[0], array2[1]);
					}
					else
					{
						_dictLocalizationTexture.Add(array2[0], array2[1]);
					}
				}
			}
		}
		TextAsset textAsset2 = Singleton<AssetsManager>.Get().Load<TextAsset>("UI/LocalizeRes/sprite/Directory");
		if (textAsset2 != null)
		{
			string[] array3 = textAsset2.text.Split('\r', '\n', '|');
			for (int j = 0; j < array3.Length; j++)
			{
				if (string.IsNullOrEmpty(array3[j]))
				{
					continue;
				}
				string[] array4 = array3[j].Split(';');
				if (array4.Length >= 2)
				{
					if (_dictLocalizationSprite.ContainsKey(array4[0]))
					{
						_dictLocalizationSprite.set_Item(array4[0], array4[1]);
					}
					else
					{
						_dictLocalizationSprite.Add(array4[0], array4[1]);
					}
				}
			}
		}
		Language = (LanguageValid(Language) ? Language : DefaultLanguage);
		Voice = (VoiceValid(Voice) ? Voice : DefaultVoice);
		Localization.language = Language;
		SwitchTexturePath();
		SwitchSpritePath();
		SwitchNaniLanguage();
		MonoSingleton<WwiseAudioMgr>.Get().SwitchAudioLanguage(Voice);
		Save();
		_initialized = true;
	}

	public void Dispose()
	{
		_dictLocalizationTexture.Clear();
		_dictLocalizationSprite.Clear();
	}

	public void SwitchLanguage(string language)
	{
		if (!_initialized || !Language.Equals(language))
		{
			if (!LanguageValid(language))
			{
				Debug.LogError("switch language failed!" + language + " is invalid");
				return;
			}
			Language = language;
			Localization.language = Language;
			SwitchTexturePath();
			SwitchSpritePath();
			SwitchNaniLanguage();
			Singleton<SystemOpenManager>.Get().UpdateCloseNotify();
			MonoSingleton<UIMgr>.Get().ReopenAllUI();
			Singleton<SignalManager>.Get().Find<Signal_Set_SwitchLanguageSuccess>()?.Invoke();
			Save();
		}
	}

	public void SwitchVoice(string voice)
	{
		if (!_initialized || !Voice.Equals(voice))
		{
			if (!VoiceValid(voice))
			{
				Debug.LogError("switch voice failed!" + voice + " is invalid");
			}
			else if (MonoSingleton<WwiseAudioMgr>.Get().SwitchAudioLanguage(voice))
			{
				Voice = voice;
				Singleton<SignalManager>.Get().Find<Signal_Set_SwitchVoiceSuccess>()?.Invoke();
				Save();
			}
		}
	}

	private void SwitchNaniLanguage()
	{
		ILocalizationManager service = Engine.GetService<ILocalizationManager>();
		if (service != null && Language != service.SelectedLocale)
		{
			Engine.GetService<ILocalizationManager>().SelectLocaleAsync(Language);
			Engine.GetService<IScriptManager>().UnloadAllScripts();
		}
	}

	private void SwitchTexturePath()
	{
		_texturePath = LOCALIZATION_TEXTURE_PATH + Language + "/";
	}

	private void SwitchSpritePath()
	{
		_spritePath = LOCALIZATION_SPRITE_PATH + Language + "/";
	}
}
