using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSMS
{
	private readonly Dictionary<int, CfgSMS> _dataMap;

	private readonly List<CfgSMS> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> NpcSmsMap { get; private set; }

	public IReadOnlyDictionary<int, CfgSMS> DataMap => _dataMap;

	public IReadOnlyList<CfgSMS> DataList => _dataList;

	public static string TableFileName { get; } = "sms";

	public TbCfgSMS(ByteBuf _buf)
	{
		_TbCommonSMS commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSMS(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSMS>(num * 3 / 2);
		_dataList = new List<CfgSMS>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSMS cfgSMS = CfgSMS.DeserializeCfgSMS(_buf, commonData);
			_dataList.Add(cfgSMS);
			_dataMap.Add(cfgSMS.Id, cfgSMS);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(NpcSmsMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgSMS Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSMS] config not found,id:" + key);
		return null;
	}

	public CfgSMS GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSMS LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSMS(loadFunc(TableFileName));
	}
}
