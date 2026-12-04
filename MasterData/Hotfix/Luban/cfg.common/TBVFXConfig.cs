using System.Collections.Generic;
using Luban.Serialization;
using cfg.GamePlay;

namespace cfg.common;

public class TBVFXConfig : BaseTable
{
	private readonly Dictionary<int, TBVFXBean> _dataMap;

	private readonly List<TBVFXBean> _dataList;

	public Dictionary<int, TBVFXBean> DataMap => _dataMap;

	public List<TBVFXBean> DataList => _dataList;

	public TBVFXBean this[int key] => _dataMap[key];

	public TBVFXConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TBVFXBean>();
		_dataList = new List<TBVFXBean>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TBVFXBean tBVFXBean = TBVFXBean.DeserializeTBVFXBean(_buf);
			_dataList.Add(tBVFXBean);
			_dataMap.Add(tBVFXBean.Id, tBVFXBean);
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

	public TBVFXBean GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TBVFXBean Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TBVFXBean data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
