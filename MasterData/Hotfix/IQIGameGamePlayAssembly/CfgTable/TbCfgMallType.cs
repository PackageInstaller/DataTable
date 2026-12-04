using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMallType
{
	private readonly Dictionary<int, CfgMallType> _dataMap;

	private readonly List<CfgMallType> _dataList;

	public IReadOnlyDictionary<MallOriginalType, IReadOnlyDictionary<int, IReadOnlyList<int>>> MallFuncTypeMap { get; private set; }

	public IReadOnlyDictionary<int, CfgMallType> DataMap => _dataMap;

	public IReadOnlyList<CfgMallType> DataList => _dataList;

	public static string TableFileName { get; } = "malltype";

	public TbCfgMallType(ByteBuf _buf)
	{
		_TbCommonMallType commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMallType(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMallType>(num * 3 / 2);
		_dataList = new List<CfgMallType>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMallType cfgMallType = CfgMallType.DeserializeCfgMallType(_buf, commonData);
			_dataList.Add(cfgMallType);
			_dataMap.Add(cfgMallType.Id, cfgMallType);
		}
		int num2 = _buf.ReadSize();
		Dictionary<MallOriginalType, IReadOnlyDictionary<int, IReadOnlyList<int>>> dictionary = (Dictionary<MallOriginalType, IReadOnlyDictionary<int, IReadOnlyList<int>>>)(MallFuncTypeMap = new Dictionary<MallOriginalType, IReadOnlyDictionary<int, IReadOnlyList<int>>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			MallOriginalType key = (MallOriginalType)_buf.ReadInt();
			int num3 = _buf.ReadSize();
			Dictionary<int, IReadOnlyList<int>> dictionary2 = new Dictionary<int, IReadOnlyList<int>>(num3 * 3 / 2);
			IReadOnlyDictionary<int, IReadOnlyList<int>> value = dictionary2;
			for (int k = 0; k < num3; k++)
			{
				int key2 = _buf.ReadInt();
				int num4 = _buf.ReadSize();
				int[] array = new int[num4];
				IReadOnlyList<int> value2 = array;
				for (int l = 0; l < num4; l++)
				{
					int num5 = _buf.ReadInt();
					array[l] = num5;
				}
				dictionary2.Add(key2, value2);
			}
			dictionary.Add(key, value);
		}
	}

	public CfgMallType Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMallType] config not found,id:" + key);
		return null;
	}

	public CfgMallType GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMallType LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMallType(loadFunc(TableFileName));
	}
}
