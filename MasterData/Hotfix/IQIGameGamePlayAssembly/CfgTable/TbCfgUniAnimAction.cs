using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgUniAnimAction
{
	private readonly Dictionary<int, CfgUniAnimAction> _dataMap;

	private readonly List<CfgUniAnimAction> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> soulIdMap { get; private set; }

	public IReadOnlyDictionary<int, IReadOnlyList<int>> skinIdMap { get; private set; }

	public IReadOnlyDictionary<int, IReadOnlyList<int>> formIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgUniAnimAction> DataMap => _dataMap;

	public IReadOnlyList<CfgUniAnimAction> DataList => _dataList;

	public static string TableFileName { get; } = "unianimaction";

	public TbCfgUniAnimAction(ByteBuf _buf)
	{
		_TbCommonUniAnimAction commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonUniAnimAction(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgUniAnimAction>(num * 3 / 2);
		_dataList = new List<CfgUniAnimAction>(num);
		for (int i = 0; i < num; i++)
		{
			CfgUniAnimAction cfgUniAnimAction = CfgUniAnimAction.DeserializeCfgUniAnimAction(_buf, commonData);
			_dataList.Add(cfgUniAnimAction);
			_dataMap.Add(cfgUniAnimAction.Id, cfgUniAnimAction);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(soulIdMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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
		Dictionary<int, IReadOnlyList<int>> dictionary2 = (Dictionary<int, IReadOnlyList<int>>)(skinIdMap = new Dictionary<int, IReadOnlyList<int>>(num5 * 3 / 2));
		for (int l = 0; l < num5; l++)
		{
			int key2 = _buf.ReadInt();
			int num6 = _buf.ReadSize();
			int[] array2 = new int[num6];
			IReadOnlyList<int> value2 = array2;
			for (int m = 0; m < num6; m++)
			{
				int num7 = _buf.ReadInt();
				array2[m] = num7;
			}
			dictionary2.Add(key2, value2);
		}
		int num8 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary3 = (Dictionary<int, IReadOnlyList<int>>)(formIdMap = new Dictionary<int, IReadOnlyList<int>>(num8 * 3 / 2));
		for (int n = 0; n < num8; n++)
		{
			int key3 = _buf.ReadInt();
			int num9 = _buf.ReadSize();
			int[] array3 = new int[num9];
			IReadOnlyList<int> value3 = array3;
			for (int num10 = 0; num10 < num9; num10++)
			{
				int num11 = _buf.ReadInt();
				array3[num10] = num11;
			}
			dictionary3.Add(key3, value3);
		}
	}

	public CfgUniAnimAction Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgUniAnimAction] config not found,id:" + key);
		return null;
	}

	public CfgUniAnimAction GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgUniAnimAction LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgUniAnimAction(loadFunc(TableFileName));
	}
}
