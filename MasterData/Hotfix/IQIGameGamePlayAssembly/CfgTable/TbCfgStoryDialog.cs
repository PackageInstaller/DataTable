using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgStoryDialog
{
	private readonly Dictionary<int, CfgStoryDialog> _dataMap;

	private readonly List<CfgStoryDialog> _dataList;

	public IReadOnlyDictionary<int, CfgStoryDialog> DataMap => _dataMap;

	public IReadOnlyList<CfgStoryDialog> DataList => _dataList;

	public static string TableFileName { get; } = "storydialog";

	public TbCfgStoryDialog(ByteBuf _buf)
	{
		_TbCommonStoryDialog commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonStoryDialog(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgStoryDialog>(num * 3 / 2);
		_dataList = new List<CfgStoryDialog>(num);
		for (int i = 0; i < num; i++)
		{
			CfgStoryDialog cfgStoryDialog = CfgStoryDialog.DeserializeCfgStoryDialog(_buf, commonData);
			_dataList.Add(cfgStoryDialog);
			_dataMap.Add(cfgStoryDialog.Id, cfgStoryDialog);
		}
	}

	public CfgStoryDialog Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgStoryDialog] config not found,id:" + key);
		return null;
	}

	public CfgStoryDialog GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgStoryDialog LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgStoryDialog(loadFunc(TableFileName));
	}
}
