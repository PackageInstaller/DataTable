using System.Collections.Generic;
using UnityEngine;

public class BoardManager
{
	private static BoardManager _inst;

	public int Width;

	public int Height;

	public Dictionary<Vector2Int, CellData> Cells;

	private List<Vector2Int> _lock1 = new List<Vector2Int>
	{
		new Vector2Int(0, 1),
		new Vector2Int(0, 2),
		new Vector2Int(0, 3),
		new Vector2Int(0, 4),
		new Vector2Int(1, 4),
		new Vector2Int(2, 4),
		new Vector2Int(3, 4)
	};

	private List<Vector2Int> _lock2 = new List<Vector2Int>
	{
		new Vector2Int(0, 0),
		new Vector2Int(1, 0),
		new Vector2Int(2, 0),
		new Vector2Int(3, 0),
		new Vector2Int(4, 0),
		new Vector2Int(4, 1),
		new Vector2Int(4, 2),
		new Vector2Int(4, 3),
		new Vector2Int(4, 4)
	};

	private bool _islock1;

	private bool _islock2;

	private int[] _emptyCells = new int[3] { 9, 16, 25 };

	public static BoardManager Inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new BoardManager();
			}
			return _inst;
		}
	}

	public void CreatBoard(int width, int height)
	{
		Width = width;
		Height = height;
		Cells = new Dictionary<Vector2Int, CellData>();
	}

	public void AddCell(CellData cell, Vector2Int posIndex)
	{
		Cells.set_Item(posIndex, cell);
	}

	public void RefreshBoard(CardBaseModel model)
	{
		foreach (KeyValuePair<Vector2Int, CellData> cell in Cells)
		{
			cell.Value.IsUsed = false;
		}
		_islock1 = model.Elite < 2;
		_islock2 = model.Elite < 3;
	}

	public bool CheckCellIsTarget(Vector2Int pos)
	{
		if (_lock1.Contains(pos) && _islock1)
		{
			return false;
		}
		if (_lock2.Contains(pos) && _islock2)
		{
			return false;
		}
		return true;
	}

	public bool CanAddKit(Vector2Int centerIndex, KitData blockData)
	{
		List<CellData> blockCells = blockData.BlockCells;
		foreach (CellData item in blockCells)
		{
			Vector2Int posToKitCenter = item.GetPosToKitCenter();
			Vector2Int vector2Int = posToKitCenter + centerIndex;
			if (vector2Int.x < 0 || vector2Int.x >= Width || vector2Int.y < 0 || vector2Int.y >= Height)
			{
				return false;
			}
			if (Cells.get_Item(vector2Int) == null)
			{
				return false;
			}
			if (Cells.get_Item(vector2Int).IsUsed)
			{
				return false;
			}
			if (_islock1 && _lock1.Contains(vector2Int))
			{
				return false;
			}
			if (_islock2 && _lock2.Contains(vector2Int))
			{
				return false;
			}
		}
		return true;
	}

	public void AddKit(Vector2Int centerIndex, KitData blockData)
	{
		foreach (CellData blockCell in blockData.BlockCells)
		{
			Vector2Int key = blockCell.GetPosToKitCenter() + centerIndex;
			Cells.get_Item(key).IsUsed = true;
		}
	}

	public void RemoveKit(Vector2Int centerIndex, KitData blockData)
	{
		foreach (CellData blockCell in blockData.BlockCells)
		{
			Vector2Int key = blockCell.GetPosToKitCenter() + centerIndex;
			Cells.get_Item(key).IsUsed = false;
		}
	}

	public int GetEmptyCellsCount()
	{
		if (_islock1)
		{
			return _emptyCells[0];
		}
		if (_islock2)
		{
			return _emptyCells[1];
		}
		return _emptyCells[2];
	}

	public int GetUsedCellsCount()
	{
		int num = 0;
		foreach (KeyValuePair<Vector2Int, CellData> cell in Cells)
		{
			if (cell.Value.IsUsed)
			{
				num++;
			}
		}
		return num;
	}

	public void Clear()
	{
		if (Cells != null)
		{
			Cells.Clear();
		}
		Height = 0;
		Width = 0;
	}
}
