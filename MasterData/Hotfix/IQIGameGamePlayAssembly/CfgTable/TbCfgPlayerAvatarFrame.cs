using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPlayerAvatarFrame
{
	private readonly Dictionary<int, CfgPlayerAvatarFrame> _dataMap;

	private readonly List<CfgPlayerAvatarFrame> _dataList;

	public IReadOnlyDictionary<int, CfgPlayerAvatarFrame> DataMap => _dataMap;

	public IReadOnlyList<CfgPlayerAvatarFrame> DataList => _dataList;

	public static string TableFileName { get; } = "playeravatarframe";

	public TbCfgPlayerAvatarFrame(ByteBuf _buf)
	{
		_TbCommonPlayerAvatarFrame commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPlayerAvatarFrame(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPlayerAvatarFrame>(num * 3 / 2);
		_dataList = new List<CfgPlayerAvatarFrame>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPlayerAvatarFrame cfgPlayerAvatarFrame = CfgPlayerAvatarFrame.DeserializeCfgPlayerAvatarFrame(_buf, commonData);
			_dataList.Add(cfgPlayerAvatarFrame);
			_dataMap.Add(cfgPlayerAvatarFrame.Id, cfgPlayerAvatarFrame);
		}
	}

	public CfgPlayerAvatarFrame Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPlayerAvatarFrame] config not found,id:" + key);
		return null;
	}

	public CfgPlayerAvatarFrame GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPlayerAvatarFrame LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPlayerAvatarFrame(loadFunc(TableFileName));
	}
}
