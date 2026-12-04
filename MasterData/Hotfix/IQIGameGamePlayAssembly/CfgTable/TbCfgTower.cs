using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgTower
{
	private readonly Dictionary<int, CfgTower> _dataMap;

	private readonly List<CfgTower> _dataList;

	public IReadOnlyDictionary<int, CfgTower> DataMap => _dataMap;

	public IReadOnlyList<CfgTower> DataList => _dataList;

	public static string TableFileName { get; } = "tower";

	public TbCfgTower(ByteBuf _buf)
	{
		_TbCommonTower commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonTower(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgTower>(num * 3 / 2);
		_dataList = new List<CfgTower>(num);
		for (int i = 0; i < num; i++)
		{
			CfgTower cfgTower = CfgTower.DeserializeCfgTower(_buf, commonData);
			_dataList.Add(cfgTower);
			_dataMap.Add(cfgTower.Id, cfgTower);
		}
	}

	public CfgTower Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgTower] config not found,id:" + key);
		return null;
	}

	public CfgTower GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgTower LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgTower(loadFunc(TableFileName));
	}
}
