using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelItemJudge
{
	private readonly Dictionary<int, CfgLevelItemJudge> _dataMap;

	private readonly List<CfgLevelItemJudge> _dataList;

	public IReadOnlyDictionary<int, CfgLevelItemJudge> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelItemJudge> DataList => _dataList;

	public static string TableFileName { get; } = "levelitemjudge";

	public TbCfgLevelItemJudge(ByteBuf _buf)
	{
		_TbCommonLevelItemJudge commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelItemJudge(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelItemJudge>(num * 3 / 2);
		_dataList = new List<CfgLevelItemJudge>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelItemJudge cfgLevelItemJudge = CfgLevelItemJudge.DeserializeCfgLevelItemJudge(_buf, commonData);
			_dataList.Add(cfgLevelItemJudge);
			_dataMap.Add(cfgLevelItemJudge.Id, cfgLevelItemJudge);
		}
	}

	public CfgLevelItemJudge Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelItemJudge] config not found,id:" + key);
		return null;
	}

	public CfgLevelItemJudge GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelItemJudge LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelItemJudge(loadFunc(TableFileName));
	}
}
