using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGuideStep
{
	private readonly Dictionary<int, CfgGuideStep> _dataMap;

	private readonly List<CfgGuideStep> _dataList;

	public IReadOnlyDictionary<int, CfgGuideStep> DataMap => _dataMap;

	public IReadOnlyList<CfgGuideStep> DataList => _dataList;

	public static string TableFileName { get; } = "guidestep";

	public TbCfgGuideStep(ByteBuf _buf)
	{
		_TbCommonGuideStep commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGuideStep(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGuideStep>(num * 3 / 2);
		_dataList = new List<CfgGuideStep>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGuideStep cfgGuideStep = CfgGuideStep.DeserializeCfgGuideStep(_buf, commonData);
			_dataList.Add(cfgGuideStep);
			_dataMap.Add(cfgGuideStep.Id, cfgGuideStep);
		}
	}

	public CfgGuideStep Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGuideStep] config not found,id:" + key);
		return null;
	}

	public CfgGuideStep GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGuideStep LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGuideStep(loadFunc(TableFileName));
	}
}
