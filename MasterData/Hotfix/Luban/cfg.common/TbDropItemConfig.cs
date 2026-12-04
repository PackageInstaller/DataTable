using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbDropItemConfig : BaseTable
{
	private readonly Dictionary<int, DropItemConfig> _dataMap;

	private readonly List<DropItemConfig> _dataList;

	public Dictionary<int, DropItemConfig> DataMap => _dataMap;

	public List<DropItemConfig> DataList => _dataList;

	public DropItemConfig this[int key] => _dataMap[key];

	public TbDropItemConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, DropItemConfig>();
		_dataList = new List<DropItemConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			DropItemConfig dropItemConfig = DropItemConfig.DeserializeDropItemConfig(_buf);
			_dataList.Add(dropItemConfig);
			_dataMap.Add(dropItemConfig.Id, dropItemConfig);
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

	public DropItemConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public DropItemConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (DropItemConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
