using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgVotingOptions
{
	private readonly Dictionary<int, CfgVotingOptions> _dataMap;

	private readonly List<CfgVotingOptions> _dataList;

	public IReadOnlyDictionary<int, CfgVotingOptions> DataMap => _dataMap;

	public IReadOnlyList<CfgVotingOptions> DataList => _dataList;

	public static string TableFileName { get; } = "votingoptions";

	public TbCfgVotingOptions(ByteBuf _buf)
	{
		_TbCommonVotingOptions commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonVotingOptions(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgVotingOptions>(num * 3 / 2);
		_dataList = new List<CfgVotingOptions>(num);
		for (int i = 0; i < num; i++)
		{
			CfgVotingOptions cfgVotingOptions = CfgVotingOptions.DeserializeCfgVotingOptions(_buf, commonData);
			_dataList.Add(cfgVotingOptions);
			_dataMap.Add(cfgVotingOptions.Id, cfgVotingOptions);
		}
	}

	public CfgVotingOptions Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgVotingOptions] config not found,id:" + key);
		return null;
	}

	public CfgVotingOptions GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgVotingOptions LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgVotingOptions(loadFunc(TableFileName));
	}
}
