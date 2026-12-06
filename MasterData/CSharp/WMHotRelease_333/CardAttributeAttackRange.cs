using System.Collections.Generic;
using UnityEngine;

public class CardAttributeAttackRange : HotBehaviour
{
	private enum GridType
	{
		yellow,
		white,
		gray
	}

	public GameObject gray;

	public GameObject white;

	public GameObject yellow;

	public Transform gridParent;

	private const int Range = 5;

	private const int Width = 18;

	private List<GridVector> _mainAttackablePosOffset;

	private bool _isFirst = true;

	private List<GameObject> _yellowGridPool = new List<GameObject>();

	private List<GameObject> _whiteGridPool = new List<GameObject>();

	private List<GameObject> _grayGridPool = new List<GameObject>();

	private int _yellowNeedCount;

	private int _whiteNeedCount;

	private int _grayNeedCount;

	public static CardAttributeAttackRange Get(Transform parent)
	{
		return LogicUtils.AddChild<CardAttributeAttackRange>(parent, "ScenePrefabs/Card/CardAttributeAttackRange", -1, string.Empty);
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
					GameObject gameObject = null;
					zero.x = i;
					zero.y = j;
					if (_mainAttackablePosOffset.ContainsGridVector(zero))
					{
						gameObject = ((!IsOutLine(zero)) ? GetOne(ref _whiteNeedCount, GridType.white) : GetOne(ref _yellowNeedCount, GridType.yellow));
					}
					else
					{
						gameObject = GetOne(ref _grayNeedCount, GridType.gray);
					}
					gameObject.transform.localPosition = new Vector3(18 * i, 18 * j, 0f);
				}
			}
		}
		if (_isFirst)
		{
			_isFirst = false;
			gray.transform.position = Define.HIDE_POS;
			white.transform.position = Define.HIDE_POS;
			yellow.transform.position = Define.HIDE_POS;
		}
	}

	private bool IsOutLine(GridVector gridVector)
	{
		List<GridVector> mainAttackablePosOffset = _mainAttackablePosOffset;
		if (gridVector.x < 0 && gridVector.y > 0)
		{
			GridVector gridVector2 = new GridVector(gridVector.x - 1, gridVector.y);
			GridVector gridVector3 = new GridVector(gridVector.x, gridVector.y + 1);
			GridVector gridVector4 = new GridVector(gridVector.x - 1, gridVector.y + 1);
			return !mainAttackablePosOffset.ContainsGridVector(gridVector4) && (!mainAttackablePosOffset.ContainsGridVector(gridVector2) || !mainAttackablePosOffset.ContainsGridVector(gridVector3));
		}
		if (gridVector.x < 0 && gridVector.y < 0)
		{
			GridVector gridVector5 = new GridVector(gridVector.x - 1, gridVector.y);
			GridVector gridVector6 = new GridVector(gridVector.x, gridVector.y - 1);
			GridVector gridVector7 = new GridVector(gridVector.x - 1, gridVector.y - 1);
			return !mainAttackablePosOffset.ContainsGridVector(gridVector7) && (!mainAttackablePosOffset.ContainsGridVector(gridVector5) || !mainAttackablePosOffset.ContainsGridVector(gridVector6));
		}
		if (gridVector.x > 0 && gridVector.y > 0)
		{
			GridVector gridVector8 = new GridVector(gridVector.x + 1, gridVector.y);
			GridVector gridVector9 = new GridVector(gridVector.x, gridVector.y + 1);
			GridVector gridVector10 = new GridVector(gridVector.x + 1, gridVector.y + 1);
			return !mainAttackablePosOffset.ContainsGridVector(gridVector10) && (!mainAttackablePosOffset.ContainsGridVector(gridVector8) || !mainAttackablePosOffset.ContainsGridVector(gridVector9));
		}
		if (gridVector.x > 0 && gridVector.y < 0)
		{
			GridVector gridVector11 = new GridVector(gridVector.x + 1, gridVector.y);
			GridVector gridVector12 = new GridVector(gridVector.x, gridVector.y - 1);
			GridVector gridVector13 = new GridVector(gridVector.x + 1, gridVector.y - 1);
			return !mainAttackablePosOffset.ContainsGridVector(gridVector13) && (!mainAttackablePosOffset.ContainsGridVector(gridVector11) || !mainAttackablePosOffset.ContainsGridVector(gridVector12));
		}
		if (gridVector.x < 0 && gridVector.y == 0)
		{
			GridVector gridVector14 = new GridVector(gridVector.x - 1, 0);
			return !mainAttackablePosOffset.ContainsGridVector(gridVector14);
		}
		if (gridVector.x > 0 && gridVector.y == 0)
		{
			GridVector gridVector15 = new GridVector(gridVector.x + 1, 0);
			return !mainAttackablePosOffset.ContainsGridVector(gridVector15);
		}
		if (gridVector.x == 0 && gridVector.y > 0)
		{
			GridVector gridVector16 = new GridVector(0, gridVector.y + 1);
			return !mainAttackablePosOffset.ContainsGridVector(gridVector16);
		}
		GridVector gridVector17 = new GridVector(0, gridVector.y - 1);
		return !mainAttackablePosOffset.ContainsGridVector(gridVector17);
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
			GridType.yellow => _yellowGridPool, 
			GridType.white => _whiteGridPool, 
			_ => _grayGridPool, 
		};
	}

	private GameObject CreateGrid(GridType gridType)
	{
		GameObject gameObject;
		switch (gridType)
		{
		case GridType.yellow:
			gameObject = Object.Instantiate(yellow);
			_yellowGridPool.Add(gameObject);
			break;
		case GridType.white:
			gameObject = Object.Instantiate(white);
			_whiteGridPool.Add(gameObject);
			break;
		default:
			gameObject = Object.Instantiate(gray);
			_grayGridPool.Add(gameObject);
			break;
		}
		Transform transform = gameObject.transform;
		transform.SetParent(gridParent);
		transform.localScale = Vector3.one;
		transform.localEulerAngles = Vector3.zero;
		return gameObject;
	}

	public void RecycleAll()
	{
		HideGrids(_yellowGridPool);
		HideGrids(_whiteGridPool);
		HideGrids(_grayGridPool);
		_yellowNeedCount = 0;
		_whiteNeedCount = 0;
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
