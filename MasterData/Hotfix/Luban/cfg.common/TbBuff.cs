using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBuff : BaseTable
{
	private readonly Dictionary<int, Buff> _dataMap;

	private readonly List<Buff> _dataList;

	public Dictionary<int, Buff> DataMap => _dataMap;

	public List<Buff> DataList => _dataList;

	public Buff this[int key] => _dataMap[key];

	public TbBuff(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Buff>();
		_dataList = new List<Buff>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Buff buff = Buff.DeserializeBuff(_buf);
			_dataList.Add(buff);
			_dataMap.Add(buff.Id, buff);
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

	public Buff GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Buff Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Buff data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
