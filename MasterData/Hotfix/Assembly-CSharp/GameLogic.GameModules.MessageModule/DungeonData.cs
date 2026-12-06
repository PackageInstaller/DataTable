using GameLogic.Data;

namespace GameLogic.GameModules.MessageModule;

public struct DungeonData : IDynamicData
{
	private GameData_Dungeon _data;

	private int[] _stars;

	public GameData_Dungeon Data => _data;

	public bool IsLock { get; set; }

	public int[] Stars => _stars;

	public DungeonData(GameData_Dungeon data, bool isLock, int[] stars)
	{
		_data = data;
		IsLock = isLock;
		_stars = stars;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Dungeon;
	}

	public void SetStarState(int index, int state)
	{
		if (_stars == null)
		{
			_stars = new int[3];
		}
		if (index < _stars.Length)
		{
			_stars[index] = state;
		}
	}

	public bool Valid()
	{
		return _data != null;
	}

	public void Dispose()
	{
		_data = null;
		IsLock = true;
		_stars = null;
	}
}
