using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgStory;

public class TbCfgStoryShow
{
	private readonly Dictionary<int, CfgStoryShow> _dataMap;

	private readonly List<CfgStoryShow> _dataList;

	public IReadOnlyDictionary<int, int> Id2IndexMapping { get; private set; }

	public string StoryName { get; private set; }

	public IReadOnlyDictionary<int, CfgStoryShow> DataMap => _dataMap;

	public IReadOnlyList<CfgStoryShow> DataList => _dataList;

	public static string TableFileName { get; } = "storyshow";

	public TbCfgStoryShow(ByteBuf _buf)
	{
		_TbCommonStoryShow commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonStoryShow(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgStoryShow>(num * 3 / 2);
		_dataList = new List<CfgStoryShow>(num);
		for (int i = 0; i < num; i++)
		{
			CfgStoryShow cfgStoryShow = CfgStoryShow.DeserializeCfgStoryShow(_buf, commonData);
			_dataList.Add(cfgStoryShow);
			_dataMap.Add(cfgStoryShow.Id, cfgStoryShow);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, int> dictionary = (Dictionary<int, int>)(Id2IndexMapping = new Dictionary<int, int>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
		StoryName = _buf.ReadString();
	}

	public CfgStoryShow Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgStoryShow] config not found,id:" + key);
		return null;
	}

	public CfgStoryShow GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgStoryShow LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgStoryShow(loadFunc(TableFileName));
	}
}
