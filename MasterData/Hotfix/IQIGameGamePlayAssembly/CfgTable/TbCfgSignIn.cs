using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSignIn
{
	private readonly Dictionary<int, CfgSignIn> _dataMap;

	private readonly List<CfgSignIn> _dataList;

	public IReadOnlyDictionary<int, CfgSignIn> DataMap => _dataMap;

	public IReadOnlyList<CfgSignIn> DataList => _dataList;

	public static string TableFileName { get; } = "signin";

	public TbCfgSignIn(ByteBuf _buf)
	{
		_TbCommonSignIn commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSignIn(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSignIn>(num * 3 / 2);
		_dataList = new List<CfgSignIn>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSignIn cfgSignIn = CfgSignIn.DeserializeCfgSignIn(_buf, commonData);
			_dataList.Add(cfgSignIn);
			_dataMap.Add(cfgSignIn.Id, cfgSignIn);
		}
	}

	public CfgSignIn Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSignIn] config not found,id:" + key);
		return null;
	}

	public CfgSignIn GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSignIn LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSignIn(loadFunc(TableFileName));
	}
}
