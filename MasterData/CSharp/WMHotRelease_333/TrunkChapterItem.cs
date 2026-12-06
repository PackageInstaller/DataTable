using System;
using System.Collections.Generic;
using UnityEngine;

public class TrunkChapterItem : HotBehaviour
{
	public TrunkStoryLineItem[] StoryLineItems;

	private int _chapterId;

	private Dictionary<int, Dictionary<string, MapRecord>> _stroyMapDic;

	private Dictionary<int, int> _normalComplete = new Dictionary<int, int>();

	private Dictionary<int, int> _eliteComplete = new Dictionary<int, int>();

	private string[] _reMoveMapIdArr = new string[2] { "10006", "10007" };

	private CallBackInt _callback;

	public static TrunkChapterItem GetItem(GameObject parent, string name)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/" + name, -1, string.Empty).GetHotComponent<TrunkChapterItem>();
	}

	public void Init(int chapterId, Dictionary<int, Dictionary<string, MapRecord>> stroyMapDic, CallBackInt callback)
	{
		_chapterId = chapterId;
		_stroyMapDic = stroyMapDic;
		_callback = callback;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicChapterConfigByTypeChapter.get_Item(1 + "_" + _chapterId);
		string[] array = readOnlyDictionary.get_Item("storyLineId").Split(';');
		_normalComplete.Clear();
		_eliteComplete.Clear();
		foreach (KeyValuePair<int, Dictionary<string, MapRecord>> item in stroyMapDic)
		{
			int key = item.Key;
			if (!_normalComplete.ContainsKey(key))
			{
				_normalComplete.set_Item(key, 0);
			}
			if (!_eliteComplete.ContainsKey(key))
			{
				_eliteComplete.set_Item(key, 0);
			}
			foreach (KeyValuePair<string, MapRecord> item2 in item.Value)
			{
				MapRecord value = item2.Value;
				if (Array.IndexOf(_reMoveMapIdArr, value.MapId) == -1 && (value.Stars > 0 || value.HaveWin))
				{
					if (!value.IsElite)
					{
						_normalComplete.get_Item(key)++;
					}
					else
					{
						_eliteComplete.get_Item(key)++;
					}
				}
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			int normalCount = (_normalComplete.ContainsKey(num) ? _normalComplete.get_Item(num) : 0);
			int eliteCount = (_eliteComplete.ContainsKey(num) ? _eliteComplete.get_Item(num) : 0);
			StoryLineItems[i].Init(_chapterId, num, readOnlyDictionary.get_Item("chapterName"), normalCount, eliteCount, !stroyMapDic.ContainsKey(num) || TrunkPanelCtrl.CheakLock(1, _chapterId, num), EnterChapterSelect);
		}
		if (StoryLineItems.Length > array.Length)
		{
			for (int j = array.Length; j < StoryLineItems.Length; j++)
			{
				StoryLineItems[j].Init(_chapterId, int.Parse(array[array.Length - 1]) + 1, readOnlyDictionary.get_Item("chapterName"), 0, 0, isLock: true, EnterChapterSelect);
			}
		}
	}

	private void EnterChapterSelect(int storyId)
	{
		if (_callback != null)
		{
			_callback(_chapterId);
		}
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 1 + "_" + _chapterId + "_" + storyId);
	}
}
