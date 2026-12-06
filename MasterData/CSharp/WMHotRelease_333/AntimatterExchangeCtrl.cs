using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AntimatterExchangeCtrl : BaseTabsCtrl
{
	public ToggleGroup TabsGroup;

	public Transform ItemAnchor;

	private int _curId;

	private List<AntimatterExchangeItemCtrl> _itemList = new List<AntimatterExchangeItemCtrl>();

	private Dictionary<string, ShopSecondaryTabCtrl> _tabsDic = new Dictionary<string, ShopSecondaryTabCtrl>();

	private IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _goodsConfig;

	private UIItemPoolComponent<AntimatterExchangeItemCtrl> _AntimatterExchangePool;

	private bool _refreshLock = true;

	public override void InitShow(int firstJumpTabId = 0)
	{
		base.InitShow(firstJumpTabId);
		StartShow();
	}

	private new void Awake()
	{
		base.Awake();
		_AntimatterExchangePool = new UIItemPoolComponent<AntimatterExchangeItemCtrl>();
		_AntimatterExchangePool.Init(CreateAntimatterExchange, HideAntimatterExchange);
	}

	private new void OnDestroy()
	{
		base.Awake();
		_AntimatterExchangePool.Clear();
	}

	private AntimatterExchangeItemCtrl CreateAntimatterExchange()
	{
		return AntimatterExchangeItemCtrl.Show(ItemAnchor);
	}

	private void HideAntimatterExchange(AntimatterExchangeItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		if (!_refreshLock)
		{
			RefreshUI(LocalPlayer.inst.model.fwz_has_recharge_list);
		}
		ClientCache.GetPlayerDataContainer().OnFWZRechargeStateChanged += RefreshUI;
		_refreshLock = false;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnFWZRechargeStateChanged -= RefreshUI;
	}

	private void StartShow()
	{
		InitStart();
	}

	private void InitStart()
	{
		PlayerModel localPlayer = LocalPlayer.inst.model;
		_goodsConfig = LogicCache.DicGoodsConfig;
		string[] array = LogicCache.DicShopsConfig.get_Item(1).get_Item("tabs").Split(';');
		string[] array2 = array;
		foreach (string key in array2)
		{
			IReadOnlyDictionary<string, string> dic = _shopsTabsConfig.get_Item(key);
			ShopSecondaryTabCtrl value = ShopSecondaryTabCtrl.Show(TabsGroup.transform, dic, (int id) =>
			{
				_curId = id;
				RefreshUI(localPlayer.fwz_has_recharge_list);
			}, TabsGroup);
			_tabsDic.Add(key, value);
		}
		_tabsDic.get_Item(array[0]).GetComponent<Toggle>().isOn = true;
	}

	private void RefreshUI(List<object> hasRechargeIdList)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			_AntimatterExchangePool.HideObject(_itemList.get_Item(i));
		}
		_itemList.Clear();
		string[] array = _shopsTabsConfig.get_Item(_curId.ToString()).get_Item("goods").Split(';');
		foreach (string text in array)
		{
			bool neverBuy = true;
			for (int k = 0; k < hasRechargeIdList.Count; k++)
			{
				string text2 = hasRechargeIdList.get_Item(k).ToString();
				if (text == text2)
				{
					neverBuy = false;
					break;
				}
			}
			AntimatterExchangeItemCtrl antimatterExchangeItemCtrl = _AntimatterExchangePool.GetObject();
			antimatterExchangeItemCtrl.InitAndRefresh(_goodsConfig.get_Item(text), neverBuy);
			antimatterExchangeItemCtrl.gameObject.SetActive(value: true);
			antimatterExchangeItemCtrl.transform.SetAsLastSibling();
			_itemList.Add(antimatterExchangeItemCtrl);
		}
	}
}
