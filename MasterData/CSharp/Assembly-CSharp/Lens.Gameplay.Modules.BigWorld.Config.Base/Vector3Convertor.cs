using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Base;

public static class Vector3Convertor
{
	public static Vector3 ToVec2(this List<int> v)
	{
		float y = ((v.Count > 1) ? v.get_Item(1) : 0);
		return new Vector2((v.Count > 0) ? v.get_Item(0) : 0, y);
	}

	public static Vector3 ToVec2(this List<float> v)
	{
		float y = ((v.Count > 1) ? v.get_Item(1) : 0f);
		return new Vector2((v.Count > 0) ? v.get_Item(0) : 0f, y);
	}

	public static Vector3 ToVec3(this List<float> v)
	{
		float z = ((v.Count > 2) ? v.get_Item(2) : 0f);
		float y = ((v.Count > 1) ? v.get_Item(1) : 0f);
		return new Vector3((v.Count > 0) ? v.get_Item(0) : 0f, y, z);
	}

	public static Vector3 ToVec3(this List<string> v)
	{
		float z = ((v.Count > 2) ? v.get_Item(2).ToFloat() : 0f);
		float y = ((v.Count > 1) ? v.get_Item(1).ToFloat() : 0f);
		return new Vector3((v.Count > 0) ? v.get_Item(0).ToFloat() : 0f, y, z);
	}

	public static List<Vector3> ToVector3List(this List<List<float>> lst)
	{
		List<Vector3> list = new List<Vector3>(lst.Count);
		foreach (List<float> item in lst)
		{
			list.Add(item.ToVec3());
		}
		return list;
	}
}
