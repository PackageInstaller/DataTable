using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgUniAnimForm
{
	private readonly Dictionary<int, CfgUniAnimForm> _dataMap;

	private readonly List<CfgUniAnimForm> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> resourceIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgUniAnimForm> DataMap => _dataMap;

	public IReadOnlyList<CfgUniAnimForm> DataList => _dataList;

	public static string TableFileName { get; } = "unianimform";

	public TbCfgUniAnimForm(ByteBuf _buf)
	{
		_TbCommonUniAnimForm commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonUniAnimForm(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgUniAnimForm>(num * 3 / 2);
		_dataList = new List<CfgUniAnimForm>(num);
		for (int i = 0; i < num; i++)
		{
			CfgUniAnimForm cfgUniAnimForm = CfgUniAnimForm.DeserializeCfgUniAnimForm(_buf, commonData);
			_dataList.Add(cfgUniAnimForm);
			_dataMap.Add(cfgUniAnimForm.Id, cfgUniAnimForm);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(resourceIdMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgUniAnimForm Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgUniAnimForm] config not found,id:" + key);
		return null;
	}

	public CfgUniAnimForm GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgUniAnimForm LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgUniAnimForm(loadFunc(TableFileName));
	}
}
