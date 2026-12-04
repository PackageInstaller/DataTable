using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMainCityFoodBuff
{
	private readonly Dictionary<int, CfgMainCityFoodBuff> _dataMap;

	private readonly List<CfgMainCityFoodBuff> _dataList;

	public IReadOnlyDictionary<int, CfgMainCityFoodBuff> DataMap => _dataMap;

	public IReadOnlyList<CfgMainCityFoodBuff> DataList => _dataList;

	public static string TableFileName { get; } = "maincityfoodbuff";

	public TbCfgMainCityFoodBuff(ByteBuf _buf)
	{
		_TbCommonMainCityFoodBuff commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMainCityFoodBuff(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMainCityFoodBuff>(num * 3 / 2);
		_dataList = new List<CfgMainCityFoodBuff>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMainCityFoodBuff cfgMainCityFoodBuff = CfgMainCityFoodBuff.DeserializeCfgMainCityFoodBuff(_buf, commonData);
			_dataList.Add(cfgMainCityFoodBuff);
			_dataMap.Add(cfgMainCityFoodBuff.Id, cfgMainCityFoodBuff);
		}
	}

	public CfgMainCityFoodBuff Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMainCityFoodBuff] config not found,id:" + key);
		return null;
	}

	public CfgMainCityFoodBuff GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMainCityFoodBuff LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMainCityFoodBuff(loadFunc(TableFileName));
	}
}
