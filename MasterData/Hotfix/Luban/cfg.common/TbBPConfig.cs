using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBPConfig : BaseTable
{
	private readonly Dictionary<int, BPConfig> _dataMap;

	private readonly List<BPConfig> _dataList;

	public Dictionary<int, BPConfig> DataMap => _dataMap;

	public List<BPConfig> DataList => _dataList;

	public BPConfig this[int key] => _dataMap[key];

	public TbBPConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BPConfig>();
		_dataList = new List<BPConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BPConfig bPConfig = BPConfig.DeserializeBPConfig(_buf);
			_dataList.Add(bPConfig);
			_dataMap.Add(bPConfig.Id, bPConfig);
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

	public BPConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BPConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BPConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
