using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgDailySignInEvent
{
	private readonly Dictionary<int, CfgDailySignInEvent> _dataMap;

	private readonly List<CfgDailySignInEvent> _dataList;

	public IReadOnlyDictionary<int, CfgDailySignInEvent> DataMap => _dataMap;

	public IReadOnlyList<CfgDailySignInEvent> DataList => _dataList;

	public static string TableFileName { get; } = "dailysigninevent";

	public TbCfgDailySignInEvent(ByteBuf _buf)
	{
		_TbCommonDailySignInEvent commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonDailySignInEvent(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgDailySignInEvent>(num * 3 / 2);
		_dataList = new List<CfgDailySignInEvent>(num);
		for (int i = 0; i < num; i++)
		{
			CfgDailySignInEvent cfgDailySignInEvent = CfgDailySignInEvent.DeserializeCfgDailySignInEvent(_buf, commonData);
			_dataList.Add(cfgDailySignInEvent);
			_dataMap.Add(cfgDailySignInEvent.Id, cfgDailySignInEvent);
		}
	}

	public CfgDailySignInEvent Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgDailySignInEvent] config not found,id:" + key);
		return null;
	}

	public CfgDailySignInEvent GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgDailySignInEvent LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgDailySignInEvent(loadFunc(TableFileName));
	}
}
