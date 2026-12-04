namespace IQIGame.Onigao.GamePlay;

public static class SceneBlockUtility
{
	public const int LoadMapRange = 1;

	public const float BlockLoadCheckInterval = 0.25f;

	public const int BlockSize = 20;

	public const float BlockUnloadExtraMin = 1.6f;

	public const float BlockExistMinTime = 3f;

	public const float BlockLoadInstantiateInterval = 0.2f;

	public static int SceneBlockXY2Id(int x, int y)
	{
		return (x << 16) | y;
	}

	public static void SceneBlockId2XY(int id, out int x, out int y)
	{
		x = id >> 16;
		y = id & 0xFFFF;
	}
}
