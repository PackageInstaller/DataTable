namespace UnityEngine.Rendering.Azur;

public static class TimeDefine
{
	public static float DAY_TIME_DWAN = 600f;

	public static float DAY_TIME_DUST = 1800f;

	public static float ONE_DAY_SECOND = 86400f;

	public static float WEATHER_SECOND_RATE = 2400f / ONE_DAY_SECOND;

	public static float DeltaTime => Time.deltaTime;

	public static float TimeScale => Time.timeScale;

	public static float TimeTime => Time.time;

	public static float DAY_TIME_MAX => 2400f;

	public static float YEAR_SEASON_MAX => 4f;
}
