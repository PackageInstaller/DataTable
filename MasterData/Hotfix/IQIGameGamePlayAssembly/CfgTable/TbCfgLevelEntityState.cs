using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelEntityState
{
	private readonly Dictionary<int, CfgLevelEntityState> _dataMap;

	private readonly List<CfgLevelEntityState> _dataList;

	public IReadOnlyDictionary<int, CfgLevelEntityState> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelEntityState> DataList => _dataList;

	public static string TableFileName { get; } = "levelentitystate";

	public TbCfgLevelEntityState(ByteBuf _buf)
	{
		_TbCommonLevelEntityState commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelEntityState(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelEntityState>(num * 3 / 2);
		_dataList = new List<CfgLevelEntityState>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelEntityState cfgLevelEntityState = CfgLevelEntityState.DeserializeCfgLevelEntityState(_buf, commonData);
			_dataList.Add(cfgLevelEntityState);
			_dataMap.Add(cfgLevelEntityState.Id, cfgLevelEntityState);
		}
	}

	public CfgLevelEntityState Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelEntityState] config not found,id:" + key);
		return null;
	}

	public CfgLevelEntityState GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelEntityState LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelEntityState(loadFunc(TableFileName));
	}
}
