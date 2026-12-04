using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgHomeLandEntity
{
	private readonly Dictionary<int, CfgHomeLandEntity> _dataMap;

	private readonly List<CfgHomeLandEntity> _dataList;

	public IReadOnlyDictionary<int, CfgHomeLandEntity> DataMap => _dataMap;

	public IReadOnlyList<CfgHomeLandEntity> DataList => _dataList;

	public static string TableFileName { get; } = "homelandentity";

	public TbCfgHomeLandEntity(ByteBuf _buf)
	{
		_TbCommonHomeLandEntity commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonHomeLandEntity(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgHomeLandEntity>(num * 3 / 2);
		_dataList = new List<CfgHomeLandEntity>(num);
		for (int i = 0; i < num; i++)
		{
			CfgHomeLandEntity cfgHomeLandEntity = CfgHomeLandEntity.DeserializeCfgHomeLandEntity(_buf, commonData);
			_dataList.Add(cfgHomeLandEntity);
			_dataMap.Add(cfgHomeLandEntity.Id, cfgHomeLandEntity);
		}
	}

	public CfgHomeLandEntity Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgHomeLandEntity] config not found,id:" + key);
		return null;
	}

	public CfgHomeLandEntity GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgHomeLandEntity LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgHomeLandEntity(loadFunc(TableFileName));
	}
}
