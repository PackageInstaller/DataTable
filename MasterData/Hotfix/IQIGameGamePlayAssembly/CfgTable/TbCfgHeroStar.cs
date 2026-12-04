using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgHeroStar
{
	private readonly Dictionary<int, CfgHeroStar> _dataMap;

	private readonly List<CfgHeroStar> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> heroIdStarMap { get; private set; }

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>> heroIdBigStarIdList { get; private set; }

	public IReadOnlyDictionary<int, CfgHeroStar> DataMap => _dataMap;

	public IReadOnlyList<CfgHeroStar> DataList => _dataList;

	public static string TableFileName { get; } = "herostar";

	public TbCfgHeroStar(ByteBuf _buf)
	{
		_TbCommonHeroStar commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonHeroStar(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgHeroStar>(num * 3 / 2);
		_dataList = new List<CfgHeroStar>(num);
		for (int i = 0; i < num; i++)
		{
			CfgHeroStar cfgHeroStar = CfgHeroStar.DeserializeCfgHeroStar(_buf, commonData);
			_dataList.Add(cfgHeroStar);
			_dataMap.Add(cfgHeroStar.Id, cfgHeroStar);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(heroIdStarMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int num3 = _buf.ReadSize();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>(num3 * 3 / 2);
			IReadOnlyDictionary<int, int> value = dictionary2;
			for (int k = 0; k < num3; k++)
			{
				int key2 = _buf.ReadInt();
				int value2 = _buf.ReadInt();
				dictionary2.Add(key2, value2);
			}
			dictionary.Add(key, value);
		}
		int num4 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>> dictionary3 = (Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>>)(heroIdBigStarIdList = new Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>>(num4 * 3 / 2));
		for (int l = 0; l < num4; l++)
		{
			int key3 = _buf.ReadInt();
			int num5 = _buf.ReadSize();
			Dictionary<int, IReadOnlyList<int>> dictionary4 = new Dictionary<int, IReadOnlyList<int>>(num5 * 3 / 2);
			IReadOnlyDictionary<int, IReadOnlyList<int>> value3 = dictionary4;
			for (int m = 0; m < num5; m++)
			{
				int key4 = _buf.ReadInt();
				int num6 = _buf.ReadSize();
				int[] array = new int[num6];
				IReadOnlyList<int> value4 = array;
				for (int n = 0; n < num6; n++)
				{
					int num7 = _buf.ReadInt();
					array[n] = num7;
				}
				dictionary4.Add(key4, value4);
			}
			dictionary3.Add(key3, value3);
		}
	}

	public CfgHeroStar Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgHeroStar] config not found,id:" + key);
		return null;
	}

	public CfgHeroStar GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgHeroStar LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgHeroStar(loadFunc(TableFileName));
	}
}
