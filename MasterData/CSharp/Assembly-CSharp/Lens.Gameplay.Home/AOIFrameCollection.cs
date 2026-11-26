using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class AOIFrameCollection<T> : IFrameCollection<T> where T : INineAOI
{
	private int m_GridSize;

	private readonly Dictionary<Vector2Int, List<T>> m_GridMap;

	private readonly List<T> m_AllElements;

	private Dictionary<int, INineAOI> m_AllObjects;

	private INineGridHandler m_GridHandler;

	private int m_CurrentUpdateIndex;

	private int m_ItemsPerFrame = 10;

	private int m_LastFrameIndex = -1;

	public int Count => m_AllElements.Count;

	public int GridSize
	{
		get
		{
			return m_GridSize;
		}
		set
		{
			if (value < 1)
			{
				MJLog.LogError("AOIFrameCollection: 网格大小不能小于1");
				return;
			}
			_ = m_GridSize;
			m_GridSize = value;
			if (m_AllElements.Count > 0)
			{
				RecalculateAllGridPositions();
			}
		}
	}

	public AOIFrameCollection(int gridSize, INineGridHandler gridHandler, int itemsPerFrame = 10, int dataSize = 16)
	{
		m_GridHandler = gridHandler;
		m_GridSize = ((gridSize > 0) ? gridSize : 10);
		SetItemsPerFrame(itemsPerFrame);
		m_GridMap = new Dictionary<Vector2Int, List<T>>();
		m_AllElements = new List<T>(dataSize);
		m_AllObjects = new Dictionary<int, INineAOI>(dataSize);
	}

	public bool AddItem(T item)
	{
		if (item == null || m_AllElements.Contains(item))
		{
			MJLog.LogError("AOIFrameCollection: 添加元素失败，元素为空或已存在");
			return false;
		}
		Vector2Int cellPosition = item.CellPosition;
		if (!m_GridMap.TryGetValue(cellPosition, out var value))
		{
			value = new List<T>();
			m_GridMap.set_Item(cellPosition, value);
		}
		value.Add(item);
		m_AllElements.Add(item);
		m_AllObjects.set_Item(item.ObjectId, (INineAOI)item);
		return true;
	}

	public bool RemoveItem(T item)
	{
		if (item == null || !m_AllElements.Contains(item))
		{
			MJLog.LogError("AOIFrameCollection: 移除元素失败，元素为空或不存在");
			return false;
		}
		m_AllElements.Remove(item);
		if (m_GridMap.TryGetValue(item.CellPosition, out var value))
		{
			value.Remove(item);
			if (value.Count == 0)
			{
				m_GridMap.Remove(item.CellPosition);
			}
		}
		if (m_CurrentUpdateIndex >= m_AllElements.Count && m_AllElements.Count > 0)
		{
			m_CurrentUpdateIndex = 0;
		}
		m_AllObjects.Remove(item.ObjectId);
		return true;
	}

	public void Clear()
	{
		m_GridMap.Clear();
		m_AllElements.Clear();
		m_CurrentUpdateIndex = 0;
		m_LastFrameIndex = -1;
		m_AllObjects.Clear();
	}

	public bool Contains(T item)
	{
		return m_AllElements.Contains(item);
	}

	public List<T> GetAll()
	{
		return new List<T>(m_AllElements);
	}

	public bool TryGetValue(int id, out INineAOI obj)
	{
		obj = null;
		if (m_AllObjects != null)
		{
			return m_AllObjects.TryGetValue(id, out obj);
		}
		return false;
	}

	public bool TryGetValue(int id)
	{
		INineAOI value;
		if (m_AllObjects != null)
		{
			return m_AllObjects.TryGetValue(id, out value);
		}
		return false;
	}

	public List<T> GetNearby(Vector3 position)
	{
		List<T> list = new List<T>();
		Vector2Int gridPosition = GetGridPosition(position);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Vector2Int key = new Vector2Int(gridPosition.x + i, gridPosition.y + j);
				if (m_GridMap.TryGetValue(key, out var value))
				{
					list.AddRange(value);
				}
			}
		}
		return list;
	}

	public List<T> GetElementsInGrid(Vector2Int gridPosition)
	{
		if (m_GridMap.TryGetValue(gridPosition, out var value))
		{
			return new List<T>(value);
		}
		return new List<T>();
	}

	public List<T> GetElementsInArea(Vector2Int minGridPosition, Vector2Int maxGridPosition)
	{
		List<T> list = new List<T>();
		for (int i = minGridPosition.x; i <= maxGridPosition.x; i++)
		{
			for (int j = minGridPosition.y; j <= maxGridPosition.y; j++)
			{
				Vector2Int key = new Vector2Int(i, j);
				if (m_GridMap.TryGetValue(key, out var value))
				{
					list.AddRange(value);
				}
			}
		}
		return list;
	}

	public void UpdateAllItem()
	{
		int? num = m_AllElements?.Count;
		for (int i = 0; i < num; i++)
		{
			T item = m_AllElements.get_Item(i);
			Vector2Int cellPosition = item.CellPosition;
			int currentUpdateIndex = m_CurrentUpdateIndex;
			item.UpdateFrame(currentUpdateIndex);
			Vector2Int gridPosition = GetGridPosition(item.Position);
			item.CellPosition = gridPosition;
			UpdateGrid(item, cellPosition, resetCenter: true);
		}
	}

	public void UpdateByFrame(int frameIndex)
	{
		if (frameIndex == m_LastFrameIndex)
		{
			return;
		}
		m_LastFrameIndex = frameIndex;
		int count = m_AllElements.Count;
		if (count == 0)
		{
			return;
		}
		int num = Mathf.Min(m_ItemsPerFrame, count);
		for (int i = 0; i < num; i++)
		{
			if (m_CurrentUpdateIndex >= count)
			{
				m_CurrentUpdateIndex = 0;
			}
			T item = m_AllElements.get_Item(m_CurrentUpdateIndex);
			Vector2Int cellPosition = item.CellPosition;
			item.UpdateFrame(frameIndex);
			Vector2Int gridPosition = GetGridPosition(item.Position);
			item.CellPosition = gridPosition;
			UpdateGrid(item, cellPosition);
			m_CurrentUpdateIndex++;
		}
	}

	public bool UpdateGrid(T item, Vector2Int oldGrid, bool resetCenter = false)
	{
		if (item == null || !m_AllElements.Contains(item))
		{
			MJLog.LogError("AOIFrameCollection: 更新格子位置失败，元素为空或不存在");
			return false;
		}
		Vector2Int cellPosition = item.CellPosition;
		bool isInNineGrid = item.IsInNineGrid;
		if (cellPosition != oldGrid)
		{
			resetCenter = true;
			if (m_GridMap.TryGetValue(oldGrid, out var value))
			{
				value.Remove(item);
				if (value.Count == 0)
				{
					m_GridMap.Remove(oldGrid);
				}
			}
			if (!m_GridMap.TryGetValue(cellPosition, out var value2))
			{
				value2 = new List<T>();
				m_GridMap.set_Item(cellPosition, value2);
			}
			value2.Add(item);
			item.OnCellChanged(oldGrid, cellPosition);
		}
		if (resetCenter)
		{
			if (isInNineGrid)
			{
				if (m_GridHandler.ShouldExitNineGrid(item))
				{
					item.IsInNineGrid = false;
					item.OnExitNineGrid();
				}
			}
			else if (m_GridHandler.ShouldEnterNineGrid(item))
			{
				item.IsInNineGrid = true;
				item.OnEnterNineGrid();
			}
		}
		return true;
	}

	public void SetItemsPerFrame(int count)
	{
		m_ItemsPerFrame = Mathf.Max(1, count);
	}

	public string GetCollectionInfo()
	{
		return $"AOIFrameCollection - 元素: {Count}, 网格数: {m_GridMap.Count}, 网格大小: {m_GridSize}, " + $"每帧处理: {m_ItemsPerFrame}, 当前索引: {m_CurrentUpdateIndex}";
	}

	public Vector2Int GetGridPosition(Vector3 worldPosition)
	{
		int x = Mathf.FloorToInt(worldPosition.x / (float)m_GridSize);
		int y = Mathf.FloorToInt(worldPosition.z / (float)m_GridSize);
		return new Vector2Int(x, y);
	}

	private void RecalculateAllGridPositions()
	{
		m_GridMap.Clear();
		foreach (T allElement in m_AllElements)
		{
			Vector2Int cellPosition = allElement.CellPosition;
			if (!m_GridMap.TryGetValue(cellPosition, out var value))
			{
				value = new List<T>();
				m_GridMap.set_Item(cellPosition, value);
			}
			value.Add(allElement);
		}
	}

	private bool TryGetDefaultNineGrid(T item, Vector3 playerPos)
	{
		Vector2Int gridPosition = GetGridPosition(playerPos);
		Vector2Int cellPosition = item.CellPosition;
		int num = Mathf.Abs(cellPosition.x - gridPosition.x);
		int num2 = Mathf.Abs(cellPosition.y - gridPosition.y);
		if (num <= 1)
		{
			return num2 <= 1;
		}
		return false;
	}
}
