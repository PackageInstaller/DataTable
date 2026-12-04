using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAoe : BaseTable
{
	private readonly Dictionary<int, Aoe> _dataMap;

	private readonly List<Aoe> _dataList;

	public Dictionary<int, Aoe> DataMap => _dataMap;

	public List<Aoe> DataList => _dataList;

	public Aoe this[int key] => _dataMap[key];

	public TbAoe(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Aoe>();
		_dataList = new List<Aoe>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Aoe aoe = Aoe.DeserializeAoe(_buf);
			_dataList.Add(aoe);
			_dataMap.Add(aoe.Id, aoe);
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

	public Aoe GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Aoe Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Aoe data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
