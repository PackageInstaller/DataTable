using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSystemEffect
{
	private readonly Dictionary<int, CfgSystemEffect> _dataMap;

	private readonly List<CfgSystemEffect> _dataList;

	public IReadOnlyDictionary<int, CfgSystemEffect> DataMap => _dataMap;

	public IReadOnlyList<CfgSystemEffect> DataList => _dataList;

	public static string TableFileName { get; } = "systemeffect";

	public TbCfgSystemEffect(ByteBuf _buf)
	{
		_TbCommonSystemEffect commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSystemEffect(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSystemEffect>(num * 3 / 2);
		_dataList = new List<CfgSystemEffect>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSystemEffect cfgSystemEffect = CfgSystemEffect.DeserializeCfgSystemEffect(_buf, commonData);
			_dataList.Add(cfgSystemEffect);
			_dataMap.Add(cfgSystemEffect.Id, cfgSystemEffect);
		}
	}

	public CfgSystemEffect Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSystemEffect] config not found,id:" + key);
		return null;
	}

	public CfgSystemEffect GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSystemEffect LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSystemEffect(loadFunc(TableFileName));
	}
}
