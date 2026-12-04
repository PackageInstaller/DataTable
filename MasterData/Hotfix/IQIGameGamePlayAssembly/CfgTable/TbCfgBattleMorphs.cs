using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBattleMorphs
{
	private readonly Dictionary<int, CfgBattleMorphs> _dataMap;

	private readonly List<CfgBattleMorphs> _dataList;

	public IReadOnlyDictionary<int, CfgBattleMorphs> DataMap => _dataMap;

	public IReadOnlyList<CfgBattleMorphs> DataList => _dataList;

	public static string TableFileName { get; } = "battlemorphs";

	public TbCfgBattleMorphs(ByteBuf _buf)
	{
		_TbCommonBattleMorphs commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBattleMorphs(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBattleMorphs>(num * 3 / 2);
		_dataList = new List<CfgBattleMorphs>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBattleMorphs cfgBattleMorphs = CfgBattleMorphs.DeserializeCfgBattleMorphs(_buf, commonData);
			_dataList.Add(cfgBattleMorphs);
			_dataMap.Add(cfgBattleMorphs.Id, cfgBattleMorphs);
		}
	}

	public CfgBattleMorphs Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBattleMorphs] config not found,id:" + key);
		return null;
	}

	public CfgBattleMorphs GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBattleMorphs LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBattleMorphs(loadFunc(TableFileName));
	}
}
