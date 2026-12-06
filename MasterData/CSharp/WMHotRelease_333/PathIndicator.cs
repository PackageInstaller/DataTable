using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PathIndicator
{
	private const string PathIndicator_straightLine = "UIPrefabsInMap/PathIndicator/PathIndicator_straightLine.prefab";

	private const string PathIndicator_corner = "UIPrefabsInMap/PathIndicator/PathIndicator_corner.prefab";

	private const string PathIndicator_end = "UIPrefabsInMap/PathIndicator/PathIndicator_end.prefab";

	private const string PathIndicator_start = "UIPrefabsInMap/PathIndicator/PathIndicator_start.prefab";

	private const string content = "content";

	private const string anchor = "content/anchor";

	private Dictionary<Transform, Transform> _trans2Content = new Dictionary<Transform, Transform>();

	private Dictionary<Transform, Transform> _trans2Anchor = new Dictionary<Transform, Transform>();

	private Transform start;

	private Transform end;

	private List<Transform> straightLines;

	private List<Transform> corners;

	private BaseUnitView _view;

	private Transform _pathIndicatorAnchor;

	private int _straightIndex;

	private int _cornerIndex;

	private static Vector3 DIR_RIGHT = new Vector3(0f, 0f, 0f);

	private static Vector3 DIR_BOTTOM = new Vector3(0f, 90f, 0f);

	private static Vector3 DIR_LEFT = new Vector3(0f, 180f, 0f);

	private static Vector3 DIR_TOP = new Vector3(0f, 270f, 0f);

	public static PathIndicator inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.pathIndicator;
		}
	}

	public PathIndicator()
	{
		Init();
	}

	private void Init()
	{
		GameObject gameObject = new GameObject("pathIndicator");
		gameObject.transform.parent = MapCtrl.inst.transform;
		_pathIndicatorAnchor = gameObject.transform;
		straightLines = new List<Transform>();
		for (int i = 0; i < 10; i++)
		{
			Transform item = CreateNode("UIPrefabsInMap/PathIndicator/PathIndicator_straightLine.prefab");
			straightLines.Add(item);
		}
		corners = new List<Transform>();
		for (int j = 0; j < 10; j++)
		{
			Transform item2 = CreateNode("UIPrefabsInMap/PathIndicator/PathIndicator_corner.prefab");
			corners.Add(item2);
		}
		start = CreateNode("UIPrefabsInMap/PathIndicator/PathIndicator_start.prefab");
		end = CreateNode("UIPrefabsInMap/PathIndicator/PathIndicator_end.prefab");
	}

	private Transform CreateNode(string path)
	{
		Transform transform = Object.Instantiate(WMResources.Load<GameObject>(path)).transform;
		_trans2Content.set_Item(transform, transform.Find("content"));
		_trans2Anchor.set_Item(transform, transform.Find("content/anchor"));
		transform.parent = _pathIndicatorAnchor;
		Recycle(transform);
		return transform;
	}

	public void SetView(BaseUnitView view)
	{
		_view = view;
	}

	public void Refresh()
	{
		Hide();
		GridVector originPos = _view.model.OriginPos;
		GridVector viewPos = _view.GetViewPos();
		List<GridVector> path = GridPathHelper.inst.GetPath(viewPos, _view.model.dynamicId);
		if (path.Count == 0)
		{
			Hide();
			return;
		}
		path.Insert(0, originPos);
		SetDirection(start, GetDirectionForStart(originPos, path.get_Item(1)));
		SetPosition(start, originPos);
		for (int i = 1; i < path.Count - 1; i++)
		{
			GridVector gridVector = path.get_Item(i - 1);
			GridVector nextPos = path.get_Item(i + 1);
			bool flag = IsCorner(gridVector, nextPos);
			Transform transform = null;
			if (flag)
			{
				transform = corners.get_Item(_cornerIndex++);
				SetDirection(transform, GetDirectionForCorner(gridVector, path.get_Item(i), nextPos));
			}
			else
			{
				transform = straightLines.get_Item(_straightIndex++);
				SetDirection(transform, GetDirectionForLine(gridVector, nextPos));
			}
			SetPosition(transform, path.get_Item(i));
		}
		SetDirection(end, GetDirectionForEnd(viewPos, path.get_Item(path.Count - 2)));
		SetPosition(end, viewPos);
	}

	private void SetPosition(Transform node, GridVector gridPos)
	{
		node.position = MapCtrl.ToWorldPosWithHeight(gridPos, offsetForZFight: true);
		BaseSelectGrid.GridProcessWithSlope(MapGridLayout.inst.GetByPos(gridPos).data, _trans2Content.get_Item(node), needAnim: false);
	}

	private void SetDirection(Transform node, Direction dir)
	{
		switch (dir)
		{
		case Direction.Right:
			_trans2Anchor.get_Item(node).localEulerAngles = DIR_RIGHT;
			break;
		case Direction.Bottom:
			_trans2Anchor.get_Item(node).localEulerAngles = DIR_BOTTOM;
			break;
		case Direction.Left:
			_trans2Anchor.get_Item(node).localEulerAngles = DIR_LEFT;
			break;
		case Direction.Top:
			_trans2Anchor.get_Item(node).localEulerAngles = DIR_TOP;
			break;
		}
	}

	private Direction GetDirectionForStart(GridVector curPos, GridVector relativePos)
	{
		if (relativePos.x > curPos.x)
		{
			return Direction.Right;
		}
		if (relativePos.x < curPos.x)
		{
			return Direction.Left;
		}
		if (relativePos.y > curPos.y)
		{
			return Direction.Top;
		}
		return Direction.Bottom;
	}

	private Direction GetDirectionForEnd(GridVector curPos, GridVector relativePos)
	{
		return GetDirectionForStart(relativePos, curPos);
	}

	private Direction GetDirectionForLine(GridVector lastPos, GridVector nextPos)
	{
		if (lastPos.y == nextPos.y)
		{
			return Direction.Right;
		}
		return Direction.Bottom;
	}

	private Direction GetDirectionForCorner(GridVector lastPos, GridVector curPos, GridVector nextPos)
	{
		if ((lastPos.x > nextPos.x && lastPos.y < nextPos.y && lastPos.x == curPos.x) || (lastPos.x < nextPos.x && lastPos.y > nextPos.y && lastPos.y == curPos.y))
		{
			return Direction.Right;
		}
		if ((lastPos.x < nextPos.x && lastPos.y < nextPos.y && lastPos.y == curPos.y) || (lastPos.x > nextPos.x && lastPos.y > nextPos.y && lastPos.x == curPos.x))
		{
			return Direction.Bottom;
		}
		if ((lastPos.x > nextPos.x && lastPos.y < nextPos.y && lastPos.y == curPos.y) || (lastPos.x < nextPos.x && lastPos.y > nextPos.y && lastPos.x == curPos.x))
		{
			return Direction.Left;
		}
		return Direction.Top;
	}

	private bool IsCorner(GridVector lastPost, GridVector nextPos)
	{
		if (lastPost.x != nextPos.x && lastPost.y != nextPos.y)
		{
			return true;
		}
		return false;
	}

	public void Hide()
	{
		_cornerIndex = 0;
		_straightIndex = 0;
		for (int i = 0; i < straightLines.Count; i++)
		{
			Recycle(straightLines.get_Item(i));
		}
		for (int j = 0; j < corners.Count; j++)
		{
			Recycle(corners.get_Item(j));
		}
		Recycle(start);
		Recycle(end);
	}

	private void Recycle(Transform indicator)
	{
		indicator.position = Define.HIDE_POS;
		Transform transform = _trans2Content.get_Item(indicator);
		transform.localPosition = Vector3.zero;
		transform.localEulerAngles = Vector3.zero;
		transform.localScale = Vector3.one;
		Transform transform2 = _trans2Anchor.get_Item(indicator);
		transform2.localEulerAngles = Vector3.zero;
	}

	public void Clear()
	{
	}
}
