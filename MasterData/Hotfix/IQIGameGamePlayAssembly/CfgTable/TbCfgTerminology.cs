using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgTerminology
{
	private readonly Dictionary<int, CfgTerminology> _dataMap;

	private readonly List<CfgTerminology> _dataList;

	public IReadOnlyDictionary<int, CfgTerminology> DataMap => _dataMap;

	public IReadOnlyList<CfgTerminology> DataList => _dataList;

	public static string TableFileName { get; } = "terminology";

	public TbCfgTerminology(ByteBuf _buf)
	{
		_TbCommonTerminology commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonTerminology(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgTerminology>(num * 3 / 2);
		_dataList = new List<CfgTerminology>(num);
		for (int i = 0; i < num; i++)
		{
			CfgTerminology cfgTerminology = CfgTerminology.DeserializeCfgTerminology(_buf, commonData);
			_dataList.Add(cfgTerminology);
			_dataMap.Add(cfgTerminology.Id, cfgTerminology);
		}
	}

	public CfgTerminology Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgTerminology] config not found,id:" + key);
		return null;
	}

	public CfgTerminology GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgTerminology LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgTerminology(loadFunc(TableFileName));
	}
}
