using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelItemSubmit
{
	private readonly Dictionary<int, CfgLevelItemSubmit> _dataMap;

	private readonly List<CfgLevelItemSubmit> _dataList;

	public IReadOnlyDictionary<int, CfgLevelItemSubmit> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelItemSubmit> DataList => _dataList;

	public static string TableFileName { get; } = "levelitemsubmit";

	public TbCfgLevelItemSubmit(ByteBuf _buf)
	{
		_TbCommonLevelItemSubmit commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelItemSubmit(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelItemSubmit>(num * 3 / 2);
		_dataList = new List<CfgLevelItemSubmit>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelItemSubmit cfgLevelItemSubmit = CfgLevelItemSubmit.DeserializeCfgLevelItemSubmit(_buf, commonData);
			_dataList.Add(cfgLevelItemSubmit);
			_dataMap.Add(cfgLevelItemSubmit.Id, cfgLevelItemSubmit);
		}
	}

	public CfgLevelItemSubmit Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelItemSubmit] config not found,id:" + key);
		return null;
	}

	public CfgLevelItemSubmit GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelItemSubmit LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelItemSubmit(loadFunc(TableFileName));
	}
}
