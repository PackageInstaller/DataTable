using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgJump
{
	private readonly Dictionary<int, CfgJump> _dataMap;

	private readonly List<CfgJump> _dataList;

	public IReadOnlyDictionary<int, CfgJump> DataMap => _dataMap;

	public IReadOnlyList<CfgJump> DataList => _dataList;

	public static string TableFileName { get; } = "jump";

	public TbCfgJump(ByteBuf _buf)
	{
		_TbCommonJump commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonJump(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgJump>(num * 3 / 2);
		_dataList = new List<CfgJump>(num);
		for (int i = 0; i < num; i++)
		{
			CfgJump cfgJump = CfgJump.DeserializeCfgJump(_buf, commonData);
			_dataList.Add(cfgJump);
			_dataMap.Add(cfgJump.Id, cfgJump);
		}
	}

	public CfgJump Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgJump] config not found,id:" + key);
		return null;
	}

	public CfgJump GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgJump LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgJump(loadFunc(TableFileName));
	}
}
