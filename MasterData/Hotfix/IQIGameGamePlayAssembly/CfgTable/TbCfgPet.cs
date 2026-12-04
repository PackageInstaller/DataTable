using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPet
{
	private readonly Dictionary<int, CfgPet> _dataMap;

	private readonly List<CfgPet> _dataList;

	public IReadOnlyDictionary<int, CfgPet> DataMap => _dataMap;

	public IReadOnlyList<CfgPet> DataList => _dataList;

	public static string TableFileName { get; } = "pet";

	public TbCfgPet(ByteBuf _buf)
	{
		_TbCommonPet commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPet(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPet>(num * 3 / 2);
		_dataList = new List<CfgPet>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPet cfgPet = CfgPet.DeserializeCfgPet(_buf, commonData);
			_dataList.Add(cfgPet);
			_dataMap.Add(cfgPet.Id, cfgPet);
		}
	}

	public CfgPet Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPet] config not found,id:" + key);
		return null;
	}

	public CfgPet GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPet LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPet(loadFunc(TableFileName));
	}
}
