using System.Collections.Generic;
using UnityEngine;

public class SelectGridPool
{
	private Dictionary<MapGridType, List<BaseSelectGrid>> _pool = new Dictionary<MapGridType, List<BaseSelectGrid>>();

	private Dictionary<MapGridType, List<BaseSelectGrid>> _gridsInUsing = new Dictionary<MapGridType, List<BaseSelectGrid>>();

	private Dictionary<MapGridType, GameObject> _loadCache = new Dictionary<MapGridType, GameObject>();

	private Transform _gridParent;

	private List<BaseSelectGrid> _getGridsCache = new List<BaseSelectGrid>();

	public void Init(Transform gridParent)
	{
		_gridParent = gridParent;
		foreach (KeyValuePair<MapGridType, string> item in SelectGridDefine.GridType2PathMap)
		{
			string value = item.Value;
			MapGridType key = item.Key;
			GameObject value2 = WMResources.Load<GameObject>(value);
			_loadCache.Add(key, value2);
			_pool.set_Item(key, new List<BaseSelectGrid>());
			_gridsInUsing.set_Item(key, new List<BaseSelectGrid>());
		}
	}

	public List<BaseSelectGrid> GetGrids(MapGridType type, int count)
	{
		_getGridsCache.Clear();
		for (int i = 0; i < count; i++)
		{
			_getGridsCache.Add(GetOne(type));
		}
		return _getGridsCache;
	}

	public List<BaseSelectGrid> GetAllUsingGrids()
	{
		_getGridsCache.Clear();
		foreach (KeyValuePair<MapGridType, List<BaseSelectGrid>> item in _gridsInUsing)
		{
			_getGridsCache.AddRange(item.Value);
		}
		return _getGridsCache;
	}

	public List<BaseSelectGrid> GetUsingGrids(MapGridType type)
	{
		_getGridsCache.Clear();
		_getGridsCache.AddRange(_gridsInUsing.get_Item(type));
		return _getGridsCache;
	}

	public Dictionary<int, GridVector> GetUsingPos()
	{
		Dictionary<int, GridVector> dictionary = new Dictionary<int, GridVector>();
		foreach (KeyValuePair<MapGridType, List<BaseSelectGrid>> item in _gridsInUsing)
		{
			List<BaseSelectGrid> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				GridVector pos = value.get_Item(i).pos;
				dictionary.set_Item(pos.ToInt(), pos);
			}
		}
		return dictionary;
	}

	private BaseSelectGrid GetOne(MapGridType type)
	{
		if (!_pool.ContainsKey(type))
		{
			if (WMUtilPlatform.IsEditor)
			{
				Debug.LogError("SelectGridPool.GetOne doesn't contains type: " + type);
			}
			else
			{
				Debug.LogWarning("SelectGridPool.GetOne doesn't contains type: " + type);
			}
		}
		if (_pool.get_Item(type).Count > 0)
		{
			return GetFromPool(type);
		}
		return CreateOneGrid(type);
	}

	private BaseSelectGrid CreateOneGrid(MapGridType type)
	{
		string path = SelectGridDefine.GridType2PathMap.get_Item(type);
		GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>(path));
		Transform transform = gameObject.transform;
		transform.SetParent(_gridParent);
		transform.position = Define.HIDE_POS;
		BaseSelectGrid baseSelectGrid = new BaseSelectGrid();
		baseSelectGrid.Init(gameObject);
		_gridsInUsing.get_Item(type).Add(baseSelectGrid);
		return baseSelectGrid;
	}

	private BaseSelectGrid GetFromPool(MapGridType type)
	{
		BaseSelectGrid baseSelectGrid = _pool.get_Item(type).get_Item(0);
		_pool.get_Item(type).RemoveAt(0);
		_gridsInUsing.get_Item(type).Add(baseSelectGrid);
		return baseSelectGrid;
	}

	public void Recycle(MapGridType type)
	{
		while (_gridsInUsing.get_Item(type).Count > 0)
		{
			BaseSelectGrid baseSelectGrid = _gridsInUsing.get_Item(type).get_Item(0);
			ResetGridAngleAndScale(baseSelectGrid.transform);
			_gridsInUsing.get_Item(type).RemoveAt(0);
			baseSelectGrid.Recycle();
			_pool.get_Item(type).Add(baseSelectGrid);
		}
	}

	private void ResetGridAngleAndScale(Transform ts)
	{
		ts.localEulerAngles = Vector3.zero;
		ts.localScale = Vector3.one;
	}

	public void RecycleAll()
	{
		foreach (KeyValuePair<MapGridType, List<BaseSelectGrid>> item in _gridsInUsing)
		{
			Recycle(item.Key);
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<MapGridType, List<BaseSelectGrid>> item in _pool)
		{
			item.Value.Clear();
		}
		_pool.Clear();
	}
}
