using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgItem
{
	private readonly Dictionary<int, CfgItem> _dataMap;

	private readonly List<CfgItem> _dataList;

	public IReadOnlyDictionary<int, CfgItem> DataMap => _dataMap;

	public IReadOnlyList<CfgItem> DataList => _dataList;

	public static string TableFileName { get; } = "item";

	public TbCfgItem(ByteBuf _buf)
	{
		_TbCommonItem commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonItem(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgItem>(num * 3 / 2);
		_dataList = new List<CfgItem>(num);
		for (int i = 0; i < num; i++)
		{
			CfgItem cfgItem = CfgItem.DeserializeCfgItem(_buf, commonData);
			_dataList.Add(cfgItem);
			_dataMap.Add(cfgItem.Id, cfgItem);
		}
	}

	public CfgItem Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgItem] config not found,id:" + key);
		return null;
	}

	public CfgItem GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgItem LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgItem(loadFunc(TableFileName));
	}
}
