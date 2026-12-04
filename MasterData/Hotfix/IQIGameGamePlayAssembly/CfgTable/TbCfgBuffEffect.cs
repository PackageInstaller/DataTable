using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBuffEffect
{
	private readonly Dictionary<int, CfgBuffEffect> _dataMap;

	private readonly List<CfgBuffEffect> _dataList;

	public IReadOnlyDictionary<int, CfgBuffEffect> DataMap => _dataMap;

	public IReadOnlyList<CfgBuffEffect> DataList => _dataList;

	public static string TableFileName { get; } = "buffeffect";

	public TbCfgBuffEffect(ByteBuf _buf)
	{
		_TbCommonBuffEffect commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBuffEffect(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBuffEffect>(num * 3 / 2);
		_dataList = new List<CfgBuffEffect>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBuffEffect cfgBuffEffect = CfgBuffEffect.DeserializeCfgBuffEffect(_buf, commonData);
			_dataList.Add(cfgBuffEffect);
			_dataMap.Add(cfgBuffEffect.Id, cfgBuffEffect);
		}
	}

	public CfgBuffEffect Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBuffEffect] config not found,id:" + key);
		return null;
	}

	public CfgBuffEffect GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBuffEffect LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBuffEffect(loadFunc(TableFileName));
	}
}
