using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBattleScene
{
	private readonly Dictionary<int, CfgBattleScene> _dataMap;

	private readonly List<CfgBattleScene> _dataList;

	public IReadOnlyDictionary<int, CfgBattleScene> DataMap => _dataMap;

	public IReadOnlyList<CfgBattleScene> DataList => _dataList;

	public static string TableFileName { get; } = "battlescene";

	public TbCfgBattleScene(ByteBuf _buf)
	{
		_TbCommonBattleScene commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBattleScene(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBattleScene>(num * 3 / 2);
		_dataList = new List<CfgBattleScene>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBattleScene cfgBattleScene = CfgBattleScene.DeserializeCfgBattleScene(_buf, commonData);
			_dataList.Add(cfgBattleScene);
			_dataMap.Add(cfgBattleScene.Id, cfgBattleScene);
		}
	}

	public CfgBattleScene Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBattleScene] config not found,id:" + key);
		return null;
	}

	public CfgBattleScene GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBattleScene LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBattleScene(loadFunc(TableFileName));
	}
}
