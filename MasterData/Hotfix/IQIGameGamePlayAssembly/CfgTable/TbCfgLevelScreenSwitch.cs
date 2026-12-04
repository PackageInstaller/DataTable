using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelScreenSwitch
{
	private readonly Dictionary<int, CfgLevelScreenSwitch> _dataMap;

	private readonly List<CfgLevelScreenSwitch> _dataList;

	public IReadOnlyDictionary<int, CfgLevelScreenSwitch> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelScreenSwitch> DataList => _dataList;

	public static string TableFileName { get; } = "levelscreenswitch";

	public TbCfgLevelScreenSwitch(ByteBuf _buf)
	{
		_TbCommonLevelScreenSwitch commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelScreenSwitch(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelScreenSwitch>(num * 3 / 2);
		_dataList = new List<CfgLevelScreenSwitch>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelScreenSwitch cfgLevelScreenSwitch = CfgLevelScreenSwitch.DeserializeCfgLevelScreenSwitch(_buf, commonData);
			_dataList.Add(cfgLevelScreenSwitch);
			_dataMap.Add(cfgLevelScreenSwitch.Id, cfgLevelScreenSwitch);
		}
	}

	public CfgLevelScreenSwitch Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelScreenSwitch] config not found,id:" + key);
		return null;
	}

	public CfgLevelScreenSwitch GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelScreenSwitch LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelScreenSwitch(loadFunc(TableFileName));
	}
}
