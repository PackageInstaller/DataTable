using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgHero
{
	private readonly Dictionary<int, CfgHero> _dataMap;

	private readonly List<CfgHero> _dataList;

	public IReadOnlyDictionary<int, CfgHero> DataMap => _dataMap;

	public IReadOnlyList<CfgHero> DataList => _dataList;

	public static string TableFileName { get; } = "hero";

	public TbCfgHero(ByteBuf _buf)
	{
		_TbCommonHero commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonHero(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgHero>(num * 3 / 2);
		_dataList = new List<CfgHero>(num);
		for (int i = 0; i < num; i++)
		{
			CfgHero cfgHero = CfgHero.DeserializeCfgHero(_buf, commonData);
			_dataList.Add(cfgHero);
			_dataMap.Add(cfgHero.Id, cfgHero);
		}
	}

	public CfgHero Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgHero] config not found,id:" + key);
		return null;
	}

	public CfgHero GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgHero LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgHero(loadFunc(TableFileName));
	}
}
