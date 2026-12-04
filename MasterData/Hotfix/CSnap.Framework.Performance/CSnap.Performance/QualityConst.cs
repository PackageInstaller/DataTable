namespace CSnap.Performance;

public static class QualityConst
{
	public const string CUR_QUALITY_VERSION = "XGame_QualityVersion";

	public const string CUR_SCORE_PREF_KEY = "XGame_Score";

	public const string CUR_PERFORMANCE_PATH_NAME_PREF_KEY = "XGame_Performance_Path_Name";

	public const string CUR_PERFORMANCE_PATH_PREF_KEY = "XGame_Performance_Path";

	public const string CUR_QUALITY_LEVEL_PREF_KEY = "XGame_QualitySetting";

	public const string CUR_BATTLE_FPS_LEVEL_PREF_KEY = "XGame_Battle_FPS_Level";

	public const int DEFAULT_FPS = 30;

	public const FPS_LEVEL DEFAULT_FPS_LEVEL = FPS_LEVEL.Medium;

	public const float DEFAULT_PERFORMANCE = 1.5f;

	public const float DEFAULT_UNISOC_PERFORMANCE = 0.05f;

	public const int ASYNC_UPLOAD_TIME_SLICE_FOR_LOADING = 12;

	public const int ASYNC_UPLOAD_BUFFER_SIZE_FOR_LOADING = 32;

	public static string QualityLevelPlayerPrefKey => GetPlayerPrefWithUserId("XGame_QualitySetting");

	public static string BattleFPSPlayerPrefKey => GetPlayerPrefWithUserId("XGame_Battle_FPS_Level");

	private static string GetPlayerPrefWithUserId(string prefKey)
	{
		return prefKey;
	}
}
