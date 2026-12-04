using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBattleBubble
{
	private readonly Dictionary<int, CfgBattleBubble> _dataMap;

	private readonly List<CfgBattleBubble> _dataList;

	public IReadOnlyDictionary<int, CfgBattleBubble> DataMap => _dataMap;

	public IReadOnlyList<CfgBattleBubble> DataList => _dataList;

	public static string TableFileName { get; } = "battlebubble";

	public TbCfgBattleBubble(ByteBuf _buf)
	{
		_TbCommonBattleBubble commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBattleBubble(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBattleBubble>(num * 3 / 2);
		_dataList = new List<CfgBattleBubble>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBattleBubble cfgBattleBubble = CfgBattleBubble.DeserializeCfgBattleBubble(_buf, commonData);
			_dataList.Add(cfgBattleBubble);
			_dataMap.Add(cfgBattleBubble.Id, cfgBattleBubble);
		}
	}

	public CfgBattleBubble Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBattleBubble] config not found,id:" + key);
		return null;
	}

	public CfgBattleBubble GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBattleBubble LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBattleBubble(loadFunc(TableFileName));
	}
}
