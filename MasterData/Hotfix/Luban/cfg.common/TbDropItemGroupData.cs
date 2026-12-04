using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbDropItemGroupData : BaseTable
{
	private readonly Dictionary<int, DropItemGroupData> _dataMap;

	private readonly List<DropItemGroupData> _dataList;

	public Dictionary<int, DropItemGroupData> DataMap => _dataMap;

	public List<DropItemGroupData> DataList => _dataList;

	public DropItemGroupData this[int key] => _dataMap[key];

	public TbDropItemGroupData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, DropItemGroupData>();
		_dataList = new List<DropItemGroupData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			DropItemGroupData dropItemGroupData = DropItemGroupData.DeserializeDropItemGroupData(_buf);
			_dataList.Add(dropItemGroupData);
			_dataMap.Add(dropItemGroupData.Id, dropItemGroupData);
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

	public DropItemGroupData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public DropItemGroupData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (DropItemGroupData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
