using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSmallTheaterDialog
{
	private readonly Dictionary<int, CfgSmallTheaterDialog> _dataMap;

	private readonly List<CfgSmallTheaterDialog> _dataList;

	public IReadOnlyDictionary<int, CfgSmallTheaterDialog> DataMap => _dataMap;

	public IReadOnlyList<CfgSmallTheaterDialog> DataList => _dataList;

	public static string TableFileName { get; } = "smalltheaterdialog";

	public TbCfgSmallTheaterDialog(ByteBuf _buf)
	{
		_TbCommonSmallTheaterDialog commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSmallTheaterDialog(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSmallTheaterDialog>(num * 3 / 2);
		_dataList = new List<CfgSmallTheaterDialog>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSmallTheaterDialog cfgSmallTheaterDialog = CfgSmallTheaterDialog.DeserializeCfgSmallTheaterDialog(_buf, commonData);
			_dataList.Add(cfgSmallTheaterDialog);
			_dataMap.Add(cfgSmallTheaterDialog.Id, cfgSmallTheaterDialog);
		}
	}

	public CfgSmallTheaterDialog Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSmallTheaterDialog] config not found,id:" + key);
		return null;
	}

	public CfgSmallTheaterDialog GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSmallTheaterDialog LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSmallTheaterDialog(loadFunc(TableFileName));
	}
}
