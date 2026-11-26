using Cysharp.Text;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

public class MusicGameHelper
{
	private const string C_TRACK_CONFIG_PATH = "Config/MusicGame/{0}.asset";

	private const string C_GAME_CONFIG_PATH = "Config/MusicGame/music_game_config.asset";

	public static string GetTrackFullPath(string trackName)
	{
		return ZString.Format("Assets/ResourcesAssets/{0}", GetTrackRelativePath(trackName));
	}

	public static string GetTrackRelativePath(string trackName)
	{
		return ZString.Format("Config/MusicGame/{0}.asset", trackName);
	}

	public static string GetGameConfigFullPath()
	{
		return ZString.Format("Assets/ResourcesAssets/{0}", GetGameConfigRelativePath());
	}

	public static string GetGameConfigRelativePath()
	{
		return "Config/MusicGame/music_game_config.asset";
	}

	public static int GetLongNoteExtraComboCount(float duration, float addTime)
	{
		return Mathf.FloorToInt(duration / addTime) + 1;
	}
}
