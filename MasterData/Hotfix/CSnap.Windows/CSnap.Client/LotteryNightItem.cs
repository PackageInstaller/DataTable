#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryNightItem : LotteryItemBase
{
	private MonoLotteryNightItem _monoData;

	private bool _isInit;

	private List<LotteryNightRewardItem> _rewardItemList = new List<LotteryNightRewardItem>();

	private int _selIndex;

	private bool _isSkipSfx;

	private AssetShowItem _assetShowItem;

	private uint openAnim;

	private uint endAnim;

	private uint closeResetPanelTimer;

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_monoData.toggleSkip.toggle.isOn = _isSkipSfx;
		_monoData.btnPurchase.onClick.AddListener(ClickPuchaseBtn);
		_monoData.btnRewardPreView.onClick.AddListener(OnBtnRewardPreViewClick);
		_monoData.btnExplain.onClick.AddListener(OnBtnExplainClick);
		_monoData.btnDetail.onClick.AddListener(OnDetailClick);
		_monoData.btnProgress.onClick.AddListener(OnCollectRewardBtnClick);
		_monoData.toggleSkip.onValueChanged.AddListener(OnSkipToggleValueChanged);
		Signals.Get<LotteryRefreshResources>().AddListener(RefreshState);
		Signals.Get<LotteryShowAnimation>().AddListener(ShowOpenAnimation);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnPurchase.onClick.RemoveListener(ClickPuchaseBtn);
		_monoData.btnRewardPreView.onClick.RemoveListener(OnBtnRewardPreViewClick);
		_monoData.btnExplain.onClick.RemoveListener(OnBtnExplainClick);
		_monoData.btnDetail.onClick.RemoveListener(OnDetailClick);
		_monoData.btnProgress.onClick.RemoveListener(OnCollectRewardBtnClick);
		_monoData.toggleSkip.onValueChanged.RemoveListener(OnSkipToggleValueChanged);
		ClearAnim();
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LotteryOpenAnimationPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("LotteryOpenAnimationPanelController");
		}
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LotteryNightLimitPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("LotteryNightLimitPanelController");
		}
		Signals.Get<LotteryRefreshResources>().RemoveListener(RefreshState);
		Signals.Get<LotteryShowAnimation>().RemoveListener(ShowOpenAnimation);
	}

	private void BindUI()
	{
		if (!_isInit)
		{
			_isInit = true;
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoLotteryNightItem>();
			}
			if (_assetShowItem == null)
			{
				_assetShowItem = _monoData.goAssetShowItem.GetComponent<AssetShowItem>();
			}
			if (_rewardItemList.Count == 0)
			{
				GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("LotteryNightRewardItem01", _monoData.transReward01.transform);
				GameObject gameObject2 = AssetFacade4Lobby.InstantiateGameObject("LotteryNightRewardItem03", _monoData.transReward02.transform);
				GameObject gameObject3 = AssetFacade4Lobby.InstantiateGameObject("LotteryNightRewardItem04", _monoData.transReward03.transform);
				GameObject gameObject4 = AssetFacade4Lobby.InstantiateGameObject("LotteryNightRewardItem02", _monoData.transReward04.transform);
				GameObject gameObject5 = AssetFacade4Lobby.InstantiateGameObject("LotteryNightRewardItem03", _monoData.transReward05.transform);
				GameObject gameObject6 = AssetFacade4Lobby.InstantiateGameObject("LotteryNightRewardItem04", _monoData.transReward06.transform);
				gameObject.transform.localScale = Vector3.one * 0.84f;
				gameObject2.transform.localScale = Vector3.one * 0.72f;
				gameObject3.transform.localScale = Vector3.one * 0.67f;
				gameObject4.transform.localScale = Vector3.one * 0.79f;
				gameObject5.transform.localScale = Vector3.one * 0.72f;
				gameObject6.transform.localScale = Vector3.one * 0.67f;
				_rewardItemList.Add(gameObject.GetComponent<LotteryNightRewardItem>());
				_rewardItemList.Add(gameObject2.GetComponent<LotteryNightRewardItem>());
				_rewardItemList.Add(gameObject3.GetComponent<LotteryNightRewardItem>());
				_rewardItemList.Add(gameObject4.GetComponent<LotteryNightRewardItem>());
				_rewardItemList.Add(gameObject5.GetComponent<LotteryNightRewardItem>());
				_rewardItemList.Add(gameObject6.GetComponent<LotteryNightRewardItem>());
			}
		}
	}

	protected override void OnRefreshTime()
	{
		long openLotteryRemainTimeMs = _modelLottery.GetOpenLotteryRemainTimeMs(curLotteryID);
		if (openLotteryRemainTimeMs > 0)
		{
			_monoData.txtTime.SetText(UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(openLotteryRemainTimeMs)));
		}
		else
		{
			_monoData.txtTime.SetTBText(12019);
		}
	}

	protected override void OnRefreshUI()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		_isSkipSfx = PlayerPrefsManager.GetInt(string.Format("{0}{1}", userId, "LotterySkipSFX"), 0) != 0;
		_monoData.toggleSkip.toggle.isOn = _isSkipSfx;
		if (lotteryTable == null)
		{
			CSnapLogInstance.Error("!! 当前id配置不存在 id：" + curLotteryID);
			return;
		}
		for (int i = 0; i < lotteryTable.RewardPool.Length; i++)
		{
			_ = lotteryTable.RewardPool[i];
			if (_rewardItemList.Count - 1 < i)
			{
				CSnapLogInstance.Error("奖励配置和UI数量对应不上了");
				break;
			}
			_rewardItemList.get_Item(i).SetData(curLotteryID, i);
			int index = i;
			_rewardItemList.get_Item(i).SetOnClick(() =>
			{
				RefreshInfo(index);
			});
		}
		RefeshRewardState();
		RefeshBtnState();
		RefreshPurshBtn();
		RefreshInfo(lotteryTable.MainRewardID.get_Item(0));
		RefreshProgress();
		ShowOpenLogic();
		_modelLottery.GetNeedGetProgressRewardList(3);
	}

	private void ShowGiftPanel()
	{
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		if (lotteryCollectReward.FirstGift != null && lotteryCollectReward.FirstGift.Count > 1 && !_modelLottery.IsFirstFreeGet(curCollectLottertID))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryNightLimitPanelController");
			Signals.Get<LotteryGiftPanelSignal>().Dispatch(curCollectLottertID, curLotteryID, ClickPuchaseBtn);
		}
		RefeshBtnState();
	}

	private void ShowOpenAnimation()
	{
		_monoData.btnPurchase.interactable = false;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryOpenAnimationPanelController");
		ClearAnim();
		endAnim = MonoSingleton<TimerManager>.Instance.AddTimer(OpenAnimaEndLogic, 2f);
	}

	private void ClearAnim()
	{
		if (openAnim != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(openAnim);
		}
		if (endAnim != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(endAnim);
		}
	}

	public void ShowOpenLogic()
	{
		ClearAnim();
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		if (lotteryCollectReward.FirstGift != null && lotteryCollectReward.FirstGift.Count > 1 && !_modelLottery.IsFirstFreeGet(curCollectLottertID))
		{
			_monoData.btnPurchase.interactable = false;
			endAnim = MonoSingleton<TimerManager>.Instance.AddTimer(OpenAnimaEndLogic, 2f);
		}
	}

	private void OpenAnimaEndLogic()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LotteryOpenAnimationPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("LotteryOpenAnimationPanelController");
		}
		ShowGiftPanel();
	}

	private void RefreshInfo(int index)
	{
		_selIndex = index;
		for (int i = 0; i < _rewardItemList.Count; i++)
		{
			_rewardItemList.get_Item(i).SetIsSelect(index == i);
		}
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable.RewardPool.Length < index + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{curLotteryID}  index;{index}");
			return;
		}
		LocalizationManager.Instance.GetLanguage(8016uL);
		int[] obj = lotteryTable.RewardPool[index];
		int num = obj[0];
		_ = obj[1];
		SetDataByLottery(num);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + num);
			return;
		}
		_monoData.txtRewardName.SetTBText(itemsBase.Name);
		switch (itemsBase.Type)
		{
		case 105:
			UIUtils.SetActive(_monoData.goGotoShow, flag: true);
			RefreshPerformanceBtn();
			break;
		case 106:
			UIUtils.SetActive(_monoData.goGotoShow, flag: true);
			RefreshPerformanceBtn();
			break;
		default:
			UIUtils.SetActive(_monoData.goGotoShow, flag: false);
			break;
		}
	}

	public void SetDataByLottery(int id)
	{
		FormationCamera lotteryCameraData = TbFormationCamera.Instance.GetLotteryCameraData();
		FormationCamera lotteryRoleData = TbFormationCamera.Instance.GetLotteryRoleData();
		FormationCamera lotteryTrailingPosData = TbFormationCamera.Instance.GetLotteryTrailingPosData();
		_assetShowItem.SetDataAll(id, lotteryCameraData, lotteryRoleData, TableUtils.WeaponSkinsLocationType.LotteryLocation, TableUtils.WeaponSkinsLocationType.LotteryRotary, lotteryTrailingPosData);
	}

	private void RefreshProgress()
	{
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
		if (lotteryCollectReward == null)
		{
			return;
		}
		int num = 0;
		int count = lotteryCollectReward.TargetIdList.Count;
		foreach (int targetId in lotteryCollectReward.TargetIdList)
		{
			if (PbConfigManager.GetTables().TbLotteryTable.Get(targetId) == null)
			{
				CSnapLogInstance.Error("!! 当前id配置不存在 id：" + targetId);
				return;
			}
			if (_modelLottery.IsReceivedCollectRewardItem(targetId))
			{
				num++;
			}
		}
		string languageText = UIUtils.GetLanguageText(43032);
		_monoData.txtProgress.text = $"{languageText}{num}/<color=#a9a9a9>{count}</color>";
		foreach (KeyValuePair<int, int> reward in lotteryCollectReward.Rewards)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(reward.Key);
			_monoData.goSupertesttitle.GetComponent<ComUserTitleItemView>().Refresh(itemsBase.Param1);
			_monoData.goSupertesttitle.GetComponent<ComUserTitleItemView>().ResetRectTransMidCenter();
		}
		if (num == count && !_modelLottery.IsCollectReward(curCollectLottertID))
		{
			_modelLottery.ReqGetCollectReward(curCollectLottertID);
		}
	}

	private void RefeshRewardState()
	{
		for (int i = 0; i < _rewardItemList.Count; i++)
		{
			_rewardItemList.get_Item(i).SetState();
		}
	}

	private void RefeshBtnState()
	{
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(curLotteryID);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		_monoData.btnPurchase.interactable = true;
		_monoData.btnPurchase.isGrey = false;
		_monoData.txtEnter.SetText(12010uL);
		_monoData.goConsume.SetActive(value: true);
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
			_monoData.btnPurchase.interactable = false;
			_monoData.btnPurchase.isGrey = true;
			_monoData.txtEnter.SetText(12015uL);
			_monoData.goConsume.SetActive(value: false);
		}
	}

	private void RefreshState()
	{
		RefeshRewardState();
		RefeshBtnState();
		RefreshPurshBtn();
	}

	protected override void OnRewardShow(int index, List<int> indexList)
	{
		if (_isSkipSfx)
		{
			ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.Lottery);
			RefreshState();
		}
		else
		{
			LotteryNightDrawParamData param = new LotteryNightDrawParamData(_rewardItemList.get_Item(index).transform);
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryNightDrawAnimPanelController", param);
		}
	}

	private void RewardSFXShowEnd(List<int> indexlist)
	{
		RewardShow(indexlist);
	}

	private void RewardSFXShowStart()
	{
	}

	private void RewardShow(List<int> _winningNumber)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable != null)
		{
			List<RewardData> list = new List<RewardData>();
			for (int i = 0; i < _winningNumber.Count; i++)
			{
				int[] array = lotteryTable.RewardPool[_winningNumber.get_Item(i)];
				list.Add(new RewardData
				{
					id = (uint)array[0],
					count = array[1]
				});
			}
			ModelFacade4All.GetModel<ModelItem>().ShowRewardPopup(list);
		}
	}

	private void RefreshPurshBtn()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID);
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
			if (num2 - num >= 0)
			{
				_monoData.txtConsume.SetText(UIUtils.GetNumText(array[1]));
			}
			else
			{
				_monoData.txtConsume.SetText(UIUtils.GetNumTextNoCost(array[1]));
			}
		}
	}

	private void RefreshPerformanceBtn()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable.RewardPool.Length < _selIndex + 1)
		{
			UIUtils.SetActive(_monoData.btnRewardPreView.gameObject, flag: false);
			CSnapLogInstance.Error($"配置和数量不一样，id:{curLotteryID}  index;{_selIndex}");
		}
		else
		{
			int itemId = lotteryTable.RewardPool[_selIndex][0];
			UIUtils.SetActive(_monoData.btnRewardPreView.gameObject, ModelFacade4All.GetModel<ModelItem>().HasPerformaceListByItemId(itemId));
		}
	}

	private void OnBtnRewardPreViewClick()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(curLotteryID);
		if (lotteryTable.RewardPool.Length < _selIndex + 1)
		{
			CSnapLogInstance.Error($"配置和数量不一样，id:{curLotteryID}  index;{_selIndex}");
			return;
		}
		int key = lotteryTable.RewardPool[_selIndex][0];
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(key);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + key);
			return;
		}
		switch (itemsBase.Type)
		{
		case 105:
		{
			int skinType2 = 0;
			ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, skinType2);
			break;
		}
		case 106:
		{
			int skinType = 1;
			ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, skinType);
			break;
		}
		}
	}

	private void OnBtnExplainClick()
	{
		LotteryMainParameterData lotteryMainParameterData = new LotteryMainParameterData(curLotteryID);
		lotteryMainParameterData.Param = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDescPanelController", lotteryMainParameterData);
	}

	private void OnDetailClick()
	{
		LotteryMainParameterData lotteryMainParameterData = new LotteryMainParameterData(curLotteryID);
		lotteryMainParameterData.Param = 0;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryDescPanelController", lotteryMainParameterData);
	}

	private void OnCollectRewardBtnClick()
	{
		foreach (KeyValuePair<int, int> reward in PbConfigManager.GetTables().TbLotteryCollectReward.Get(curCollectLottertID).Rewards)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(_monoData.btnProgress.transform));
			}
			Signals.Get<ShowLotteryCollectRewardTipsSignal>().Dispatch(reward.Key, curCollectLottertID, new ItemTipsParam(_monoData.btnProgress.transform));
		}
	}

	private void OnSkipToggleValueChanged(bool v)
	{
		_isSkipSfx = v;
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		PlayerPrefsManager.SetInt(string.Format("{0}{1}", userId, "LotterySkipSFX"), _isSkipSfx ? 1 : 0);
	}

	private void ClickPuchaseBtn()
	{
		CheckIsEnoughOrDarw(isDarw: true);
	}
}
