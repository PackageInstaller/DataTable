using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGuide
{
	private readonly Dictionary<int, CfgGuide> _dataMap;

	private readonly List<CfgGuide> _dataList;

	public IReadOnlyDictionary<int, CfgGuide> DataMap => _dataMap;

	public IReadOnlyList<CfgGuide> DataList => _dataList;

	public static string TableFileName { get; } = "guide";

	public TbCfgGuide(ByteBuf _buf)
	{
		_TbCommonGuide commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGuide(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGuide>(num * 3 / 2);
		_dataList = new List<CfgGuide>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGuide cfgGuide = CfgGuide.DeserializeCfgGuide(_buf, commonData);
			_dataList.Add(cfgGuide);
			_dataMap.Add(cfgGuide.Id, cfgGuide);
		}
	}

	public CfgGuide Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGuide] config not found,id:" + key);
		return null;
	}

	public CfgGuide GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGuide LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGuide(loadFunc(TableFileName));
	}
}
