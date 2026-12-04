using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPetLevel
{
	private readonly Dictionary<int, CfgPetLevel> _dataMap;

	private readonly List<CfgPetLevel> _dataList;

	public IReadOnlyDictionary<int, CfgPetLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgPetLevel> DataList => _dataList;

	public static string TableFileName { get; } = "petlevel";

	public TbCfgPetLevel(ByteBuf _buf)
	{
		_TbCommonPetLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPetLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPetLevel>(num * 3 / 2);
		_dataList = new List<CfgPetLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPetLevel cfgPetLevel = CfgPetLevel.DeserializeCfgPetLevel(_buf, commonData);
			_dataList.Add(cfgPetLevel);
			_dataMap.Add(cfgPetLevel.Id, cfgPetLevel);
		}
	}

	public CfgPetLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPetLevel] config not found,id:" + key);
		return null;
	}

	public CfgPetLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPetLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPetLevel(loadFunc(TableFileName));
	}
}
