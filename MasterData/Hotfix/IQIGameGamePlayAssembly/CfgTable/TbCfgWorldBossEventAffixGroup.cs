using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgWorldBossEventAffixGroup
{
	private readonly Dictionary<int, CfgWorldBossEventAffixGroup> _dataMap;

	private readonly List<CfgWorldBossEventAffixGroup> _dataList;

	public IReadOnlyDictionary<int, CfgWorldBossEventAffixGroup> DataMap => _dataMap;

	public IReadOnlyList<CfgWorldBossEventAffixGroup> DataList => _dataList;

	public static string TableFileName { get; } = "worldbosseventaffixgroup";

	public TbCfgWorldBossEventAffixGroup(ByteBuf _buf)
	{
		_TbCommonWorldBossEventAffixGroup commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonWorldBossEventAffixGroup(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgWorldBossEventAffixGroup>(num * 3 / 2);
		_dataList = new List<CfgWorldBossEventAffixGroup>(num);
		for (int i = 0; i < num; i++)
		{
			CfgWorldBossEventAffixGroup cfgWorldBossEventAffixGroup = CfgWorldBossEventAffixGroup.DeserializeCfgWorldBossEventAffixGroup(_buf, commonData);
			_dataList.Add(cfgWorldBossEventAffixGroup);
			_dataMap.Add(cfgWorldBossEventAffixGroup.Id, cfgWorldBossEventAffixGroup);
		}
	}

	public CfgWorldBossEventAffixGroup Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgWorldBossEventAffixGroup] config not found,id:" + key);
		return null;
	}

	public CfgWorldBossEventAffixGroup GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgWorldBossEventAffixGroup LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgWorldBossEventAffixGroup(loadFunc(TableFileName));
	}
}
