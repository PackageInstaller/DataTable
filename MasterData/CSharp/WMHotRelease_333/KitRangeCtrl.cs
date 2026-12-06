using System.Collections.Generic;
using UnityEngine;

public class KitRangeCtrl : HotBehaviour
{
	private enum GridType
	{
		left,
		up,
		gray,
		down,
		right
	}

	public GameObject gray;

	public GameObject down;

	public GameObject up;

	public GameObject left;

	public GameObject right;

	public Transform gridParent;

	private const int Range = 22;

	private KitData _data;

	private bool _isFirst = true;

	private List<GameObject> _grayGridPool = new List<GameObject>();

	private List<GameObject> _leftGridPool = new List<GameObject>();

	private List<GameObject> _upGridPool = new List<GameObject>();

	private List<GameObject> _rightGridPool = new List<GameObject>();

	private List<GameObject> _downGridPool = new List<GameObject>();

	private int _grayNeedCount;

	private int _leftNeedCount;

	private int _upNeedCount;

	private int _rightNeedCount;

	private int _downNeedCount;

	public void Show(KitData data)
	{
		RecycleAll();
		_data = data;
		int x = _data.RectSize.x;
		int y = _data.RectSize.y;
		float num = (float)(y - 1) / 2f * 22f;
		float num2 = (float)(x - 1) / 2f * 22f;
		GridVector zero = GridVector.zero;
		float y2 = num + 22f;
		float y3 = 0f - num - 22f;
		float x2 = 0f - num2 - 22f;
		float x3 = num2 + 22f;
		for (int i = 1; i <= y; i++)
		{
			float y4 = num - (float)((i - 1) * 22);
			for (int j = 1; j <= x; j++)
			{
				float x4 = num2 - (float)((j - 1) * 22);
				if (i == 1)
				{
					GameObject one = GetOne(ref _upNeedCount, GridType.up);
					one.transform.localPosition = new Vector2(x4, y2);
				}
				if (i == y)
				{
					GameObject one2 = GetOne(ref _downNeedCount, GridType.down);
					one2.transform.localPosition = new Vector2(x4, y3);
				}
				if (j == 1)
				{
					GameObject one3 = GetOne(ref _rightNeedCount, GridType.right);
					one3.transform.localPosition = new Vector2(x3, y4);
				}
				if (j == 1)
				{
					GameObject one4 = GetOne(ref _leftNeedCount, GridType.left);
					one4.transform.localPosition = new Vector2(x2, y4);
				}
				GameObject one5 = GetOne(ref _grayNeedCount, GridType.gray);
				one5.transform.localPosition = new Vector2(x4, y4);
			}
		}
		if (_isFirst)
		{
			_isFirst = false;
			gray.transform.position = Define.HIDE_POS;
			down.transform.position = Define.HIDE_POS;
			up.transform.position = Define.HIDE_POS;
			left.transform.position = Define.HIDE_POS;
			right.transform.position = Define.HIDE_POS;
		}
	}

	private GameObject GetOne(ref int useCount, GridType gridType)
	{
		useCount++;
		List<GameObject> pool = GetPool(gridType);
		if (pool.Count >= useCount)
		{
			return pool.get_Item(useCount - 1);
		}
		return CreateGrid(gridType);
	}

	private List<GameObject> GetPool(GridType type)
	{
		return type switch
		{
			GridType.left => _leftGridPool, 
			GridType.up => _upGridPool, 
			GridType.down => _downGridPool, 
			GridType.right => _rightGridPool, 
			_ => _grayGridPool, 
		};
	}

	private GameObject CreateGrid(GridType gridType)
	{
		GameObject gameObject;
		switch (gridType)
		{
		case GridType.left:
			gameObject = Object.Instantiate(left);
			_leftGridPool.Add(gameObject);
			break;
		case GridType.up:
			gameObject = Object.Instantiate(up);
			_upGridPool.Add(gameObject);
			break;
		case GridType.down:
			gameObject = Object.Instantiate(down);
			_downGridPool.Add(gameObject);
			break;
		case GridType.right:
			gameObject = Object.Instantiate(right);
			_rightGridPool.Add(gameObject);
			break;
		default:
			gameObject = Object.Instantiate(gray);
			_grayGridPool.Add(gameObject);
			break;
		}
		Transform transform = gameObject.transform;
		transform.SetParent(gridParent);
		transform.localScale = Vector3.one;
		return gameObject;
	}

	public void RecycleAll()
	{
		HideGrids(_leftGridPool);
		HideGrids(_upGridPool);
		HideGrids(_downGridPool);
		HideGrids(_rightGridPool);
		HideGrids(_grayGridPool);
		_leftNeedCount = 0;
		_upNeedCount = 0;
		_rightNeedCount = 0;
		_downNeedCount = 0;
		_grayNeedCount = 0;
	}

	private void HideGrids(List<GameObject> grids)
	{
		int count = grids.Count;
		for (int i = 0; i < count; i++)
		{
			grids.get_Item(i).transform.position = Define.HIDE_POS;
		}
	}
}
