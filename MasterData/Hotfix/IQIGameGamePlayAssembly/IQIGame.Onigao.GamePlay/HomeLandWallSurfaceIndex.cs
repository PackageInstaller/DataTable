using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

internal sealed class HomeLandWallSurfaceIndex
{
	private readonly Dictionary<HomeLandWallSpanId, HomeLandVirtualWallSpan> _activeSpans = new Dictionary<HomeLandWallSpanId, HomeLandVirtualWallSpan>();

	private readonly Dictionary<HomeLandWallUnitEdgeKey, List<HomeLandWallSpanId>> _spansByUnitEdge = new Dictionary<HomeLandWallUnitEdgeKey, List<HomeLandWallSpanId>>();

	private readonly Dictionary<(int floor, HomeLandWallEdgeAxis axis, int line2), List<HomeLandVirtualWallSpan>> _activeSpansByLine = new Dictionary<(int, HomeLandWallEdgeAxis, int), List<HomeLandVirtualWallSpan>>();

	private readonly List<HomeLandVirtualWallSection> _activeWallSections = new List<HomeLandVirtualWallSection>();

	public IReadOnlyDictionary<HomeLandWallSpanId, HomeLandVirtualWallSpan> ActiveSpans => _activeSpans;

	public IReadOnlyList<HomeLandVirtualWallSection> ActiveWallSections => _activeWallSections;

	public void Rebuild(IEnumerable<HomeLandVirtualWallSpan> activeSpans)
	{
		Clear();
		foreach (HomeLandVirtualWallSpan activeSpan in activeSpans)
		{
			_activeSpans.Add(activeSpan.Id, activeSpan);
			AddSpanToIndexes(activeSpan);
		}
		RebuildActiveWallSections();
	}

	public void Clear()
	{
		_activeSpans.Clear();
		_spansByUnitEdge.Clear();
		_activeSpansByLine.Clear();
		_activeWallSections.Clear();
	}

	public bool TryGetActiveSpan(HomeLandWallSpanId spanId, out HomeLandVirtualWallSpan span)
	{
		return _activeSpans.TryGetValue(spanId, out span);
	}

	public bool TryGetSpansAtUnitEdge(HomeLandWallUnitEdgeKey edgeKey, out IReadOnlyList<HomeLandWallSpanId> spans)
	{
		if (_spansByUnitEdge.TryGetValue(edgeKey, out var value))
		{
			spans = value;
			return true;
		}
		spans = Array.Empty<HomeLandWallSpanId>();
		return false;
	}

	public void CollectRaycastCandidates(Ray ray, int floor, List<HomeLandVirtualWallSpan> candidates)
	{
		candidates.Clear();
		foreach (KeyValuePair<(int, HomeLandWallEdgeAxis, int), List<HomeLandVirtualWallSpan>> item in _activeSpansByLine)
		{
			if (item.Key.Item1 != floor)
			{
				continue;
			}
			float num = ((item.Key.Item2 == HomeLandWallEdgeAxis.Horizontal) ? ray.direction.z : ray.direction.x);
			if (Mathf.Abs(num) < 0.0001f)
			{
				continue;
			}
			float num2 = ((item.Key.Item2 == HomeLandWallEdgeAxis.Horizontal) ? ray.origin.z : ray.origin.x);
			float num3 = ((float)item.Key.Item3 * HomelandConstant.WallTopologyUnitSize - num2) / num;
			if (num3 <= 0f)
			{
				continue;
			}
			float num4 = ((item.Key.Item2 == HomeLandWallEdgeAxis.Horizontal) ? (ray.origin.x + ray.direction.x * num3) : (ray.origin.z + ray.direction.z * num3));
			foreach (HomeLandVirtualWallSpan item2 in item.Value)
			{
				int a = ((item.Key.Item2 == HomeLandWallEdgeAxis.Horizontal) ? item2.Start2.x : item2.Start2.y);
				int b = ((item.Key.Item2 == HomeLandWallEdgeAxis.Horizontal) ? item2.End2.x : item2.End2.y);
				float num5 = (float)Mathf.Min(a, b) * HomelandConstant.WallTopologyUnitSize;
				float num6 = (float)Mathf.Max(a, b) * HomelandConstant.WallTopologyUnitSize;
				if (num4 >= num5 - 0.0001f && num4 <= num6 + 0.0001f)
				{
					candidates.Add(item2);
				}
			}
		}
	}

