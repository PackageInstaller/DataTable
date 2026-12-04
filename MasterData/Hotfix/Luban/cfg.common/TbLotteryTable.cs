using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLotteryTable : BaseTable
{
	private readonly Dictionary<int, LotteryTable> _dataMap;

	private readonly List<LotteryTable> _dataList;

	public Dictionary<int, LotteryTable> DataMap => _dataMap;

	public List<LotteryTable> DataList => _dataList;

	public LotteryTable this[int key] => _dataMap[key];

	public TbLotteryTable(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LotteryTable>();
		_dataList = new List<LotteryTable>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LotteryTable lotteryTable = LotteryTable.DeserializeLotteryTable(_buf);
			_dataList.Add(lotteryTable);
			_dataMap.Add(lotteryTable.ID, lotteryTable);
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

	public LotteryTable GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LotteryTable Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LotteryTable data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
