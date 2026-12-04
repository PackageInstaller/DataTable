using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGachaBox : BaseTable
{
	private readonly Dictionary<int, GachaBox> _dataMap;

	private readonly List<GachaBox> _dataList;

	public Dictionary<int, GachaBox> DataMap => _dataMap;

	public List<GachaBox> DataList => _dataList;

	public GachaBox this[int key] => _dataMap[key];

	public TbGachaBox(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GachaBox>();
		_dataList = new List<GachaBox>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GachaBox gachaBox = GachaBox.DeserializeGachaBox(_buf);
			_dataList.Add(gachaBox);
			_dataMap.Add(gachaBox.ID, gachaBox);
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

	public GachaBox GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GachaBox Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GachaBox data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
