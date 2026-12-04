using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBattleTransition
{
	private readonly Dictionary<int, CfgBattleTransition> _dataMap;

	private readonly List<CfgBattleTransition> _dataList;

	public IReadOnlyDictionary<int, CfgBattleTransition> DataMap => _dataMap;

	public IReadOnlyList<CfgBattleTransition> DataList => _dataList;

	public static string TableFileName { get; } = "battletransition";

	public TbCfgBattleTransition(ByteBuf _buf)
	{
		_TbCommonBattleTransition commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBattleTransition(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBattleTransition>(num * 3 / 2);
		_dataList = new List<CfgBattleTransition>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBattleTransition cfgBattleTransition = CfgBattleTransition.DeserializeCfgBattleTransition(_buf, commonData);
			_dataList.Add(cfgBattleTransition);
			_dataMap.Add(cfgBattleTransition.Id, cfgBattleTransition);
		}
	}

	public CfgBattleTransition Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBattleTransition] config not found,id:" + key);
		return null;
	}

	public CfgBattleTransition GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBattleTransition LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBattleTransition(loadFunc(TableFileName));
	}
}
