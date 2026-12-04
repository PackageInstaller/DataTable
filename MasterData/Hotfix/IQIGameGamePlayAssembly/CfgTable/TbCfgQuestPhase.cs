using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgQuestPhase
{
	private readonly Dictionary<int, CfgQuestPhase> _dataMap;

	private readonly List<CfgQuestPhase> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> questIdMap { get; private set; }

	public IReadOnlyDictionary<int, IReadOnlyList<int>> sceneIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgQuestPhase> DataMap => _dataMap;

	public IReadOnlyList<CfgQuestPhase> DataList => _dataList;

	public static string TableFileName { get; } = "questphase";

	public TbCfgQuestPhase(ByteBuf _buf)
	{
		_TbCommonQuestPhase commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonQuestPhase(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgQuestPhase>(num * 3 / 2);
		_dataList = new List<CfgQuestPhase>(num);
		for (int i = 0; i < num; i++)
		{
			CfgQuestPhase cfgQuestPhase = CfgQuestPhase.DeserializeCfgQuestPhase(_buf, commonData);
			_dataList.Add(cfgQuestPhase);
			_dataMap.Add(cfgQuestPhase.Id, cfgQuestPhase);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(questIdMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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
		Dictionary<int, IReadOnlyList<int>> dictionary2 = (Dictionary<int, IReadOnlyList<int>>)(sceneIdMap = new Dictionary<int, IReadOnlyList<int>>(num5 * 3 / 2));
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
	}

	public CfgQuestPhase Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgQuestPhase] config not found,id:" + key);
		return null;
	}

	public CfgQuestPhase GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgQuestPhase LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgQuestPhase(loadFunc(TableFileName));
	}
}
