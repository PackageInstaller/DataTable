using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public static class LgLevelConvertUtil
{
	public static int MillisecToFrame(int milliSec)
	{
		return (int)((float)milliSec / 1000f * 30f);
	}

	public static float LevelDistanceToMeter(int levelUnitValue)
	{
		return (float)levelUnitValue / 100f;
	}

	public static int MeterToLevelDistance(int meterValue)
	{
		return meterValue * 100;
	}

	public static Vector3Logic UnityXYZToLogicVector(float x, float y, float z)
	{
		return new Vector3Logic(x * 100f, y * 100f, z * 100f);
	}
}
