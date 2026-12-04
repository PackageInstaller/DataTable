using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgNonLevelServiceUnit
{
	private readonly Dictionary<int, CfgNonLevelServiceUnit> _dataMap;

	private readonly List<CfgNonLevelServiceUnit> _dataList;

	public IReadOnlyDictionary<int, CfgNonLevelServiceUnit> DataMap => _dataMap;

	public IReadOnlyList<CfgNonLevelServiceUnit> DataList => _dataList;

	public static string TableFileName { get; } = "nonlevelserviceunit";

	public TbCfgNonLevelServiceUnit(ByteBuf _buf)
	{
		_TbCommonNonLevelServiceUnit commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonNonLevelServiceUnit(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgNonLevelServiceUnit>(num * 3 / 2);
		_dataList = new List<CfgNonLevelServiceUnit>(num);
		for (int i = 0; i < num; i++)
		{
			CfgNonLevelServiceUnit cfgNonLevelServiceUnit = CfgNonLevelServiceUnit.DeserializeCfgNonLevelServiceUnit(_buf, commonData);
			_dataList.Add(cfgNonLevelServiceUnit);
			_dataMap.Add(cfgNonLevelServiceUnit.Id, cfgNonLevelServiceUnit);
		}
	}

	public CfgNonLevelServiceUnit Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgNonLevelServiceUnit] config not found,id:" + key);
		return null;
	}

	public CfgNonLevelServiceUnit GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgNonLevelServiceUnit LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgNonLevelServiceUnit(loadFunc(TableFileName));
	}
}
