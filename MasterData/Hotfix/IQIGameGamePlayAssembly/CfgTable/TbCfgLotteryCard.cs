using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLotteryCard
{
	private readonly Dictionary<int, CfgLotteryCard> _dataMap;

	private readonly List<CfgLotteryCard> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> packCardsMap { get; private set; }

	public IReadOnlyDictionary<int, CfgLotteryCard> DataMap => _dataMap;

	public IReadOnlyList<CfgLotteryCard> DataList => _dataList;

	public static string TableFileName { get; } = "lotterycard";

	public TbCfgLotteryCard(ByteBuf _buf)
	{
		_TbCommonLotteryCard commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLotteryCard(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLotteryCard>(num * 3 / 2);
		_dataList = new List<CfgLotteryCard>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLotteryCard cfgLotteryCard = CfgLotteryCard.DeserializeCfgLotteryCard(_buf, commonData);
			_dataList.Add(cfgLotteryCard);
			_dataMap.Add(cfgLotteryCard.Id, cfgLotteryCard);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(packCardsMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int num3 = _buf.ReadSize();
			int[] array = new int[num3];
			IReadOnlyList<int> value = array;
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array[k] = num4;
			}
			dictionary.Add(key, value);
		}
	}

	public CfgLotteryCard Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLotteryCard] config not found,id:" + key);
		return null;
	}

	public CfgLotteryCard GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLotteryCard LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLotteryCard(loadFunc(TableFileName));
	}
}
