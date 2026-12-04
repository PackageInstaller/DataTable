using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgDropLib
{
	private readonly Dictionary<int, CfgDropLib> _dataMap;

	private readonly List<CfgDropLib> _dataList;

	public IReadOnlyDictionary<int, CfgDropLib> DataMap => _dataMap;

	public IReadOnlyList<CfgDropLib> DataList => _dataList;

	public static string TableFileName { get; } = "droplib";

	public TbCfgDropLib(ByteBuf _buf)
	{
		_TbCommonDropLib commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonDropLib(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgDropLib>(num * 3 / 2);
		_dataList = new List<CfgDropLib>(num);
		for (int i = 0; i < num; i++)
		{
			CfgDropLib cfgDropLib = CfgDropLib.DeserializeCfgDropLib(_buf, commonData);
			_dataList.Add(cfgDropLib);
			_dataMap.Add(cfgDropLib.Id, cfgDropLib);
		}
	}

	public CfgDropLib Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgDropLib] config not found,id:" + key);
		return null;
	}

	public CfgDropLib GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgDropLib LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgDropLib(loadFunc(TableFileName));
	}
}
