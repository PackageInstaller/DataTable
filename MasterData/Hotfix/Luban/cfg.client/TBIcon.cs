using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TBIcon : BaseTable
{
	private readonly Dictionary<int, Icon> _dataMap;

	private readonly List<Icon> _dataList;

	public Dictionary<int, Icon> DataMap => _dataMap;

	public List<Icon> DataList => _dataList;

	public Icon this[int key] => _dataMap[key];

	public TBIcon(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Icon>();
		_dataList = new List<Icon>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Icon icon = Icon.DeserializeIcon(_buf);
			_dataList.Add(icon);
			_dataMap.Add(icon.Id, icon);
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

	public Icon GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Icon Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Icon data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
