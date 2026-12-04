using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgFormula
{
	private readonly Dictionary<int, CfgFormula> _dataMap;

	private readonly List<CfgFormula> _dataList;

	public IReadOnlyDictionary<int, CfgFormula> DataMap => _dataMap;

	public IReadOnlyList<CfgFormula> DataList => _dataList;

	public static string TableFileName { get; } = "formula";

	public TbCfgFormula(ByteBuf _buf)
	{
		_TbCommonFormula commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonFormula(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgFormula>(num * 3 / 2);
		_dataList = new List<CfgFormula>(num);
		for (int i = 0; i < num; i++)
		{
			CfgFormula cfgFormula = CfgFormula.DeserializeCfgFormula(_buf, commonData);
			_dataList.Add(cfgFormula);
			_dataMap.Add(cfgFormula.Id, cfgFormula);
		}
	}

	public CfgFormula Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgFormula] config not found,id:" + key);
		return null;
	}

	public CfgFormula GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgFormula LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgFormula(loadFunc(TableFileName));
	}
}
