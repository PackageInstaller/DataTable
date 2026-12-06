using System.Collections.Generic;
using UnityEngine;

public class CardWeaponAttackRangeCtrl : HotBehaviour
{
	private enum GridType
	{
		Yellow,
		Center
	}

	public GameObject Center;

	public GameObject Yellow;

	public Transform GridParent;

	private const int range = 5;

	private const float width = 20.1f;

	private List<GridVector> _mainAttackablePosOffset;

	private bool _isFirst = true;

	private List<GameObject> _yellowGridPool = new List<GameObject>();

	private List<GameObject> _centerGridPool = new List<GameObject>();

	private int _yellowNeedCount;

	private int _centerNeedCount;

	public static CardWeaponAttackRangeCtrl Get(Transform parent)
	{
		return LogicUtils.AddChild<CardWeaponAttackRangeCtrl>(parent, "ScenePrefabs/CardAttribute/CardWeaponAttackRange", -1, string.Empty);
	}

	public void Show(CardBaseModel cardBaseModel)
	{
		RecycleAll();
		_mainAttackablePosOffset = MapGridRange.CalcRange(cardBaseModel.mainWeaponAttackPosConfigStr);
		GridVector zero = GridVector.zero;
		for (int i = -5; i <= 5; i++)
		{
			for (int j = -5; j <= 5; j++)
			{
				if (Mathf.Abs(i) + Mathf.Abs(j) <= 5 && (i != 0 || j != 0))
				{
					zero.x = i;
					zero.y = j;
					if (_mainAttackablePosOffset.ContainsGridVector(zero))
					{
						GameObject one = GetOne(ref _yellowNeedCount, GridType.Yellow);
						one.transform.localPosition = new Vector3(20.1f * (float)i, 20.1f * (float)j, 0f);
					}
				}
			}
		}
		if (_isFirst)
		{
			_isFirst = false;
			Yellow.transform.position = Define.HIDE_POS;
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
		if (type == GridType.Yellow)
		{
			return _yellowGridPool;
		}
		return _centerGridPool;
	}

	private GameObject CreateGrid(GridType gridType)
	{
		GameObject gameObject;
		if (gridType == GridType.Yellow)
		{
			gameObject = Object.Instantiate(Yellow);
			_yellowGridPool.Add(gameObject);
		}
		else
		{
			gameObject = Object.Instantiate(Center);
			_centerGridPool.Add(gameObject);
		}
		Transform transform = gameObject.transform;
		transform.SetParent(GridParent);
		transform.localScale = Vector3.one;
		transform.localEulerAngles = Vector3.zero;
		return gameObject;
	}

	public void RecycleAll()
	{
		HideGrids(_yellowGridPool);
		HideGrids(_centerGridPool);
		_yellowNeedCount = 0;
		_centerNeedCount = 0;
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
