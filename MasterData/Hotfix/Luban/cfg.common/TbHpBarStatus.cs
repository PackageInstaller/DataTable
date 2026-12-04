using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbHpBarStatus : BaseTable
{
	private readonly Dictionary<int, HpBarStatus> _dataMap;

	private readonly List<HpBarStatus> _dataList;

	public Dictionary<int, HpBarStatus> DataMap => _dataMap;

	public List<HpBarStatus> DataList => _dataList;

	public HpBarStatus this[int key] => _dataMap[key];

	public TbHpBarStatus(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, HpBarStatus>();
		_dataList = new List<HpBarStatus>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			HpBarStatus hpBarStatus = HpBarStatus.DeserializeHpBarStatus(_buf);
			_dataList.Add(hpBarStatus);
			_dataMap.Add(hpBarStatus.Id, hpBarStatus);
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

	public HpBarStatus GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public HpBarStatus Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (HpBarStatus data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
