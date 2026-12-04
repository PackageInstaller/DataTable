using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGoodsLibrary
{
	private readonly Dictionary<int, CfgGoodsLibrary> _dataMap;

	private readonly List<CfgGoodsLibrary> _dataList;

	public IReadOnlyDictionary<int, CfgGoodsLibrary> DataMap => _dataMap;

	public IReadOnlyList<CfgGoodsLibrary> DataList => _dataList;

	public static string TableFileName { get; } = "goodslibrary";

	public TbCfgGoodsLibrary(ByteBuf _buf)
	{
		_TbCommonGoodsLibrary commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGoodsLibrary(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGoodsLibrary>(num * 3 / 2);
		_dataList = new List<CfgGoodsLibrary>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGoodsLibrary cfgGoodsLibrary = CfgGoodsLibrary.DeserializeCfgGoodsLibrary(_buf, commonData);
			_dataList.Add(cfgGoodsLibrary);
			_dataMap.Add(cfgGoodsLibrary.Id, cfgGoodsLibrary);
		}
	}

	public CfgGoodsLibrary Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGoodsLibrary] config not found,id:" + key);
		return null;
	}

	public CfgGoodsLibrary GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGoodsLibrary LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGoodsLibrary(loadFunc(TableFileName));
	}
}
