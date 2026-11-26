namespace Azur.Gameplay.Table;

public struct TDSceneMode
{
	public int rowOffset;

	public int id => TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetInstance().GetInt(rowOffset, 0);

	public int dungeonTypeId => TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetInstance().GetInt(rowOffset, 1);

	public int sceneTypeId => TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetInstance().GetInt(rowOffset, 2);

	public int isMultiPlay => TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetInstance().GetInt(rowOffset, 3);

	public int isTimeStop => TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetInstance().GetInt(rowOffset, 4);

	public int skipEnterBattleStory => TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDSceneMode left, TDSceneMode right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSceneMode left, TDSceneMode right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSceneMode? left, TDSceneMode? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDSceneMode? left, TDSceneMode? right)
	{
		return !(left == right);
	}
}
