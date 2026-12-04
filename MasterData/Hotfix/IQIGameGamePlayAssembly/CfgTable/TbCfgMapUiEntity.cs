using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMapUiEntity
{
	private readonly Dictionary<int, CfgMapUiEntity> _dataMap;

	private readonly List<CfgMapUiEntity> _dataList;

	public int PlayerCid { get; private set; }

	public int MainQuestTargetCid { get; private set; }

	public int SideQuestTargetCid { get; private set; }

	public int QuestAreaCid { get; private set; }

	public int SelectionCid { get; private set; }

	public int TracerCid { get; private set; }

	public int offerQuestCid { get; private set; }

	public IReadOnlyDictionary<int, CfgMapUiEntity> DataMap => _dataMap;

	public IReadOnlyList<CfgMapUiEntity> DataList => _dataList;

	public static string TableFileName { get; } = "mapuientity";

	public TbCfgMapUiEntity(ByteBuf _buf)
	{
		_TbCommonMapUiEntity commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMapUiEntity(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMapUiEntity>(num * 3 / 2);
		_dataList = new List<CfgMapUiEntity>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMapUiEntity cfgMapUiEntity = CfgMapUiEntity.DeserializeCfgMapUiEntity(_buf, commonData);
			_dataList.Add(cfgMapUiEntity);
			_dataMap.Add(cfgMapUiEntity.Id, cfgMapUiEntity);
		}
		PlayerCid = _buf.ReadInt();
		MainQuestTargetCid = _buf.ReadInt();
		SideQuestTargetCid = _buf.ReadInt();
		QuestAreaCid = _buf.ReadInt();
		SelectionCid = _buf.ReadInt();
		TracerCid = _buf.ReadInt();
		offerQuestCid = _buf.ReadInt();
	}

	public CfgMapUiEntity Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMapUiEntity] config not found,id:" + key);
		return null;
	}

	public CfgMapUiEntity GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMapUiEntity LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMapUiEntity(loadFunc(TableFileName));
	}
}
