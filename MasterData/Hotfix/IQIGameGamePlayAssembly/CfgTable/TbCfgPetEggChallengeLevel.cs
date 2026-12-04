using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPetEggChallengeLevel
{
	private readonly Dictionary<int, CfgPetEggChallengeLevel> _dataMap;

	private readonly List<CfgPetEggChallengeLevel> _dataList;

	public IReadOnlyDictionary<int, CfgPetEggChallengeLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgPetEggChallengeLevel> DataList => _dataList;

	public static string TableFileName { get; } = "peteggchallengelevel";

	public TbCfgPetEggChallengeLevel(ByteBuf _buf)
	{
		_TbCommonPetEggChallengeLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPetEggChallengeLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPetEggChallengeLevel>(num * 3 / 2);
		_dataList = new List<CfgPetEggChallengeLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPetEggChallengeLevel cfgPetEggChallengeLevel = CfgPetEggChallengeLevel.DeserializeCfgPetEggChallengeLevel(_buf, commonData);
			_dataList.Add(cfgPetEggChallengeLevel);
			_dataMap.Add(cfgPetEggChallengeLevel.Id, cfgPetEggChallengeLevel);
		}
	}

	public CfgPetEggChallengeLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPetEggChallengeLevel] config not found,id:" + key);
		return null;
	}

	public CfgPetEggChallengeLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPetEggChallengeLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPetEggChallengeLevel(loadFunc(TableFileName));
	}
}
