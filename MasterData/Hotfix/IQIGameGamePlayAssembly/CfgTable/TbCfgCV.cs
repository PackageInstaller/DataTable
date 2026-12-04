using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgCV
{
	private readonly Dictionary<int, CfgCV> _dataMap;

	private readonly List<CfgCV> _dataList;

	public IReadOnlyDictionary<int, CfgCV> DataMap => _dataMap;

	public IReadOnlyList<CfgCV> DataList => _dataList;

	public static string TableFileName { get; } = "cv";

	public TbCfgCV(ByteBuf _buf)
	{
		_TbCommonCV commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonCV(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgCV>(num * 3 / 2);
		_dataList = new List<CfgCV>(num);
		for (int i = 0; i < num; i++)
		{
			CfgCV cfgCV = CfgCV.DeserializeCfgCV(_buf, commonData);
			_dataList.Add(cfgCV);
			_dataMap.Add(cfgCV.Id, cfgCV);
		}
	}

	public CfgCV Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgCV] config not found,id:" + key);
		return null;
	}

	public CfgCV GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgCV LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgCV(loadFunc(TableFileName));
	}
}
