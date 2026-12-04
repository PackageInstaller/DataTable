using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEntityBubbleGroup
{
	private readonly Dictionary<int, CfgEntityBubbleGroup> _dataMap;

	private readonly List<CfgEntityBubbleGroup> _dataList;

	public IReadOnlyDictionary<int, CfgEntityBubbleGroup> DataMap => _dataMap;

	public IReadOnlyList<CfgEntityBubbleGroup> DataList => _dataList;

	public static string TableFileName { get; } = "entitybubblegroup";

	public TbCfgEntityBubbleGroup(ByteBuf _buf)
	{
		_TbCommonEntityBubbleGroup commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEntityBubbleGroup(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEntityBubbleGroup>(num * 3 / 2);
		_dataList = new List<CfgEntityBubbleGroup>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEntityBubbleGroup cfgEntityBubbleGroup = CfgEntityBubbleGroup.DeserializeCfgEntityBubbleGroup(_buf, commonData);
			_dataList.Add(cfgEntityBubbleGroup);
			_dataMap.Add(cfgEntityBubbleGroup.Id, cfgEntityBubbleGroup);
		}
	}

	public CfgEntityBubbleGroup Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEntityBubbleGroup] config not found,id:" + key);
		return null;
	}

	public CfgEntityBubbleGroup GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEntityBubbleGroup LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEntityBubbleGroup(loadFunc(TableFileName));
	}
}
