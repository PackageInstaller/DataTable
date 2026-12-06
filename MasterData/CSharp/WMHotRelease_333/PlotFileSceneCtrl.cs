using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlotFileSceneCtrl : WMBaseScene
{
	public Text Tittle;

	public GameObject Trunk;

	public Text ChapterName;

	public Text ChapterEnglishName;

	public GameObject Extend;

	public RawImage ExtendImage;

	public RectTransform ExtendImageRect;

	public GameObject Activity;

	public RawImage ActivityImage;

	public Text ChapterCount;

	public GameObject ContentGrid;

	public GameObject ItemHideParent;

	public WMScrollGridGroup ScrollGridGroup;

	public Text AllCount;

	public ToggleGroup ChapterGroup;

	public ToggleGroup StoryLineGroup;

	private Dictionary<string, PlotReviewItemCtrl> _storyItemDic = new Dictionary<string, PlotReviewItemCtrl>();

	private Dictionary<int, Dictionary<int, List<string>>> _allStoryId = new Dictionary<int, Dictionary<int, List<string>>>();

	private Queue<PlotReviewItemCtrl> _itemQueue = new Queue<PlotReviewItemCtrl>();

	private int _selectChapter = -1;

	private int _selectStoryLineId = -1;

	private Dictionary<int, FileButtomItemCtrl> _chapterItem = new Dictionary<int, FileButtomItemCtrl>();

	private Dictionary<int, List<string>> _unLockStoryId = new Dictionary<int, List<string>>();

	private int _type;

	private Dictionary<int, string> _chapterName = new Dictionary<int, string>();

	private Dictionary<int, string> _chapterEnglishName = new Dictionary<int, string>();

	private string cancleId = "10067";

	private UIItemPoolComponent<PlotFileStoryLineItemCtrl> _linePool;

	private List<PlotFileStoryLineItemCtrl> _lineList = new List<PlotFileStoryLineItemCtrl>();

	private Dictionary<int, int> _extraChapter = new Dictionary<int, int>();

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		_type = int.Parse(sceneData.objParam.ToString());
		if (_type == 1)
		{
			Tittle.text = HotBehaviour.LANG("1559");
			Trunk.SetActive(value: true);
			Extend.SetActive(value: false);
			Activity.SetActive(value: false);
		}
		else if (_type == 4)
		{
			Tittle.text = HotBehaviour.LANG("1560");
			Trunk.SetActive(value: false);
			Activity.SetActive(value: false);
			Extend.SetActive(value: true);
			List<IReadOnlyDictionary<string, string>> list = LogicCache.DicExtendChapterConfig.get_Item(_type.ToString());
			_extraChapter.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(i);
				if (readOnlyDictionary.ContainsKey("is_extra_chapter") && readOnlyDictionary.get_Item("is_extra_chapter") == "1")
				{
					_extraChapter.Add(int.Parse(readOnlyDictionary.get_Item("chapterId")), int.Parse(readOnlyDictionary.get_Item("main_chapter")));
				}
			}
		}
		else if (_type == 14)
		{
			Tittle.text = HotBehaviour.LANG("1561");
			Trunk.SetActive(value: false);
			Extend.SetActive(value: false);
			Activity.SetActive(value: true);
			StoryLineGroup.gameObject.SetActive(value: false);
		}
		ChapterStoryLineSceneCtrl._curChapterMusic = "home_bgm_01";
		Init();
	}

	private void Awake()
	{
		_linePool = new UIItemPoolComponent<PlotFileStoryLineItemCtrl>();
		_linePool.Init(CreateStoryLineItem, HideStoryLineItem);
		WMClientLanguage.SetLanguageTexture(ActivityImage, "Textures/Chapter/ui-da-lezh-logo.png");
	}

	private PlotFileStoryLineItemCtrl CreateStoryLineItem()
	{
		return PlotFileStoryLineItemCtrl.GetItem(StoryLineGroup.transform);
	}

	private void HideStoryLineItem(PlotFileStoryLineItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
	}

	private void Init()
	{
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicSynopsisByTypeConfig.get_Item(_type.ToString());
		_allStoryId.Clear();
		_unLockStoryId.Clear();
		int allCount = 0;
		for (int i = 0; i < list.Count; i++)
		{
			string text = list.get_Item(i).get_Item("script_id");
			if (!(cancleId == text))
			{
				int key = int.Parse(list.get_Item(i).get_Item("chapterID"));
				if (_extraChapter.ContainsKey(key))
				{
					key = _extraChapter.get_Item(key);
				}
				if (!_allStoryId.ContainsKey(key))
				{
					_allStoryId.Add(key, new Dictionary<int, List<string>>());
				}
				if (!_unLockStoryId.ContainsKey(key))
				{
					_unLockStoryId.Add(key, new List<string>());
				}
				int key2 = int.Parse(list.get_Item(i).get_Item("story_line_id"));
				if (!_allStoryId.get_Item(key).ContainsKey(key2))
				{
					_allStoryId.get_Item(key).Add(key2, new List<string>());
				}
				if (!_allStoryId.get_Item(key).get_Item(key2).Contains(text))
				{
					_allStoryId.get_Item(key).get_Item(key2).Add(text);
					allCount++;
				}
			}
		}
		foreach (KeyValuePair<int, Dictionary<int, List<string>>> item2 in _allStoryId)
		{
			Dictionary<int, List<string>> value = item2.Value;
			foreach (KeyValuePair<int, List<string>> item3 in value)
			{
				List<string> value2 = item3.Value;
				value2.Sort((string storyId1, string storyId2) => CheckIndex(storyId1, storyId2));
			}
		}
		RpcClient.inst.Rpc("main.logic_chapter.on_getStory", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list2 = dictionary.get_Item("storyArry") as List<object>;
			int num = 0;
			for (int j = 0; j < list2.Count; j++)
			{
				string text2 = list2.get_Item(j).ToString();
				if (!(cancleId == text2) && LogicCache.DicSynopsisConfig.ContainsKey(text2))
				{
					IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSynopsisConfig.get_Item(text2);
					int num2 = int.Parse(readOnlyDictionary.get_Item("type"));
					if (num2 == _type)
					{
						int key3 = int.Parse(readOnlyDictionary.get_Item("chapterID"));
						if (_extraChapter.ContainsKey(key3))
						{
							key3 = _extraChapter.get_Item(key3);
						}
						if (!_unLockStoryId.ContainsKey(key3))
						{
							_unLockStoryId.Add(key3, new List<string>());
						}
						if (!_unLockStoryId.get_Item(key3).Contains(text2))
						{
							_unLockStoryId.get_Item(key3).Add(text2);
							num++;
						}
					}
				}
			}
			_chapterItem.Clear();
			List<IReadOnlyDictionary<string, string>> list3 = new List<IReadOnlyDictionary<string, string>>();
			if (_type == 1)
			{
				list3 = LogicCache.DicChapterConfig.get_Item(_type.ToString());
			}
			else if (_type == 4)
			{
				list3 = LogicCache.DicExtendChapterConfig.get_Item(_type.ToString());
				list3.Sort(SortByExtendOrder);
			}
			else if (_type == 14)
			{
				list3 = LogicCache.DicSecretChapterConfigByType.get_Item(_type.ToString());
			}
			int num3 = -1;
			for (int k = 0; k < list3.Count; k++)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary2 = list3.get_Item(k);
				if (!readOnlyDictionary2.ContainsKey("is_extra_chapter") || !(readOnlyDictionary2.get_Item("is_extra_chapter") == "1"))
				{
					int num4 = int.Parse(readOnlyDictionary2.get_Item("chapterId"));
					if (_type == 4)
					{
						int key4 = int.Parse(readOnlyDictionary2.get_Item("activityId"));
						if ((_type == 4 && !LogicCache.DicActivityOpenTimeConfig.ContainsKey(key4)) || !_unLockStoryId.ContainsKey(num4) || _unLockStoryId.get_Item(num4).Count == 0)
						{
							continue;
						}
					}
					FileButtomItemCtrl item = FileButtomItemCtrl.GetItem(ChapterGroup.transform);
					if (_type == 1)
					{
						_chapterName.Add(num4, readOnlyDictionary2.get_Item("chapterName"));
						_chapterEnglishName.Add(num4, readOnlyDictionary2.get_Item("english_name"));
					}
					item.Init(num4, readOnlyDictionary2.get_Item("chapterName"), readOnlyDictionary2.get_Item("english_name"), ChapterGroup, SelectChapter);
					if (!_unLockStoryId.ContainsKey(num4))
					{
						item.LockItem();
					}
					_chapterItem.Add(num4, item);
					num3 = num4;
				}
			}
			if (num3 != -1)
			{
				_chapterItem.get_Item(num3).HideLine();
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(ChapterGroup.GetComponent<RectTransform>());
			AllCount.text = "<color=#ff7000>" + num + "</color>/" + allCount;
			ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
			using Dictionary<int, FileButtomItemCtrl>.Enumerator enumerator3 = _chapterItem.GetEnumerator();
			if (enumerator3.MoveNext())
			{
				enumerator3.Current.Value.ToggleItem.isOn = true;
			}
		}, (string err) =>
		{
			Debug.LogError("MainScene get data error: " + err);
		});
	}

	private PlotReviewItemCtrl GetItem(GameObject parent)
	{
		if (_itemQueue.Count == 0)
		{
			return PlotReviewItemCtrl.GetItem(parent);
		}
		return _itemQueue.Dequeue();
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		string text = _allStoryId.get_Item(_selectChapter).get_Item(_selectStoryLineId).get_Item(index);
		PlotReviewItemCtrl item = GetItem(ContentGrid);
		item.transform.SetParent(ScrollGridGroup.transform);
		item.transform.localPosition = pos;
		item.Show(text, !_unLockStoryId.get_Item(_selectChapter).Contains(text), OnClickCard);
		_storyItemDic.Add(text, item);
	}

	private void HideItem(int index)
	{
		string key = _allStoryId.get_Item(_selectChapter).get_Item(_selectStoryLineId).get_Item(index);
		PlotReviewItemCtrl plotReviewItemCtrl = _storyItemDic.get_Item(key);
		plotReviewItemCtrl.transform.SetParent(ItemHideParent.transform);
		_storyItemDic.Remove(key);
		_itemQueue.Enqueue(plotReviewItemCtrl);
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		string key = _allStoryId.get_Item(_selectChapter).get_Item(_selectStoryLineId).get_Item(index);
		PlotReviewItemCtrl plotReviewItemCtrl = _storyItemDic.get_Item(key);
		string text = _allStoryId.get_Item(_selectChapter).get_Item(_selectStoryLineId).get_Item(index);
		plotReviewItemCtrl.transform.localPosition = pos;
		plotReviewItemCtrl.Show(text, !_unLockStoryId.get_Item(_selectChapter).Contains(text), OnClickCard);
		_storyItemDic.Remove(key);
		_storyItemDic.Add(text, plotReviewItemCtrl);
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		string key = _allStoryId.get_Item(_selectChapter).get_Item(_selectStoryLineId).get_Item(index);
		PlotReviewItemCtrl plotReviewItemCtrl = _storyItemDic.get_Item(key);
		plotReviewItemCtrl.transform.localPosition = pos;
	}

	private void OnClickCard(string storyId)
	{
	}

	private void SelectChapter(int defenceId)
	{
		if (defenceId == _selectChapter)
		{
			return;
		}
		_selectChapter = defenceId;
		int num = 0;
		foreach (KeyValuePair<int, List<string>> item in _allStoryId.get_Item(_selectChapter))
		{
			num += item.Value.Count;
		}
		ChapterCount.text = "<color=#E8E5D2>" + _unLockStoryId.get_Item(_selectChapter).Count + "</color>/" + num;
		string[] array = Array.Empty<string>();
		if (_type == 1)
		{
			ChapterName.text = _chapterName.get_Item(defenceId);
			ChapterEnglishName.text = _chapterEnglishName.get_Item(defenceId);
			array = LogicCache.DicChapterConfigByTypeChapter.get_Item(_type + "_" + _selectChapter).get_Item("storyLineId").Split(';');
		}
		else if (_type == 4)
		{
			array = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(_type + "_" + _selectChapter).get_Item("storyLineId").Split(';');
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + _selectChapter);
			WMClientLanguage.SetLanguageTexture(ExtendImage, string.Format("Textures/FileScene/{0}.png", readOnlyDictionary.get_Item("file_plot_logo")));
		}
		else if (_type == 14)
		{
			array = LogicCache.DicSecretChapterConfigByTypeChapter.get_Item(_type + "_" + _selectChapter).get_Item("storyLineId").Split(';');
		}
		for (int i = 0; i < _lineList.Count; i++)
		{
			_linePool.HideObject(_lineList.get_Item(i));
		}
		_lineList.Clear();
		for (int j = 0; j < array.Length; j++)
		{
			int num2 = int.Parse(array[j]);
			if (_allStoryId.get_Item(_selectChapter).ContainsKey(num2))
			{
				PlotFileStoryLineItemCtrl plotFileStoryLineItemCtrl = _linePool.GetObject();
				plotFileStoryLineItemCtrl.Show(num2, _type, _selectChapter, isLock: false, StoryLineGroup, (int id) =>
				{
					_selectStoryLineId = id;
					ShowCards();
				});
				plotFileStoryLineItemCtrl.transform.SetAsLastSibling();
				_lineList.Add(plotFileStoryLineItemCtrl);
			}
		}
		if (_type == 4 && LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(_type + "_" + _selectChapter).ContainsKey("extra_chapter"))
		{
			string text = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(_type + "_" + _selectChapter).get_Item("extra_chapter");
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text.Split(';')[0];
				IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(_type + "_" + text2);
				string[] array2 = readOnlyDictionary2.get_Item("storyLineId").Split(';');
				for (int num3 = 0; num3 < array2.Length; num3++)
				{
					int num4 = int.Parse(array2[num3]);
					if (_allStoryId.get_Item(_selectChapter).ContainsKey(num4))
					{
						PlotFileStoryLineItemCtrl plotFileStoryLineItemCtrl2 = _linePool.GetObject();
						plotFileStoryLineItemCtrl2.Show(num4, _type, int.Parse(text2), isLock: false, StoryLineGroup, (int id) =>
						{
							_selectStoryLineId = id;
							ShowCards();
						});
						plotFileStoryLineItemCtrl2.ChangeName(readOnlyDictionary2.get_Item("chapterName"));
						plotFileStoryLineItemCtrl2.transform.SetAsLastSibling();
						_lineList.Add(plotFileStoryLineItemCtrl2);
					}
				}
			}
		}
		if (_lineList.Count > 0)
		{
			_lineList.get_Item(0).ToggleItem.isOn = true;
			_selectStoryLineId = _lineList.get_Item(0).GetStoryId();
		}
		if (!_allStoryId.get_Item(_selectChapter).ContainsKey(_selectStoryLineId))
		{
			using Dictionary<int, List<string>>.Enumerator enumerator2 = _allStoryId.get_Item(_selectChapter).GetEnumerator();
			if (enumerator2.MoveNext())
			{
				_selectStoryLineId = enumerator2.Current.Key;
			}
		}
		ShowCards();
	}

	private void ShowCards()
	{
		if (_storyItemDic.Count > 0)
		{
			foreach (KeyValuePair<string, PlotReviewItemCtrl> item in _storyItemDic)
			{
				PlotReviewItemCtrl value = item.Value;
				value.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value);
			}
			_storyItemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(_allStoryId.get_Item(_selectChapter).get_Item(_selectStoryLineId).Count);
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene(sceneData.objParam);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private int CheckIndex(string stroyId1, string stroyId2)
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(stroyId1, LogicCache.DicSynopsisConfig);
		int newCardNum = int.Parse(dicByKey.get_Item("sort_id"));
		IReadOnlyDictionary<string, string> dicByKey2 = LogicCache.GetDicByKey(stroyId2, LogicCache.DicSynopsisConfig);
		int oldCardNum = int.Parse(dicByKey2.get_Item("sort_id"));
		return CheckCardNumParamSmall(newCardNum, oldCardNum);
	}

	protected int CheckCardNumParamSmall(int newCardNum, int oldCardNum)
	{
		if (newCardNum == oldCardNum)
		{
			return 0;
		}
		if (newCardNum < oldCardNum)
		{
			return -1;
		}
		return 1;
	}

	private int SortByExtendOrder(IReadOnlyDictionary<string, string> id1, IReadOnlyDictionary<string, string> id2)
	{
		int num = int.Parse(id1.get_Item("order"));
		int num2 = int.Parse(id2.get_Item("order"));
		if (num >= num2)
		{
			return 1;
		}
		return -1;
	}
}
