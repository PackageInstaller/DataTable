using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbInfinityModeMain : BaseTable
{
	private readonly Dictionary<int, InfinityModeMain> _dataMap;

	private readonly List<InfinityModeMain> _dataList;

	public Dictionary<int, InfinityModeMain> DataMap => _dataMap;

	public List<InfinityModeMain> DataList => _dataList;

	public InfinityModeMain this[int key] => _dataMap[key];

	public TbInfinityModeMain(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, InfinityModeMain>();
		_dataList = new List<InfinityModeMain>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			InfinityModeMain infinityModeMain = InfinityModeMain.DeserializeInfinityModeMain(_buf);
			_dataList.Add(infinityModeMain);
			_dataMap.Add(infinityModeMain.Id, infinityModeMain);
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

	public InfinityModeMain GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public InfinityModeMain Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (InfinityModeMain data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
