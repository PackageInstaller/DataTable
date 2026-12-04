using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInstantFireBullet : BaseTable
{
	private readonly Dictionary<int, InstantFireBullet> _dataMap;

	private readonly List<InstantFireBullet> _dataList;

	public Dictionary<int, InstantFireBullet> DataMap => _dataMap;

	public List<InstantFireBullet> DataList => _dataList;

	public InstantFireBullet this[int key] => _dataMap[key];

	public TbInstantFireBullet(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InstantFireBullet>();
		_dataList = new List<InstantFireBullet>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InstantFireBullet instantFireBullet = InstantFireBullet.DeserializeInstantFireBullet(_buf);
			_dataList.Add(instantFireBullet);
			_dataMap.Add(instantFireBullet.Id, instantFireBullet);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public InstantFireBullet GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InstantFireBullet Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InstantFireBullet data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
