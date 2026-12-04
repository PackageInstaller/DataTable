using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgAudio
{
	private readonly Dictionary<int, CfgAudio> _dataMap;

	private readonly List<CfgAudio> _dataList;

	public IReadOnlyDictionary<int, CfgAudio> DataMap => _dataMap;

	public IReadOnlyList<CfgAudio> DataList => _dataList;

	public static string TableFileName { get; } = "audio";

	public TbCfgAudio(ByteBuf _buf)
	{
		_TbCommonAudio commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonAudio(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgAudio>(num * 3 / 2);
		_dataList = new List<CfgAudio>(num);
		for (int i = 0; i < num; i++)
		{
			CfgAudio cfgAudio = CfgAudio.DeserializeCfgAudio(_buf, commonData);
			_dataList.Add(cfgAudio);
			_dataMap.Add(cfgAudio.Id, cfgAudio);
		}
	}

	public CfgAudio Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgAudio] config not found,id:" + key);
		return null;
	}

	public CfgAudio GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgAudio LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgAudio(loadFunc(TableFileName));
	}
}
