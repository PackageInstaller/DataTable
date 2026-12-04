using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgHolidayTime
{
	private readonly Dictionary<int, CfgHolidayTime> _dataMap;

	private readonly List<CfgHolidayTime> _dataList;

	public IReadOnlyDictionary<int, CfgHolidayTime> DataMap => _dataMap;

	public IReadOnlyList<CfgHolidayTime> DataList => _dataList;

	public static string TableFileName { get; } = "holidaytime";

	public TbCfgHolidayTime(ByteBuf _buf)
	{
		_TbCommonHolidayTime commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonHolidayTime(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgHolidayTime>(num * 3 / 2);
		_dataList = new List<CfgHolidayTime>(num);
		for (int i = 0; i < num; i++)
		{
			CfgHolidayTime cfgHolidayTime = CfgHolidayTime.DeserializeCfgHolidayTime(_buf, commonData);
			_dataList.Add(cfgHolidayTime);
			_dataMap.Add(cfgHolidayTime.Id, cfgHolidayTime);
		}
	}

	public CfgHolidayTime Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgHolidayTime] config not found,id:" + key);
		return null;
	}

	public CfgHolidayTime GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgHolidayTime LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgHolidayTime(loadFunc(TableFileName));
	}
}
