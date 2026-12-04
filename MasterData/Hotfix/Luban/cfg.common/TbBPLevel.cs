using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBPLevel : BaseTable
{
	private readonly Dictionary<int, BPLevel> _dataMap;

	private readonly List<BPLevel> _dataList;

	public Dictionary<int, BPLevel> DataMap => _dataMap;

	public List<BPLevel> DataList => _dataList;

	public BPLevel this[int key] => _dataMap[key];

	public TbBPLevel(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BPLevel>();
		_dataList = new List<BPLevel>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BPLevel bPLevel = BPLevel.DeserializeBPLevel(_buf);
			_dataList.Add(bPLevel);
			_dataMap.Add(bPLevel.Id, bPLevel);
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

	public BPLevel GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BPLevel Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BPLevel data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
