using System.Collections.Generic;

public class BaseStaticInfoCache<T>
{
	public delegate T CreateObjectCallBack(int key);

	private CreateObjectCallBack _create;

	private Dictionary<int, T> _cache = new Dictionary<int, T>();

	protected void Init(CreateObjectCallBack create)
	{
		_create = create;
	}

	public T Get(int key)
	{
		if (_cache.ContainsKey(key))
		{
			return _cache.get_Item(key);
		}
		T val = _create(key);
		_cache.Add(key, val);
		return val;
	}

	public void Clear()
	{
		_cache.Clear();
	}
}
