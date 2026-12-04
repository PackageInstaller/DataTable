using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPlayerAvatar
{
	private readonly Dictionary<int, CfgPlayerAvatar> _dataMap;

	private readonly List<CfgPlayerAvatar> _dataList;

	public IReadOnlyDictionary<int, CfgPlayerAvatar> DataMap => _dataMap;

	public IReadOnlyList<CfgPlayerAvatar> DataList => _dataList;

	public static string TableFileName { get; } = "playeravatar";

	public TbCfgPlayerAvatar(ByteBuf _buf)
	{
		_TbCommonPlayerAvatar commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPlayerAvatar(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPlayerAvatar>(num * 3 / 2);
		_dataList = new List<CfgPlayerAvatar>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPlayerAvatar cfgPlayerAvatar = CfgPlayerAvatar.DeserializeCfgPlayerAvatar(_buf, commonData);
			_dataList.Add(cfgPlayerAvatar);
			_dataMap.Add(cfgPlayerAvatar.Id, cfgPlayerAvatar);
		}
	}

	public CfgPlayerAvatar Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPlayerAvatar] config not found,id:" + key);
		return null;
	}

	public CfgPlayerAvatar GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPlayerAvatar LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPlayerAvatar(loadFunc(TableFileName));
	}
}
