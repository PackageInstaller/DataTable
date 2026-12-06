using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class BaseSelectGrid
{
	public enum Dir
	{
		left,
		right,
		top,
		bottom
	}

	private GameObject _gameObject;

	private Transform _transform;

	private MapGridType _gridType;

	private GridVector _relativePos;

	private WMTimer _timer;

	private Transform leftBoundary;

	private Transform rightBoundary;

	private Transform topBoundary;

	private Transform bottomBoundary;

	protected readonly Vector3 HIDE_POS = new Vector3(-10000f, -10000f, -10000f);

	protected readonly Vector3 LEFT_BOUNDARY_POS = new Vector3(-0.47f, 0f, 0f);

	protected readonly Vector3 RIGHT_BOUNDARY_POS = new Vector3(0.47f, 0f, 0f);

	protected readonly Vector3 TOP_BOUNDARY_POS = new Vector3(0f, 0.47f, 0f);

	protected readonly Vector3 BOTTOM_BOUNDARY_POS = new Vector3(0f, -0.47f, 0f);

	private readonly GridVector LEFT_OFFSET = GridVector.LEFT;

	private readonly GridVector RIGHT_OFFSET = GridVector.RIGHT;

	private readonly GridVector TOP_OFFSET = GridVector.TOP;

	private readonly GridVector BOTTOM_OFFSET = GridVector.BOTTOM;

	private bool _hasBoundary;

	private Vector3 _worldPos;

	private bool _lit;

	private const float scaleSpeed = 0.3f;

	private static Vector3 scaleForLR = new Vector3(1.2f, 1f, 1f);

	private static Vector3 scaleForTB = new Vector3(1f, 1f, 1.2f);

	private static Vector3 ONE = Vector3.one;

	private static Vector3 START_SIZE = new Vector3(0.3f, 0.3f, 0.3f);

	private static Vector3 _tempVector3 = Vector3.zero;

	public Transform transform
	{
		[CompilerGenerated]
		get
		{
			return _transform;
		}
	}

	public GameObject gameObject
	{
		[CompilerGenerated]
		get
		{
			return _gameObject;
		}
	}

	public GridVector pos
	{
		[CompilerGenerated]
		get
		{
			return _relativePos;
		}
	}

	public MapGridType gridType
	{
		[CompilerGenerated]
		get
		{
			return _gridType;
		}
	}

	public virtual void Init(GameObject go)
	{
		_gameObject = go;
		_transform = go.transform;
		Transform transform = _transform.Find("content/left");
		if (transform == null)
		{
			_hasBoundary = false;
		}
		else
		{
			_hasBoundary = true;
			leftBoundary = transform;
			rightBoundary = _transform.Find("content/right");
			topBoundary = _transform.Find("content/top");
			bottomBoundary = _transform.Find("content/bottom");
		}
		Recycle();
	}

	public void SetGridStyle(MapGridType type)
	{
		_gridType = type;
	}

	public void Show(GridVector relativePos, Vector3 worldPos, MapGridType type, float yield = 0f, bool lit = true)
	{
		_relativePos = relativePos;
		SetGridStyle(type);
		_worldPos = worldPos;
		_lit = lit;
		if (yield > 0.001f)
		{
			_timer = WMTimer.Delay(yield, PlayGridAnim);
		}
		else
		{
			PlayGridAnim();
		}
	}

	private void PlayGridAnim()
	{
		if (!(_transform == null))
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_relativePos);
			_transform.position = _worldPos;
			bool needAnim = _gridType != MapGridType.Dengerous;
			GridProcessWithSlope(byPos.data, _transform, needAnim);
		}
	}

	public static void GridProcessWithSlope(MapGridItemData gridItemData, Transform transform, bool needAnim)
	{
		if (needAnim)
		{
			transform.localScale = START_SIZE;
		}
		if (gridItemData.slopeDir == SlopeDirection.None)
		{
			if (needAnim)
			{
				transform.DOScale(ONE, 0.3f);
			}
			else
			{
				transform.localScale = ONE;
			}
			if (WMUtilPlatform.IsEditor && BattleEditScene.inst != null)
			{
				transform.localEulerAngles = Vector3.zero;
			}
			return;
		}
		if (gridItemData.slopeDir == SlopeDirection.Left)
		{
			transform.localEulerAngles = GetVector3(0f, 0f, gridItemData.slopeAngle);
			transform.localPosition += GetVector3(gridItemData.slopeOffsetX, 0f, 0f);
			if (needAnim)
			{
				transform.DOScale(scaleForLR, 0.3f);
			}
			else
			{
				transform.localScale = scaleForLR;
			}
		}
		else if (gridItemData.slopeDir == SlopeDirection.Right)
		{
			transform.localEulerAngles = GetVector3(0f, 0f, 0f - gridItemData.slopeAngle);
			transform.localPosition += GetVector3(gridItemData.slopeOffsetX, 0f, 0f);
			if (needAnim)
			{
				transform.DOScale(scaleForLR, 0.3f);
			}
			else
			{
				transform.localScale = scaleForLR;
			}
		}
		else if (gridItemData.slopeDir == SlopeDirection.Top)
		{
			transform.localEulerAngles = GetVector3(gridItemData.slopeAngle, 0f, 0f);
			transform.localPosition += GetVector3(0f, 0f, gridItemData.slopeOffsetX);
			if (needAnim)
			{
				transform.DOScale(scaleForTB, 0.3f);
			}
			else
			{
				transform.localScale = scaleForTB;
			}
		}
		else
		{
			transform.localEulerAngles = GetVector3(0f - gridItemData.slopeAngle, 0f, 0f);
			transform.localPosition += GetVector3(0f, 0f, gridItemData.slopeOffsetX);
			if (needAnim)
			{
				transform.DOScale(scaleForTB, 0.3f);
			}
			else
			{
				transform.localScale = scaleForTB;
			}
		}
		transform.localPosition += gridItemData.slopeOffsetForward * transform.up;
	}

	private static Vector3 GetVector3(float x, float y, float z)
	{
		_tempVector3.x = x;
		_tempVector3.y = y;
		_tempVector3.z = z;
		return _tempVector3;
	}

	public virtual void ShowBoundary(List<GridVector> allPos)
	{
		if (_hasBoundary)
		{
			leftBoundary.localPosition = ((!HasNeighborWithSameTypeV3(Dir.left, allPos)) ? LEFT_BOUNDARY_POS : HIDE_POS);
			rightBoundary.localPosition = ((!HasNeighborWithSameTypeV3(Dir.right, allPos)) ? RIGHT_BOUNDARY_POS : HIDE_POS);
			topBoundary.localPosition = ((!HasNeighborWithSameTypeV3(Dir.top, allPos)) ? TOP_BOUNDARY_POS : HIDE_POS);
			bottomBoundary.localPosition = ((!HasNeighborWithSameTypeV3(Dir.bottom, allPos)) ? BOTTOM_BOUNDARY_POS : HIDE_POS);
		}
	}

	public virtual void HideBoundary()
	{
		if (_hasBoundary)
		{
			leftBoundary.localPosition = HIDE_POS;
			rightBoundary.localPosition = HIDE_POS;
			topBoundary.localPosition = HIDE_POS;
			bottomBoundary.localPosition = HIDE_POS;
		}
	}

	public Vector2 GetBoundaryPos(Dir dir)
	{
		return dir switch
		{
			Dir.top => new Vector2(_relativePos.x, (float)_relativePos.y + 0.5f), 
			Dir.bottom => new Vector2(_relativePos.x, (float)_relativePos.y - 0.5f), 
			Dir.left => new Vector2((float)_relativePos.x - 0.5f, _relativePos.y), 
			_ => new Vector2((float)_relativePos.x + 0.5f, _relativePos.y), 
		};
	}

	public virtual void ShowBoundaryV2(Dir dir)
	{
		if (_hasBoundary)
		{
			switch (dir)
			{
			case Dir.top:
				topBoundary.localPosition = TOP_BOUNDARY_POS;
				break;
			case Dir.bottom:
				bottomBoundary.localPosition = BOTTOM_BOUNDARY_POS;
				break;
			case Dir.left:
				leftBoundary.localPosition = LEFT_BOUNDARY_POS;
				break;
			default:
				rightBoundary.localPosition = RIGHT_BOUNDARY_POS;
				break;
			}
		}
	}

	protected bool HasNeighborWithSameType(Dir dir, List<GridVector> all)
	{
		GridVector gridVector = null;
		switch (dir)
		{
		case Dir.left:
			gridVector = _relativePos + LEFT_OFFSET;
			break;
		case Dir.right:
			gridVector = _relativePos + RIGHT_OFFSET;
			break;
		case Dir.top:
			gridVector = _relativePos + TOP_OFFSET;
			break;
		case Dir.bottom:
			gridVector = _relativePos + BOTTOM_OFFSET;
			break;
		}
		BaseSelectGrid byPos = SelectGridManager.inst.GetByPos(gridVector);
		if (all.ContainsGridVector(gridVector) && byPos != null && byPos.gridType == _gridType)
		{
			return true;
		}
		return false;
	}

	protected bool HasNeighborWithSameTypeV3(Dir dir, List<GridVector> all)
	{
		if (!HasNeighborWithSameType(dir, all))
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			for (int i = 0; i < all.Count; i++)
			{
				switch (dir)
				{
				case Dir.right:
					if (all.get_Item(i).x <= _relativePos.x)
					{
						break;
					}
					if (all.get_Item(i).x == _relativePos.x + 1)
					{
						if (all.get_Item(i).y > _relativePos.y)
						{
							flag3 = true;
						}
						else
						{
							if (all.get_Item(i).y >= _relativePos.y)
							{
								return true;
							}
							flag2 = true;
						}
					}
					if (all.get_Item(i).y == _relativePos.y)
					{
						flag = true;
					}
					break;
				case Dir.left:
					if (all.get_Item(i).x >= _relativePos.x)
					{
						break;
					}
					if (all.get_Item(i).x == _relativePos.x - 1)
					{
						if (all.get_Item(i).y > _relativePos.y)
						{
							flag3 = true;
						}
						else
						{
							if (all.get_Item(i).y >= _relativePos.y)
							{
								return true;
							}
							flag2 = true;
						}
					}
					if (all.get_Item(i).y == _relativePos.y)
					{
						flag = true;
					}
					break;
				case Dir.bottom:
					if (all.get_Item(i).y >= _relativePos.y)
					{
						break;
					}
					if (all.get_Item(i).y == _relativePos.y - 1)
					{
						if (all.get_Item(i).x > _relativePos.x)
						{
							flag3 = true;
						}
						else
						{
							if (all.get_Item(i).x >= _relativePos.x)
							{
								return true;
							}
							flag2 = true;
						}
					}
					if (all.get_Item(i).x == _relativePos.x)
					{
						flag = true;
					}
					break;
				default:
					if (all.get_Item(i).y <= _relativePos.y)
					{
						break;
					}
					if (all.get_Item(i).y == _relativePos.y + 1)
					{
						if (all.get_Item(i).x > _relativePos.x)
						{
							flag3 = true;
						}
						else
						{
							if (all.get_Item(i).x >= _relativePos.x)
							{
								return true;
							}
							flag2 = true;
						}
					}
					if (all.get_Item(i).x == _relativePos.x)
					{
						flag = true;
					}
					break;
				}
				if (flag2 && flag3 && flag)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public virtual void Recycle()
	{
		WMTimer.Cancel(_timer);
		_gridType = MapGridType.Walkable;
		_transform.position = HIDE_POS;
		HideBoundary();
	}

	public static void ResetGridAngleAndScale(Transform ts)
	{
		ts.localEulerAngles = Vector3.zero;
		ts.localScale = Vector3.one;
	}
}
