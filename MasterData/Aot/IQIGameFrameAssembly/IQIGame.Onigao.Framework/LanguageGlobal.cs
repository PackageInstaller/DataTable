using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public static class LanguageGlobal
{
	public static readonly string ZHCNLangKey = eLanguageType.ZH_CN.ToString();

	public static readonly int LanguageCount = Enum.GetValues(typeof(eLanguageType)).Length;

	public static eLanguageType language { get; private set; } = eLanguageType.ZH_CN;

	public static eLanguageType voiceLanguage { get; private set; } = eLanguageType.ZH_CN;

	private static string LangStr { get; set; }

	private static string LangStrLower { get; set; }

	private static string VoiceLangStr { get; set; }

	private static string VoiceLangStrLower { get; set; }

	public static void InitLanguage()
	{
		ChangeRunTimeLanguage(GetDefaultLanguage(0));
	}

	public static eLanguageType GetDefaultLanguage(int channelId)
	{
		if (channelId < 100)
		{
			return eLanguageType.ZH_CN;
		}
		if (channelId >= 100 && channelId < 200)
		{
			return eLanguageType.EN_US;
		}
		if (channelId >= 200 && channelId < 300)
		{
			return eLanguageType.JA_JP;
		}
		if (channelId >= 300 && channelId < 400)
		{
			return eLanguageType.KO_KR;
		}
		if (channelId >= 400 && channelId < 500)
		{
			return eLanguageType.ZH_TW;
		}
		Debug.LogError("chanelId is not support,id:" + channelId);
		return eLanguageType.ZH_CN;
	}

	public static void ChangeRunTimeLanguage(eLanguageType langType, eLanguageType voiceType = eLanguageType.ZH_CN)
	{
		language = langType;
		voiceLanguage = voiceType;
		InitLanguageStr();
	}

	private static void InitLanguageStr()
	{
		LangStr = GetLangStrByType(language);
		LangStrLower = GetLangStrByType(language, toLower: true);
		VoiceLangStr = GetLangStrByType(voiceLanguage);
		VoiceLangStrLower = GetLangStrByType(voiceLanguage, toLower: true);
	}

	public static int GetLanguageInt()
	{
		return (int)language;
	}

	public static string GetLanguageStr(bool toLower = false)
	{
		if (toLower)
		{
			return LangStrLower;
		}
		return LangStr;
	}

	public static string GetVoiceLanguageStr(bool toLower = false)
	{
		if (toLower)
		{
			return VoiceLangStrLower;
		}
		return VoiceLangStr;
	}

	public static string GetLangStrByType(eLanguageType type, bool toLower = false)
	{
		string text = type switch
		{
			eLanguageType.ZH_TW => "ZH_TW", 
			eLanguageType.EN_US => "EN_US", 
			eLanguageType.JA_JP => "JA_JP", 
			eLanguageType.KO_KR => "KO_KR", 
			_ => "ZH_CN", 
		};
		if (toLower)
		{
			text = text.ToLower();
		}
		return text;
	}

	private static void SwitchGameLanguage()
	{
		switch (Application.systemLanguage)
		{
		case SystemLanguage.Chinese:
			language = GetSystemLanguage();
			break;
		case SystemLanguage.ChineseSimplified:
			language = eLanguageType.ZH_CN;
			break;
		case SystemLanguage.ChineseTraditional:
			language = eLanguageType.ZH_TW;
			break;
		case SystemLanguage.Japanese:
			language = eLanguageType.JA_JP;
			break;
		case SystemLanguage.Korean:
			language = eLanguageType.KO_KR;
			break;
		default:
			language = eLanguageType.EN_US;
			break;
		}
	}

	private static string CurIOSLang()
	{
		return "zh-Hans";
	}

	private static eLanguageType GetSystemLanguage()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer && !CurIOSLang().StartsWith("zh-Hans"))
		{
			return eLanguageType.ZH_TW;
		}
		return eLanguageType.ZH_CN;
	}
}
