using System;
using System.Collections.Generic;

namespace Lens.Simulate.Boid;

public class PointOCTreeManager<T> where T : struct
{
	private static PointOCTreeManager<T> inst;

	private Dictionary<int, PointOctree<T>> dic;

	public Dictionary<int, List<T>> nearBy;

	public static PointOCTreeManager<T> Inst
	{
		get
		{
			if (inst == null)
			{
				inst = new PointOCTreeManager<T>();
				inst.dic = new Dictionary<int, PointOctree<T>>(8);
			}
			return inst;
		}
	}

	public void AddTree(int id, PointOctree<T> data)
	{
		if (dic.ContainsKey(id))
		{
			throw new Exception("ID aleady exist");
		}
		dic.Add(id, data);
	}

	public PointOctree<T> GetTree(int id)
	{
		if (dic.ContainsKey(id))
		{
			return dic.get_Item(id);
		}
		throw new Exception("ID not exist");
	}

	public List<T> GetNearBy(int groupID, int instId)
	{
		int key = groupID * 10000 + instId;
		if (nearBy == null)
		{
			nearBy = new Dictionary<int, List<T>>(1024);
		}
		if (nearBy.ContainsKey(key))
		{
			return nearBy.get_Item(key);
		}
		List<T> list = new List<T>(64);
		nearBy.Add(key, list);
		return list;
	}
}
