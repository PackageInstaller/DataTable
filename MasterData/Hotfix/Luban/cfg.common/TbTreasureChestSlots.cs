using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTreasureChestSlots : BaseTable
{
	private readonly Dictionary<int, TreasureChestSlots> _dataMap;

	private readonly List<TreasureChestSlots> _dataList;

	public Dictionary<int, TreasureChestSlots> DataMap => _dataMap;

	public List<TreasureChestSlots> DataList => _dataList;

	public TreasureChestSlots this[int key] => _dataMap[key];

	public TbTreasureChestSlots(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TreasureChestSlots>();
		_dataList = new List<TreasureChestSlots>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TreasureChestSlots treasureChestSlots = TreasureChestSlots.DeserializeTreasureChestSlots(_buf);
			_dataList.Add(treasureChestSlots);
			_dataMap.Add(treasureChestSlots.Id, treasureChestSlots);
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

	public TreasureChestSlots GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TreasureChestSlots Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TreasureChestSlots data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
