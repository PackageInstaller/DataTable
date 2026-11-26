using Azur.Gameplay.Table;

namespace Azur.Gameplay.World.Proxy;

public static class ProxyHelper
{
	public static float GetCutWorldDelay()
	{
		return 0.75f;
	}

	public static bool ShouldUseDungeonParam(int dungeonId)
	{
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonId);
		if (data == null)
		{
			return false;
		}
		if (data.expandParams.Count > 0 && data.expandParams.TryGetValue(2, out var value) && value == 1)
		{
			return false;
		}
		return true;
	}
}
