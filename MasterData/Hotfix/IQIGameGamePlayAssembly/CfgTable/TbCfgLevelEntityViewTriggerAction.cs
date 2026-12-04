using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelEntityViewTriggerAction
{
	private readonly Dictionary<int, CfgLevelEntityViewTriggerAction> _dataMap;

	private readonly List<CfgLevelEntityViewTriggerAction> _dataList;

	public IReadOnlyDictionary<int, CfgLevelEntityViewTriggerAction> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelEntityViewTriggerAction> DataList => _dataList;

	public static string TableFileName { get; } = "levelentityviewtriggeraction";

	public TbCfgLevelEntityViewTriggerAction(ByteBuf _buf)
	{
		_TbCommonLevelEntityViewTriggerAction commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelEntityViewTriggerAction(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelEntityViewTriggerAction>(num * 3 / 2);
		_dataList = new List<CfgLevelEntityViewTriggerAction>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelEntityViewTriggerAction cfgLevelEntityViewTriggerAction = CfgLevelEntityViewTriggerAction.DeserializeCfgLevelEntityViewTriggerAction(_buf, commonData);
			_dataList.Add(cfgLevelEntityViewTriggerAction);
			_dataMap.Add(cfgLevelEntityViewTriggerAction.Id, cfgLevelEntityViewTriggerAction);
		}
	}

	public CfgLevelEntityViewTriggerAction Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelEntityViewTriggerAction] config not found,id:" + key);
		return null;
	}

	public CfgLevelEntityViewTriggerAction GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelEntityViewTriggerAction LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelEntityViewTriggerAction(loadFunc(TableFileName));
	}
}
