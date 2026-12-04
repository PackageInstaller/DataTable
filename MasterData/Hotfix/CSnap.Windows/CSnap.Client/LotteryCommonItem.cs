using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class LotteryCommonItem : LotteryItemBase
{
	private MonoLotteryCommonItem _monoData;

	private AssetShowItem _showItem;

	private List<LotteryCapsuleToysConsumeItem> stageRewardObjList = new List<LotteryCapsuleToysConsumeItem>();

	private float[] progressPositions = new float[5] { 207f, 347f, 487f, 627f, 769f };

	private bool _isSkipSfx;

	private LotteryPuchaButton tenButton;

	private LotteryPuchaButton singleButton;

	private uint closeResetPanelTimer;

	private uint giftTimer;

	private bool _hasBinderUI;

	public float OpAnimTime;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryCommonItem>();
		}
		_monoData.toggleSkip.onValueChanged.AddListener(OnSkipToggleValueChanged);
		_monoData.btnExchange.onClick.AddListener(ClickShop);
		if (_monoData.singleButton != null)
		{
			_monoData.singleButton.onClick.AddListener(ClickSingleLottery);
			singleButton = _monoData.singleButton.GetComponent<LotteryPuchaButton>();
		}
		if (_monoData.tenButton != null)
		{
			_monoData.tenButton.onClick.AddListener(ClickLottery);
			tenButton = _monoData.tenButton.GetComponent<LotteryPuchaButton>();
		}
		Signals.Get<LotteryRefreshResources>().AddListener(RefreshState);
		_monoData.btnReward.onClick.AddListener(ClickDesc);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnExchange.onClick.RemoveListener(ClickShop);
		if (_monoData.singleButton != null)
		{
			_monoData.singleButton.onClick.RemoveListener(ClickSingleLottery);
		}
		if (_monoData.tenButton != null)
		{
			_monoData.tenButton.onClick.RemoveListener(ClickLottery);
		}
		_monoData.btnReward.onClick.RemoveListener(ClickDesc);
		if (giftTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(giftTimer);
		}
		Signals.Get<LotteryRefreshResources>().RemoveListener(RefreshState);
	}

	private void ShowOpenAnim()
	{
		LotteryMould lotteryMould = PbConfigManager.GetTables().TbLotteryMould.Get(curLotteryID);
		if (lotteryMould != null)
		{
			string openPrefab = lotteryMould.OpenPrefab;
			MonoSingleton<UIViewManager>.Instance.OpenScreen(openPrefab);
		}
	}

	private void ShowGiftPanel(bool needFadein = false)
	{
		if (needFadein)
		{
			Animation component = GetComponent<Animation>();
			component.get_Item(AnimName_fadeIn).enabled = true;
			component.get_Item(AnimName_fadeIn).time = 0f;
			component.Play(AnimName_fadeIn);
		}
		string limitPrefab = PbConfigManager.GetTables().TbLotteryMould.Get(curLotteryID).LimitPrefab;
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		if (lotteryCollectReward.FirstGift != null && lotteryCollectReward.FirstGift.Count > 1 && !_modelLottery.IsFirstFreeGet(curCollectLottertID))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(limitPrefab);
			Signals.Get<LotteryGiftPanelSignal>().Dispatch(curCollectLottertID, curLotteryID, ClickSingleLottery);
		}
		RefeshBtnState();
	}

	private void BindUI()
	{
		if (_hasBinderUI)
		{
			return;
		}
		_hasBinderUI = true;
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable != null)
		{
			if (_monoData.rolePreviewButton != null)
			{
				_monoData.rolePreviewButton.GetComponent<LotteryRewardPreViewButton>().SetItem(lotteryTable.RewardPool[0][0]);
			}
			if (_monoData.gunPreviewButton != null)
			{
				_monoData.gunPreviewButton.GetComponent<LotteryRewardPreViewButton>().SetItem(lotteryTable.RewardPool[1][0]);
			}
		}
	}

	private void RefreshUI()
	{
		RefreshProgress();
		RefreshState();
	}

	private void RefreshProgress()
	{
		stageRewardObjList.Clear();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		_monoData.uiListConsume.GetComponent<UIList_New>().IdleAll();
		int num = lotteryTable.StageReward.Length;
		if (_monoData.bigRewardConsume != null)
		{
			num--;
			LotteryCapsuleToysConsumeItem component = _monoData.bigRewardConsume.GetComponent<LotteryCapsuleToysConsumeItem>();
			if (component != null)
			{
				int state = _modelLottery.IsProgressRewardGet(curLotteryID, lotteryTable.StageReward.Length - 1);
				component.SetState(state);
				component.SetIndex(lotteryTable.StageReward.Length - 1);
				component.SetItem(lotteryTable.StageReward[lotteryTable.StageReward.Length - 1][1], lotteryTable.StageReward[lotteryTable.StageReward.Length - 1][2], lotteryTable.StageReward[lotteryTable.StageReward.Length - 1][0], curLotteryID);
			}
		}
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = _monoData.uiListConsume.GetComponent<UIList_New>().AddListItem();
			gameObject.GetComponent<LotteryCapsuleToysConsumeItem>().SetItem(lotteryTable.StageReward[i][1], lotteryTable.StageReward[i][2], lotteryTable.StageReward[i][0], curLotteryID);
			int state2 = _modelLottery.IsProgressRewardGet(curLotteryID, i);
			gameObject.GetComponent<LotteryCapsuleToysConsumeItem>().SetState(state2);
			gameObject.GetComponent<LotteryCapsuleToysConsumeItem>().SetIndex(i);
			stageRewardObjList.Add(gameObject.GetComponent<LotteryCapsuleToysConsumeItem>());
		}
		int curStageCost = _modelLottery.GetCurStageCost(curLotteryID);
		_monoData.txtTotalTicket.SetText(curStageCost.ToString());
		float width = _monoData.imgFill.GetComponent<RectTransform>().rect.width;
		int num2 = -1;
		for (int num3 = lotteryTable.StageReward.Length - 1; num3 >= 0; num3--)
		{
			if (curStageCost >= lotteryTable.StageReward[num3][0])
			{
				num2 = num3;
				break;
			}
		}
		if (num2 < 0)
		{
			float fillAmount = (float)curStageCost / (float)lotteryTable.StageReward[0][0] * progressPositions[0] / width;
			_monoData.imgFill.fillAmount = fillAmount;
		}
		else if (num2 < lotteryTable.StageReward.Length - 1)
		{
			float fillAmount2 = ((float)(curStageCost - lotteryTable.StageReward[num2][0]) / (float)(lotteryTable.StageReward[num2 + 1][0] - lotteryTable.StageReward[num2][0]) * (progressPositions[num2 + 1] - progressPositions[num2]) + progressPositions[num2]) / width;
			_monoData.imgFill.fillAmount = fillAmount2;
		}
		else
		{
			_monoData.imgFill.fillAmount = 1f;
		}
	}

	private void RefreshState()
	{
		RefreshPurshBtn();
		RefeshBtnState();
		RefreshShopBtn();
	}

	private void RefreshShopBtn()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable == null)
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(lotteryTable.ExchangeItemID);
		if (itemsBase != null)
		{
			long itemCount = ModelFacade4All.GetModel<ModelItem>().GetItemCount(lotteryTable.ExchangeItemID);
			UIUtils.SetImage(itemsBase.Icon, _monoData.imgDeco);
			_monoData.txtExchangeNum.SetText(itemCount.ToString());
		}
		ModelShop model = ModelFacade4Lobby.GetModel<ModelShop>();
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(lotteryTable.Navigate);
		List<int> data = new List<int>();
		if (model.TryGetProductList(navigate.IParam1, out data))
		{
			data.Sort(model.ProductListSort);
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(data.get_Item(0));
			if (productList != null)
			{
				int[][] priceCount = productList.PriceCount;
				int id = priceCount[0][0];
				int num = priceCount[0][1];
				ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(productList.ItemId.First().Key);
				long itemCount2 = ModelFacade4All.GetModel<ModelItem>().GetItemCount(id);
				long num2 = num - itemCount2;
				string arg = $"<color=#ff6f30>{num2}</color>";
				if (num2 > 0)
				{
					_monoData.shopText.gameObject.SetActive(value: true);
					LocalizationManager.Instance.TryGetLanguage(194290uL, out var value);
					LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase2.Name, out var value2);
					_monoData.shopText.SetText(string.Format(value, arg, value2));
				}
				else
				{
					_monoData.shopText.gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			_monoData.shopText.gameObject.SetActive(value: false);
		}
	}

	private void RefreshPurshBtn()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (lotteryTable.Typ != 3)
		{
			int lotteryDataNum = _modelLottery.GetLotteryDataNum(curLotteryID);
			if (lotteryDataNum < lotteryTable.TicketCost.Length)
			{
				int[] array = lotteryTable.TicketCost[lotteryDataNum];
				int num = array[1];
				int num2 = (int)model.GetItemCount(array[0]);
				if (lotteryCollectReward.FirstGift.Count > 0)
				{
					num2 += (int)model.GetItemCount(lotteryCollectReward.FirstGift.get_Item(0));
				}
				int num3 = num2 - num;
				tenButton.SetUIIcon(array[0]);
				UIUtils.SetImage(PbConfigManager.GetTables().TbItemsBase.Get(array[0]).Icon, _monoData.imgTicket);
				if (num3 >= 0)
				{
					tenButton.SetText(UIUtils.GetNumText(array[1]));
				}
				else
				{
					tenButton.SetText(UIUtils.GetNumTextNoCost(array[1]));
				}
			}
		}
		else
		{
			int num4 = lotteryTable.TicketCostPrice[0][1];
			int num5 = lotteryTable.TicketCost[0][1];
			int num6 = (int)model.GetItemCount(lotteryTable.TicketCost[0][0]) - num5 * 10;
			tenButton.SetUIIcon(lotteryTable.TicketCost[0][0]);
			singleButton.SetUIIcon(lotteryTable.TicketCost[0][0]);
			UIUtils.SetImage(PbConfigManager.GetTables().TbItemsBase.Get(lotteryTable.TicketCost[0][0]).Icon, _monoData.imgTicket);
			singleButton.SetPuchaData(UIUtils.GetNumText(lotteryTable.TicketCost[0][1]), 0);
			if (num4 == num5)
			{
				num4 = 0;
			}
			if (num6 >= 0)
			{
				tenButton.SetPuchaData(UIUtils.GetNumText(lotteryTable.TicketCost[0][1] * 10), num4 * 10);
			}
			else
			{
				tenButton.SetPuchaData(UIUtils.GetNumTextNoCost(lotteryTable.TicketCost[0][1] * 10), num4 * 10);
			}
		}
	}

	private void RefeshBtnState()
	{
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(curLotteryID);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		tenButton.GetComponent<UIButton>().interactable = true;
		tenButton.GetComponent<UIButton>().isGrey = false;
		if (lotteryTable.Typ == 3)
		{
			tenButton.SetUILanguage(8223);
			singleButton.gameObject.SetActive(value: true);
			singleButton.SetUILanguage(8222);
		}
		else
		{
			tenButton.SetUILanguage(12010);
			singleButton.gameObject.SetActive(value: false);
		}
		if (lotteryDataNum < lotteryTable.RewardPool.Length)
		{
			return;
		}
		if (lotteryTable.Typ == 2)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(12017uL, 711uL, 2, () =>
			{
				_modelLottery.ReqResetLotteryTable(curLotteryID);
				if (closeResetPanelTimer != 0)
				{
					MonoSingleton<TimerManager>.Instance.RemoveTimer(closeResetPanelTimer);
					closeResetPanelTimer = 0u;
				}
			}, null, null, null, 0uL);
			if (closeResetPanelTimer != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(closeResetPanelTimer);
				closeResetPanelTimer = 0u;
			}
			closeResetPanelTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ConfirmPopupCommonPanelController"))
				{
					MonoSingleton<UIViewManager>.Instance.CloseScreen("ConfirmPopupCommonPanelController");
				}
				_modelLottery.ReqResetLotteryTable(curLotteryID);
			}, 3f);
		}
		else if (lotteryTable.Typ == 1)
		{
			tenButton.GetComponent<UIButton>().interactable = false;
			tenButton.GetComponent<UIButton>().isGrey = true;
			tenButton.SetUILanguage(12015, isShow: false);
		}
	}

	protected override void OnRefreshUI()
	{
		if (_isPassive)
		{
			ShowOpenAnim();
			if (giftTimer != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(giftTimer);
			}
			giftTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				ShowGiftPanel(needFadein: true);
			}, OpAnimTime);
			_isPassive = false;
		}
		else
		{
			ShowGiftPanel();
		}
		BindUI();
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		_isSkipSfx = PlayerPrefsManager.GetInt(string.Format("{0}{1}", userId, "LotterySkipSFX"), 0) != 0;
		_monoData.toggleSkip.toggle.isOn = _isSkipSfx;
		RefreshUI();
	}

	private void OnSkipToggleValueChanged(bool v)
	{
		_isSkipSfx = v;
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		PlayerPrefsManager.SetInt(string.Format("{0}{1}", userId, "LotterySkipSFX"), _isSkipSfx ? 1 : 0);
	}

	protected override void OnRewardShow(int index, List<int> indexList)
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		List<int> list = new List<int>();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		foreach (int index2 in indexList)
		{
			int item = lotteryTable.RewardPool[index2][0];
			list.Add(item);
		}
		ModelFacade4Lobby.GetModel<ModelLottery>().SetConvertDictionary();
		if (_isSkipSfx)
		{
			if (model.ShowCacheSkinQueueHasCount())
			{
				ModelFacade4Lobby.GetModel<ModelLottery>().DrawCardShowQueue();
				ModelFacade4Lobby.GetModel<ModelLottery>().SetDrawCardShowData(curLotteryID, indexList);
			}
			else
			{
				ModelFacade4Lobby.GetModel<ModelLottery>().SetDrawCardShowData(curLotteryID, indexList);
				ModelFacade4Lobby.GetModel<ModelLottery>().DrawCardShowResult();
			}
			RefreshUI();
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDrawCardPanelController", new LotteryRewardDrawParamData(curLotteryID, indexList));
			RefreshUI();
		}
	}

	protected override void OnRefreshTime()
	{
		base.OnRefreshTime();
		if (!(_monoData == null) && !(_monoData.txtTimeText == null))
		{
			long openLotteryRemainTimeMs = _modelLottery.GetOpenLotteryRemainTimeMs(curLotteryID);
			string language = LocalizationManager.Instance.GetLanguage(8016uL);
			if (openLotteryRemainTimeMs > 0)
			{
				_monoData.txtTimeText.SetText(language + UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(openLotteryRemainTimeMs)));
			}
			else
			{
				_monoData.txtTimeText.SetTBText(12019);
			}
		}
	}

	private void ClickLottery()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable != null && lotteryTable.Typ == 3)
		{
			CheckIsEnoughOrDarw(isDarw: true, isTen: true);
		}
	}

	private void ClickSingleLottery()
	{
		CheckIsEnoughOrDarw(isDarw: true);
	}

	private void ClickDesc()
	{
		LotteryMainParameterData lotteryMainParameterData = new LotteryMainParameterData(curLotteryID);
		lotteryMainParameterData.Param = 0;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDescPanelController", lotteryMainParameterData);
	}

	private void ClickReward()
	{
		LotteryMainParameterData lotteryMainParameterData = new LotteryMainParameterData(curLotteryID);
		lotteryMainParameterData.Param = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDescPanelController", lotteryMainParameterData);
	}

	private void ClickDescAndReward()
	{
		LotteryMainParameterData lotteryMainParameterData = new LotteryMainParameterData(curLotteryID);
		lotteryMainParameterData.Param = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDescPanelController", lotteryMainParameterData);
	}

	private void ClickShop()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(lotteryTable.Navigate);
		NavigateController.Instance.DoNavigateByCustom(ENavigate.ShopMain, navigate.IParam1, 0);
	}
}
