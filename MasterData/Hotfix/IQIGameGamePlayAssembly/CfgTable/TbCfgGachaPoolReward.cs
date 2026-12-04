using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGachaPoolReward
{
	private readonly Dictionary<int, CfgGachaPoolReward> _dataMap;

	private readonly List<CfgGachaPoolReward> _dataList;

	public IReadOnlyDictionary<int, CfgGachaPoolReward> DataMap => _dataMap;

	public IReadOnlyList<CfgGachaPoolReward> DataList => _dataList;

	public static string TableFileName { get; } = "gachapoolreward";

	public TbCfgGachaPoolReward(ByteBuf _buf)
	{
		_TbCommonGachaPoolReward commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGachaPoolReward(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGachaPoolReward>(num * 3 / 2);
		_dataList = new List<CfgGachaPoolReward>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGachaPoolReward cfgGachaPoolReward = CfgGachaPoolReward.DeserializeCfgGachaPoolReward(_buf, commonData);
			_dataList.Add(cfgGachaPoolReward);
			_dataMap.Add(cfgGachaPoolReward.Id, cfgGachaPoolReward);
		}
	}

	public CfgGachaPoolReward Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGachaPoolReward] config not found,id:" + key);
		return null;
	}

	public CfgGachaPoolReward GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGachaPoolReward LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGachaPoolReward(loadFunc(TableFileName));
	}
}
