#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using UnityEngine.Events;

namespace CSnap.Client;

public class UIListView : UIComponentBase
{
	[SerializeField]
	private AUITabGroupCell _sourcePrefab;

	[SerializeField]
	private Transform _parentTransform;

	private List<AUITabGroupCell> _cells = new List<AUITabGroupCell>();

	private int _selectedIndex = -1;

	private IList _dataSource;

	private const int MAX_POOL_SIZE = 10;

	private Queue<AUITabGroupCell> _objectPool = new Queue<AUITabGroupCell>();

	public UnityEvent<int> OnSelectedIndexChanged = new UnityEvent<int>();

	public AUITabGroupCell SourcePrefab
	{
		get
		{
			return _sourcePrefab;
		}
		set
		{
			_sourcePrefab = value;
			if (_sourcePrefab != null && _sourcePrefab.gameObject != null)
			{
				UIUtils.SetActive(_sourcePrefab.gameObject, flag: false);
			}
		}
	}

	public Transform ParentTransform
	{
		get
		{
			if (_parentTransform == null)
			{
				return transform;
			}
			return _parentTransform;
		}
		set
		{
			_parentTransform = value;
		}
	}

	public IList DataSource
	{
		get
		{
			return _dataSource;
		}
		private set
		{
			_dataSource = value;
		}
	}

	public int SelectedIndex
	{
		get
		{
			return _selectedIndex;
		}
		set
		{
			SelectCell(value);
		}
	}

	public int CellCount => _cells.Count;

