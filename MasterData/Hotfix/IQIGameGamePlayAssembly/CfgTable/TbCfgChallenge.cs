using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgChallenge
{
	private readonly Dictionary<int, CfgChallenge> _dataMap;

	private readonly List<CfgChallenge> _dataList;

	public IReadOnlyDictionary<int, CfgChallenge> DataMap => _dataMap;

	public IReadOnlyList<CfgChallenge> DataList => _dataList;

	public static string TableFileName { get; } = "challenge";

	public TbCfgChallenge(ByteBuf _buf)
	{
		_TbCommonChallenge commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonChallenge(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgChallenge>(num * 3 / 2);
		_dataList = new List<CfgChallenge>(num);
		for (int i = 0; i < num; i++)
		{
			CfgChallenge cfgChallenge = CfgChallenge.DeserializeCfgChallenge(_buf, commonData);
			_dataList.Add(cfgChallenge);
			_dataMap.Add(cfgChallenge.Id, cfgChallenge);
		}
	}

	public CfgChallenge Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgChallenge] config not found,id:" + key);
		return null;
	}

	public CfgChallenge GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgChallenge LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgChallenge(loadFunc(TableFileName));
	}
}
