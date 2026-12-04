using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBullet : BaseTable
{
	private readonly Dictionary<int, Bullet> _dataMap;

	private readonly List<Bullet> _dataList;

	public Dictionary<int, Bullet> DataMap => _dataMap;

	public List<Bullet> DataList => _dataList;

	public Bullet this[int key] => _dataMap[key];

	public TbBullet(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Bullet>();
		_dataList = new List<Bullet>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Bullet bullet = Bullet.DeserializeBullet(_buf);
			_dataList.Add(bullet);
			_dataMap.Add(bullet.Id, bullet);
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

	public Bullet GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Bullet Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Bullet data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
