using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPabilityAttribute
{
	private readonly Dictionary<int, CfgPabilityAttribute> _dataMap;

	private readonly List<CfgPabilityAttribute> _dataList;

	public IReadOnlyDictionary<int, CfgPabilityAttribute> DataMap => _dataMap;

	public IReadOnlyList<CfgPabilityAttribute> DataList => _dataList;

	public static string TableFileName { get; } = "pabilityattribute";

	public TbCfgPabilityAttribute(ByteBuf _buf)
	{
		_TbCommonPabilityAttribute commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPabilityAttribute(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPabilityAttribute>(num * 3 / 2);
		_dataList = new List<CfgPabilityAttribute>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPabilityAttribute cfgPabilityAttribute = CfgPabilityAttribute.DeserializeCfgPabilityAttribute(_buf, commonData);
			_dataList.Add(cfgPabilityAttribute);
			_dataMap.Add(cfgPabilityAttribute.Id, cfgPabilityAttribute);
		}
	}

	public CfgPabilityAttribute Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPabilityAttribute] config not found,id:" + key);
		return null;
	}

	public CfgPabilityAttribute GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPabilityAttribute LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPabilityAttribute(loadFunc(TableFileName));
	}
}
