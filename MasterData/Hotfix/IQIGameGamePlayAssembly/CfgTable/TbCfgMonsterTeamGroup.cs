using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMonsterTeamGroup
{
	private readonly Dictionary<int, CfgMonsterTeamGroup> _dataMap;

	private readonly List<CfgMonsterTeamGroup> _dataList;

	public IReadOnlyDictionary<int, CfgMonsterTeamGroup> DataMap => _dataMap;

	public IReadOnlyList<CfgMonsterTeamGroup> DataList => _dataList;

	public static string TableFileName { get; } = "monsterteamgroup";

	public TbCfgMonsterTeamGroup(ByteBuf _buf)
	{
		_TbCommonMonsterTeamGroup commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMonsterTeamGroup(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMonsterTeamGroup>(num * 3 / 2);
		_dataList = new List<CfgMonsterTeamGroup>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMonsterTeamGroup cfgMonsterTeamGroup = CfgMonsterTeamGroup.DeserializeCfgMonsterTeamGroup(_buf, commonData);
			_dataList.Add(cfgMonsterTeamGroup);
			_dataMap.Add(cfgMonsterTeamGroup.Id, cfgMonsterTeamGroup);
		}
	}

	public CfgMonsterTeamGroup Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMonsterTeamGroup] config not found,id:" + key);
		return null;
	}

	public CfgMonsterTeamGroup GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMonsterTeamGroup LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMonsterTeamGroup(loadFunc(TableFileName));
	}
}
