using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions;

public class LBrokenLineListRenderer : UILineRendererList
{
	public enum BreakingDirection
	{
		HorizonFirst,
		VerticalFirst
	}

	public enum BreakingType
	{
		TwoSegments,
		ThreeSegments
	}

	public BreakingDirection breakingDirection;

	public BreakingType breakingType;

	public bool updatePositionEveryFrame;

	private readonly List<Vector2> _startPointList = new List<Vector2>();

	private readonly List<Vector2> _endPointList = new List<Vector2>();

	private readonly List<Vector2> _cachePoints = new List<Vector2>();

	private bool _dirty;

	private void Update()
	{
		if (!LineList)
		{
			LineList = true;
		}
		if (!LineCaps)
		{
			LineCaps = true;
		}
		if (updatePositionEveryFrame || _dirty)
		{
			RefreshLinePoints();
		}
		if (_dirty)
		{
			SetAllDirty();
			_dirty = false;
		}
	}

	private void RefreshLinePoints()
	{
		_cachePoints.Clear();
		for (int i = 0; i < _startPointList.Count; i++)
		{
			InternalAddLine(_startPointList.get_Item(i), _endPointList.get_Item(i));
		}
		Points = _cachePoints;
		_dirty = true;
	}

	private void InternalAddLine(Vector2 start, Vector2 end)
	{
		if (breakingType == BreakingType.TwoSegments)
		{
			Vector2 item;
			if (breakingDirection == BreakingDirection.HorizonFirst)
			{
				item = new Vector2(end.x, start.y);
			}
			else
			{
				if (breakingDirection != BreakingDirection.VerticalFirst)
				{
					throw new Exception("Invalid BreakingType");
				}
				item = new Vector2(start.x, end.y);
			}
			_cachePoints.Add(start);
			_cachePoints.Add(item);
			_cachePoints.Add(item);
			_cachePoints.Add(end);
			return;
		}
		Vector2 vector = (start + end) * 0.5f;
		Vector2 item2;
		Vector2 item3;
		if (breakingDirection == BreakingDirection.HorizonFirst)
		{
			item2 = new Vector2(vector.x, start.y);
			item3 = new Vector2(vector.x, end.y);
		}
		else
		{
			if (breakingDirection != BreakingDirection.VerticalFirst)
			{
				throw new Exception("Invalid BreakingType");
			}
			item2 = new Vector2(vector.x, start.y);
			item3 = new Vector2(vector.x, end.y);
		}
		_cachePoints.Add(start);
		_cachePoints.Add(item2);
		_cachePoints.Add(item2);
		_cachePoints.Add(item3);
		_cachePoints.Add(item3);
		_cachePoints.Add(end);
	}

	public void AddLine(Vector2 start, Vector2 end)
	{
		_startPointList.Add(start);
		_endPointList.Add(end);
		InternalAddLine(start, end);
		Points = _cachePoints;
		_dirty = true;
	}

	public void RemoveAll()
	{
		_startPointList.Clear();
		_endPointList.Clear();
		_cachePoints.Clear();
		_dirty = true;
	}
}
