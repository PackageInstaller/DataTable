using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ShopMainSceneCtrl : WMBaseScene
{
	public ToggleGroup TabsGroup;

	public Transform ShopsAnchor;

	public Text GlbCountTxt;

	public Text XydCountTxt;

	public Text FwzCountTxt;

	public GameObject TabsMask;

	public RawImage Tips1BtnImg;

	public Text Tips1Text;

	public Text JpTips2Text;

	private ShopType _curType;

	private int _curSecondTabId;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _dicShops;

	public Dictionary<ShopType, ShopTabCtrl> _itemDic = new Dictionary<ShopType, ShopTabCtrl>();

	private Dictionary<ShopType, BaseTabsCtrl> _shopsDic = new Dictionary<ShopType, BaseTabsCtrl>();

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged += ChangeRes;
		}
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnFWZNumGhanged += OnFWZNumGhanged;
		}
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnFWZNumGhanged -= OnFWZNumGhanged;
		}
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (resModel.r_id == 4001)
		{
			GlbCountTxt.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
		else if (resModel.r_id == 4002)
		{
			XydCountTxt.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
	}

	private void OnFWZNumGhanged()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4003);
		FwzCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
	}

	public override void OnSceneForwarded()
	{
		CheckShopGuide();
		base.OnSceneForwarded();
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			try
			{
				_curType = (ShopType)int.Parse(array[0]);
				if (array.Length > 1)
				{
					_curSecondTabId = int.Parse(array[1]);
				}
			}
			catch
			{
				Debug.LogError("传入路径参数有误，已默认跳转为推荐商品页");
				_curType = ShopType.Recommend;
			}
		}
		DifferentVersionShow();
		InitScene();
	}

	private void CheckShopGuide()
	{
		if (!LocalPlayer.inst.model.guide_shop)
		{
			StoryManager.Inst.ShowStoryDialog("1", "10063", 1, 1, HotBehaviour.LANG("823"), string.Empty, () =>
			{
				RpcClient.inst.RpcWithoutBack("main.logic_guide.on_finish_shop_guide", null);
				LocalPlayer.inst.model.guide_shop = true;
				ChapterStoryLineSceneCtrl._curChapterMusic = "shop_bgm_01";
			});
		}
		else
		{
			GameAudioManger.Inst.PlayBGM("shop_bgm_01");
		}
	}

	private void DifferentVersionShow()
	{
		bool flag = WMClientLanguage.CurrentLanguage == Language.jp;
		Tips1BtnImg.raycastTarget = flag;
		JpTips2Text.gameObject.SetActive(flag);
		Tips1Text.text = ((!flag) ? HotBehaviour.LANG("1830") : LogicCache.DicCommonConfig.get_Item("pay_tips2").get_Item("value"));
		if (flag)
		{
			JpTips2Text.text = LogicCache.DicCommonConfig.get_Item("pay_tips1").get_Item("value");
			JpTips2Text.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, JpTips2Text.preferredWidth);
		}
	}

	private void InitScene()
	{
		RefreshCoins();
		RefreshTabs();
	}

	public void RefreshCoins()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4001);
		ResourceModel resById2 = resourceContainer.GetResById(4002);
		ResourceModel resById3 = resourceContainer.GetResById(4003);
		GlbCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
		XydCountTxt.text = LogicUtils.ConvertResNumToString(resById2.r_num);
		FwzCountTxt.text = LogicUtils.ConvertResNumToString(resById3.r_num);
	}

	private void RefreshTabs()
	{
		Common.ClearChilds(TabsGroup.transform);
		_itemDic.Clear();
		_dicShops = LogicCache.DicShopsConfig;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> dicShop in _dicShops)
		{
			list.Add(dicShop.Key);
		}
		list.Sort(SortByShopOrder);
		foreach (int item in list)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = _dicShops.get_Item(item);
			if (!readOnlyDictionary.ContainsKey("isHide") || !(readOnlyDictionary.get_Item("isHide") == "1"))
			{
				ShopTabCtrl value = ShopTabCtrl.Show(TabsGroup.transform, readOnlyDictionary, (object typeObj) =>
				{
					_curType = (ShopType)typeObj;
					NeteaseLogSendPlayerActionLog(_curType);
					JumpToShopType();
				}, TabsGroup);
				_itemDic.Add((ShopType)item, value);
			}
		}
		if (_itemDic.ContainsKey(_curType))
		{
			_itemDic.get_Item(_curType).GetComponent<Toggle>().isOn = true;
		}
		else if (_itemDic.Count > 0)
		{
			_itemDic.First().Value.GetComponent<Toggle>().isOn = true;
		}
		else
		{
			Debug.LogError("当前没有任何商店页开放！！！");
		}
	}

	private int SortByShopOrder(int id1, int id2)
	{
		int num = int.Parse(_dicShops.get_Item(id1).get_Item("order"));
		int num2 = int.Parse(_dicShops.get_Item(id2).get_Item("order"));
		if (num > num2)
		{
			return 1;
		}
		return -1;
	}

	private void NeteaseLogSendPlayerActionLog(ShopType shopType)
	{
		LogPlayerActionType type = LogPlayerActionType.None;
		switch (shopType)
		{
		case ShopType.AntimatterExchange:
			type = LogPlayerActionType.click_anti;
			break;
		case ShopType.GiftBag:
			type = LogPlayerActionType.click_pkg;
			break;
		case ShopType.FashionStore:
			type = LogPlayerActionType.click_fashion;
			break;
		case ShopType.BadgeExchange:
			type = LogPlayerActionType.click_badge;
			break;
		}
		NeteaseLog.SendPlayerActionLog(type);
	}

	private void JumpToShopType()
	{
		HideOtherShops();
		if (_shopsDic.ContainsKey(_curType))
		{
			_shopsDic.get_Item(_curType).gameObject.SetActive(value: true);
		}
		else
		{
			if (string.IsNullOrEmpty(_dicShops.get_Item((int)_curType).get_Item("prefab_path")))
			{
				Debug.LogError("还没有在t_shops表配置id为" + (int)_curType + "的商店预制体路径!");
				return;
			}
			BaseTabsCtrl hotComponent = LogicUtils.AddGameObjectChild(ShopsAnchor, _dicShops.get_Item((int)_curType).get_Item("prefab_path"), -1, string.Empty).GetHotComponent<BaseTabsCtrl>();
			hotComponent.InitShow(_curSecondTabId);
			_curSecondTabId = 0;
			_shopsDic.Add(_curType, hotComponent);
		}
		JpTips2Text.gameObject.SetActive(WMClientLanguage.CurrentLanguage == Language.jp && _curType == ShopType.Recommend);
	}

	private void HideOtherShops()
	{
		foreach (KeyValuePair<ShopType, BaseTabsCtrl> kv in _shopsDic)
		{
			if (kv.Key != _curType && kv.Value.gameObject.activeSelf)
			{
				TabsMask.SetActive(value: true);
				WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(kv.Value.gameObject, () =>
				{
					TabsMask.SetActive(value: false);
					kv.Value.gameObject.SetActive(value: false);
				});
				break;
			}
		}
	}

	public void OnClickAWZ()
	{
		_curType = ShopType.AntimatterExchange;
		_itemDic.get_Item(_curType).GetComponent<Toggle>().isOn = true;
	}

	public void OnClickLMB()
	{
		_curType = ShopType.BadgeExchange;
		_itemDic.get_Item(_curType).GetComponent<Toggle>().isOn = true;
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickHome()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void OnClickFWZFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4003, FwzCountTxt.transform.parent.position);
	}

	public void OnClickGLBFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4001, GlbCountTxt.transform.parent.position);
	}

	public void OnClickXYDFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4002, XydCountTxt.transform.parent.position);
	}

	public void ShowCommercialLawPannel()
	{
		CommercialLawPannelCtrl dialog = CommercialLawPannelCtrl.GetDialog();
		dialog.Show();
	}

	public void ShowCommercialLawPannel2()
	{
		CommercialLawPannelCtrl dialog = CommercialLawPannelCtrl.GetDialog();
		dialog.Show(1);
	}

	public static string CheckNeedTokenImagePath(string tokenStr)
	{
		if (tokenStr == "4003")
		{
			return "ui-cg-sz-fwztb";
		}
		if (tokenStr == "4002")
		{
			return "ui-cg-sz-xyd";
		}
		return null;
	}
}
