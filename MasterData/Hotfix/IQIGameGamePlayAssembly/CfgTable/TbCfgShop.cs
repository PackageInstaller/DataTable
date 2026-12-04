using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgShop
{
	private readonly Dictionary<int, CfgShop> _dataMap;

	private readonly List<CfgShop> _dataList;

	public IReadOnlyDictionary<int, CfgShop> DataMap => _dataMap;

	public IReadOnlyList<CfgShop> DataList => _dataList;

	public static string TableFileName { get; } = "shop";

	public TbCfgShop(ByteBuf _buf)
	{
		_TbCommonShop commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonShop(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgShop>(num * 3 / 2);
		_dataList = new List<CfgShop>(num);
		for (int i = 0; i < num; i++)
		{
			CfgShop cfgShop = CfgShop.DeserializeCfgShop(_buf, commonData);
			_dataList.Add(cfgShop);
			_dataMap.Add(cfgShop.Id, cfgShop);
		}
	}

	public CfgShop Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgShop] config not found,id:" + key);
		return null;
	}

	public CfgShop GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgShop LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgShop(loadFunc(TableFileName));
	}
}
