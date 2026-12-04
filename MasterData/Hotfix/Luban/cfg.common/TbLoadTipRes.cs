using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLoadTipRes : BaseTable
{
	private readonly Dictionary<int, LoadTipRes> _dataMap;

	private readonly List<LoadTipRes> _dataList;

	public Dictionary<int, LoadTipRes> DataMap => _dataMap;

	public List<LoadTipRes> DataList => _dataList;

	public LoadTipRes this[int key] => _dataMap[key];

	public TbLoadTipRes(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LoadTipRes>();
		_dataList = new List<LoadTipRes>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LoadTipRes loadTipRes = LoadTipRes.DeserializeLoadTipRes(_buf);
			_dataList.Add(loadTipRes);
			_dataMap.Add(loadTipRes.Id, loadTipRes);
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

	public LoadTipRes GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LoadTipRes Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LoadTipRes data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
