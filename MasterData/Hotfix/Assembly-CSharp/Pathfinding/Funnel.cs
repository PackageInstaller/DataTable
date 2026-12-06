using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public class Funnel
{
	public struct FunnelPortals
	{
		public List<Vector3> left;

		public List<Vector3> right;
	}

	public struct PathPart
	{
		public int startIndex;

		public int endIndex;

		public Vector3 startPoint;

		public Vector3 endPoint;

		public bool isLink;
	}

	public static List<PathPart> SplitIntoParts(Path path)
	{
		List<GraphNode> path2 = path.path;
		List<PathPart> list = ListPool<PathPart>.Claim();
		if (path2 == null || path2.Count == 0)
		{
			return list;
		}
		int i;
		for (i = 0; i < path2.Count; i++)
		{
			if (path2.get_Item(i) is TriangleMeshNode || path2.get_Item(i) is GridNodeBase)
			{
				PathPart item = new PathPart
				{
					startIndex = i
				};
				for (uint graphIndex = path2.get_Item(i).GraphIndex; i < path2.Count && (path2.get_Item(i).GraphIndex == graphIndex || path2.get_Item(i) is NodeLink3Node); i++)
				{
				}
				i = (item.endIndex = i - 1);
				if (item.startIndex == 0)
				{
					item.startPoint = path.vectorPath.get_Item(0);
				}
				else
				{
					item.startPoint = (Vector3)path2.get_Item(item.startIndex - 1).position;
				}
				if (item.endIndex == path2.Count - 1)
				{
					item.endPoint = path.vectorPath.get_Item(path.vectorPath.Count - 1);
				}
				else
				{
					item.endPoint = (Vector3)path2.get_Item(item.endIndex + 1).position;
				}
				list.Add(item);
			}
			else
			{
				if (!(NodeLink2.GetNodeLink(path2.get_Item(i)) != null))
				{
					throw new Exception("Unsupported node type or null node");
				}
				PathPart item2 = new PathPart
				{
					startIndex = i
				};
				uint graphIndex2 = path2.get_Item(i).GraphIndex;
				for (i++; i < path2.Count && path2.get_Item(i).GraphIndex == graphIndex2; i++)
				{
				}
				i--;
				if (i - item2.startIndex != 0)
				{
					if (i - item2.startIndex != 1)
					{
						throw new Exception("NodeLink2 link length greater than two (2) nodes. " + (i - item2.startIndex + 1));
					}
					item2.endIndex = i;
					item2.isLink = true;
					item2.startPoint = (Vector3)path2.get_Item(item2.startIndex).position;
					item2.endPoint = (Vector3)path2.get_Item(item2.endIndex).position;
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public static FunnelPortals ConstructFunnelPortals(List<GraphNode> nodes, PathPart part)
	{
		List<Vector3> list = ListPool<Vector3>.Claim(nodes.Count + 1);
		List<Vector3> list2 = ListPool<Vector3>.Claim(nodes.Count + 1);
		if (nodes == null || nodes.Count == 0)
		{
			return new FunnelPortals
			{
				left = list,
				right = list2
			};
		}
		if (part.endIndex < part.startIndex || part.startIndex < 0 || part.endIndex > nodes.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		list.Add(part.startPoint);
		list2.Add(part.startPoint);
		for (int i = part.startIndex; i < part.endIndex - 1; i++)
		{
			if (!nodes.get_Item(i).GetPortal(nodes.get_Item(i + 1), list, list2, backwards: false))
			{
				list.Add((Vector3)nodes.get_Item(i).position);
				list2.Add((Vector3)nodes.get_Item(i).position);
				list.Add((Vector3)nodes.get_Item(i + 1).position);
				list2.Add((Vector3)nodes.get_Item(i + 1).position);
			}
		}
		list.Add(part.endPoint);
		list2.Add(part.endPoint);
		return new FunnelPortals
		{
			left = list,
			right = list2
		};
	}

	public static void ShrinkPortals(FunnelPortals portals, float shrink)
	{
		if (shrink <= 1E-05f)
		{
			return;
		}
		for (int i = 0; i < portals.left.Count; i++)
		{
			Vector3 vector = portals.left.get_Item(i);
			Vector3 vector2 = portals.right.get_Item(i);
			float magnitude = (vector - vector2).magnitude;
			if (magnitude > 0f)
			{
				float num = Mathf.Min(shrink / magnitude, 0.4f);
				portals.left.set_Item(i, Vector3.Lerp(vector, vector2, num));
				portals.right.set_Item(i, Vector3.Lerp(vector, vector2, 1f - num));
			}
		}
	}

	private static bool UnwrapHelper(Vector3 portalStart, Vector3 portalEnd, Vector3 prevPoint, Vector3 nextPoint, ref Quaternion mRot, ref Vector3 mOffset)
	{
		if (VectorMath.IsColinear(portalStart, portalEnd, nextPoint))
		{
			return false;
		}
		Vector3 vector = portalEnd - portalStart;
		float sqrMagnitude = vector.sqrMagnitude;
		prevPoint -= Vector3.Dot(prevPoint - portalStart, vector) / sqrMagnitude * vector;
		nextPoint -= Vector3.Dot(nextPoint - portalStart, vector) / sqrMagnitude * vector;
		Quaternion quaternion = Quaternion.FromToRotation(nextPoint - portalStart, portalStart - prevPoint);
		mOffset += mRot * (portalStart - quaternion * portalStart);
		mRot *= quaternion;
		return true;
	}

	public static void Unwrap(FunnelPortals funnel, Vector2[] left, Vector2[] right)
	{
		Vector3 fromDirection = Vector3.Cross(funnel.right.get_Item(1) - funnel.left.get_Item(0), funnel.left.get_Item(1) - funnel.left.get_Item(0));
		left[0] = (right[0] = Vector2.zero);
		Vector3 vector = funnel.left.get_Item(1);
		Vector3 vector2 = funnel.right.get_Item(1);
		Vector3 prevPoint = funnel.left.get_Item(0);
		Quaternion mRot = Quaternion.FromToRotation(fromDirection, Vector3.forward);
		Vector3 mOffset = mRot * -funnel.right.get_Item(0);
		for (int i = 1; i < funnel.left.Count; i++)
		{
			if (UnwrapHelper(vector, vector2, prevPoint, funnel.left.get_Item(i), ref mRot, ref mOffset))
			{
				prevPoint = vector;
				vector = funnel.left.get_Item(i);
			}
			left[i] = mRot * funnel.left.get_Item(i) + mOffset;
			if (UnwrapHelper(vector, vector2, prevPoint, funnel.right.get_Item(i), ref mRot, ref mOffset))
			{
				prevPoint = vector2;
				vector2 = funnel.right.get_Item(i);
			}
			right[i] = mRot * funnel.right.get_Item(i) + mOffset;
		}
	}

	private static int FixFunnel(ref Vector2[] left, ref Vector2[] right)
	{
		if (left.Length != right.Length)
		{
			throw new ArgumentException("left and right lists must have equal length");
		}
		if (left.Length < 3)
		{
			return -1;
		}
		int num = 0;
		while (left[1] == left[2] && right[1] == right[2])
		{
			left[1] = left[0];
			right[1] = right[0];
			num++;
			if (left.Length - num < 3)
			{
				return -1;
			}
		}
		Vector2 vector = left[num + 2];
		if (vector == left[num + 1])
		{
			vector = right[num + 2];
		}
		while (VectorMath.IsColinear(left[num], left[num + 1], right[num + 1]) || VectorMath.RightOrColinear(left[num + 1], right[num + 1], vector) == VectorMath.RightOrColinear(left[num + 1], right[num + 1], left[num]))
		{
			left[num + 1] = left[num];
			right[num + 1] = right[num];
			num++;
			if (left.Length - num < 3)
			{
				return -1;
			}
			vector = left[num + 2];
			if (vector == left[num + 1])
			{
				vector = right[num + 2];
			}
		}
		if (!VectorMath.RightOrColinear(left[num], left[num + 1], right[num + 1]) && !VectorMath.IsColinear(left[num], left[num + 1], right[num + 1]))
		{
			Vector2[] array = left;
			left = right;
			right = array;
		}
		return num;
	}

	protected static Vector2 ToXZ(Vector3 p)
	{
		return new Vector2(p.x, p.z);
	}

	protected static Vector3 FromXZ(Vector2 p)
	{
		return new Vector3(p.x, 0f, p.y);
	}

	protected static bool RightOrColinear(Vector2 a, Vector2 b)
	{
		return a.x * b.y - b.x * a.y <= 0f;
	}

	protected static bool LeftOrColinear(Vector2 a, Vector2 b)
	{
		return a.x * b.y - b.x * a.y >= 0f;
	}

	public static List<Vector3> Calculate(FunnelPortals funnel, bool unwrap, bool splitAtEveryPortal)
	{
		Vector2[] left = new Vector2[funnel.left.Count];
		Vector2[] right = new Vector2[funnel.left.Count];
		if (unwrap)
		{
			Unwrap(funnel, left, right);
		}
		else
		{
			for (int i = 0; i < left.Length; i++)
			{
				left[i] = ToXZ(funnel.left.get_Item(i));
				right[i] = ToXZ(funnel.right.get_Item(i));
			}
		}
		Vector2[] array = left;
		int num = FixFunnel(ref left, ref right);
		List<Vector3> list = funnel.left;
		List<Vector3> list2 = funnel.right;
		if (array != left)
		{
			list = funnel.right;
			list2 = funnel.left;
		}
		List<int> list3 = ListPool<int>.Claim();
		if (num == -1)
		{
			list3.Add(0);
			list3.Add(funnel.left.Count - 1);
		}
		else
		{
			Calculate(left, right, num, list3, int.MaxValue, out var _);
		}
		List<Vector3> list4 = ListPool<Vector3>.Claim(list3.Count);
		Vector2 p = left[0];
		int num2 = 0;
		for (int j = 0; j < list3.Count; j++)
		{
			int num3 = list3.get_Item(j);
			if (splitAtEveryPortal)
			{
				Vector2 vector = ((num3 >= 0) ? left[num3] : right[-num3]);
				for (int k = num2 + 1; k < Math.Abs(num3); k++)
				{
					float t = VectorMath.LineIntersectionFactorXZ(FromXZ(left[k]), FromXZ(right[k]), FromXZ(p), FromXZ(vector));
					list4.Add(Vector3.Lerp(list.get_Item(k), list2.get_Item(k), t));
				}
				num2 = Mathf.Abs(num3);
				p = vector;
			}
			if (num3 >= 0)
			{
				list4.Add(list.get_Item(num3));
			}
			else
			{
				list4.Add(list2.get_Item(-num3));
			}
		}
		ListPool<Vector3>.Release(funnel.left);
		ListPool<Vector3>.Release(funnel.right);
		ListPool<int>.Release(list3);
		return list4;
	}

	private static void Calculate(Vector2[] left, Vector2[] right, int startIndex, List<int> funnelPath, int maxCorners, out bool lastCorner)
	{
		if (left.Length != right.Length)
		{
			throw new ArgumentException();
		}
		lastCorner = false;
		int num = startIndex;
		int num2 = startIndex + 1;
		int num3 = startIndex + 1;
		Vector2 vector = left[num];
		Vector2 vector2 = left[num3];
		Vector2 vector3 = right[num2];
		funnelPath.Add(num);
		for (int i = startIndex + 2; i < left.Length; i++)
		{
			if (funnelPath.Count >= maxCorners)
			{
				return;
			}
			if (funnelPath.Count > 2000)
			{
				break;
			}
			Vector2 vector4 = left[i];
			Vector2 vector5 = right[i];
			if (LeftOrColinear(vector3 - vector, vector5 - vector))
			{
				if (!(vector == vector3) && !RightOrColinear(vector2 - vector, vector5 - vector))
				{
					vector = (vector3 = vector2);
					i = (num = (num2 = num3));
					funnelPath.Add(num);
					continue;
				}
				vector3 = vector5;
				num2 = i;
			}
			if (RightOrColinear(vector2 - vector, vector4 - vector))
			{
				if (vector == vector2 || LeftOrColinear(vector3 - vector, vector4 - vector))
				{
					vector2 = vector4;
					num3 = i;
				}
				else
				{
					vector = (vector2 = vector3);
					i = (num = (num3 = num2));
					funnelPath.Add(-num);
				}
			}
		}
		lastCorner = true;
		funnelPath.Add(left.Length - 1);
	}
}
