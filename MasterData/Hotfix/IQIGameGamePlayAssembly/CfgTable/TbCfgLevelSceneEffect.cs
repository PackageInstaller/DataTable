using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelSceneEffect
{
	private readonly Dictionary<int, CfgLevelSceneEffect> _dataMap;

	private readonly List<CfgLevelSceneEffect> _dataList;

	public IReadOnlyDictionary<int, CfgLevelSceneEffect> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelSceneEffect> DataList => _dataList;

	public static string TableFileName { get; } = "levelsceneeffect";

	public TbCfgLevelSceneEffect(ByteBuf _buf)
	{
		_TbCommonLevelSceneEffect commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelSceneEffect(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelSceneEffect>(num * 3 / 2);
		_dataList = new List<CfgLevelSceneEffect>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelSceneEffect cfgLevelSceneEffect = CfgLevelSceneEffect.DeserializeCfgLevelSceneEffect(_buf, commonData);
			_dataList.Add(cfgLevelSceneEffect);
			_dataMap.Add(cfgLevelSceneEffect.Id, cfgLevelSceneEffect);
		}
	}

	public CfgLevelSceneEffect Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelSceneEffect] config not found,id:" + key);
		return null;
	}

	public CfgLevelSceneEffect GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelSceneEffect LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelSceneEffect(loadFunc(TableFileName));
	}
}
