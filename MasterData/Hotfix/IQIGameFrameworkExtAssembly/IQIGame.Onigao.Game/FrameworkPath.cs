using System;
using System.Collections.Generic;
using System.IO;
using CriWare;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class FrameworkPath
{
	private static Dictionary<(string, string), string> full_path_cache_2 = new Dictionary<(string, string), string>();

	private static Dictionary<(string, string, string), string> full_path_cache_3 = new Dictionary<(string, string, string), string>();

	public const string AssetBundleExtension = ".ab";

	public const string ResABScenePath = "Res/01_Scenes/";

	public const string PrefabPath = "Res/03_Prefabs/";

	public const string UIPrefabPath = "Res/03_Prefabs/UI/";

	public const string AtlasSpritePath = "Res/05_Images/Sprite/";

	public const string TexturePath = "Res/05_Images/Texture/";

	public const string MediaPath = "Res/21_Media";

	public const string AudioPath = "Res/21_Media/Audios/";

	public const string VideoPath = "Res/21_Media/Videos/";

	public const string PackedMediaPath = "Media";

	public const string PackedMediaConfigJsonFileName = "media_config.txt";

	public const string PackedMediaConfigJsonPath = "Media/media_config.txt";

	public const string PackedAudioPath = "Media/Audios/";

	public const string PackedVideoPath = "Media/Videos/";

	public const string AudioVoicePath = "Voice/";

	public const string AudioAcbExtension = ".acb";

	public const string AudioAwbExtension = ".awb";

	public const string VideoExtension = ".usm";

	public static string GetFullPathCache(string prefix, string url)
	{
		(string, string) key = (prefix, url);
		if (!full_path_cache_2.TryGetValue(key, out var value))
		{
			value = prefix + url;
			full_path_cache_2.Add(key, value);
		}
		return value;
	}

	public static string GetFullPathCache(string prefix, string url, string endfix)
	{
		(string, string, string) key = (prefix, url, endfix);
		if (!full_path_cache_3.TryGetValue(key, out var value))
		{
			value = prefix + url + endfix;
			full_path_cache_3.Add(key, value);
		}
		return value;
	}

	public static string GetABScenePath(string sceneName)
	{
		return "Res/01_Scenes/" + sceneName + ".ab";
	}

	public static string GetUIPrefabPath(string prefabName)
	{
		return "Res/03_Prefabs/UI/" + prefabName + ".prefab";
	}

	public static string GetAudioFilePath(string filePath, out bool isPersistentPath)
	{
		string text = Path.Combine(Singleton<FilePathHelper>.Instance.PersistentDataPath, "Media/Audios/", filePath);
		isPersistentPath = true;
		if (!File.Exists(text))
		{
			text = Path.Combine(Common.streamingAssetsPath, "Media/Audios/", filePath);
			isPersistentPath = false;
		}
		return text;
	}

	public static string GetAudioAcbFilePath(string acbName, AudioSourceType sourceType, out bool isPersistentPath)
	{
		switch (sourceType)
		{
		case AudioSourceType.BgmSource:
		case AudioSourceType.SfxSource:
		case AudioSourceType.LoopSource:
		case AudioSourceType.Entity:
			return GetAudioFilePath(acbName + ".acb", out isPersistentPath);
		case AudioSourceType.VoiceSource:
			return GetAudioFilePath(string.Concat("Voice/", LanguageGlobal.GetVoiceLanguageStr(), "/", acbName + ".acb"), out isPersistentPath);
		default:
			throw new ArgumentOutOfRangeException("sourceType", sourceType, null);
		}
	}

	public static string GetAudioAwbFilePath(string awbName, AudioSourceType sourceType, out bool isPersistentPath)
	{
		switch (sourceType)
		{
		case AudioSourceType.BgmSource:
		case AudioSourceType.SfxSource:
		case AudioSourceType.LoopSource:
		case AudioSourceType.Entity:
			return GetAudioFilePath(awbName + ".awb", out isPersistentPath);
		case AudioSourceType.VoiceSource:
			return GetAudioFilePath(string.Concat("Voice/", LanguageGlobal.GetVoiceLanguageStr(), "/", awbName + ".awb"), out isPersistentPath);
		default:
			throw new ArgumentOutOfRangeException("sourceType", sourceType, null);
		}
	}

	public static string GetVideoFilePath(string filePath)
	{
		string path = filePath + ".usm";
		string text = Path.Combine(Singleton<FilePathHelper>.Instance.PersistentDataPath, "Media/Videos/", path);
		if (!File.Exists(text))
		{
			text = Path.Combine(Common.streamingAssetsPath, "Media/Videos/", path);
		}
		return text;
	}
}
