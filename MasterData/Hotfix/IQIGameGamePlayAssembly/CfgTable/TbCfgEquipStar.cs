using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEquipStar
{
	private readonly Dictionary<int, CfgEquipStar> _dataMap;

	private readonly List<CfgEquipStar> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> itemIdStarMap { get; private set; }

	public IReadOnlyDictionary<int, CfgEquipStar> DataMap => _dataMap;

	public IReadOnlyList<CfgEquipStar> DataList => _dataList;

	public static string TableFileName { get; } = "equipstar";

	public TbCfgEquipStar(ByteBuf _buf)
	{
		_TbCommonEquipStar commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEquipStar(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEquipStar>(num * 3 / 2);
		_dataList = new List<CfgEquipStar>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEquipStar cfgEquipStar = CfgEquipStar.DeserializeCfgEquipStar(_buf, commonData);
			_dataList.Add(cfgEquipStar);
			_dataMap.Add(cfgEquipStar.Id, cfgEquipStar);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(itemIdStarMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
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
	}

	public CfgEquipStar Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEquipStar] config not found,id:" + key);
		return null;
	}

	public CfgEquipStar GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEquipStar LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEquipStar(loadFunc(TableFileName));
	}
}
