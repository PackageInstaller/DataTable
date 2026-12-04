using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgNonLevelExecution
{
	private readonly Dictionary<int, CfgNonLevelExecution> _dataMap;

	private readonly List<CfgNonLevelExecution> _dataList;

	public IReadOnlyDictionary<int, CfgNonLevelExecution> DataMap => _dataMap;

	public IReadOnlyList<CfgNonLevelExecution> DataList => _dataList;

	public static string TableFileName { get; } = "nonlevelexecution";

	public TbCfgNonLevelExecution(ByteBuf _buf)
	{
		_TbCommonNonLevelExecution commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonNonLevelExecution(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgNonLevelExecution>(num * 3 / 2);
		_dataList = new List<CfgNonLevelExecution>(num);
		for (int i = 0; i < num; i++)
		{
			CfgNonLevelExecution cfgNonLevelExecution = CfgNonLevelExecution.DeserializeCfgNonLevelExecution(_buf, commonData);
			_dataList.Add(cfgNonLevelExecution);
			_dataMap.Add(cfgNonLevelExecution.Id, cfgNonLevelExecution);
		}
	}

	public CfgNonLevelExecution Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgNonLevelExecution] config not found,id:" + key);
		return null;
	}

	public CfgNonLevelExecution GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgNonLevelExecution LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgNonLevelExecution(loadFunc(TableFileName));
	}
}
