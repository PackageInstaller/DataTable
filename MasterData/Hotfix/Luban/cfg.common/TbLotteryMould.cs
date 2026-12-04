using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLotteryMould : BaseTable
{
	private readonly Dictionary<int, LotteryMould> _dataMap;

	private readonly List<LotteryMould> _dataList;

	public Dictionary<int, LotteryMould> DataMap => _dataMap;

	public List<LotteryMould> DataList => _dataList;

	public LotteryMould this[int key] => _dataMap[key];

	public TbLotteryMould(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LotteryMould>();
		_dataList = new List<LotteryMould>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LotteryMould lotteryMould = LotteryMould.DeserializeLotteryMould(_buf);
			_dataList.Add(lotteryMould);
			_dataMap.Add(lotteryMould.Id, lotteryMould);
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

	public LotteryMould GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LotteryMould Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LotteryMould data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
