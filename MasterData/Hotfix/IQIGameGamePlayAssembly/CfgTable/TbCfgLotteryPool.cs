using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLotteryPool
{
	private readonly Dictionary<int, CfgLotteryPool> _dataMap;

	private readonly List<CfgLotteryPool> _dataList;

	public IReadOnlyDictionary<int, CfgLotteryPool> DataMap => _dataMap;

	public IReadOnlyList<CfgLotteryPool> DataList => _dataList;

	public static string TableFileName { get; } = "lotterypool";

	public TbCfgLotteryPool(ByteBuf _buf)
	{
		_TbCommonLotteryPool commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLotteryPool(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLotteryPool>(num * 3 / 2);
		_dataList = new List<CfgLotteryPool>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLotteryPool cfgLotteryPool = CfgLotteryPool.DeserializeCfgLotteryPool(_buf, commonData);
			_dataList.Add(cfgLotteryPool);
			_dataMap.Add(cfgLotteryPool.Id, cfgLotteryPool);
		}
	}

	public CfgLotteryPool Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLotteryPool] config not found,id:" + key);
		return null;
	}

	public CfgLotteryPool GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLotteryPool LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLotteryPool(loadFunc(TableFileName));
	}
}
