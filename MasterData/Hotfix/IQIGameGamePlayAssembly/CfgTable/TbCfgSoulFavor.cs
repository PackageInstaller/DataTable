using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSoulFavor
{
	private readonly Dictionary<int, CfgSoulFavor> _dataMap;

	private readonly List<CfgSoulFavor> _dataList;

	public IReadOnlyDictionary<int, CfgSoulFavor> DataMap => _dataMap;

	public IReadOnlyList<CfgSoulFavor> DataList => _dataList;

	public static string TableFileName { get; } = "soulfavor";

	public TbCfgSoulFavor(ByteBuf _buf)
	{
		_TbCommonSoulFavor commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSoulFavor(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSoulFavor>(num * 3 / 2);
		_dataList = new List<CfgSoulFavor>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSoulFavor cfgSoulFavor = CfgSoulFavor.DeserializeCfgSoulFavor(_buf, commonData);
			_dataList.Add(cfgSoulFavor);
			_dataMap.Add(cfgSoulFavor.Id, cfgSoulFavor);
		}
	}

	public CfgSoulFavor Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSoulFavor] config not found,id:" + key);
		return null;
	}

	public CfgSoulFavor GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSoulFavor LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSoulFavor(loadFunc(TableFileName));
	}
}
