using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSoul
{
	private readonly Dictionary<int, CfgSoul> _dataMap;

	private readonly List<CfgSoul> _dataList;

	public IReadOnlyDictionary<int, CfgSoul> DataMap => _dataMap;

	public IReadOnlyList<CfgSoul> DataList => _dataList;

	public static string TableFileName { get; } = "soul";

	public TbCfgSoul(ByteBuf _buf)
	{
		_TbCommonSoul commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSoul(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSoul>(num * 3 / 2);
		_dataList = new List<CfgSoul>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSoul cfgSoul = CfgSoul.DeserializeCfgSoul(_buf, commonData);
			_dataList.Add(cfgSoul);
			_dataMap.Add(cfgSoul.Id, cfgSoul);
		}
	}

	public CfgSoul Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSoul] config not found,id:" + key);
		return null;
	}

	public CfgSoul GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSoul LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSoul(loadFunc(TableFileName));
	}
}
