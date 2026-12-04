using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBattleCondition
{
	private readonly Dictionary<int, CfgBattleCondition> _dataMap;

	private readonly List<CfgBattleCondition> _dataList;

	public IReadOnlyDictionary<int, CfgBattleCondition> DataMap => _dataMap;

	public IReadOnlyList<CfgBattleCondition> DataList => _dataList;

	public static string TableFileName { get; } = "battlecondition";

	public TbCfgBattleCondition(ByteBuf _buf)
	{
		_TbCommonBattleCondition commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBattleCondition(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBattleCondition>(num * 3 / 2);
		_dataList = new List<CfgBattleCondition>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBattleCondition cfgBattleCondition = CfgBattleCondition.DeserializeCfgBattleCondition(_buf, commonData);
			_dataList.Add(cfgBattleCondition);
			_dataMap.Add(cfgBattleCondition.Id, cfgBattleCondition);
		}
	}

	public CfgBattleCondition Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBattleCondition] config not found,id:" + key);
		return null;
	}

	public CfgBattleCondition GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBattleCondition LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBattleCondition(loadFunc(TableFileName));
	}
}
