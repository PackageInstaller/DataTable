using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AdvMonthCardStageBuyDialogCtrl : WMBaseDialog
{
	public RawImage Bg;

	public RawImage TitleImg;

	public RawImage RoleImg;

	public Text RoleNameText;

	public RawImage SeniorPanelNameImg;

	public Text ActivityOpenTime;

	public WmCommonButton NomalBuyBase;

	public WmCommonButton SeniorBuyBase;

	public Text NomalBuyText;

	public Text SeniorBuyText;

	public Text OriginSeniorBuyText;

	public Image OriginSeniorBuyLine;

	public Text NomalHaveBuyText;

	public Text SeniorHaveBuyText;

	public WMScrollGridGroup NormalAwardGroup;

	public Transform NormalAwardItemHideParent;

	public Transform SeniorAwardsGroup;

	public Text JpTips;

	public List<Text> SeniorPanelTipsDescList;

	public VerticalLayoutGroup SeniorPanelTipsDescLayoutGroup;

	private int _nowStage;

	private string _activityId;

	private List<ResourceModel> _normalAwardsList = new List<ResourceModel>();

	private Dictionary<int, CommonResItemCtrl> _currentShowNormalAwardItemDic = new Dictionary<int, CommonResItemCtrl>();

	private Queue<CommonResItemCtrl> _normalAwardItemQueue = new Queue<CommonResItemCtrl>();

	public static AdvMonthCardStageBuyDialogCtrl GetDialog()
	{
		AdvMonthCardStageBuyDialogCtrl advMonthCardStageBuyDialogCtrl = LogicUtils.AddChild<AdvMonthCardStageBuyDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/AdvMonthCard/AdvMonthCardStageBuyDialog.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(advMonthCardStageBuyDialogCtrl.transform);
		return advMonthCardStageBuyDialogCtrl;
	}

	public void Init(string activityId, int stageId)
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(activityId, LogicCache.DicAdvMonthCardBaseConfig);
		TitleImg.transform.localPosition = LogicUtils.StringToVector2(dicByKey.get_Item("adv_stage_buy_dialog_title_pos"), ",");
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/AdvMonthCard/" + dicByKey.get_Item("title_texture"), (Texture tex) =>
		{
			TitleImg.SetNativeSize();
		});
		RoleImg.transform.localPosition = LogicUtils.StringToVector2(dicByKey.get_Item("adv_stage_buy_dialog_painting_pos"), ",");
		WMResourcesHelper.LoadTextureToRawImage(RoleImg, "Textures/AdvMonthCard/" + dicByKey.get_Item("adv_stage_buy_dialog_painting_texture"), (Texture tex) =>
		{
			RoleImg.SetNativeSize();
		});
		RoleNameText.text = dicByKey.get_Item("role_name");
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/AdvMonthCard/" + dicByKey.get_Item("adv_stage_buy_dialog_bg_texture"));
		WMClientLanguage.SetLanguageTexture(SeniorPanelNameImg, "Textures/AdvMonthCard/ui-sdhz-yz.png");
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(int.Parse(activityId));
		string[] array = readOnlyDictionary.get_Item("only_show_open_time").Split('-', ' ', ':');
		string[] array2 = readOnlyDictionary.get_Item("only_show_close_time").Split('-', ' ', ':');
		ActivityOpenTime.text = string.Format(HotBehaviour.LANG("1523"), array[1] + "." + array[2], array2[1] + "." + array2[2]);
		ShowNormalAwards();
		string[] array3 = HotBehaviour.LANG("1520").Split(';');
		for (int num = 0; num < array3.Length; num++)
		{
			SeniorPanelTipsDescList.get_Item(num).text = array3[num];
			SeniorPanelTipsDescList.get_Item(num).rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SeniorPanelTipsDescList.get_Item(num).preferredWidth);
		}
		ShowSeniorAwards();
		NomalHaveBuyText.text = string.Format("- {0} -", HotBehaviour.LANG("505"));
		SeniorHaveBuyText.text = string.Format("- {0} -", HotBehaviour.LANG("505"));
		bool flag = WMClientLanguage.CurrentLanguage == Language.jp;
		JpTips.gameObject.SetActive(flag);
		if (flag)
		{
			JpTips.text = LogicCache.DicCommonConfig.get_Item("pay_tips1").get_Item("value");
			JpTips.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, JpTips.preferredWidth);
		}
		RefreshDialog(stageId);
	}

	private void ShowNormalAwards()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicAdvMonthCardLevelAwardsInfoList.get_Item(_activityId);
		foreach (IReadOnlyDictionary<string, string> item in list)
		{
			string[] array = item.get_Item("advanced_rewards").Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split('-');
				string key = array3[0] + "-" + array3[1];
				int num = int.Parse(array3[2]);
				if (dictionary.ContainsKey(key))
				{
					dictionary.get_Item(key) += num;
				}
				else
				{
					dictionary.Add(key, num);
				}
			}
		}
		foreach (KeyValuePair<string, int> item2 in dictionary)
		{
			string[] array4 = item2.Key.Split('-');
			ResourceModel resourceModel = new ResourceModel();
			resourceModel.r_type = int.Parse(array4[0]);
			resourceModel.r_id = int.Parse(array4[1]);
			_normalAwardsList.Add(resourceModel);
		}
		_normalAwardsList.Sort(CheckRarity);
		NormalAwardGroup.Init(ShowNormalAwardItem, HideNormalAwardItem, RefreshNormalAwardItemIndex, RefreshNormalAwardItemPos);
		NormalAwardGroup.RefreshShow(_normalAwardsList.Count);
	}

	private int CheckRarity(ResourceModel a, ResourceModel b)
	{
		int num = int.Parse(LogicCache.DicResInfo.get_Item(a.r_id).get_Item("rarity"));
		int num2 = int.Parse(LogicCache.DicResInfo.get_Item(b.r_id).get_Item("rarity"));
		num = ((num != 0) ? num : 5);
		num2 = ((num2 != 0) ? num2 : 5);
		if (num > num2)
		{
			return 1;
		}
		if (num == num2)
		{
			return CheckResIdAscending(a, b);
		}
		return -1;
	}

	private int CheckResIdAscending(ResourceModel a, ResourceModel b)
	{
		if (a.r_id > b.r_id)
		{
			return 1;
		}
		return -1;
	}

	private void ShowNormalAwardItem(int index, Vector2 pos, ScrollRect scroll)
	{
		ResourceModel resourceModel = _normalAwardsList.get_Item(index);
		CommonResItemCtrl commonResItemCtrl = ((_normalAwardItemQueue.Count != 0) ? _normalAwardItemQueue.Dequeue() : CommonResItemCtrl.GetItemParent(NormalAwardGroup.gameObject));
		commonResItemCtrl.ShowResUIWithoutCount(resourceModel.r_id.ToString());
		commonResItemCtrl.ResRarity.DOFade(0.5f, 0f);
		commonResItemCtrl.transform.SetParent(NormalAwardGroup.transform);
		commonResItemCtrl.transform.localPosition = pos;
		_currentShowNormalAwardItemDic.Add(index, commonResItemCtrl);
	}

	private void HideNormalAwardItem(int index)
	{
		CommonResItemCtrl commonResItemCtrl = _currentShowNormalAwardItemDic.get_Item(index);
		commonResItemCtrl.transform.SetParent(NormalAwardItemHideParent);
		_currentShowNormalAwardItemDic.Remove(index);
		_normalAwardItemQueue.Enqueue(commonResItemCtrl);
	}

	private void RefreshNormalAwardItemIndex(int index, int newIndex, Vector2 pos)
	{
		if (_currentShowNormalAwardItemDic.ContainsKey(index))
		{
			ResourceModel resourceModel = _normalAwardsList.get_Item(newIndex);
			CommonResItemCtrl commonResItemCtrl = _currentShowNormalAwardItemDic.get_Item(index);
			commonResItemCtrl.ShowResUIWithoutCount(resourceModel.r_id.ToString());
			commonResItemCtrl.ResRarity.DOFade(0.5f, 0f);
			commonResItemCtrl.transform.localPosition = pos;
			_currentShowNormalAwardItemDic.Remove(index);
			_currentShowNormalAwardItemDic.Add(newIndex, commonResItemCtrl);
		}
	}

	private void RefreshNormalAwardItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		CommonResItemCtrl commonResItemCtrl = _currentShowNormalAwardItemDic.get_Item(index);
		commonResItemCtrl.transform.localPosition = pos;
	}

	private void ShowSeniorAwards()
	{
		string key = LogicCache.DicAdvMonthCardBaseConfig.get_Item(_activityId).get_Item("goods_id_3");
		string[] array = LogicCache.DicGoodsConfig.get_Item(key).get_Item("resInfo").Split(';');
		string[] array2 = array;
		foreach (string resStr in array2)
		{
			AMCStageBuySeniorAwardItemCtrl item = AMCStageBuySeniorAwardItemCtrl.GetItem(SeniorAwardsGroup);
			item.Show(resStr);
		}
	}

	public void RefreshDialog(int stageId)
	{
		_nowStage = stageId;
		NomalBuyBase.onClick.RemoveAllListeners();
		SeniorBuyBase.onClick.RemoveAllListeners();
		if (stageId < 2)
		{
			string text = LogicCache.DicAdvMonthCardBaseConfig.get_Item(_activityId).get_Item("goods_id_" + 2);
			string text2 = null;
			string text3 = null;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(text);
			if (IAPHelper.HasGoodsLocalPrice(text))
			{
				ProductDetails productDetails = IAPHelper.ProductDetailsDic.get_Item(text);
				LogicUtils.ShowGoodsPrice(productDetails);
				text2 = productDetails.realMoneyPrice;
			}
			else
			{
				text2 = readOnlyDictionary.get_Item("real_money_discount_price");
			}
			text3 = readOnlyDictionary.get_Item("real_money_original_price");
			if (stageId < 1)
			{
				string text4 = LogicCache.DicAdvMonthCardBaseConfig.get_Item(_activityId).get_Item("goods_id_" + 1);
				string text5 = null;
				string text6 = null;
				if (IAPHelper.HasGoodsLocalPrice(text4))
				{
					ProductDetails productDetails2 = IAPHelper.ProductDetailsDic.get_Item(text4);
					LogicUtils.ShowGoodsPrice(productDetails2);
					text5 = productDetails2.realMoneyPrice;
					text6 = productDetails2.realMoneySymbol;
				}
				else
				{
					IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicGoodsConfig.get_Item(text4);
					text5 = readOnlyDictionary2.get_Item("real_money_discount_price");
					text6 = LogicCache.DicGoodsCurrencyConfig.get_Item(readOnlyDictionary2.get_Item("real_money_type")).get_Item("symbol");
				}
				NomalBuyText.text = text6 + text5;
				SeniorBuyText.text = text6 + text2;
				OriginSeniorBuyText.text = text6 + text3;
				NomalBuyBase.onClick.AddListener(OnClickBuy68MothCard);
				SeniorBuyBase.onClick.AddListener(OnClickBuy128MothCard);
				NomalBuyBase.gameObject.SetActive(value: true);
				SeniorBuyBase.gameObject.SetActive(value: true);
				OriginSeniorBuyText.gameObject.SetActive(value: true);
				NomalHaveBuyText.gameObject.SetActive(value: false);
				SeniorHaveBuyText.gameObject.SetActive(value: false);
			}
			else
			{
				string text7 = LogicCache.DicAdvMonthCardBaseConfig.get_Item(_activityId).get_Item("goods_id_" + 3);
				string text8 = null;
				string text9 = null;
				if (IAPHelper.HasGoodsLocalPrice(text7))
				{
					ProductDetails productDetails3 = IAPHelper.ProductDetailsDic.get_Item(text7);
					LogicUtils.ShowGoodsPrice(productDetails3);
					text8 = productDetails3.realMoneyPrice;
					text9 = productDetails3.realMoneySymbol;
				}
				else
				{
					IReadOnlyDictionary<string, string> readOnlyDictionary3 = LogicCache.DicGoodsConfig.get_Item(text7);
					text8 = readOnlyDictionary3.get_Item("real_money_discount_price");
					text9 = LogicCache.DicGoodsCurrencyConfig.get_Item(readOnlyDictionary3.get_Item("real_money_type")).get_Item("symbol");
				}
				SeniorBuyBase.onClick.AddListener(OnClickBuy128MothCard);
				SeniorBuyText.text = text9 + text8;
				OriginSeniorBuyText.text = text9 + text3;
				SeniorBuyBase.gameObject.SetActive(value: true);
				OriginSeniorBuyText.gameObject.SetActive(value: false);
				NomalBuyBase.gameObject.SetActive(value: false);
				NomalHaveBuyText.gameObject.SetActive(value: true);
				SeniorHaveBuyText.gameObject.SetActive(value: false);
			}
			OriginSeniorBuyText.rectTransform.sizeDelta = new Vector2(OriginSeniorBuyText.preferredWidth, OriginSeniorBuyText.rectTransform.sizeDelta.y);
		}
		else
		{
			NomalBuyBase.gameObject.SetActive(value: false);
			SeniorBuyBase.gameObject.SetActive(value: false);
			NomalHaveBuyText.gameObject.SetActive(value: true);
			SeniorHaveBuyText.gameObject.SetActive(value: true);
		}
	}

	private void OnClickBuy68MothCard()
	{
		if (_nowStage == 0)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAdvMonthCardBaseConfig.get_Item(_activityId);
			string text = readOnlyDictionary.get_Item("goods_id_1").ToString();
			dictionary.set_Item("goodsId", (object)text);
			dictionary.set_Item("goodstype", (object)13);
			IReadOnlyDictionary<string, string> goods = LogicCache.DicGoodsConfig.get_Item(text);
			RpcClient.inst.RpcWait("main.logic_shop.on_buyBefore", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				OrderData order = new OrderData
				{
					serverId = LoginBase.inst.lastLoginRst.areaId.ToString(),
					userId = LoginBase.inst.lastLoginRst.uid,
					gameOrderId = dictionary2.get_Item("orderId").ToString(),
					purchaseId = goods.get_Item("goods_id"),
					title = goods.get_Item("name"),
					price = goods.get_Item("real_money_discount_price")
				};
				LoginBase.inst.OrderGoods(order);
			}, (string err) =>
			{
				Debug.LogError("AntimatterExchangeItemCtrl.OnClick error: " + err.ToString());
				if (err.StartsWith("ANTIADDICTION"))
				{
					AlertManager.ShowAntiAddiction(err.Substring("ANTIADDICTION".Length));
				}
				else
				{
					AlertManager.ShowMini(err);
				}
			});
		}
		else
		{
			Debug.LogError("当前阶段不能购买");
		}
	}

	private void OnClickBuy128MothCard()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAdvMonthCardBaseConfig.get_Item("8");
		string text;
		if (_nowStage == 0)
		{
			text = readOnlyDictionary.get_Item("goods_id_2").ToString();
			dictionary.set_Item("goodsId", (object)text);
			dictionary.set_Item("goodstype", (object)13);
		}
		else
		{
			if (_nowStage != 1)
			{
				Debug.LogError("当前阶段不能购买");
				return;
			}
			text = readOnlyDictionary.get_Item("goods_id_3").ToString();
			dictionary.set_Item("goodsId", (object)text);
			dictionary.set_Item("goodstype", (object)13);
		}
		IReadOnlyDictionary<string, string> goods = LogicCache.DicGoodsConfig.get_Item(text);
		RpcClient.inst.RpcWait("main.logic_shop.on_buyBefore", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			OrderData order = new OrderData
			{
				serverId = LoginBase.inst.lastLoginRst.areaId.ToString(),
				userId = LoginBase.inst.lastLoginRst.uid,
				gameOrderId = dictionary2.get_Item("orderId").ToString(),
				purchaseId = goods.get_Item("goods_id"),
				title = goods.get_Item("name"),
				price = goods.get_Item("real_money_discount_price")
			};
			LoginBase.inst.OrderGoods(order);
		}, (string err) =>
		{
			Debug.LogError("AntimatterExchangeItemCtrl.OnClick error: " + err.ToString());
			if (err.StartsWith("ANTIADDICTION"))
			{
				AlertManager.ShowAntiAddiction(err.Substring("ANTIADDICTION".Length));
			}
			else
			{
				AlertManager.ShowMini(err);
			}
		});
	}

	public void OnClickClose()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		HideDialog();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void ShowCommercialLawPannel()
	{
		CommercialLawPannelCtrl dialog = CommercialLawPannelCtrl.GetDialog();
		dialog.Show(1);
	}
}
