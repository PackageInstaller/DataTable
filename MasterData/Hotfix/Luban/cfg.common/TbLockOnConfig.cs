using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLockOnConfig : BaseTable
{
	private readonly Dictionary<int, LockOnConfig> _dataMap;

	private readonly List<LockOnConfig> _dataList;

	public Dictionary<int, LockOnConfig> DataMap => _dataMap;

	public List<LockOnConfig> DataList => _dataList;

	public LockOnConfig this[int key] => _dataMap[key];

	public TbLockOnConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LockOnConfig>();
		_dataList = new List<LockOnConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LockOnConfig lockOnConfig = LockOnConfig.DeserializeLockOnConfig(_buf);
			_dataList.Add(lockOnConfig);
			_dataMap.Add(lockOnConfig.Id, lockOnConfig);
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

	public LockOnConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LockOnConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LockOnConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
