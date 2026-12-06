using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChapterStarsAwardPanelCtrl : WMBaseDialog
{
	public RawImage BG;

	public WMScrollGridGroup ScrollGridGroup;

	public Transform ItemHideParent;

	public GameObject CanGetBtn;

	private Dictionary<int, StarsAwardItemCtrl> _itemDic = new Dictionary<int, StarsAwardItemCtrl>();

	private Queue<StarsAwardItemCtrl> _itemQueue = new Queue<StarsAwardItemCtrl>();

	private CallbackVoid _callback;

	private List<int> _isGetList = new List<int>();

	private List<int> _noGetList = new List<int>();

	private List<int> _canGetList = new List<int>();

	private List<int> _allList = new List<int>();

	private List<int> _getAwardsList = new List<int>();

	private int _starCount;

	private bool _canGet;

	private int _type;

	private int _chapterId;

	private new void Awake()
	{
		base.Awake();
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
	}

	public static ChapterStarsAwardPanelCtrl Show(int type, int chapterId, int starsCount, CallbackVoid callback)
	{
		ChapterStarsAwardPanelCtrl chapterStarsAwardPanelCtrl = LogicUtils.AddChild<ChapterStarsAwardPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterScene/ChapterStarsAwardPanel", -1, string.Empty);
		chapterStarsAwardPanelCtrl.Init(type, chapterId, starsCount, callback);
		return chapterStarsAwardPanelCtrl;
	}

	public void Init(int type, int chapterId, int starsCount, CallbackVoid callback)
	{
		_type = type;
		_chapterId = chapterId;
		_callback = callback;
		_starCount = starsCount;
		CanGetBtn.SetActive(value: false);
		EffectUtils.ShowBlurEffect(gameObject, BG, () =>
		{
			Refresh();
			ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
			ScrollGridGroup.RefreshShow(_allList.Count);
			gameObject.SetActive(value: true);
		});
	}

	private void Refresh()
	{
		_isGetList.Clear();
		_noGetList.Clear();
		_canGetList.Clear();
		_allList.Clear();
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicStarAwardsConfig.get_Item(_type + "_" + _chapterId);
		_getAwardsList = ((_type != 13) ? LocalPlayer.inst.model.get_star_awards : LocalPlayer.inst.model.get_hard_raid_star_awards);
		for (int i = 0; i < list.Count; i++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(i);
			int item = int.Parse(readOnlyDictionary.get_Item("id"));
			int num = int.Parse(readOnlyDictionary.get_Item("star_count"));
			bool flag = _getAwardsList.Contains(item);
			bool flag2 = !flag && _starCount >= num;
			if (flag)
			{
				_isGetList.Add(item);
			}
			else
			{
				_noGetList.Add(item);
			}
			if (flag2)
			{
				_canGetList.Add(item);
			}
		}
		_canGet = _canGetList.Count > 0;
		CanGetBtn.SetActive(_canGet);
		_allList.AddRange(_noGetList);
		_allList.AddRange(_isGetList);
	}

	private void RefreshSort(int id)
	{
		if (_isGetList.Contains(id))
		{
			return;
		}
		_isGetList.Add(id);
		_isGetList.Sort((int a, int b) => a - b);
		_noGetList.Remove(id);
		if (_canGetList.Contains(id))
		{
			_canGetList.Remove(id);
			_canGet = _canGetList.Count > 0;
			CanGetBtn.SetActive(_canGet);
		}
		_allList.Clear();
		_allList.AddRange(_noGetList);
		_allList.AddRange(_isGetList);
		if (_itemDic.Count > 0)
		{
			foreach (KeyValuePair<int, StarsAwardItemCtrl> item in _itemDic)
			{
				StarsAwardItemCtrl value = item.Value;
				value.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value);
			}
			_itemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(_allList.Count);
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int num = _allList.get_Item(index);
		if (!_itemDic.ContainsKey(num))
		{
			StarsAwardItemCtrl item = GetItem(ScrollGridGroup.gameObject);
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicStarAwardsByIdConfig.get_Item(num);
			int num2 = int.Parse(readOnlyDictionary.get_Item("star_count"));
			bool flag = _isGetList.Contains(num);
			bool canGet = !flag && _starCount >= num2;
			item.transform.SetParent(ScrollGridGroup.transform);
			item.transform.localPosition = pos;
			item.Init(num, readOnlyDictionary, flag, canGet, RefreshSort);
			_itemDic.Add(num, item);
		}
	}

	private void HideItem(int index)
	{
		int key = _allList.get_Item(index);
		if (_itemDic.ContainsKey(key))
		{
			StarsAwardItemCtrl starsAwardItemCtrl = _itemDic.get_Item(key);
			starsAwardItemCtrl.transform.SetParent(ItemHideParent.transform);
			_itemDic.Remove(key);
			_itemQueue.Enqueue(starsAwardItemCtrl);
		}
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		int key = _allList.get_Item(index);
		StarsAwardItemCtrl starsAwardItemCtrl = _itemDic.get_Item(key);
		int num = _allList.get_Item(newIndex);
		starsAwardItemCtrl.transform.localPosition = pos;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicStarAwardsByIdConfig.get_Item(num);
		int num2 = int.Parse(readOnlyDictionary.get_Item("star_count"));
		bool flag = _isGetList.Contains(num);
		bool canGet = !flag && _starCount >= num2;
		starsAwardItemCtrl.Init(num, readOnlyDictionary, flag, canGet, RefreshSort);
		_itemDic.Remove(key);
		_itemDic.Add(num, starsAwardItemCtrl);
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		int key = _allList.get_Item(index);
		StarsAwardItemCtrl starsAwardItemCtrl = _itemDic.get_Item(key);
		starsAwardItemCtrl.transform.localPosition = pos;
	}

	private StarsAwardItemCtrl GetItem(GameObject parent)
	{
		if (_itemQueue.Count == 0)
		{
			return StarsAwardItemCtrl.GetItem(parent);
		}
		return _itemQueue.Dequeue();
	}

	public void OnClickAward()
	{
		if (!_canGet)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("type", (object)_type);
		dictionary.set_Item("chapterId", (object)_chapterId);
		RpcClient.inst.Rpc("main.logic_chapter.on_getAllStarAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("fail"))
			{
				AlertManager.ShowMini(dictionary2.get_Item("fail").ToString());
			}
			else
			{
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, (bool isAward) =>
				{
				}, isDrawCard: false);
				_canGet = false;
				CanGetBtn.SetActive(value: false);
				if (dictionary2.ContainsKey("get_star_awards"))
				{
					List<object> starAwardList = dictionary2.get_Item("get_star_awards") as List<object>;
					LocalPlayer.inst.model.RefreshStarAwardsList(starAwardList);
				}
				else if (dictionary2.ContainsKey("get_hard_raid_star_awards"))
				{
					LocalPlayer.inst.model.RefreshHardRaidInfo(dictionary2);
				}
				Refresh();
				foreach (KeyValuePair<int, StarsAwardItemCtrl> item in _itemDic)
				{
					item.Value.transform.SetParent(ItemHideParent.transform);
					_itemQueue.Enqueue(item.Value);
				}
				_itemDic.Clear();
				ScrollGridGroup.RefreshShow(_allList.Count);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OnClickClose()
	{
		if (_itemDic.Count > 0)
		{
			foreach (KeyValuePair<int, StarsAwardItemCtrl> item in _itemDic)
			{
				StarsAwardItemCtrl value = item.Value;
				value.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value);
			}
			_itemDic.Clear();
		}
		_itemDic.Clear();
		_noGetList.Clear();
		_isGetList.Clear();
		_allList.Clear();
		if (_callback != null)
		{
			_callback();
		}
		gameObject.SetActive(value: false);
	}
}
