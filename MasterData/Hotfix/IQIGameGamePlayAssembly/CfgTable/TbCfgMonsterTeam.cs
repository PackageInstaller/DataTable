using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMonsterTeam
{
	private readonly Dictionary<int, CfgMonsterTeam> _dataMap;

	private readonly List<CfgMonsterTeam> _dataList;

	public IReadOnlyDictionary<int, CfgMonsterTeam> DataMap => _dataMap;

	public IReadOnlyList<CfgMonsterTeam> DataList => _dataList;

	public static string TableFileName { get; } = "monsterteam";

	public TbCfgMonsterTeam(ByteBuf _buf)
	{
		_TbCommonMonsterTeam commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMonsterTeam(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMonsterTeam>(num * 3 / 2);
		_dataList = new List<CfgMonsterTeam>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMonsterTeam cfgMonsterTeam = CfgMonsterTeam.DeserializeCfgMonsterTeam(_buf, commonData);
			_dataList.Add(cfgMonsterTeam);
			_dataMap.Add(cfgMonsterTeam.Id, cfgMonsterTeam);
		}
	}

	public CfgMonsterTeam Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMonsterTeam] config not found,id:" + key);
		return null;
	}

	public CfgMonsterTeam GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMonsterTeam LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMonsterTeam(loadFunc(TableFileName));
	}
}
