using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgOperateEvents
{
	private readonly Dictionary<int, CfgOperateEvents> _dataMap;

	private readonly List<CfgOperateEvents> _dataList;

	public IReadOnlyDictionary<int, CfgOperateEvents> DataMap => _dataMap;

	public IReadOnlyList<CfgOperateEvents> DataList => _dataList;

	public static string TableFileName { get; } = "operateevents";

	public TbCfgOperateEvents(ByteBuf _buf)
	{
		_TbCommonOperateEvents commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonOperateEvents(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgOperateEvents>(num * 3 / 2);
		_dataList = new List<CfgOperateEvents>(num);
		for (int i = 0; i < num; i++)
		{
			CfgOperateEvents cfgOperateEvents = CfgOperateEvents.DeserializeCfgOperateEvents(_buf, commonData);
			_dataList.Add(cfgOperateEvents);
			_dataMap.Add(cfgOperateEvents.Id, cfgOperateEvents);
		}
	}

	public CfgOperateEvents Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgOperateEvents] config not found,id:" + key);
		return null;
	}

	public CfgOperateEvents GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgOperateEvents LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgOperateEvents(loadFunc(TableFileName));
	}
}
