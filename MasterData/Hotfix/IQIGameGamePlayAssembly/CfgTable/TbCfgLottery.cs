using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLottery
{
	private readonly Dictionary<int, CfgLottery> _dataMap;

	private readonly List<CfgLottery> _dataList;

	public IReadOnlyDictionary<int, CfgLottery> DataMap => _dataMap;

	public IReadOnlyList<CfgLottery> DataList => _dataList;

	public static string TableFileName { get; } = "lottery";

	public TbCfgLottery(ByteBuf _buf)
	{
		_TbCommonLottery commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLottery(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLottery>(num * 3 / 2);
		_dataList = new List<CfgLottery>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLottery cfgLottery = CfgLottery.DeserializeCfgLottery(_buf, commonData);
			_dataList.Add(cfgLottery);
			_dataMap.Add(cfgLottery.Id, cfgLottery);
		}
	}

	public CfgLottery Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLottery] config not found,id:" + key);
		return null;
	}

	public CfgLottery GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLottery LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLottery(loadFunc(TableFileName));
	}
}
