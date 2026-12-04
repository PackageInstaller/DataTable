using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGachaPoolEvent
{
	private readonly Dictionary<int, CfgGachaPoolEvent> _dataMap;

	private readonly List<CfgGachaPoolEvent> _dataList;

	public IReadOnlyDictionary<int, CfgGachaPoolEvent> DataMap => _dataMap;

	public IReadOnlyList<CfgGachaPoolEvent> DataList => _dataList;

	public static string TableFileName { get; } = "gachapoolevent";

	public TbCfgGachaPoolEvent(ByteBuf _buf)
	{
		_TbCommonGachaPoolEvent commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGachaPoolEvent(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGachaPoolEvent>(num * 3 / 2);
		_dataList = new List<CfgGachaPoolEvent>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGachaPoolEvent cfgGachaPoolEvent = CfgGachaPoolEvent.DeserializeCfgGachaPoolEvent(_buf, commonData);
			_dataList.Add(cfgGachaPoolEvent);
			_dataMap.Add(cfgGachaPoolEvent.Id, cfgGachaPoolEvent);
		}
	}

	public CfgGachaPoolEvent Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGachaPoolEvent] config not found,id:" + key);
		return null;
	}

	public CfgGachaPoolEvent GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGachaPoolEvent LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGachaPoolEvent(loadFunc(TableFileName));
	}
}
