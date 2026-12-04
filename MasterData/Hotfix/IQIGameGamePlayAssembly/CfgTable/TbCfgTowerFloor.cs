using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgTowerFloor
{
	private readonly Dictionary<int, CfgTowerFloor> _dataMap;

	private readonly List<CfgTowerFloor> _dataList;

	public IReadOnlyDictionary<int, CfgTowerFloor> DataMap => _dataMap;

	public IReadOnlyList<CfgTowerFloor> DataList => _dataList;

	public static string TableFileName { get; } = "towerfloor";

	public TbCfgTowerFloor(ByteBuf _buf)
	{
		_TbCommonTowerFloor commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonTowerFloor(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgTowerFloor>(num * 3 / 2);
		_dataList = new List<CfgTowerFloor>(num);
		for (int i = 0; i < num; i++)
		{
			CfgTowerFloor cfgTowerFloor = CfgTowerFloor.DeserializeCfgTowerFloor(_buf, commonData);
			_dataList.Add(cfgTowerFloor);
			_dataMap.Add(cfgTowerFloor.Id, cfgTowerFloor);
		}
	}

	public CfgTowerFloor Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgTowerFloor] config not found,id:" + key);
		return null;
	}

	public CfgTowerFloor GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgTowerFloor LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgTowerFloor(loadFunc(TableFileName));
	}
}
