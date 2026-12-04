using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgDatingEvents
{
	private readonly Dictionary<int, CfgDatingEvents> _dataMap;

	private readonly List<CfgDatingEvents> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> DatingSoulList { get; private set; }

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>> DatingSoulPlaceList { get; private set; }

	public IReadOnlyDictionary<int, CfgDatingEvents> DataMap => _dataMap;

	public IReadOnlyList<CfgDatingEvents> DataList => _dataList;

	public static string TableFileName { get; } = "datingevents";

	public TbCfgDatingEvents(ByteBuf _buf)
	{
		_TbCommonDatingEvents commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonDatingEvents(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgDatingEvents>(num * 3 / 2);
		_dataList = new List<CfgDatingEvents>(num);
		for (int i = 0; i < num; i++)
		{
			CfgDatingEvents cfgDatingEvents = CfgDatingEvents.DeserializeCfgDatingEvents(_buf, commonData);
			_dataList.Add(cfgDatingEvents);
			_dataMap.Add(cfgDatingEvents.Id, cfgDatingEvents);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(DatingSoulList = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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
		int num5 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>> dictionary2 = (Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>>)(DatingSoulPlaceList = new Dictionary<int, IReadOnlyDictionary<int, IReadOnlyList<int>>>(num5 * 3 / 2));
		for (int l = 0; l < num5; l++)
		{
			int key2 = _buf.ReadInt();
			int num6 = _buf.ReadSize();
			Dictionary<int, IReadOnlyList<int>> dictionary3 = new Dictionary<int, IReadOnlyList<int>>(num6 * 3 / 2);
			IReadOnlyDictionary<int, IReadOnlyList<int>> value2 = dictionary3;
			for (int m = 0; m < num6; m++)
			{
				int key3 = _buf.ReadInt();
				int num7 = _buf.ReadSize();
				int[] array2 = new int[num7];
				IReadOnlyList<int> value3 = array2;
				for (int n = 0; n < num7; n++)
				{
					int num8 = _buf.ReadInt();
					array2[n] = num8;
				}
				dictionary3.Add(key3, value3);
			}
			dictionary2.Add(key2, value2);
		}
	}

	public CfgDatingEvents Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgDatingEvents] config not found,id:" + key);
		return null;
	}

	public CfgDatingEvents GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgDatingEvents LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgDatingEvents(loadFunc(TableFileName));
	}
}
