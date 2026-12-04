using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGuideBattle
{
	private readonly Dictionary<int, CfgGuideBattle> _dataMap;

	private readonly List<CfgGuideBattle> _dataList;

	public IReadOnlyDictionary<int, CfgGuideBattle> DataMap => _dataMap;

	public IReadOnlyList<CfgGuideBattle> DataList => _dataList;

	public static string TableFileName { get; } = "guidebattle";

	public TbCfgGuideBattle(ByteBuf _buf)
	{
		_TbCommonGuideBattle commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGuideBattle(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGuideBattle>(num * 3 / 2);
		_dataList = new List<CfgGuideBattle>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGuideBattle cfgGuideBattle = CfgGuideBattle.DeserializeCfgGuideBattle(_buf, commonData);
			_dataList.Add(cfgGuideBattle);
			_dataMap.Add(cfgGuideBattle.Id, cfgGuideBattle);
		}
	}

	public CfgGuideBattle Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGuideBattle] config not found,id:" + key);
		return null;
	}

	public CfgGuideBattle GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGuideBattle LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGuideBattle(loadFunc(TableFileName));
	}
}
