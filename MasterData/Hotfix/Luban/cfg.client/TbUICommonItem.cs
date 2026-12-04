using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbUICommonItem : BaseTable
{
	private readonly Dictionary<string, UICommonItem> _dataMap;

	private readonly List<UICommonItem> _dataList;

	public Dictionary<string, UICommonItem> DataMap => _dataMap;

	public List<UICommonItem> DataList => _dataList;

	public UICommonItem this[string key] => _dataMap[key];

	public TbUICommonItem(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, UICommonItem>();
		_dataList = new List<UICommonItem>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			UICommonItem uICommonItem = UICommonItem.DeserializeUICommonItem(_buf);
			_dataList.Add(uICommonItem);
			_dataMap.Add(uICommonItem.Id, uICommonItem);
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

	public UICommonItem GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public UICommonItem Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (UICommonItem data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
