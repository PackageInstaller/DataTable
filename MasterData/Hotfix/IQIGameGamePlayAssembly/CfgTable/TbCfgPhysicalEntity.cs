using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPhysicalEntity
{
	private readonly Dictionary<int, CfgPhysicalEntity> _dataMap;

	private readonly List<CfgPhysicalEntity> _dataList;

	public IReadOnlyDictionary<int, CfgPhysicalEntity> DataMap => _dataMap;

	public IReadOnlyList<CfgPhysicalEntity> DataList => _dataList;

	public static string TableFileName { get; } = "physicalentity";

	public TbCfgPhysicalEntity(ByteBuf _buf)
	{
		_TbCommonPhysicalEntity commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPhysicalEntity(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPhysicalEntity>(num * 3 / 2);
		_dataList = new List<CfgPhysicalEntity>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPhysicalEntity cfgPhysicalEntity = CfgPhysicalEntity.DeserializeCfgPhysicalEntity(_buf, commonData);
			_dataList.Add(cfgPhysicalEntity);
			_dataMap.Add(cfgPhysicalEntity.Id, cfgPhysicalEntity);
		}
	}

	public CfgPhysicalEntity Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPhysicalEntity] config not found,id:" + key);
		return null;
	}

	public CfgPhysicalEntity GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPhysicalEntity LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPhysicalEntity(loadFunc(TableFileName));
	}
}
