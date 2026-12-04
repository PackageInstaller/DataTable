using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPetEggChallenge
{
	private readonly Dictionary<int, CfgPetEggChallenge> _dataMap;

	private readonly List<CfgPetEggChallenge> _dataList;

	public IReadOnlyDictionary<int, CfgPetEggChallenge> DataMap => _dataMap;

	public IReadOnlyList<CfgPetEggChallenge> DataList => _dataList;

	public static string TableFileName { get; } = "peteggchallenge";

	public TbCfgPetEggChallenge(ByteBuf _buf)
	{
		_TbCommonPetEggChallenge commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPetEggChallenge(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPetEggChallenge>(num * 3 / 2);
		_dataList = new List<CfgPetEggChallenge>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPetEggChallenge cfgPetEggChallenge = CfgPetEggChallenge.DeserializeCfgPetEggChallenge(_buf, commonData);
			_dataList.Add(cfgPetEggChallenge);
			_dataMap.Add(cfgPetEggChallenge.Id, cfgPetEggChallenge);
		}
	}

	public CfgPetEggChallenge Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPetEggChallenge] config not found,id:" + key);
		return null;
	}

	public CfgPetEggChallenge GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPetEggChallenge LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPetEggChallenge(loadFunc(TableFileName));
	}
}
