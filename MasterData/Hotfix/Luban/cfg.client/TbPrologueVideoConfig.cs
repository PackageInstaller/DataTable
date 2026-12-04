using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbPrologueVideoConfig : BaseTable
{
	private readonly Dictionary<int, PrologueVideoConfig> _dataMap;

	private readonly List<PrologueVideoConfig> _dataList;

	public Dictionary<int, PrologueVideoConfig> DataMap => _dataMap;

	public List<PrologueVideoConfig> DataList => _dataList;

	public PrologueVideoConfig this[int key] => _dataMap[key];

	public TbPrologueVideoConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PrologueVideoConfig>();
		_dataList = new List<PrologueVideoConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PrologueVideoConfig prologueVideoConfig = PrologueVideoConfig.DeserializePrologueVideoConfig(_buf);
			_dataList.Add(prologueVideoConfig);
			_dataMap.Add(prologueVideoConfig.ContentId, prologueVideoConfig);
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

	public PrologueVideoConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PrologueVideoConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PrologueVideoConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
