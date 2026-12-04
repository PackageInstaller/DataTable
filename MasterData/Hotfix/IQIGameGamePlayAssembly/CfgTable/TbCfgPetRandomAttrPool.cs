using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPetRandomAttrPool
{
	private readonly Dictionary<int, CfgPetRandomAttrPool> _dataMap;

	private readonly List<CfgPetRandomAttrPool> _dataList;

	public IReadOnlyDictionary<int, CfgPetRandomAttrPool> DataMap => _dataMap;

	public IReadOnlyList<CfgPetRandomAttrPool> DataList => _dataList;

	public static string TableFileName { get; } = "petrandomattrpool";

	public TbCfgPetRandomAttrPool(ByteBuf _buf)
	{
		_TbCommonPetRandomAttrPool commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPetRandomAttrPool(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPetRandomAttrPool>(num * 3 / 2);
		_dataList = new List<CfgPetRandomAttrPool>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPetRandomAttrPool cfgPetRandomAttrPool = CfgPetRandomAttrPool.DeserializeCfgPetRandomAttrPool(_buf, commonData);
			_dataList.Add(cfgPetRandomAttrPool);
			_dataMap.Add(cfgPetRandomAttrPool.Id, cfgPetRandomAttrPool);
		}
	}

	public CfgPetRandomAttrPool Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPetRandomAttrPool] config not found,id:" + key);
		return null;
	}

	public CfgPetRandomAttrPool GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPetRandomAttrPool LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPetRandomAttrPool(loadFunc(TableFileName));
	}
}
