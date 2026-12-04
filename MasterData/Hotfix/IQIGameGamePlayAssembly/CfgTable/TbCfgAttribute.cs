using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgAttribute
{
	private readonly Dictionary<int, CfgAttribute> _dataMap;

	private readonly List<CfgAttribute> _dataList;

	public IReadOnlyDictionary<int, CfgAttribute> DataMap => _dataMap;

	public IReadOnlyList<CfgAttribute> DataList => _dataList;

	public static string TableFileName { get; } = "attribute";

	public TbCfgAttribute(ByteBuf _buf)
	{
		_TbCommonAttribute commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonAttribute(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgAttribute>(num * 3 / 2);
		_dataList = new List<CfgAttribute>(num);
		for (int i = 0; i < num; i++)
		{
			CfgAttribute cfgAttribute = CfgAttribute.DeserializeCfgAttribute(_buf, commonData);
			_dataList.Add(cfgAttribute);
			_dataMap.Add(cfgAttribute.Id, cfgAttribute);
		}
	}

	public CfgAttribute Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgAttribute] config not found,id:" + key);
		return null;
	}

	public CfgAttribute GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgAttribute LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgAttribute(loadFunc(TableFileName));
	}
}
