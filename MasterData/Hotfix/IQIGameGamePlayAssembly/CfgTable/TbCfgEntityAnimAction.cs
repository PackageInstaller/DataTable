using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEntityAnimAction
{
	private readonly Dictionary<int, CfgEntityAnimAction> _dataMap;

	private readonly List<CfgEntityAnimAction> _dataList;

	public IReadOnlyDictionary<int, CfgEntityAnimAction> DataMap => _dataMap;

	public IReadOnlyList<CfgEntityAnimAction> DataList => _dataList;

	public static string TableFileName { get; } = "entityanimaction";

	public TbCfgEntityAnimAction(ByteBuf _buf)
	{
		_TbCommonEntityAnimAction commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEntityAnimAction(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEntityAnimAction>(num * 3 / 2);
		_dataList = new List<CfgEntityAnimAction>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEntityAnimAction cfgEntityAnimAction = CfgEntityAnimAction.DeserializeCfgEntityAnimAction(_buf, commonData);
			_dataList.Add(cfgEntityAnimAction);
			_dataMap.Add(cfgEntityAnimAction.Id, cfgEntityAnimAction);
		}
	}

	public CfgEntityAnimAction Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEntityAnimAction] config not found,id:" + key);
		return null;
	}

	public CfgEntityAnimAction GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEntityAnimAction LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEntityAnimAction(loadFunc(TableFileName));
	}
}
