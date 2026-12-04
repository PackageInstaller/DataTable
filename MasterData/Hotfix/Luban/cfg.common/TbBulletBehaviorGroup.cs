using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBulletBehaviorGroup : BaseTable
{
	private readonly Dictionary<int, BulletBehaviorGroup> _dataMap;

	private readonly List<BulletBehaviorGroup> _dataList;

	public Dictionary<int, BulletBehaviorGroup> DataMap => _dataMap;

	public List<BulletBehaviorGroup> DataList => _dataList;

	public BulletBehaviorGroup this[int key] => _dataMap[key];

	public TbBulletBehaviorGroup(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BulletBehaviorGroup>();
		_dataList = new List<BulletBehaviorGroup>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BulletBehaviorGroup bulletBehaviorGroup = BulletBehaviorGroup.DeserializeBulletBehaviorGroup(_buf);
			_dataList.Add(bulletBehaviorGroup);
			_dataMap.Add(bulletBehaviorGroup.Id, bulletBehaviorGroup);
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

	public BulletBehaviorGroup GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BulletBehaviorGroup Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BulletBehaviorGroup data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