	public bool TryGetCanonicalSurfaceCellSpan(HomeLandVirtualWallSpan sourceSpan, HomeLandWallAttachmentRequest request, HomeLandWallUnitEdgeKey edgeKey, out HomeLandVirtualWallSpan cellSpan)
	{
		cellSpan = null;
		if (!_spansByUnitEdge.TryGetValue(edgeKey, out var value))
		{
			return false;
		}
		foreach (HomeLandWallSpanId item in value)
		{
			if (_activeSpans.TryGetValue(item, out var value2) && value2.NetworkId == sourceSpan.NetworkId && value2.Axis == sourceSpan.Axis && (value2.Sides & request.OccupiedSides) == request.OccupiedSides && (request.OffsetV + request.Size.y) * 2 <= value2.HeightUnits && (cellSpan == null || value2.Id.CompareTo(cellSpan.Id) < 0))
			{
				cellSpan = value2;
			}
		}
		return cellSpan != null;
	}

	public bool IsAttachmentBlockedByCrossingWall(HomeLandVirtualWallSpan sourceSpan, HomeLandWallAttachmentRequest request, Vector2Int start2, Vector2Int end2)
	{
		bool flag = sourceSpan.Axis == HomeLandWallEdgeAxis.Horizontal;
		HomeLandWallEdgeAxis item = (flag ? HomeLandWallEdgeAxis.Vertical : HomeLandWallEdgeAxis.Horizontal);
		int num = (flag ? Mathf.Min(start2.x, end2.x) : Mathf.Min(start2.y, end2.y));
		int num2 = (flag ? Mathf.Max(start2.x, end2.x) : Mathf.Max(start2.y, end2.y));
		int num3 = (flag ? start2.y : start2.x);
		int num4 = request.OffsetV * 2;
		for (int i = num + 1; i < num2; i++)
		{
			if (!_activeSpansByLine.TryGetValue((sourceSpan.Floor, item, i), out var value))
			{
				continue;
			}
			foreach (HomeLandVirtualWallSpan item2 in value)
			{
				if (item2.HeightUnits > num4)
				{
					int num5 = (flag ? Mathf.Min(item2.Start2.y, item2.End2.y) : Mathf.Min(item2.Start2.x, item2.End2.x));
					int num6 = (flag ? Mathf.Max(item2.Start2.y, item2.End2.y) : Mathf.Max(item2.Start2.x, item2.End2.x));
					if (((request.OccupiedSides & HomeLandWallSurfaceSide.Front) != 0 && num5 <= num3 && num6 > num3) || ((request.OccupiedSides & HomeLandWallSurfaceSide.Back) != 0 && num5 < num3 && num6 >= num3))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static HomeLandWallUnitEdgeKey CreateUnitEdgeKey(HomeLandVirtualWallSpan span, Vector2Int edgeStart, Vector2Int edgeEnd)
	{
		return new HomeLandWallUnitEdgeKey(span.Floor, Mathf.Min(edgeStart.x, edgeEnd.x), Mathf.Min(edgeStart.y, edgeEnd.y), span.Axis);
	}

	public static int GetSpanCellOffset(HomeLandVirtualWallSpan span, HomeLandWallUnitEdgeKey edgeKey)
	{
		Vector2Int vector2Int = span.End2 - span.Start2;
		if (span.Axis == HomeLandWallEdgeAxis.Horizontal)
		{
			if (vector2Int.x <= 0)
			{
				return span.Start2.x - edgeKey.X2 - 1;
			}
			return edgeKey.X2 - span.Start2.x;
		}
		if (vector2Int.y <= 0)
		{
			return span.Start2.y - edgeKey.Y2 - 1;
		}
		return edgeKey.Y2 - span.Start2.y;
	}

	private void AddSpanToIndexes(HomeLandVirtualWallSpan span)
	{
		int item = ((span.Axis == HomeLandWallEdgeAxis.Horizontal) ? span.Start2.y : span.Start2.x);
		(int, HomeLandWallEdgeAxis, int) key = (span.Floor, span.Axis, item);
		if (!_activeSpansByLine.TryGetValue(key, out var value))
		{
			value = new List<HomeLandVirtualWallSpan>();
			_activeSpansByLine.Add(key, value);
		}
		value.Add(span);
		Vector2Int vector2Int = span.End2 - span.Start2;
		Vector2Int vector2Int2 = new Vector2Int(Math.Sign(vector2Int.x), Math.Sign(vector2Int.y));
		Vector2Int vector2Int3 = span.Start2;
		for (int i = 0; i < span.LengthUnits; i++)
		{
			Vector2Int vector2Int4 = vector2Int3 + vector2Int2;
			HomeLandWallUnitEdgeKey key2 = new HomeLandWallUnitEdgeKey(span.Floor, Mathf.Min(vector2Int3.x, vector2Int4.x), Mathf.Min(vector2Int3.y, vector2Int4.y), span.Axis);
			if (!_spansByUnitEdge.TryGetValue(key2, out var value2))
			{
				value2 = new List<HomeLandWallSpanId>(1);
				_spansByUnitEdge.Add(key2, value2);
			}
			value2.Add(span.Id);
			vector2Int3 = vector2Int4;
		}
	}

	private void RebuildActiveWallSections()
	{
		_activeWallSections.Clear();
		foreach (KeyValuePair<(int, HomeLandWallEdgeAxis, int), List<HomeLandVirtualWallSpan>> item in _activeSpansByLine)
		{
			List<HomeLandVirtualWallSpan> value = item.Value;
			value.Sort(CompareSpansAlongWallLine);
			HomeLandVirtualWallSection homeLandVirtualWallSection = null;
			int num = int.MinValue;
			foreach (HomeLandVirtualWallSpan item2 in value)
			{
				int spanLineStart = GetSpanLineStart2(item2);
				int spanLineEnd = GetSpanLineEnd2(item2);
				if (homeLandVirtualWallSection == null || spanLineStart > num || homeLandVirtualWallSection.NetworkId != item2.NetworkId || homeLandVirtualWallSection.HeightUnits != item2.HeightUnits || homeLandVirtualWallSection.Sides != item2.Sides)
				{
					homeLandVirtualWallSection = new HomeLandVirtualWallSection(item2);
					_activeWallSections.Add(homeLandVirtualWallSection);
					num = spanLineEnd;
				}
				else
				{
					homeLandVirtualWallSection.AddSpan(item2);
					num = Mathf.Max(num, spanLineEnd);
				}
			}
		}
	}

	private static int CompareSpansAlongWallLine(HomeLandVirtualWallSpan left, HomeLandVirtualWallSpan right)
	{
		int num = GetSpanLineStart2(left).CompareTo(GetSpanLineStart2(right));
		if (num != 0)
		{
			return num;
		}
		num = GetSpanLineEnd2(left).CompareTo(GetSpanLineEnd2(right));
		if (num == 0)
		{
			return left.Id.CompareTo(right.Id);
		}
		return num;
	}

	private static int GetSpanLineStart2(HomeLandVirtualWallSpan span)
	{
		if (span.Axis != HomeLandWallEdgeAxis.Horizontal)
		{
			return Mathf.Min(span.Start2.y, span.End2.y);
		}
		return Mathf.Min(span.Start2.x, span.End2.x);
	}

	private static int GetSpanLineEnd2(HomeLandVirtualWallSpan span)
	{
		if (span.Axis != HomeLandWallEdgeAxis.Horizontal)
		{
			return Mathf.Max(span.Start2.y, span.End2.y);
		}
		return Mathf.Max(span.Start2.x, span.End2.x);
	}
}
