using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMonster
{
	private readonly Dictionary<int, CfgMonster> _dataMap;

	private readonly List<CfgMonster> _dataList;

	public IReadOnlyDictionary<int, CfgMonster> DataMap => _dataMap;

	public IReadOnlyList<CfgMonster> DataList => _dataList;

	public static string TableFileName { get; } = "monster";

	public TbCfgMonster(ByteBuf _buf)
	{
		_TbCommonMonster commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMonster(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMonster>(num * 3 / 2);
		_dataList = new List<CfgMonster>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMonster cfgMonster = CfgMonster.DeserializeCfgMonster(_buf, commonData);
			_dataList.Add(cfgMonster);
			_dataMap.Add(cfgMonster.Id, cfgMonster);
		}
	}

	public CfgMonster Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMonster] config not found,id:" + key);
		return null;
	}

	public CfgMonster GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMonster LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMonster(loadFunc(TableFileName));
	}
}
