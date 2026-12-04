using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbInfoHintWindow : BaseTable
{
	private readonly Dictionary<int, InfoHintWindow> _dataMap;

	private readonly List<InfoHintWindow> _dataList;

	public Dictionary<int, InfoHintWindow> DataMap => _dataMap;

	public List<InfoHintWindow> DataList => _dataList;

	public InfoHintWindow this[int key] => _dataMap[key];

	public TbInfoHintWindow(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InfoHintWindow>();
		_dataList = new List<InfoHintWindow>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InfoHintWindow infoHintWindow = InfoHintWindow.DeserializeInfoHintWindow(_buf);
			_dataList.Add(infoHintWindow);
			_dataMap.Add(infoHintWindow.Id, infoHintWindow);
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

	public InfoHintWindow GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InfoHintWindow Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InfoHintWindow data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
