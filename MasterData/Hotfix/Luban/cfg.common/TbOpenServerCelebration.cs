using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbOpenServerCelebration : BaseTable
{
	private readonly Dictionary<int, OpenServerCelebration> _dataMap;

	private readonly List<OpenServerCelebration> _dataList;

	public Dictionary<int, OpenServerCelebration> DataMap => _dataMap;

	public List<OpenServerCelebration> DataList => _dataList;

	public OpenServerCelebration this[int key] => _dataMap[key];

	public TbOpenServerCelebration(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, OpenServerCelebration>();
		_dataList = new List<OpenServerCelebration>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			OpenServerCelebration openServerCelebration = OpenServerCelebration.DeserializeOpenServerCelebration(_buf);
			_dataList.Add(openServerCelebration);
			_dataMap.Add(openServerCelebration.Id, openServerCelebration);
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

	public OpenServerCelebration GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public OpenServerCelebration Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (OpenServerCelebration data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
