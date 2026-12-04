using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgExchange
{
	private readonly Dictionary<int, CfgExchange> _dataMap;

	private readonly List<CfgExchange> _dataList;

	public IReadOnlyDictionary<int, CfgExchange> DataMap => _dataMap;

	public IReadOnlyList<CfgExchange> DataList => _dataList;

	public static string TableFileName { get; } = "exchange";

	public TbCfgExchange(ByteBuf _buf)
	{
		_TbCommonExchange commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonExchange(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgExchange>(num * 3 / 2);
		_dataList = new List<CfgExchange>(num);
		for (int i = 0; i < num; i++)
		{
			CfgExchange cfgExchange = CfgExchange.DeserializeCfgExchange(_buf, commonData);
			_dataList.Add(cfgExchange);
			_dataMap.Add(cfgExchange.Id, cfgExchange);
		}
	}

	public CfgExchange Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgExchange] config not found,id:" + key);
		return null;
	}

	public CfgExchange GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgExchange LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgExchange(loadFunc(TableFileName));
	}
}
