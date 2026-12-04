using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgRankRewards
{
	private readonly Dictionary<int, CfgRankRewards> _dataMap;

	private readonly List<CfgRankRewards> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> rankIdList { get; private set; }

	public IReadOnlyDictionary<int, CfgRankRewards> DataMap => _dataMap;

	public IReadOnlyList<CfgRankRewards> DataList => _dataList;

	public static string TableFileName { get; } = "rankrewards";

	public TbCfgRankRewards(ByteBuf _buf)
	{
		_TbCommonRankRewards commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonRankRewards(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgRankRewards>(num * 3 / 2);
		_dataList = new List<CfgRankRewards>(num);
		for (int i = 0; i < num; i++)
		{
			CfgRankRewards cfgRankRewards = CfgRankRewards.DeserializeCfgRankRewards(_buf, commonData);
			_dataList.Add(cfgRankRewards);
			_dataMap.Add(cfgRankRewards.Id, cfgRankRewards);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(rankIdList = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgRankRewards Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgRankRewards] config not found,id:" + key);
		return null;
	}

	public CfgRankRewards GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgRankRewards LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgRankRewards(loadFunc(TableFileName));
	}
}
