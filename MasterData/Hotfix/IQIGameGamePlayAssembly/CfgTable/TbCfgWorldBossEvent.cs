using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgWorldBossEvent
{
	private readonly Dictionary<int, CfgWorldBossEvent> _dataMap;

	private readonly List<CfgWorldBossEvent> _dataList;

	public IReadOnlyDictionary<int, CfgWorldBossEvent> DataMap => _dataMap;

	public IReadOnlyList<CfgWorldBossEvent> DataList => _dataList;

	public static string TableFileName { get; } = "worldbossevent";

	public TbCfgWorldBossEvent(ByteBuf _buf)
	{
		_TbCommonWorldBossEvent commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonWorldBossEvent(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgWorldBossEvent>(num * 3 / 2);
		_dataList = new List<CfgWorldBossEvent>(num);
		for (int i = 0; i < num; i++)
		{
			CfgWorldBossEvent cfgWorldBossEvent = CfgWorldBossEvent.DeserializeCfgWorldBossEvent(_buf, commonData);
			_dataList.Add(cfgWorldBossEvent);
			_dataMap.Add(cfgWorldBossEvent.Id, cfgWorldBossEvent);
		}
	}

	public CfgWorldBossEvent Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgWorldBossEvent] config not found,id:" + key);
		return null;
	}

	public CfgWorldBossEvent GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgWorldBossEvent LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgWorldBossEvent(loadFunc(TableFileName));
	}
}
