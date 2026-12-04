using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgStoryNpc
{
	private readonly Dictionary<int, CfgStoryNpc> _dataMap;

	private readonly List<CfgStoryNpc> _dataList;

	public IReadOnlyDictionary<int, CfgStoryNpc> DataMap => _dataMap;

	public IReadOnlyList<CfgStoryNpc> DataList => _dataList;

	public static string TableFileName { get; } = "storynpc";

	public TbCfgStoryNpc(ByteBuf _buf)
	{
		_TbCommonStoryNpc commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonStoryNpc(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgStoryNpc>(num * 3 / 2);
		_dataList = new List<CfgStoryNpc>(num);
		for (int i = 0; i < num; i++)
		{
			CfgStoryNpc cfgStoryNpc = CfgStoryNpc.DeserializeCfgStoryNpc(_buf, commonData);
			_dataList.Add(cfgStoryNpc);
			_dataMap.Add(cfgStoryNpc.Id, cfgStoryNpc);
		}
	}

	public CfgStoryNpc Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgStoryNpc] config not found,id:" + key);
		return null;
	}

	public CfgStoryNpc GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgStoryNpc LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgStoryNpc(loadFunc(TableFileName));
	}
}
