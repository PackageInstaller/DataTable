using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPetIncubateRandomPool
{
	private readonly Dictionary<int, CfgPetIncubateRandomPool> _dataMap;

	private readonly List<CfgPetIncubateRandomPool> _dataList;

	public IReadOnlyDictionary<int, CfgPetIncubateRandomPool> DataMap => _dataMap;

	public IReadOnlyList<CfgPetIncubateRandomPool> DataList => _dataList;

	public static string TableFileName { get; } = "petincubaterandompool";

	public TbCfgPetIncubateRandomPool(ByteBuf _buf)
	{
		_TbCommonPetIncubateRandomPool commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPetIncubateRandomPool(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPetIncubateRandomPool>(num * 3 / 2);
		_dataList = new List<CfgPetIncubateRandomPool>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPetIncubateRandomPool cfgPetIncubateRandomPool = CfgPetIncubateRandomPool.DeserializeCfgPetIncubateRandomPool(_buf, commonData);
			_dataList.Add(cfgPetIncubateRandomPool);
			_dataMap.Add(cfgPetIncubateRandomPool.Id, cfgPetIncubateRandomPool);
		}
	}

	public CfgPetIncubateRandomPool Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPetIncubateRandomPool] config not found,id:" + key);
		return null;
	}

	public CfgPetIncubateRandomPool GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPetIncubateRandomPool LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPetIncubateRandomPool(loadFunc(TableFileName));
	}
}
