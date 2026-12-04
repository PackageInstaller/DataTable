using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLoadTipSet : BaseTable
{
	private readonly Dictionary<int, LoadTipSet> _dataMap;

	private readonly List<LoadTipSet> _dataList;

	public Dictionary<int, LoadTipSet> DataMap => _dataMap;

	public List<LoadTipSet> DataList => _dataList;

	public LoadTipSet this[int key] => _dataMap[key];

	public TbLoadTipSet(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LoadTipSet>();
		_dataList = new List<LoadTipSet>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LoadTipSet loadTipSet = LoadTipSet.DeserializeLoadTipSet(_buf);
			_dataList.Add(loadTipSet);
			_dataMap.Add(loadTipSet.Id, loadTipSet);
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

	public LoadTipSet GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LoadTipSet Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LoadTipSet data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
