using System.Collections.Generic;
using AzurEngine.Streaming.BRG.BrgData;
using AzurEngine.Streaming.BRG.FillAll;
using Unity.Collections;
using UnityEngine;

namespace AzurEngine.Streaming.BRG.BrgDebug;

public class BrgGizmos : MonoBehaviour
{
	public int lvIdx;

	private NativeArray<int> levelDebugEnableStatus;

	private List<SceneLevels.LevelBaseInfo> _levelBaseInfos;

	private NativeArray<Level> _levelList;

	private NativeArray<Tile> _tiles;

	private Camera _camera;

	public bool Log = true;

	public void ShowLevelDebugGizmos(int levelIndex, bool visible)
	{
		_levelBaseInfos = BrgDataMgr.Get().sceneLevels.levelBaseInfos;
		_levelList = BrgDataMgr.Get().levelList;
		_tiles = BrgDataMgr.Get().tileArr;
		_camera = Camera.main;
		levelDebugEnableStatus = BrgDataMgr.Get().levelDebugEnableStatus;
		SceneLevels.LevelBaseInfo levelBaseInfo = _levelBaseInfos.get_Item(levelIndex);
		for (int i = 0; i < _levelList.Length; i++)
		{
			if (levelBaseInfo.levelId.Equals(_levelList.get_Item(i).id))
			{
				levelDebugEnableStatus.set_Item(i, visible ? 1 : 0);
			}
		}
		if (Log)
		{
			Log = false;
			for (int j = 0; j < _levelList.Length; j++)
			{
				SceneLevels.LevelBaseInfo layer = GetLayer(_levelList.get_Item(j), _levelBaseInfos);
			}
		}
	}

	public void OnDrawGizmos()
	{
		if (lvIdx == -1)
		{
			return;
		}
		for (int i = 0; i < levelDebugEnableStatus.Length; i++)
		{
			if (levelDebugEnableStatus.get_Item(i) == 0)
			{
				continue;
			}
			int sceneTileStartIndex = _levelList.get_Item(i).sceneTileStartIndex;
			int sceneTileCount = _levelList.get_Item(i).sceneTileCount;
			Vector3 position = _camera.transform.position;
			int num = Mathf.FloorToInt(position.x / (float)_levelList.get_Item(i).levelTileSize);
			int num2 = Mathf.FloorToInt(position.z / (float)_levelList.get_Item(i).levelTileSize);
			Gizmos.color = Color.red;
			for (int j = -10; j < 10; j++)
			{
				for (int k = -10; k < 10; k++)
				{
					Vector3 center = new Vector3((float)((num + k) * _levelList.get_Item(i).levelTileSize) + (float)_levelList.get_Item(i).levelTileSize / 2f, 50f, (float)((num2 + j) * _levelList.get_Item(i).levelTileSize) + (float)_levelList.get_Item(i).levelTileSize / 2f);
					Vector3 size = new Vector3(_levelList.get_Item(i).levelTileSize, _levelList.get_Item(i).levelTileSize, _levelList.get_Item(i).levelTileSize);
					Gizmos.DrawWireCube(center, size);
				}
			}
			Gizmos.color = Color.white;
			for (int l = sceneTileStartIndex; l < sceneTileStartIndex + sceneTileCount; l++)
			{
				Gizmos.DrawWireCube(_tiles.get_Item(l).tileBounds.center, _tiles.get_Item(l).tileBounds.size);
			}
		}
	}

	public SceneLevels.LevelBaseInfo GetLayer(Level input, List<SceneLevels.LevelBaseInfo> levels)
	{
		for (int i = 0; i < levels.Count; i++)
		{
			if (levels.get_Item(i).levelId.Equals(input.id))
			{
				return levels.get_Item(i);
			}
		}
		return null;
	}
}
