using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgI18N
{
	private readonly Dictionary<int, CfgI18N> _dataMap;

	private readonly List<CfgI18N> _dataList;

	public IReadOnlyDictionary<int, CfgI18N> DataMap => _dataMap;

	public IReadOnlyList<CfgI18N> DataList => _dataList;

	public static string TableFileName { get; } = "i18n";

	public TbCfgI18N(ByteBuf _buf)
	{
		_TbCommonI18N commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonI18N(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgI18N>(num * 3 / 2);
		_dataList = new List<CfgI18N>(num);
		for (int i = 0; i < num; i++)
		{
			CfgI18N cfgI18N = CfgI18N.DeserializeCfgI18N(_buf, commonData);
			_dataList.Add(cfgI18N);
			_dataMap.Add(cfgI18N.Id, cfgI18N);
		}
	}

	public CfgI18N Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgI18N] config not found,id:" + key);
		return null;
	}

	public CfgI18N GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgI18N LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgI18N(loadFunc(TableFileName));
	}
}
