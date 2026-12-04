using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelEntityInfo
{
	private readonly Dictionary<int, CfgLevelEntityInfo> _dataMap;

	private readonly List<CfgLevelEntityInfo> _dataList;

	public IReadOnlyDictionary<int, CfgLevelEntityInfo> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelEntityInfo> DataList => _dataList;

	public static string TableFileName { get; } = "levelentityinfo";

	public TbCfgLevelEntityInfo(ByteBuf _buf)
	{
		_TbCommonLevelEntityInfo commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelEntityInfo(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelEntityInfo>(num * 3 / 2);
		_dataList = new List<CfgLevelEntityInfo>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelEntityInfo cfgLevelEntityInfo = CfgLevelEntityInfo.DeserializeCfgLevelEntityInfo(_buf, commonData);
			_dataList.Add(cfgLevelEntityInfo);
			_dataMap.Add(cfgLevelEntityInfo.Id, cfgLevelEntityInfo);
		}
	}

	public CfgLevelEntityInfo Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelEntityInfo] config not found,id:" + key);
		return null;
	}

	public CfgLevelEntityInfo GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelEntityInfo LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelEntityInfo(loadFunc(TableFileName));
	}
}
