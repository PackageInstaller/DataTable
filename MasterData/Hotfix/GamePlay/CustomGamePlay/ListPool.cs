using System.Collections;
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class ListPool<T> : IListPool where T : IList
{
	public List<IList> _pool = new List<IList>();

	public IList Pop()
	{
		IList list = default(T);
		if (_pool.Count > 0)
		{
			list = _pool[_pool.Count - 1];
			_pool.RemoveAt(_pool.Count - 1);
			return list;
		}
		return ReflectionUtil.CreateInstance(typeof(T)) as IList;
	}

	public void Push(IList item)
	{
		if (item != null)
		{
			item.Clear();
			_pool.Add(item);
		}
	}

	public void Clear()
	{
		for (int i = 0; i < _pool.Count; i++)
		{
			_pool[i].Clear();
		}
		_pool.Clear();
	}
}
