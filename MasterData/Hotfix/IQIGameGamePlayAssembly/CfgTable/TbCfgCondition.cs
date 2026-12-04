using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgCondition
{
	private readonly Dictionary<int, CfgCondition> _dataMap;

	private readonly List<CfgCondition> _dataList;

	public IReadOnlyDictionary<int, CfgCondition> DataMap => _dataMap;

	public IReadOnlyList<CfgCondition> DataList => _dataList;

	public static string TableFileName { get; } = "condition";

	public TbCfgCondition(ByteBuf _buf)
	{
		_TbCommonCondition commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonCondition(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgCondition>(num * 3 / 2);
		_dataList = new List<CfgCondition>(num);
		for (int i = 0; i < num; i++)
		{
			CfgCondition cfgCondition = CfgCondition.DeserializeCfgCondition(_buf, commonData);
			_dataList.Add(cfgCondition);
			_dataMap.Add(cfgCondition.Id, cfgCondition);
		}
	}

	public CfgCondition Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgCondition] config not found,id:" + key);
		return null;
	}

	public CfgCondition GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgCondition LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgCondition(loadFunc(TableFileName));
	}
}
