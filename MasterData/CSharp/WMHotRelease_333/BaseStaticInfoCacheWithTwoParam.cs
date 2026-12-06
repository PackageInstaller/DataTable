using System.Collections.Generic;

public class BaseStaticInfoCacheWithTwoParam<T>
{
	public delegate T CreateObjectCallBack(string key1, string key2);

	private CreateObjectCallBack _create;

	private Dictionary<string, T> _cache = new Dictionary<string, T>();

	protected void Init(CreateObjectCallBack create)
	{
		_create = create;
	}

	protected virtual string GetKey(string key1, string key2)
	{
		return key1 + "_" + key2;
	}

	public T Get(string key1, string key2)
	{
		string key3 = GetKey(key1, key2);
		if (_cache.ContainsKey(key3))
		{
			return _cache.get_Item(key3);
		}
		T val = _create(key1, key2);
		_cache.Add(key3, val);
		return val;
	}

	public void Clear()
	{
		_cache.Clear();
	}
}
