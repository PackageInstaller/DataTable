using System.Collections.Generic;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class HomeLandVirtualWallMounting
{
	public static bool TryRaycast(HomeLandWallTopologyManager topology, Ray ray, int floor, Vector2Int size, bool alignToBottom, out HomeLandVirtualWallHit hit)
	{
		hit = default;
		if (topology == null || size.x <= 0 || size.y <= 0)
		{
			return false;
		}
		bool result = false;
		float num = float.MaxValue;
		List<HomeLandVirtualWallSpan> list = ListPool<HomeLandVirtualWallSpan>.Get();
		topology.CollectRaycastCandidates(ray, floor, list);
		foreach (HomeLandVirtualWallSpan item in list)
		{
			int gridHeight = GetGridHeight(item);
			if (item.Floor != floor || size.y > gridHeight)
			{
				continue;
			}
			Vector3 worldPoint = GetWorldPoint(item.Start2, 0f);
			Vector3 tangent = GetTangent(item);
			Vector3 frontNormal = GetFrontNormal(item.Axis);
			float num2 = Vector3.Dot(ray.direction, frontNormal);
			if (Mathf.Abs(num2) < 0.0001f)
			{
				continue;
			}
			float num3 = Vector3.Dot(worldPoint - ray.origin, frontNormal) / num2;
			if (num3 <= 0f || num3 >= num)
			{
				continue;
			}
			Vector3 point = ray.GetPoint(num3);
			float num4 = Vector3.Dot(point - worldPoint, tangent);
			float num5 = (float)item.LengthUnits * HomelandConstant.WallTopologyUnitSize;
			if (num4 < 0f || num4 > num5)
			{
				continue;
			}
			Vector3 worldPoint2 = GetWorldPoint(GetGridOrigin2(item), 0f);
			float num6 = Vector3.Dot(point - worldPoint2, tangent) / HomelandConstant.UnitSize;
			float num7 = point.y / HomelandConstant.UnitSize;
			float num8 = (alignToBottom ? 0f : ((float)size.y * 0.5f));
			float num9 = (alignToBottom ? ((float)gridHeight) : ((float)gridHeight - (float)size.y * 0.5f));
			if (num7 < num8 || num7 > num9)
			{
				continue;
			}
			int num10 = Mathf.RoundToInt(num6 - (float)size.x * 0.5f);
			int num11 = ((!alignToBottom) ? Mathf.Clamp(Mathf.RoundToInt(num7 - (float)size.y * 0.5f), 0, gridHeight - size.y) : 0);
			HomeLandWallSurfaceSide homeLandWallSurfaceSide = ((Vector3.Dot(ray.origin - worldPoint, frontNormal) >= 0f) ? HomeLandWallSurfaceSide.Front : HomeLandWallSurfaceSide.Back);
			if ((item.Sides & homeLandWallSurfaceSide) != 0)
			{
				Vector2Int offset = new Vector2Int(num10, num11);
				HomeLandWallAttachmentRequest request = new HomeLandWallAttachmentRequest(item.Id, homeLandWallSurfaceSide, homeLandWallSurfaceSide, item.Floor, num10, num11, size, 0);
				if (topology.CanPlaceOnSurface(request, out var _))
				{
					Vector3 worldCenter = GetWorldCenter(item, offset, size);
					hit = new HomeLandVirtualWallHit(item, homeLandWallSurfaceSide, offset, worldCenter, GetFacingDirection(item.Axis, homeLandWallSurfaceSide));
					num = num3;
					result = true;
				}
			}
		}
		ListPool<HomeLandVirtualWallSpan>.Put(list);
		return result;
	}

	public static Vector3 GetWorldCenter(HomeLandVirtualWallSpan span, Vector2Int offset, Vector2Int size)
	{
		Vector3 worldPoint = GetWorldPoint(GetGridOrigin2(span), 0f);
		Vector3 tangent = GetTangent(span);
		return worldPoint + tangent * (((float)offset.x + (float)size.x * 0.5f) * HomelandConstant.UnitSize) + Vector3.up * (((float)offset.y + (float)size.y * 0.5f) * HomelandConstant.UnitSize);
	}

	public static int GetGridHeight(HomeLandVirtualWallSpan span)
	{
		return span.HeightUnits / 2;
	}

	public static Vector2Int GetGridOrigin2(HomeLandVirtualWallSpan span)
	{
		if ((Mathf.Abs((span.Axis == HomeLandWallEdgeAxis.Horizontal) ? span.Start2.x : span.Start2.y) & 1) == 0)
		{
			return span.Start2;
		}
		return span.Start2 + GetTopologyStep(span);
	}

	public static HomeLandEntityDirection GetFacingDirection(HomeLandWallEdgeAxis axis, HomeLandWallSurfaceSide side)
	{
		if (axis == HomeLandWallEdgeAxis.Horizontal)
		{
			if (side != HomeLandWallSurfaceSide.Front)
			{
				return HomeLandEntityDirection.Down;
			}
			return HomeLandEntityDirection.Up;
		}
		if (side != HomeLandWallSurfaceSide.Front)
		{
			return HomeLandEntityDirection.Left;
		}
		return HomeLandEntityDirection.Right;
	}

	private static Vector3 GetWorldPoint(Vector2Int point2, float height)
	{
		return new Vector3((float)point2.x * HomelandConstant.WallTopologyUnitSize, height, (float)point2.y * HomelandConstant.WallTopologyUnitSize);
	}

	private static Vector3 GetTangent(HomeLandVirtualWallSpan span)
	{
		Vector2Int topologyStep = GetTopologyStep(span);
		return new Vector3(topologyStep.x, 0f, topologyStep.y);
	}

	private static Vector2Int GetTopologyStep(HomeLandVirtualWallSpan span)
	{
		Vector2Int vector2Int = span.End2 - span.Start2;
		int x = ((vector2Int.x != 0) ? ((vector2Int.x > 0) ? 1 : (-1)) : 0);
		int y = ((vector2Int.y != 0) ? ((vector2Int.y > 0) ? 1 : (-1)) : 0);
		return new Vector2Int(x, y);
	}

	private static Vector3 GetFrontNormal(HomeLandWallEdgeAxis axis)
	{
		if (axis != HomeLandWallEdgeAxis.Horizontal)
		{
			return Vector3.right;
		}
		return Vector3.forward;
	}
}
