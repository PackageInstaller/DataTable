using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLotteryCollectReward : BaseTable
{
	private readonly Dictionary<int, LotteryCollectReward> _dataMap;

	private readonly List<LotteryCollectReward> _dataList;

	public Dictionary<int, LotteryCollectReward> DataMap => _dataMap;

	public List<LotteryCollectReward> DataList => _dataList;

	public LotteryCollectReward this[int key] => _dataMap[key];

	public TbLotteryCollectReward(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LotteryCollectReward>();
		_dataList = new List<LotteryCollectReward>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LotteryCollectReward lotteryCollectReward = LotteryCollectReward.DeserializeLotteryCollectReward(_buf);
			_dataList.Add(lotteryCollectReward);
			_dataMap.Add(lotteryCollectReward.Id, lotteryCollectReward);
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

	public LotteryCollectReward GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LotteryCollectReward Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LotteryCollectReward data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
