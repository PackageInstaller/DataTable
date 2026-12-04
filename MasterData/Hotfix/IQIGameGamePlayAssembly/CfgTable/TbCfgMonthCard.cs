using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMonthCard
{
	private readonly Dictionary<int, CfgMonthCard> _dataMap;

	private readonly List<CfgMonthCard> _dataList;

	public IReadOnlyDictionary<int, CfgMonthCard> DataMap => _dataMap;

	public IReadOnlyList<CfgMonthCard> DataList => _dataList;

	public static string TableFileName { get; } = "monthcard";

	public TbCfgMonthCard(ByteBuf _buf)
	{
		_TbCommonMonthCard commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMonthCard(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMonthCard>(num * 3 / 2);
		_dataList = new List<CfgMonthCard>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMonthCard cfgMonthCard = CfgMonthCard.DeserializeCfgMonthCard(_buf, commonData);
			_dataList.Add(cfgMonthCard);
			_dataMap.Add(cfgMonthCard.Id, cfgMonthCard);
		}
	}

	public CfgMonthCard Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMonthCard] config not found,id:" + key);
		return null;
	}

	public CfgMonthCard GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMonthCard LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMonthCard(loadFunc(TableFileName));
	}
}
