using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEquipSkin
{
	private readonly Dictionary<int, CfgEquipSkin> _dataMap;

	private readonly List<CfgEquipSkin> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> itemIdList { get; private set; }

	public IReadOnlyDictionary<int, CfgEquipSkin> DataMap => _dataMap;

	public IReadOnlyList<CfgEquipSkin> DataList => _dataList;

	public static string TableFileName { get; } = "equipskin";

	public TbCfgEquipSkin(ByteBuf _buf)
	{
		_TbCommonEquipSkin commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEquipSkin(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEquipSkin>(num * 3 / 2);
		_dataList = new List<CfgEquipSkin>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEquipSkin cfgEquipSkin = CfgEquipSkin.DeserializeCfgEquipSkin(_buf, commonData);
			_dataList.Add(cfgEquipSkin);
			_dataMap.Add(cfgEquipSkin.Id, cfgEquipSkin);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(itemIdList = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgEquipSkin Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEquipSkin] config not found,id:" + key);
		return null;
	}

	public CfgEquipSkin GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEquipSkin LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEquipSkin(loadFunc(TableFileName));
	}
}
