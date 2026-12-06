using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetDrawCardRecordCtrl : WMBaseDialog
{
	public ToggleGroup TabsGroup;

	public GameObject Record;

	public Text PageNumber;

	public GameObject Title;

	public GameObject NoRecordText;

	private List<Dictionary<string, string>> _drawCardRecord = new List<Dictionary<string, string>>();

	private int _pageCount;

	private int _totalPage;

	private int _total;

	private int _nowPage;

	private int[] _poolId;

	private List<GetDrawCardPoolTabCtrl> _getDrawCardPoolTab = new List<GetDrawCardPoolTabCtrl>();

	private Dictionary<CardPool, GetDrawCardPoolTabCtrl> _getDrawCardPoolTabDic = new Dictionary<CardPool, GetDrawCardPoolTabCtrl>();

	private Dictionary<CardPool, string> _nameDic = new Dictionary<CardPool, string>
	{
		{
			CardPool.SpecialJurisdiction,
			"980"
		},
		{
			CardPool.RegularShift,
			"1857"
		},
		{
			CardPool.Convention,
			"1856"
		},
		{
			CardPool.Dingxiang,
			"2193"
		},
		{
			CardPool.Urgent,
			"2220"
		}
	};

	private UIItemPoolComponent<GetDrawCardMessageCtrl> _GetDrawCardMessageCtrl;

	private List<GetDrawCardMessageCtrl> _itemList = new List<GetDrawCardMessageCtrl>();

	private IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> _dicCardElite = LogicCache.DicCardEliteConfig;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _dicCardPool = LogicCache.DicCardPoolConfig;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _dicCardConfig = LogicCache.DicCardConfig;

	private new void Awake()
	{
		base.Awake();
		_GetDrawCardMessageCtrl = new UIItemPoolComponent<GetDrawCardMessageCtrl>();
		_GetDrawCardMessageCtrl.Init(CreateGetDrawCardMessageCtrl, HideGetDrawCardMessageCtrl);
	}

	private GetDrawCardMessageCtrl CreateGetDrawCardMessageCtrl()
	{
		return GetDrawCardMessageCtrl.Show(Record.transform);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		_GetDrawCardMessageCtrl.Clear();
	}

	private void HideGetDrawCardMessageCtrl(GetDrawCardMessageCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	public static GetDrawCardRecordCtrl GetDialog()
	{
		GetDrawCardRecordCtrl getDrawCardRecordCtrl = LogicUtils.AddChild<GetDrawCardRecordCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/DrawCard/GetDrawCardRecord.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(getDrawCardRecordCtrl.transform);
		return getDrawCardRecordCtrl;
	}

	public void Init(CardPool cardPool = CardPool.AssumePrivilege)
	{
		foreach (KeyValuePair<CardPool, string> item in _nameDic)
		{
			GetDrawCardPoolTabCtrl getDrawCardPoolTabCtrl = GetDrawCardPoolTabCtrl.Show(TabsGroup.transform, HotBehaviour.LANG(item.Value), item.Key, (object CardPool) =>
			{
				List<int> list = new List<int>();
				foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item2 in _dicCardPool)
				{
					if (_dicCardPool.get_Item(item2.Key).get_Item("pool_type") == CardPool.ToString())
					{
						list.Add(item2.Key);
					}
				}
				int num = 0;
				_poolId = new int[list.Count];
				foreach (int item3 in list)
				{
					_poolId[num] = item3;
					num++;
				}
				TogglePoolType();
			}, TabsGroup);
			_getDrawCardPoolTab.Add(getDrawCardPoolTabCtrl);
			_getDrawCardPoolTabDic.Add(item.Key, getDrawCardPoolTabCtrl);
		}
		TabsGroup.GetComponent<RectTransform>().sizeDelta = new Vector2(340f, TabsGroup.GetComponent<VerticalLayoutGroup>().preferredHeight + 1f);
		if (_getDrawCardPoolTabDic.ContainsKey(cardPool))
		{
			_getDrawCardPoolTabDic.get_Item(cardPool).GetComponent<Toggle>().isOn = true;
		}
	}

	private void TogglePoolType()
	{
		_nowPage = 1;
		ShowPageRecord(_nowPage);
	}

	private void ShowPageRecord(int page)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			_GetDrawCardMessageCtrl.HideObject(_itemList.get_Item(i));
		}
		_itemList.Clear();
		if (page < 10)
		{
			string text = "0" + page;
			PageNumber.text = text;
		}
		else
		{
			PageNumber.text = page.ToString();
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("pooId", (object)_poolId);
		dictionary.set_Item("pageCount", (object)10);
		dictionary.set_Item("page", (object)(page - 1));
		RpcClient.inst.RpcWait("main.logic_draw_card.get_draw_card_record", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("result") as List<object>;
			_pageCount = int.Parse(dictionary2.get_Item("pageCount").ToString());
			_totalPage = int.Parse(dictionary2.get_Item("totalPage").ToString());
			_total = int.Parse(dictionary2.get_Item("total").ToString());
			if (list.Count == 0)
			{
				Title.SetActive(value: false);
				NoRecordText.SetActive(value: true);
			}
			else
			{
				Title.SetActive(value: true);
				NoRecordText.SetActive(value: false);
				for (int j = 0; j < list.Count; j++)
				{
					Dictionary<string, object> dictionary3 = list.get_Item(j) as Dictionary<string, object>;
					Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
					foreach (KeyValuePair<string, object> item in dictionary3)
					{
						dictionary4.Add(item.Key, item.Value.ToString());
					}
					string id = _dicCardElite.get_Item(int.Parse(dictionary4.get_Item("resId"))).get_Item(0).get_Item("number_basic");
					string source = _dicCardPool.get_Item(int.Parse(dictionary4.get_Item("poolId"))).get_Item("pool_name");
					string time = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds(double.Parse(dictionary4.get_Item("timeInt"))).ToString("yyyy-MM-dd HH:mm:ss");
					int stars = int.Parse(_dicCardConfig.get_Item(int.Parse(dictionary4.get_Item("resId"))).get_Item("stars"));
					string color = ((j % 2 != 0) ? "black" : "white");
					GetDrawCardMessageCtrl getDrawCardMessageCtrl = _GetDrawCardMessageCtrl.GetObject();
					getDrawCardMessageCtrl.Init(id, source, time, color, stars);
					getDrawCardMessageCtrl.gameObject.SetActive(value: true);
					getDrawCardMessageCtrl.transform.SetAsLastSibling();
					_itemList.Add(getDrawCardMessageCtrl);
				}
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void NextPage()
	{
		if (_nowPage < _totalPage)
		{
			_nowPage++;
			ShowPageRecord(_nowPage);
		}
	}

	public void LastPage()
	{
		if (_nowPage != 1)
		{
			_nowPage--;
			ShowPageRecord(_nowPage);
		}
	}

	public void FirstPage()
	{
		if (_nowPage != 1)
		{
			_nowPage = 1;
			ShowPageRecord(1);
		}
	}

	public void FinallyPage()
	{
		if (_nowPage < _totalPage)
		{
			_nowPage = _totalPage;
			ShowPageRecord(_totalPage);
		}
	}

	public void OnClose()
	{
		HideDialog();
	}
}
