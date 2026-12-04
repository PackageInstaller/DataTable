using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbDriftPlatformInstance : BaseTable
{
	private readonly Dictionary<int, DriftPlatformInstance> _dataMap;

	private readonly List<DriftPlatformInstance> _dataList;

	public Dictionary<int, DriftPlatformInstance> DataMap => _dataMap;

	public List<DriftPlatformInstance> DataList => _dataList;

	public DriftPlatformInstance this[int key] => _dataMap[key];

	public TbDriftPlatformInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, DriftPlatformInstance>();
		_dataList = new List<DriftPlatformInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			DriftPlatformInstance driftPlatformInstance = DriftPlatformInstance.DeserializeDriftPlatformInstance(_buf);
			_dataList.Add(driftPlatformInstance);
			_dataMap.Add(driftPlatformInstance.Id, driftPlatformInstance);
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

	public DriftPlatformInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public DriftPlatformInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (DriftPlatformInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
