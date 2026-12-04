using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBulletBehavior : BaseTable
{
	private readonly Dictionary<int, BulletBehavior> _dataMap;

	private readonly List<BulletBehavior> _dataList;

	public Dictionary<int, BulletBehavior> DataMap => _dataMap;

	public List<BulletBehavior> DataList => _dataList;

	public BulletBehavior this[int key] => _dataMap[key];

	public TbBulletBehavior(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BulletBehavior>();
		_dataList = new List<BulletBehavior>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BulletBehavior bulletBehavior = BulletBehavior.DeserializeBulletBehavior(_buf);
			_dataList.Add(bulletBehavior);
			_dataMap.Add(bulletBehavior.Id, bulletBehavior);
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

	public BulletBehavior GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BulletBehavior Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BulletBehavior data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
