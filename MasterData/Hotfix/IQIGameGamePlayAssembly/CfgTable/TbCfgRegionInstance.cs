using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgRegionInstance
{
	private readonly Dictionary<int, CfgRegionInstance> _dataMap;

	private readonly List<CfgRegionInstance> _dataList;

	public IReadOnlyDictionary<int, CfgRegionInstance> DataMap => _dataMap;

	public IReadOnlyList<CfgRegionInstance> DataList => _dataList;

	public static string TableFileName { get; } = "regioninstance";

	public TbCfgRegionInstance(ByteBuf _buf)
	{
		_TbCommonRegionInstance commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonRegionInstance(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgRegionInstance>(num * 3 / 2);
		_dataList = new List<CfgRegionInstance>(num);
		for (int i = 0; i < num; i++)
		{
			CfgRegionInstance cfgRegionInstance = CfgRegionInstance.DeserializeCfgRegionInstance(_buf, commonData);
			_dataList.Add(cfgRegionInstance);
			_dataMap.Add(cfgRegionInstance.Id, cfgRegionInstance);
		}
	}

	public CfgRegionInstance Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgRegionInstance] config not found,id:" + key);
		return null;
	}

	public CfgRegionInstance GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgRegionInstance LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgRegionInstance(loadFunc(TableFileName));
	}
}
