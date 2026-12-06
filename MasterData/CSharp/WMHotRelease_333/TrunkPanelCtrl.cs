using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TrunkPanelCtrl : HotBehaviour
{
	public GameObject TrunkChapterPanel;

	public GameObject TrunkTipGroup;

	public Text CompleteStarts;

	public Text MaxStars;

	public GameObject StarsRed;

	public GameObject LeftBtn;

	public GameObject RightBtn;

	private int _typeId = 1;

	private Dictionary<int, Dictionary<int, Dictionary<string, MapRecord>>> _storyMapsCount = new Dictionary<int, Dictionary<int, Dictionary<string, MapRecord>>>();

	private Dictionary<int, int> _finishStarsCount = new Dictionary<int, int>();

	private Dictionary<int, int> _maxStarsCount = new Dictionary<int, int>();

	private int _chapterId = -1;

	private Dictionary<int, TrunkChapterItem> _chapterItemDic = new Dictionary<int, TrunkChapterItem>();

	private Dictionary<int, Image> _tipDic = new Dictionary<int, Image>();

	private string[] _reMoveMapIdArr = new string[2] { "10006", "10007" };

	private CallBackInt _callback;

	private ChapterStarsAwardPanelCtrl _startPanel;

	private float _startX;

	private bool _inChange;

	public static TrunkPanelCtrl GetPanel(GameObject parent)
	{
		TrunkPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/TrunkPanel", -1, string.Empty).GetHotComponent<TrunkPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(CallBackInt callback, int jumpChapter = -1)
	{
		_callback = callback;
		RedPoint.Show(StarsRed.transform);
		StarsRed.SetActive(value: false);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_typeId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getChaptersByType", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("chapterInfo") as Dictionary<string, object>;
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
			if (dictionary2.ContainsKey("eliteInfo"))
			{
				dictionary4 = dictionary2.get_Item("eliteInfo") as Dictionary<string, object>;
			}
			_storyMapsCount.Clear();
			_tipDic.Clear();
			_chapterItemDic.Clear();
			int num = 1;
			foreach (KeyValuePair<string, object> item in dictionary3)
			{
				Dictionary<string, object> dictionary5 = item.Value as Dictionary<string, object>;
				Dictionary<string, object> dictionary6 = dictionary5.get_Item("mapsInfo") as Dictionary<string, object>;
				if (dictionary4.ContainsKey(item.Key))
				{
					Dictionary<string, object> dictionary7 = dictionary4.get_Item(item.Key) as Dictionary<string, object>;
					Dictionary<string, object> dictionary8 = dictionary7.get_Item("mapsInfo") as Dictionary<string, object>;
					foreach (KeyValuePair<string, object> item2 in dictionary8)
					{
						if (!dictionary6.ContainsKey(item2.Key))
						{
							dictionary6.Add(item2.Key, item2.Value);
						}
					}
				}
				foreach (KeyValuePair<string, object> item3 in dictionary6)
				{
					Dictionary<string, object> dataDic = item3.Value as Dictionary<string, object>;
					string key = item3.Key;
					IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(key);
					if (mapsDicByKey.Count != 0)
					{
						int num2 = int.Parse(mapsDicByKey.get_Item("chapterId"));
						int key2 = int.Parse(mapsDicByKey.get_Item("storyLineID"));
						MapRecord mapRecord = new MapRecord(key, dataDic);
						if (Array.IndexOf(_reMoveMapIdArr, mapRecord.MapId) == -1)
						{
							if (!_storyMapsCount.ContainsKey(num2))
							{
								_storyMapsCount.Add(num2, new Dictionary<int, Dictionary<string, MapRecord>>());
								GameObject gameObject = LogicUtils.AddGameObjectChild(TrunkTipGroup.transform, "ScenePrefabs/ChapterScene/TrunkTipItem.prefab", -1, string.Empty);
								Image component = gameObject.GetComponent<Image>();
								_tipDic.Add(num2, component);
							}
							if (!_storyMapsCount.get_Item(num2).ContainsKey(key2))
							{
								Dictionary<string, MapRecord> value = new Dictionary<string, MapRecord>();
								_storyMapsCount.get_Item(num2).Add(key2, value);
							}
							_storyMapsCount.get_Item(num2).get_Item(key2).Add(key, mapRecord);
							if (!_finishStarsCount.ContainsKey(num2))
							{
								_finishStarsCount.Add(num2, 0);
							}
							if (!_maxStarsCount.ContainsKey(num2))
							{
								IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicChapterConfigByTypeChapter.get_Item(1 + "_" + num2);
								int value2 = ((!readOnlyDictionary.ContainsKey("map_all_stars")) ? (int.Parse(readOnlyDictionary.get_Item("maps_count")) * 3) : int.Parse(readOnlyDictionary.get_Item("map_all_stars")));
								_maxStarsCount.Add(num2, value2);
							}
							if (int.Parse(mapsDicByKey.get_Item("mode")) != 9999)
							{
								_finishStarsCount.get_Item(num2) += mapRecord.Stars;
							}
							num = ((num2 <= num) ? num : num2);
						}
					}
				}
			}
			if (jumpChapter != -1)
			{
				num = jumpChapter;
			}
			ShowChapter(num);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void ShowChapter(int chapterId)
	{
		if (_chapterId != chapterId)
		{
			LeftBtn.SetActive(chapterId > 1);
			RightBtn.SetActive(chapterId < _storyMapsCount.Count);
			if (!_chapterItemDic.ContainsKey(chapterId))
			{
				InitChapter(chapterId);
			}
			if (_chapterItemDic.ContainsKey(_chapterId))
			{
				_chapterItemDic.get_Item(_chapterId).gameObject.SetActive(value: false);
			}
			if (_tipDic.ContainsKey(_chapterId))
			{
				_tipDic.get_Item(_chapterId).color = new Color(1f, 1f, 1f, 0.3f);
			}
			_tipDic.get_Item(chapterId).color = Color.white;
			_chapterId = chapterId;
			_chapterItemDic.get_Item(chapterId).gameObject.SetActive(value: true);
			_chapterItemDic.get_Item(chapterId).transform.SetAsLastSibling();
			ChangeStarAwardsInfo();
		}
	}

	private void ChangeStarAwardsInfo()
	{
		CompleteStarts.text = _finishStarsCount.get_Item(_chapterId).ToString();
		RectTransform component = CompleteStarts.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, CompleteStarts.preferredWidth);
		MaxStars.text = "/" + _maxStarsCount.get_Item(_chapterId);
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicStarAwardsConfig.get_Item(_typeId + "_" + _chapterId);
		List<int> get_star_awards = LocalPlayer.inst.model.get_star_awards;
		StarsRed.SetActive(value: false);
		for (int i = 0; i < list.Count; i++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(i);
			int item = int.Parse(readOnlyDictionary.get_Item("id"));
			if (!get_star_awards.Contains(item))
			{
				int num = int.Parse(readOnlyDictionary.get_Item("star_count"));
				if (_finishStarsCount.get_Item(_chapterId) >= num)
				{
					StarsRed.SetActive(value: true);
					break;
				}
			}
		}
	}

	private void InitChapter(int chapterId)
	{
		TrunkChapterItem item = TrunkChapterItem.GetItem(TrunkChapterPanel, "TrunkChapter" + chapterId);
		item.Init(chapterId, _storyMapsCount.get_Item(chapterId), _callback);
		_chapterItemDic.Add(chapterId, item);
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
		_startX = eventData.position.x;
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y))
		{
			if (eventData.position.x > _startX)
			{
				ClickToLeft();
			}
			else
			{
				ClickToRight();
			}
		}
	}

	public void ClickToLeft()
	{
		if (!_inChange && _chapterId > 1)
		{
			int chapterId = _chapterId;
			int chapterId2 = _chapterId - 1;
			ShowChapter(chapterId2);
		}
	}

	public void ClickToRight()
	{
		if (!_inChange && _chapterId < _storyMapsCount.Count)
		{
			int chapterId = _chapterId;
			int chapterId2 = _chapterId + 1;
			ShowChapter(chapterId2);
		}
	}

	public void OnClickStartAward()
	{
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_main_progress_award);
		if (_startPanel == null)
		{
			_startPanel = ChapterStarsAwardPanelCtrl.Show(1, _chapterId, _finishStarsCount.get_Item(_chapterId), ChangeStarAwardsInfo);
		}
		else
		{
			_startPanel.Init(1, _chapterId, _finishStarsCount.get_Item(_chapterId), ChangeStarAwardsInfo);
		}
	}

	public static bool CheakLock(int typeId, int chapterId, int storyId)
	{
		if (typeId != 1)
		{
			return false;
		}
		if (chapterId == 2 && storyId == 2)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.MainChapterNormal);
		}
		if (chapterId == 2 && storyId == 3)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.AirForceLine);
		}
		if (chapterId == 2 && storyId == 4)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.UnionLine);
		}
		if (chapterId == 3 && storyId == 6)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.ChapterTwo);
		}
		if (chapterId == 3 && storyId == 7)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.ChapterTwoSecond);
		}
		return false;
	}

	public static bool CheckStoryLineNoConfig(int typeId, int chapterId, int storyId)
	{
		if (typeId != 1)
		{
			return false;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicChapterConfigByTypeChapter.get_Item(typeId + "_" + chapterId);
		string[] array = readOnlyDictionary.get_Item("storyLineId").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (storyId == int.Parse(array[i]))
			{
				return false;
			}
		}
		return true;
	}
}
