using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEquipLevel
{
	private readonly Dictionary<int, CfgEquipLevel> _dataMap;

	private readonly List<CfgEquipLevel> _dataList;

	public IReadOnlyDictionary<int, CfgEquipLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgEquipLevel> DataList => _dataList;

	public static string TableFileName { get; } = "equiplevel";

	public TbCfgEquipLevel(ByteBuf _buf)
	{
		_TbCommonEquipLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEquipLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEquipLevel>(num * 3 / 2);
		_dataList = new List<CfgEquipLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEquipLevel cfgEquipLevel = CfgEquipLevel.DeserializeCfgEquipLevel(_buf, commonData);
			_dataList.Add(cfgEquipLevel);
			_dataMap.Add(cfgEquipLevel.Id, cfgEquipLevel);
		}
	}

	public CfgEquipLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEquipLevel] config not found,id:" + key);
		return null;
	}

	public CfgEquipLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEquipLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEquipLevel(loadFunc(TableFileName));
	}
}
