using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelCustomTriggerKey
{
	private readonly Dictionary<int, CfgLevelCustomTriggerKey> _dataMap;

	private readonly List<CfgLevelCustomTriggerKey> _dataList;

	public IReadOnlyDictionary<int, CfgLevelCustomTriggerKey> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelCustomTriggerKey> DataList => _dataList;

	public static string TableFileName { get; } = "levelcustomtriggerkey";

	public TbCfgLevelCustomTriggerKey(ByteBuf _buf)
	{
		_TbCommonLevelCustomTriggerKey commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelCustomTriggerKey(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelCustomTriggerKey>(num * 3 / 2);
		_dataList = new List<CfgLevelCustomTriggerKey>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelCustomTriggerKey cfgLevelCustomTriggerKey = CfgLevelCustomTriggerKey.DeserializeCfgLevelCustomTriggerKey(_buf, commonData);
			_dataList.Add(cfgLevelCustomTriggerKey);
			_dataMap.Add(cfgLevelCustomTriggerKey.Id, cfgLevelCustomTriggerKey);
		}
	}

	public CfgLevelCustomTriggerKey Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelCustomTriggerKey] config not found,id:" + key);
		return null;
	}

	public CfgLevelCustomTriggerKey GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelCustomTriggerKey LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelCustomTriggerKey(loadFunc(TableFileName));
	}
}
