using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBattleAIMove
{
	private readonly Dictionary<int, CfgBattleAIMove> _dataMap;

	private readonly List<CfgBattleAIMove> _dataList;

	public IReadOnlyDictionary<int, CfgBattleAIMove> DataMap => _dataMap;

	public IReadOnlyList<CfgBattleAIMove> DataList => _dataList;

	public static string TableFileName { get; } = "battleaimove";

	public TbCfgBattleAIMove(ByteBuf _buf)
	{
		_TbCommonBattleAIMove commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBattleAIMove(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBattleAIMove>(num * 3 / 2);
		_dataList = new List<CfgBattleAIMove>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBattleAIMove cfgBattleAIMove = CfgBattleAIMove.DeserializeCfgBattleAIMove(_buf, commonData);
			_dataList.Add(cfgBattleAIMove);
			_dataMap.Add(cfgBattleAIMove.Id, cfgBattleAIMove);
		}
	}

	public CfgBattleAIMove Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBattleAIMove] config not found,id:" + key);
		return null;
	}

	public CfgBattleAIMove GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBattleAIMove LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBattleAIMove(loadFunc(TableFileName));
	}
}
