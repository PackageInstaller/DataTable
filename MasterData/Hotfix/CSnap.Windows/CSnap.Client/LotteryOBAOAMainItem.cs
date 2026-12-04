using System;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryOBAOAMainItem : LotteryItemBase
{
	private MonoLotteryOBAOAMainItem _monoData;

	private AssetShowItem _showItem;

	private LotteryOBAOATitleItem titlePrefab;

	private List<LotteryCapsuleToysConsumeItem> stageRewardObjList = new List<LotteryCapsuleToysConsumeItem>();

	private float[] progressPositions = new float[5] { 184f, 309f, 434f, 559f, 684f };

	private bool _isSkipSfx;

	private LotteryPuchaButton tenButton;

	private LotteryPuchaButton singleButton;

	private uint closeResetPanelTimer;

	private uint giftTimer;

	private uint rewardTimers;

	private bool _hasBindUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryOBAOAMainItem>();
		}
		_monoData.toggleSkip.onValueChanged.AddListener(OnSkipToggleValueChanged);
		_monoData.btnExchange.onClick.AddListener(ClickShop);
		if (giftTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(giftTimer);
		}
		Signals.Get<LotteryRefreshResources>().AddListener(RefreshState);
		giftTimer = MonoSingleton<TimerManager>.Instance.AddTimer(ShowGiftPanel, 0.75f);
	}

	private void ShowGiftPanel()
	{
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		if (lotteryCollectReward.FirstGift != null && lotteryCollectReward.FirstGift.Count > 1 && !_modelLottery.IsFirstFreeGet(curCollectLottertID))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryCapsuleLimitPanelController");
			Signals.Get<LotteryGiftPanelSignal>().Dispatch(curCollectLottertID, curLotteryID, ClickLottery);
		}
		RefeshBtnState();
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnExchange.onClick.RemoveListener(ClickShop);
		Signals.Get<LotteryRefreshResources>().RemoveListener(RefreshState);
	}

	private void BindUI()
	{
		if (_hasBindUI)
		{
			return;
		}
		_hasBindUI = true;
		_showItem = _monoData.goAssetShowItem.GetComponent<AssetShowItem>();
		LotteryMould lotteryMould = PbConfigManager.GetTables().TbLotteryMould.Get(curLotteryID);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryMould == null)
		{
			Debug.LogError("No Model" + curLotteryID);
			return;
		}
		AssetFacade4Lobby.InstantiateGameObject(lotteryMould.BgPrefab, _monoData.transBg);
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject(lotteryMould.TitlePrefab, _monoData.transTitle);
		if (gameObject != null)
		{
			titlePrefab = gameObject.GetComponent<LotteryOBAOATitleItem>();
		}
		_monoData.transDownItem.GetComponent<RectTransform>().anchoredPosition = new Vector2(lotteryMould.ProgressPositon, _monoData.transDownItem.GetComponent<RectTransform>().anchoredPosition.y);
		UIUtils.SetColor(_monoData.imgProgressBg, lotteryMould.ProgressBgColor);
		UIUtils.SetColor(_monoData.imgFill, lotteryMould.ProgressFillColor);
		Sprite sprite = AssetFacadeAdapter.LoadSprite(lotteryMould.ShopIcon);
		if (sprite != null)
		{
			_monoData.imgDeco.sprite = sprite;
		}
		_monoData.btnExchange.GetComponent<RectTransform>().anchoredPosition = new Vector2(_monoData.btnExchange.GetComponent<RectTransform>().anchoredPosition.x, lotteryMould.ShopPosition);
		Transform parent = _monoData.goProgress.transform.parent;
		if (lotteryMould.PreviewBtnPos1.Count > 1)
		{
			GameObject gameObject2 = AssetFacade4Lobby.InstantiateGameObject(lotteryMould.PreviewBtnPrefab, parent);
			gameObject2.GetComponent<RectTransform>().anchoredPosition = new Vector2(lotteryMould.PreviewBtnPos1.get_Item(0), lotteryMould.PreviewBtnPos1.get_Item(1));
			bool isComplete = ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem(lotteryTable.RewardPool[0][0]);
			gameObject2.GetComponent<LotteryRewardPreViewButton>().SetIsComplete(isComplete);
			gameObject2.GetComponent<LotteryRewardPreViewButton>().SetItem(lotteryTable.RewardPool[0][0]);
		}
		if (lotteryMould.PreviewBtnPos2.Count > 1)
		{
			GameObject gameObject3 = AssetFacade4Lobby.InstantiateGameObject(lotteryMould.PreviewBtnPrefab, parent);
			gameObject3.GetComponent<RectTransform>().anchoredPosition = new Vector2(lotteryMould.PreviewBtnPos2.get_Item(0), lotteryMould.PreviewBtnPos2.get_Item(1));
			gameObject3.GetComponent<LotteryRewardPreViewButton>().SetItem(lotteryTable.RewardPool[1][0]);
			bool isComplete2 = ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem(lotteryTable.RewardPool[1][0]);
			gameObject3.GetComponent<LotteryRewardPreViewButton>().SetIsComplete(isComplete2);
		}
		_monoData.btnDesc.onClick.AddListener(ClickReward);
		_monoData.btnReward.onClick.AddListener(ClickDesc);
		Sprite sprite2 = AssetFacadeAdapter.LoadSprite(lotteryMould.DescBgIcon);
		if (sprite2 != null)
		{
			_monoData.imgRewardBg.sprite = sprite2;
			UIUtils.SetColor(_monoData.imgRewardBg, lotteryMould.DescBgColor);
		}
		Transform child = _monoData.toggleSkip.transform.parent.GetChild(2);
		tenButton = child.GetChild(0).gameObject.GetComponent<LotteryPuchaButton>();
		tenButton.GetComponent<UIButton>().onClick.AddListener(ClickLottery);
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
		for (int i = 0; i < lotteryTable.StageReward.Length; i++)
		{
			GameObject gameObject = _monoData.uiListConsume.GetComponent<UIList_New>().AddListItem();
			gameObject.GetComponent<LotteryCapsuleToysConsumeItem>().SetItem(lotteryTable.StageReward[i][1], lotteryTable.StageReward[i][2], lotteryTable.StageReward[i][0], curLotteryID);
			int state = _modelLottery.IsProgressRewardGet(curLotteryID, i);
			gameObject.GetComponent<LotteryCapsuleToysConsumeItem>().SetState(state);
			stageRewardObjList.Add(gameObject.GetComponent<LotteryCapsuleToysConsumeItem>());
		}
		int curStageCost = _modelLottery.GetCurStageCost(curLotteryID);
		_monoData.txtTotalTicket.SetText(curStageCost.ToString());
		float width = _monoData.imgFill.GetComponent<RectTransform>().rect.width;
		int num = -1;
		for (int num2 = lotteryTable.StageReward.Length - 1; num2 >= 0; num2--)
		{
			if (curStageCost >= lotteryTable.StageReward[num2][0])
			{
				num = num2;
				break;
			}
		}
		if (num < 0)
		{
			float fillAmount = (float)curStageCost / (float)lotteryTable.StageReward[0][0] * progressPositions[0] / width;
			_monoData.imgFill.fillAmount = fillAmount;
		}
		else if (num < lotteryTable.StageReward.Length - 1)
		{
			float fillAmount2 = ((float)(curStageCost - lotteryTable.StageReward[num][0]) / (float)(lotteryTable.StageReward[num + 1][0] - lotteryTable.StageReward[num][0]) * (progressPositions[num + 1] - progressPositions[num]) + progressPositions[num]) / width;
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
		if (lotteryTable != null)
		{
			long itemCount = ModelFacade4All.GetModel<ModelItem>().GetItemCount(lotteryTable.ExchangeItemID);
			_monoData.txtExchangeNum.SetText(itemCount.ToString());
		}
	}

	private void RefreshPurshBtn()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		_ = tenButton != null;
		_ = singleButton != null;
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(curLotteryID);
		if (lotteryDataNum < lotteryTable.TicketCost.Length)
		{
			int[] array = lotteryTable.TicketCost[lotteryDataNum];
			ModelItem model = ModelFacade4All.GetModel<ModelItem>();
			int num = array[1];
			int num2 = (int)model.GetItemCount(array[0]);
			if (lotteryCollectReward.FirstGift.Count > 0)
			{
				num2 += (int)model.GetItemCount(lotteryCollectReward.FirstGift.get_Item(0));
			}
			int num3 = num2 - num;
			tenButton.SetUIIcon(array[0]);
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

	private void RefeshBtnState()
	{
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(curLotteryID);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		tenButton.GetComponent<UIButton>().interactable = true;
		tenButton.GetComponent<UIButton>().isGrey = false;
		tenButton.SetUILanguage(12010);
		if (lotteryDataNum >= lotteryTable.RewardPool.Length)
		{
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
		if (lotteryTable.ExchangeItemID == 0 || lotteryTable.Navigate == 0)
		{
			_monoData.btnExchange.gameObject.SetActive(value: false);
		}
	}

	protected override void OnRefreshUI()
	{
		if (_isPassive)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryCapsuleToysItem_Op");
			AudioManager.Instance.PostVFXEvent("play_ui_outside_caramelholiday_open");
			_isPassive = false;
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
		if (_isSkipSfx)
		{
			model.SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.Lottery);
			RefreshUI();
			return;
		}
		model.SetQueuePopShow(needSuspend: true, ITEM_POPSHOW_REASON.Lottery);
		AudioManager.Instance.PostVFXEvent("play_ui_outside_caramelholiday_draw");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryCapsuleToysItem_Gacha");
		RefreshUI();
	}

	protected override void OnRefreshTime()
	{
		base.OnRefreshTime();
		if (!(titlePrefab == null) && !(titlePrefab.timeText == null))
		{
			long openLotteryRemainTimeMs = _modelLottery.GetOpenLotteryRemainTimeMs(curLotteryID);
			string language = LocalizationManager.Instance.GetLanguage(8016uL);
			if (openLotteryRemainTimeMs > 0)
			{
				titlePrefab.timeText.SetText(language + UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(openLotteryRemainTimeMs)));
			}
			else
			{
				titlePrefab.timeText.SetTBText(12019);
			}
		}
	}

	private void ClickLottery()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (_modelLottery.GetOpenLotteryRemainTimeMs(curLotteryID) <= 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
		}
		else if (lotteryTable != null && lotteryTable.Typ != 3)
		{
			CheckIsEnoughOrDarw(isDarw: true);
		}
	}

	private void ClickSingleLottery()
	{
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
		NavigateController.Instance.DoActivityNavigate(lotteryTable.Navigate);
	}
}
