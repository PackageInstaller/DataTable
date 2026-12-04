using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMediaSubscribe : BaseTable
{
	private readonly Dictionary<int, MediaSubscribe> _dataMap;

	private readonly List<MediaSubscribe> _dataList;

	public Dictionary<int, MediaSubscribe> DataMap => _dataMap;

	public List<MediaSubscribe> DataList => _dataList;

	public MediaSubscribe this[int key] => _dataMap[key];

	public TbMediaSubscribe(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MediaSubscribe>();
		_dataList = new List<MediaSubscribe>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MediaSubscribe mediaSubscribe = MediaSubscribe.DeserializeMediaSubscribe(_buf);
			_dataList.Add(mediaSubscribe);
			_dataMap.Add(mediaSubscribe.Id, mediaSubscribe);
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

	public MediaSubscribe GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MediaSubscribe Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MediaSubscribe data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
