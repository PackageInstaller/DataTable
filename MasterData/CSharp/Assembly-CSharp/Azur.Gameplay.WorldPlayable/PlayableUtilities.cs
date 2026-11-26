using System.Collections.Generic;
using Azur.Gameplay.Table;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public static class PlayableUtilities
{
	public static bool TryGetPlayableAoiRange(int playableId, bool allBlockShow, out Vector3 offset, out float radius)
	{
		offset = Vector3.zero;
		radius = 0f;
		if (playableId == 0)
		{
			return false;
		}
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(playableId);
		if (data == null)
		{
			return false;
		}
		List<List<float>> objectAoiRanges = data.GetObjectAoiRanges();
		int num = TDGameTable.QueryInt(ConstType.AOI_ALWAYS_SHOW_RANGE, 1024);
		if (objectAoiRanges == null || objectAoiRanges.Count == 0)
		{
			radius = (allBlockShow ? ((float)num) : data.aoiRange);
			return true;
		}
		List<(float, Vector3)> list = CollectionPool<List<(float, Vector3)>, (float, Vector3)>.Get();
		list.Clear();
		foreach (List<float> item in objectAoiRanges)
		{
			if (item == null || item.Count < 5)
			{
				continue;
			}
			item.get_Item(0);
			if (allBlockShow)
			{
				list.Add((num, new Vector3(item.get_Item(2), item.get_Item(3), item.get_Item(4))));
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData((int)item.get_Item(1));
			if (!(data2 == null))
			{
				list.Add((data2.aoiRange, new Vector3(item.get_Item(2), item.get_Item(3), item.get_Item(4))));
			}
		}
		list.Add((data.aoiRange, Vector3.zero));
		GetApproxEnclosingCircle(list, out radius, out offset);
		list.Clear();
		CollectionPool<List<(float, Vector3)>, (float, Vector3)>.Release(list);
		offset.y = 0f;
		return true;
	}

	private static void GetApproxEnclosingCircle(List<(float r, Vector3 pos)> circles, out float radius, out Vector3 center)
	{
		radius = 0f;
		center = Vector3.zero;
		if (circles.Count == 0)
		{
			return;
		}
		if (circles.Count == 1)
		{
			center = circles.get_Item(0).Item2;
			radius = circles.get_Item(0).Item1;
			return;
		}
		float y;
		if (circles.Count == 2)
		{
			(float, Vector3) tuple = circles.get_Item(0);
			(float, Vector3) tuple2 = circles.get_Item(1);
			y = (tuple.Item2.y + tuple2.Item2.y) * 0.5f;
			Vector2 vector = new Vector2(tuple.Item2.x, tuple.Item2.z);
			Vector2 vector2 = new Vector2(tuple2.Item2.x, tuple2.Item2.z);
			float num = Vector2.Distance(vector, vector2);
			if (num < 1E-05f)
			{
				center = new Vector3(tuple.Item2.x, y, tuple.Item2.z);
				radius = Mathf.Max(tuple.Item1, tuple2.Item1);
				return;
			}
			if (num + tuple.Item1 <= tuple2.Item1)
			{
				center = new Vector3(tuple2.Item2.x, y, tuple2.Item2.z);
				(radius, _) = tuple2;
				return;
			}
			if (num + tuple2.Item1 <= tuple.Item1)
			{
				center = new Vector3(tuple.Item2.x, y, tuple.Item2.z);
				(radius, _) = tuple;
				return;
			}
			float num2 = (num + tuple2.Item1 - tuple.Item1) * 0.5f;
			Vector2 vector3 = (vector2 - vector) / num;
			Vector2 vector4 = vector + vector3 * num2;
			center = new Vector3(vector4.x, y, vector4.y);
			radius = num2 + tuple.Item1;
			return;
		}
		(float, Vector3) tuple5 = circles.get_Item(0);
		float num3 = tuple5.Item2.x - tuple5.Item1;
		float num4 = tuple5.Item2.x + tuple5.Item1;
		float num5 = tuple5.Item2.z - tuple5.Item1;
		float num6 = tuple5.Item2.z + tuple5.Item1;
		float num7 = tuple5.Item2.y;
		for (int i = 1; i < circles.Count; i++)
		{
			(float, Vector3) tuple6 = circles.get_Item(i);
			num7 += tuple6.Item2.y;
			num3 = Mathf.Min(num3, tuple6.Item2.x - tuple6.Item1);
			num4 = Mathf.Max(num4, tuple6.Item2.x + tuple6.Item1);
			num5 = Mathf.Min(num5, tuple6.Item2.z - tuple6.Item1);
			num6 = Mathf.Max(num6, tuple6.Item2.z + tuple6.Item1);
		}
		y = num7 / (float)circles.Count;
		float num8 = (num3 + num4) * 0.5f;
		float num9 = (num5 + num6) * 0.5f;
		center = new Vector3(num8, y, num9);
		radius = 0f;
		foreach (var circle in circles)
		{
			float num10 = circle.pos.x - num8;
			float num11 = circle.pos.z - num9;
			float b = Mathf.Sqrt(num10 * num10 + num11 * num11) + circle.r;
			radius = Mathf.Max(radius, b);
		}
	}
}
