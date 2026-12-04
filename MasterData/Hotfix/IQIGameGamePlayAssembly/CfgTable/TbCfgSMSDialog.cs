using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSMSDialog
{
	private readonly Dictionary<int, CfgSMSDialog> _dataMap;

	private readonly List<CfgSMSDialog> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> SmsIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgSMSDialog> DataMap => _dataMap;

	public IReadOnlyList<CfgSMSDialog> DataList => _dataList;

	public static string TableFileName { get; } = "smsdialog";

	public TbCfgSMSDialog(ByteBuf _buf)
	{
		_TbCommonSMSDialog commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSMSDialog(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSMSDialog>(num * 3 / 2);
		_dataList = new List<CfgSMSDialog>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSMSDialog cfgSMSDialog = CfgSMSDialog.DeserializeCfgSMSDialog(_buf, commonData);
			_dataList.Add(cfgSMSDialog);
			_dataMap.Add(cfgSMSDialog.Id, cfgSMSDialog);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(SmsIdMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgSMSDialog Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSMSDialog] config not found,id:" + key);
		return null;
	}

	public CfgSMSDialog GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSMSDialog LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSMSDialog(loadFunc(TableFileName));
	}
}
