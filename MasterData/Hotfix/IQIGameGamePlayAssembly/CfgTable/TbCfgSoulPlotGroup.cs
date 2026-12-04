using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSoulPlotGroup
{
	private readonly Dictionary<int, CfgSoulPlotGroup> _dataMap;

	private readonly List<CfgSoulPlotGroup> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> SoulIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgSoulPlotGroup> DataMap => _dataMap;

	public IReadOnlyList<CfgSoulPlotGroup> DataList => _dataList;

	public static string TableFileName { get; } = "soulplotgroup";

	public TbCfgSoulPlotGroup(ByteBuf _buf)
	{
		_TbCommonSoulPlotGroup commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSoulPlotGroup(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSoulPlotGroup>(num * 3 / 2);
		_dataList = new List<CfgSoulPlotGroup>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSoulPlotGroup cfgSoulPlotGroup = CfgSoulPlotGroup.DeserializeCfgSoulPlotGroup(_buf, commonData);
			_dataList.Add(cfgSoulPlotGroup);
			_dataMap.Add(cfgSoulPlotGroup.Id, cfgSoulPlotGroup);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(SoulIdMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgSoulPlotGroup Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSoulPlotGroup] config not found,id:" + key);
		return null;
	}

	public CfgSoulPlotGroup GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSoulPlotGroup LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSoulPlotGroup(loadFunc(TableFileName));
	}
}
