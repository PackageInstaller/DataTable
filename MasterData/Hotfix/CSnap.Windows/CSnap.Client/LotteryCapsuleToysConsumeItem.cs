using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryCapsuleToysConsumeItem : AUIItemView
{
	private MonoLotteryCapsuleToysConsumeItem monoData;

	private ModelLottery modelLottery;

	private int _lotteryId;

	private int _itemId;

	private int _itemCount;

	private int _curIndex;

	private bool isGetReward;

	public GameObject rewardfx;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryCapsuleToysConsumeItem>();
		}
		if (modelLottery == null)
		{
			modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		monoData.btnConsume.onClick.AddListener(ClickGetBtn);
	}

	protected override void OnClose()
	{
		base.OnClose();
		monoData.btnConsume.onClick.RemoveListener(ClickGetBtn);
	}

	public void SetItem(int itemId, int itemCount, int costCount, int lotteryid)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryCapsuleToysConsumeItem>();
		}
		if (modelLottery == null)
		{
			modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase != null)
		{
			UIUtils.SetImage(itemsBase.Icon, monoData.imgIcon);
		}
		monoData.txtConsumeNum.text = costCount.ToString();
		_lotteryId = lotteryid;
		_itemCount = itemCount;
		_itemId = itemId;
	}

	public void SetIndex(int index)
	{
		_curIndex = index;
	}

	public void SetState(int state)
	{
		monoData.goReceived.SetActive(state == 2);
		isGetReward = state == 2;
		rewardfx.SetActive(state >= 1);
		ColorUtility.TryParseHtmlString((state >= 1) ? "#FFFFFF" : "#C5C5C5", out var color);
		monoData.txtConsumeNum.color = color;
		if (monoData.goCanReceive != null)
		{
			monoData.goCanReceive.SetActive(state == 1);
		}
	}

	private void ClickGetBtn()
	{
		if (isGetReward)
		{
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_itemId, _itemCount, transform);
			return;
		}
		List<int> needGetProgressRewardList = modelLottery.GetNeedGetProgressRewardList(_lotteryId);
		if (needGetProgressRewardList.Count <= 0)
		{
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_itemId, _itemCount, transform);
		}
		else if (!needGetProgressRewardList.Contains(_curIndex))
		{
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_itemId, _itemCount, transform);
		}
		else
		{
			modelLottery.ReqGetLotteryStageReward(_lotteryId, needGetProgressRewardList);
		}
	}
}
