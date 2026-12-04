using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbDecoration : BaseTable
{
	private readonly Dictionary<int, DecorationConfig> _dataMap;

	private readonly List<DecorationConfig> _dataList;

	public Dictionary<int, DecorationConfig> DataMap => _dataMap;

	public List<DecorationConfig> DataList => _dataList;

	public DecorationConfig this[int key] => _dataMap[key];

	public TbDecoration(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, DecorationConfig>();
		_dataList = new List<DecorationConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			DecorationConfig decorationConfig = DecorationConfig.DeserializeDecorationConfig(_buf);
			_dataList.Add(decorationConfig);
			_dataMap.Add(decorationConfig.Id, decorationConfig);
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

	public DecorationConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public DecorationConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (DecorationConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
