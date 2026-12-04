using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPuzzleAdvRoom
{
	private readonly Dictionary<int, CfgPuzzleAdvRoom> _dataMap;

	private readonly List<CfgPuzzleAdvRoom> _dataList;

	public IReadOnlyDictionary<int, CfgPuzzleAdvRoom> DataMap => _dataMap;

	public IReadOnlyList<CfgPuzzleAdvRoom> DataList => _dataList;

	public static string TableFileName { get; } = "puzzleadvroom";

	public TbCfgPuzzleAdvRoom(ByteBuf _buf)
	{
		_TbCommonPuzzleAdvRoom commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPuzzleAdvRoom(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPuzzleAdvRoom>(num * 3 / 2);
		_dataList = new List<CfgPuzzleAdvRoom>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPuzzleAdvRoom cfgPuzzleAdvRoom = CfgPuzzleAdvRoom.DeserializeCfgPuzzleAdvRoom(_buf, commonData);
			_dataList.Add(cfgPuzzleAdvRoom);
			_dataMap.Add(cfgPuzzleAdvRoom.Id, cfgPuzzleAdvRoom);
		}
	}

	public CfgPuzzleAdvRoom Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPuzzleAdvRoom] config not found,id:" + key);
		return null;
	}

	public CfgPuzzleAdvRoom GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPuzzleAdvRoom LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPuzzleAdvRoom(loadFunc(TableFileName));
	}
}
