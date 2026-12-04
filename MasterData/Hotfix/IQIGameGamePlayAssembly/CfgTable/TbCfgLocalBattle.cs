using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLocalBattle
{
	private readonly Dictionary<int, CfgLocalBattle> _dataMap;

	private readonly List<CfgLocalBattle> _dataList;

	public IReadOnlyDictionary<int, CfgLocalBattle> DataMap => _dataMap;

	public IReadOnlyList<CfgLocalBattle> DataList => _dataList;

	public static string TableFileName { get; } = "localbattle";

	public TbCfgLocalBattle(ByteBuf _buf)
	{
		_TbCommonLocalBattle commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLocalBattle(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLocalBattle>(num * 3 / 2);
		_dataList = new List<CfgLocalBattle>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLocalBattle cfgLocalBattle = CfgLocalBattle.DeserializeCfgLocalBattle(_buf, commonData);
			_dataList.Add(cfgLocalBattle);
			_dataMap.Add(cfgLocalBattle.Id, cfgLocalBattle);
		}
	}

	public CfgLocalBattle Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLocalBattle] config not found,id:" + key);
		return null;
	}

	public CfgLocalBattle GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLocalBattle LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLocalBattle(loadFunc(TableFileName));
	}
}