	public override void Init()
	{
		if (_sourcePrefab != null && _sourcePrefab.gameObject != null)
		{
			UIUtils.SetActive(_sourcePrefab.gameObject, flag: false);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		OnSelectedIndexChanged.RemoveAllListeners();
		ClearObjectPool();
		foreach (AUITabGroupCell cell in _cells)
		{
			if (cell != null)
			{
				cell.OwnerListView = null;
			}
		}
		_cells.Clear();
		_dataSource = null;
	}

	private AUITabGroupCell CreateCell()
	{
		AUITabGroupCell aUITabGroupCell;
		if (_objectPool.Count > 0)
		{
			aUITabGroupCell = _objectPool.Dequeue();
			UIUtils.SetActive(aUITabGroupCell.gameObject, flag: true);
		}
		else
		{
			if (_sourcePrefab == null)
			{
				CSnapLogInstance.Error("SourcePrefab is not set. Cannot create new cells.");
				return null;
			}
			aUITabGroupCell = Object.Instantiate(_sourcePrefab, ParentTransform);
			UIUtils.SetActive(aUITabGroupCell.gameObject, flag: true);
		}
		aUITabGroupCell.InitCell();
		return aUITabGroupCell;
	}

	private void RecycleCell(AUITabGroupCell cell)
	{
		if (!(cell == null))
		{
			_cells.Remove(cell);
			cell.ReleaseCell();
			cell.gameObject.SetActive(value: false);
			cell.IsSelected = false;
			if (_objectPool.Count >= 10)
			{
				Object.Destroy(cell.gameObject);
			}
			else
			{
				_objectPool.Enqueue(cell);
			}
		}
	}

	public void SetParent(Transform parent)
	{
		_parentTransform = parent;
	}

	public void Reparent(Transform parent)
	{
		_parentTransform = parent;
		foreach (AUITabGroupCell cell in _cells)
		{
			if (cell != null)
			{
				cell.transform.SetParent(ParentTransform, worldPositionStays: false);
			}
		}
	}

	public void BindCell(AUITabGroupCell cell)
	{
		if (!(cell == null) && !_cells.Contains(cell))
		{
			int count = _cells.Count;
			cell.CellIndex = count;
			cell.OwnerListView = this;
			_cells.Add(cell);
			if (_cells.Count == 1)
			{
				SelectCell(0);
			}
			else
			{
				cell.IsSelected = false;
			}
		}
	}

	public void SelectCell(int index)
	{
		if (index >= 0 && index < _cells.Count && _selectedIndex != index)
		{
			_ = _selectedIndex;
			_selectedIndex = index;
			for (int i = 0; i < _cells.Count; i++)
			{
				_cells.get_Item(i).IsSelected = i == index;
			}
			OnSelectedIndexChanged?.Invoke(index);
		}
	}

	public void SetData(IList dataSource, int selectedIndex = -1)
	{
		if (dataSource == null || dataSource.Count == 0)
		{
			ClearCells();
			return;
		}
		DataSource = dataSource;
		int count = dataSource.Count;
		ResizeCells(count);
		int num = selectedIndex;
		if (num < 0 || num >= dataSource.Count)
		{
			num = 0;
		}
		RefreshAllCells();
		SelectCell(num);
	}

	public void RefreshAllCells()
	{
		foreach (AUITabGroupCell cell in _cells)
		{
			cell.RefreshCell(DataSource, cell.CellIndex);
		}
	}

	public void RefreshCell(int index)
	{
		if (index >= 0 && index < _cells.Count)
		{
			AUITabGroupCell aUITabGroupCell = _cells.get_Item(index);
			if (aUITabGroupCell != null)
			{
				aUITabGroupCell.RefreshCell(DataSource, index);
			}
		}
	}

	public void RefreshCells(int startIndex, int count)
	{
		int num = Mathf.Min(startIndex + count, _cells.Count);
		for (int i = startIndex; i < num; i++)
		{
			RefreshCell(i);
		}
	}

	public AUITabGroupCell GetCell(int index)
	{
		if (index < 0 || index >= _cells.Count)
		{
			return null;
		}
		return _cells.get_Item(index);
	}

	public void ClearCells()
	{
		_cells.Clear();
		_selectedIndex = -1;
	}

	public void RecycleAllCells()
	{
		for (int num = _cells.Count - 1; num >= 0; num--)
		{
			RecycleCell(_cells.get_Item(num));
		}
		_selectedIndex = -1;
	}

	public void ClearObjectPool()
	{
		while (_objectPool.Count > 0)
		{
			Object.Destroy(_objectPool.Dequeue().gameObject);
		}
	}

	public void DestroyAllCells()
	{
		for (int i = 0; i < _cells.Count; i++)
		{
			Object.Destroy(_cells.get_Item(i).gameObject);
		}
		_cells.Clear();
		ClearObjectPool();
		_selectedIndex = -1;
	}

	public AUITabGroupCell[] GenerateCells(int count)
	{
		if (count <= 0)
		{
			return new AUITabGroupCell[0];
		}
		List<AUITabGroupCell> list = new List<AUITabGroupCell>();
		for (int i = 0; i < count; i++)
		{
			AUITabGroupCell aUITabGroupCell = CreateCell();
			if (aUITabGroupCell != null)
			{
				BindCell(aUITabGroupCell);
				list.Add(aUITabGroupCell);
			}
		}
		return list.ToArray();
	}

	public AUITabGroupCell[] ResizeCells(int targetCount)
	{
		if (targetCount < 0)
		{
			targetCount = 0;
		}
		int count = _cells.Count;
		if (targetCount > count)
		{
			return GenerateCells(targetCount - count);
		}
		if (targetCount < count)
		{
			for (int num = count - 1; num >= targetCount; num--)
			{
				AUITabGroupCell cell = _cells.get_Item(num);
				RecycleCell(cell);
			}
		}
		if (_selectedIndex >= targetCount)
		{
			SelectCell(targetCount - 1);
		}
		return _cells.ToArray();
	}

	public int GetObjectPoolCount()
	{
		return _objectPool.Count;
	}

	public int GetActiveCellCount()
	{
		return _cells.Count;
	}

	public int GetTotalCellCount()
	{
		return _cells.Count + _objectPool.Count;
	}
}
