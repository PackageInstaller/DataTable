using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgChallengeLevel
{
	private readonly Dictionary<int, CfgChallengeLevel> _dataMap;

	private readonly List<CfgChallengeLevel> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> challengeTypeMap { get; private set; }

	public IReadOnlyDictionary<int, CfgChallengeLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgChallengeLevel> DataList => _dataList;

	public static string TableFileName { get; } = "challengelevel";

	public TbCfgChallengeLevel(ByteBuf _buf)
	{
		_TbCommonChallengeLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonChallengeLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgChallengeLevel>(num * 3 / 2);
		_dataList = new List<CfgChallengeLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgChallengeLevel cfgChallengeLevel = CfgChallengeLevel.DeserializeCfgChallengeLevel(_buf, commonData);
			_dataList.Add(cfgChallengeLevel);
			_dataMap.Add(cfgChallengeLevel.Id, cfgChallengeLevel);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(challengeTypeMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int num3 = _buf.ReadSize();
			int[] array = new int[num3];
			IReadOnlyList<int> value = array;
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array[k] = num4;
			}
			dictionary.Add(key, value);
		}
	}

	public CfgChallengeLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgChallengeLevel] config not found,id:" + key);
		return null;
	}

	public CfgChallengeLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgChallengeLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgChallengeLevel(loadFunc(TableFileName));
	}
}
