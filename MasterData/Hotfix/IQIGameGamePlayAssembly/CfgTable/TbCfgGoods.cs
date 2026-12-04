using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGoods
{
	private readonly Dictionary<int, CfgGoods> _dataMap;

	private readonly List<CfgGoods> _dataList;

	public IReadOnlyDictionary<int, CfgGoods> DataMap => _dataMap;

	public IReadOnlyList<CfgGoods> DataList => _dataList;

	public static string TableFileName { get; } = "goods";

	public TbCfgGoods(ByteBuf _buf)
	{
		_TbCommonGoods commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGoods(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGoods>(num * 3 / 2);
		_dataList = new List<CfgGoods>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGoods cfgGoods = CfgGoods.DeserializeCfgGoods(_buf, commonData);
			_dataList.Add(cfgGoods);
			_dataMap.Add(cfgGoods.Id, cfgGoods);
		}
	}

	public CfgGoods Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGoods] config not found,id:" + key);
		return null;
	}

	public CfgGoods GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGoods LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGoods(loadFunc(TableFileName));
	}
}
