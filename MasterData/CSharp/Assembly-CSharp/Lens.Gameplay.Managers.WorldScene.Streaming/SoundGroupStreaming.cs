using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundGroupStreaming
{
	public const int BaseLevelIndex = -1;

	public string sceneName;

	public string platformName;

	private Dictionary<int, SingleBlock> inRangeGroupDict;

	private Vector2Int currentCoord = new Vector2Int(int.MinValue, int.MinValue);

	private Dictionary<int, SingleBlock> m_tempGroupDict;

	private Vector2Int rtSize = new Vector2Int(64, 64);

	private int loadRange = 1;

	private SoundRuntimeContext m_context;

	private HashSet<int> m_activeLevelIndices = new HashSet<int>();

	public bool allLoaded { get; private set; }

	public int RtSize => rtSize.x;

	public int LoadRange => loadRange;

	public void Initialize(string _sceneName, string _platformName)
	{
		sceneName = _sceneName;
		platformName = _platformName;
		inRangeGroupDict = new Dictionary<int, SingleBlock>(GetBaseBlockLoadedCount());
		m_tempGroupDict = new Dictionary<int, SingleBlock>();
		allLoaded = false;
		m_activeLevelIndices.Clear();
		m_activeLevelIndices.Add(-1);
	}

	public void BindContext(SoundRuntimeContext context)
	{
		m_context = context;
	}

	public bool IsLevelActive(int levelIndex)
	{
		if (levelIndex >= 0)
		{
			return m_activeLevelIndices.Contains(levelIndex);
		}
		return true;
	}

	public void SetLevelActive(string levelName, bool enable)
	{
		if (!string.IsNullOrEmpty(levelName) && m_context != null && m_context.TryGetLevelIndex(levelName, out var index))
		{
			SetLevelActive(index, enable);
		}
	}

	public void SetLevelActive(int levelIndex, bool enable)
	{
		if (levelIndex < 0 || enable == m_activeLevelIndices.Contains(levelIndex))
		{
			return;
		}
		if (enable)
		{
			m_activeLevelIndices.Add(levelIndex);
		}
		else
		{
			m_activeLevelIndices.Remove(levelIndex);
		}
		if (inRangeGroupDict == null)
		{
			return;
		}
		foreach (SingleBlock value in inRangeGroupDict.Values)
		{
			value.OnLevelActiveChanged(levelIndex, enable);
		}
	}

	public void Clear()
	{
		foreach (SingleBlock value in inRangeGroupDict.Values)
		{
			value.Clear();
			BaseCacheData<SingleBlock>.Return(value);
		}
		inRangeGroupDict.Clear();
		ref Vector2Int reference = ref currentCoord;
		int x = (currentCoord.y = int.MinValue);
		reference.x = x;
		m_tempGroupDict = null;
		allLoaded = false;
		m_context = null;
		m_activeLevelIndices.Clear();
	}

	public bool Update(Vector3 position, SoundRuntimeContext context)
	{
		Vector2Int coord = SoundConstants.GetCoord(position, rtSize);
		if (coord != currentCoord)
		{
			currentCoord = coord;
			RefreshBlocks(currentCoord, context);
			return true;
		}
		return false;
	}

	public void RetileSoundBySize(int tileSize, int range)
	{
		int num = Math.Max(SoundConstants.baseBlockSize.x, tileSize / SoundConstants.baseBlockSize.x * SoundConstants.baseBlockSize.x);
		ref Vector2Int reference = ref rtSize;
		int x = (rtSize.y = num);
		reference.x = x;
		loadRange = Math.Max(range, 0);
		ref Vector2Int reference2 = ref currentCoord;
		x = (currentCoord.y = int.MinValue);
		reference2.x = x;
	}

	private int GetBaseBlockLoadedCount()
	{
		int num = rtSize.x / SoundConstants.baseBlockSize.x;
		int num2 = rtSize.y / SoundConstants.baseBlockSize.y;
		return (int)Math.Pow(2 * loadRange + 1, 2.0) * num * num2;
	}

	private void RefreshBlocks(Vector2Int coord, SoundRuntimeContext context)
	{
		Vector2Int[] coordOffset = SoundConstants.GetCoordOffset(loadRange);
		foreach (Vector2Int vector2Int in coordOffset)
		{
			foreach (int item in SoundRetileMapper.GetBaseBlockId(coord + vector2Int, rtSize, SoundConstants.baseBlockSize))
			{
				int index;
				if (inRangeGroupDict.TryGetValue(item, out var value))
				{
					m_tempGroupDict.Add(item, value);
					inRangeGroupDict.Remove(item);
				}
				else if (context.TryGetBlockIndex(item, out index))
				{
					SingleBlock singleBlock = BaseCacheData<SingleBlock>.Get();
					singleBlock.Init(sceneName, platformName, item, context, this);
					m_tempGroupDict.Add(item, singleBlock);
				}
			}
		}
		foreach (SingleBlock value2 in inRangeGroupDict.Values)
		{
			value2.Clear();
			BaseCacheData<SingleBlock>.Return(value2);
		}
		inRangeGroupDict.Clear();
		Dictionary<int, SingleBlock> tempGroupDict = m_tempGroupDict;
		Dictionary<int, SingleBlock> tempGroupDict2 = inRangeGroupDict;
		inRangeGroupDict = tempGroupDict;
		m_tempGroupDict = tempGroupDict2;
		allLoaded = false;
	}
}
