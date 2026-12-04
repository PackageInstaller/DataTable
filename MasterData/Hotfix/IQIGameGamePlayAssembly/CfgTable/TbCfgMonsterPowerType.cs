using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMonsterPowerType
{
	private readonly Dictionary<int, CfgMonsterPowerType> _dataMap;

	private readonly List<CfgMonsterPowerType> _dataList;

	public IReadOnlyDictionary<int, CfgMonsterPowerType> DataMap => _dataMap;

	public IReadOnlyList<CfgMonsterPowerType> DataList => _dataList;

	public static string TableFileName { get; } = "monsterpowertype";

	public TbCfgMonsterPowerType(ByteBuf _buf)
	{
		_TbCommonMonsterPowerType commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMonsterPowerType(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMonsterPowerType>(num * 3 / 2);
		_dataList = new List<CfgMonsterPowerType>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMonsterPowerType cfgMonsterPowerType = CfgMonsterPowerType.DeserializeCfgMonsterPowerType(_buf, commonData);
			_dataList.Add(cfgMonsterPowerType);
			_dataMap.Add(cfgMonsterPowerType.Id, cfgMonsterPowerType);
		}
	}

	public CfgMonsterPowerType Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMonsterPowerType] config not found,id:" + key);
		return null;
	}

	public CfgMonsterPowerType GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMonsterPowerType LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMonsterPowerType(loadFunc(TableFileName));
	}
}
