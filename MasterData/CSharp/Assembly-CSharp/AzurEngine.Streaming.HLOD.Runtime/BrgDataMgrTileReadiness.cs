using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Unity.Collections;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal sealed class BrgDataMgrTileReadiness : IBrgTileReadiness
{
	private readonly BrgDataMgr _dataMgr;

	private readonly NativeArray<byte> _currentLod;

	private readonly NativeArray<byte> _targetState;

	public BrgDataMgrTileReadiness(BrgDataMgr dataMgr, NativeArray<byte> currentLod, NativeArray<byte> targetState)
	{
		_dataMgr = dataMgr;
		_currentLod = currentLod;
		_targetState = targetState;
	}

	public bool IsLayoutCompatible(HlodRuntimeLayout layout)
	{
		if (_dataMgr == null || !_dataMgr.levelList.IsCreated)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < _dataMgr.levelList.Length; i++)
		{
			Level level = _dataMgr.levelList.get_Item(i);
			if (level.isHlod)
			{
				result = true;
				if (level.levelTileSize != layout.brgTileSize)
				{
					return false;
				}
			}
		}
		return result;
	}

	public BrgTileReadiness GetReadiness(BrgTileCoord tile)
	{
		if (_dataMgr == null || !_dataMgr.levelList.IsCreated || !_dataMgr.tileCoordDict.IsCreated || !_dataMgr.tileArr.IsCreated || !_dataMgr.instObjIndexer.IsCreated || !_currentLod.IsCreated || !_targetState.IsCreated)
		{
			return BrgTileReadiness.Unavailable;
		}
		bool flag = false;
		for (int i = 0; i < _dataMgr.levelList.Length; i++)
		{
			Level level = _dataMgr.levelList.get_Item(i);
			if (!level.isHlod)
			{
				continue;
			}
			TileBaseInfo key = new TileBaseInfo
			{
				levelId = level.id,
				xIndex = tile.Xz.x,
				zIndex = tile.Xz.y
			};
			if (!_dataMgr.tileCoordDict.TryGetValue(key, out var item))
			{
				continue;
			}
			if ((uint)item >= (uint)_dataMgr.tileArr.Length)
			{
				return BrgTileReadiness.Unavailable;
			}
			flag = true;
			Tile tile2 = _dataMgr.tileArr.get_Item(item);
			int num = tile2.instObjStartIndex + tile2.instObjCount;
			for (int j = tile2.instObjStartIndex; j < num; j++)
			{
				if ((uint)j < (uint)_dataMgr.instObjIndexer.Length)
				{
					int num2 = _dataMgr.instObjIndexer.get_Item(j);
					if ((uint)num2 < (uint)_currentLod.Length && _currentLod.get_Item(num2) == byte.MaxValue && ((uint)num2 >= (uint)_targetState.Length || _targetState.get_Item(num2) != 3))
					{
						return BrgTileReadiness.Pending;
					}
				}
			}
		}
		if (!flag)
		{
			return BrgTileReadiness.Unavailable;
		}
		return BrgTileReadiness.Ready;
	}
}
