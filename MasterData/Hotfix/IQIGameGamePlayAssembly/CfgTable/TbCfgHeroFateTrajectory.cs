using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgHeroFateTrajectory
{
	private readonly Dictionary<int, CfgHeroFateTrajectory> _dataMap;

	private readonly List<CfgHeroFateTrajectory> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> heroIdStageMap { get; private set; }

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>> heroIdGroupIdList { get; private set; }

	public IReadOnlyDictionary<int, CfgHeroFateTrajectory> DataMap => _dataMap;

	public IReadOnlyList<CfgHeroFateTrajectory> DataList => _dataList;

	public static string TableFileName { get; } = "herofatetrajectory";

	public TbCfgHeroFateTrajectory(ByteBuf _buf)
	{
		_TbCommonHeroFateTrajectory commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonHeroFateTrajectory(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgHeroFateTrajectory>(num * 3 / 2);
		_dataList = new List<CfgHeroFateTrajectory>(num);
		for (int i = 0; i < num; i++)
		{
			CfgHeroFateTrajectory cfgHeroFateTrajectory = CfgHeroFateTrajectory.DeserializeCfgHeroFateTrajectory(_buf, commonData);
			_dataList.Add(cfgHeroFateTrajectory);
			_dataMap.Add(cfgHeroFateTrajectory.Id, cfgHeroFateTrajectory);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(heroIdStageMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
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
		Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>> dictionary3 = (Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>>)(heroIdGroupIdList = new Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>>(num4 * 3 / 2));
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

	public CfgHeroFateTrajectory Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgHeroFateTrajectory] config not found,id:" + key);
		return null;
	}

	public CfgHeroFateTrajectory GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgHeroFateTrajectory LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgHeroFateTrajectory(loadFunc(TableFileName));
	}
}
