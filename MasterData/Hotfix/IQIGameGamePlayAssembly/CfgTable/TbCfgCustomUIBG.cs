using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgCustomUIBG
{
	private readonly Dictionary<int, CfgCustomUIBG> _dataMap;

	private readonly List<CfgCustomUIBG> _dataList;

	public IReadOnlyDictionary<int, CfgCustomUIBG> DataMap => _dataMap;

	public IReadOnlyList<CfgCustomUIBG> DataList => _dataList;

	public static string TableFileName { get; } = "customuibg";

	public TbCfgCustomUIBG(ByteBuf _buf)
	{
		_TbCommonCustomUIBG commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonCustomUIBG(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgCustomUIBG>(num * 3 / 2);
		_dataList = new List<CfgCustomUIBG>(num);
		for (int i = 0; i < num; i++)
		{
			CfgCustomUIBG cfgCustomUIBG = CfgCustomUIBG.DeserializeCfgCustomUIBG(_buf, commonData);
			_dataList.Add(cfgCustomUIBG);
			_dataMap.Add(cfgCustomUIBG.Id, cfgCustomUIBG);
		}
	}

	public CfgCustomUIBG Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgCustomUIBG] config not found,id:" + key);
		return null;
	}

	public CfgCustomUIBG GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgCustomUIBG LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgCustomUIBG(loadFunc(TableFileName));
	}
}
