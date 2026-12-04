using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSoulPlotChapter
{
	private readonly Dictionary<int, CfgSoulPlotChapter> _dataMap;

	private readonly List<CfgSoulPlotChapter> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> GroupIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgSoulPlotChapter> DataMap => _dataMap;

	public IReadOnlyList<CfgSoulPlotChapter> DataList => _dataList;

	public static string TableFileName { get; } = "soulplotchapter";

	public TbCfgSoulPlotChapter(ByteBuf _buf)
	{
		_TbCommonSoulPlotChapter commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSoulPlotChapter(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSoulPlotChapter>(num * 3 / 2);
		_dataList = new List<CfgSoulPlotChapter>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSoulPlotChapter cfgSoulPlotChapter = CfgSoulPlotChapter.DeserializeCfgSoulPlotChapter(_buf, commonData);
			_dataList.Add(cfgSoulPlotChapter);
			_dataMap.Add(cfgSoulPlotChapter.Id, cfgSoulPlotChapter);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(GroupIdMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgSoulPlotChapter Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSoulPlotChapter] config not found,id:" + key);
		return null;
	}

	public CfgSoulPlotChapter GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSoulPlotChapter LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSoulPlotChapter(loadFunc(TableFileName));
	}
}
