using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityExchangeCardPanelController : APanelController
{
	private MonoLaunchActivityExchangeCardPanelController monoData;

	private Dictionary<int, int> multipleChoiceDic = new Dictionary<int, int>();

	private int _itemid;

	private List<RewardData> dataList = new List<RewardData>();

	protected override void OnOpen()
	{
		Signals.Get<CardExchangeMultipleChoiceSignal>().AddListener(ChangeSelect);
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_itemid = activityParamData.actId;
		}
		_itemid = 90152;
		RefreshUI();
	}

	protected override void OnClose()
	{
		Signals.Get<CardExchangeMultipleChoiceSignal>().RemoveListener(ChangeSelect);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI()
	{
		multipleChoiceDic.Clear();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemid);
		dataList = UIUtils.ItemsShow2RewardDataList(itemsBase.ItemsShow, itemsBase.Type);
		monoData.scrollChestItem.Clear();
		monoData.scrollChestItem.SetUpdateFunc(UpdateCell);
		monoData.scrollChestItem.UpdateScrollView(dataList);
		UIUtils.SetImageAsync(itemsBase.Icon, monoData.rawimgRawimgBox);
		monoData.txtOwner.SetTBText(itemsBase.Name);
		long itemCount = ModelFacade4All.GetModel<ModelItem>().GetItemCount(_itemid);
		monoData.txtPackNum.SetText(itemCount.ToString());
		monoData.txtItemDes.SetTBText(itemsBase.Explain);
		monoData.btnPurchase.interactable = false;
		monoData.btnPurchase.isGrey = true;
	}

	private void UpdateCell(int index, AUILoopCell cell)
	{
		LaunchActivityExchangeCardItem launchActivityExchangeCardItem = (LaunchActivityExchangeCardItem)cell;
		if (!(launchActivityExchangeCardItem == null))
		{
			launchActivityExchangeCardItem.SetSelectCount(GetSelectCount((int)dataList.get_Item(index).id));
		}
	}

	private void ChangeSelect(int itemid, int addCount)
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in multipleChoiceDic)
		{
			num += item.Value;
		}
		int num2 = (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(_itemid);
		bool flag = num2 > 0;
		if (!flag)
		{
			Signals.Get<CardExchangeMultipleRefreshSignal>().Dispatch(itemid, 0);
			monoData.btnPurchase.interactable = flag;
			monoData.btnPurchase.isGrey = !flag;
			return;
		}
		if (num + addCount > num2)
		{
			Signals.Get<CardExchangeMultipleRefreshSignal>().Dispatch(itemid, 0);
			monoData.btnPurchase.interactable = num + addCount > 0;
			monoData.btnPurchase.isGrey = num + addCount <= 0;
			return;
		}
		monoData.btnPurchase.interactable = num + addCount > 0;
		monoData.btnPurchase.isGrey = num + addCount <= 0;
		if (multipleChoiceDic.ContainsKey(itemid))
		{
			multipleChoiceDic.get_Item(itemid) += addCount;
		}
		else
		{
			multipleChoiceDic.set_Item(itemid, addCount);
		}
		Signals.Get<CardExchangeMultipleRefreshSignal>().Dispatch(itemid, addCount);
	}

	private int GetSelectCount(int id)
	{
		if (multipleChoiceDic.ContainsKey(id))
		{
			return multipleChoiceDic.get_Item(id);
		}
		return 0;
	}

	private void OnBtnGetMooreClick()
	{
		NavigateController.Instance.DoActivityNavigateByNavId(172);
		CloseUI();
	}

	private void OnBtnPurchaseClick()
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemid);
		List<RewardData> list = UIUtils.ItemsShow2RewardDataList(itemsBase.ItemsShow, itemsBase.Type);
		List<uint> list2 = new List<uint>();
		foreach (RewardData item in list)
		{
			list2.Add(item.id);
		}
		List<ItemInfo> itemDataByItemId = ModelFacade4All.GetModel<ModelItem>().GetItemDataByItemId(_itemid);
		foreach (KeyValuePair<int, int> item2 in multipleChoiceDic)
		{
			if (item2.Value > 0)
			{
				int param = list2.IndexOf((uint)item2.Key);
				ModelFacade4All.GetModel<ModelItem>().Req_UseItems(itemDataByItemId.get_Item(0).guid, (ulong)item2.Value, (uint)param);
			}
		}
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityExchangeCardPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGetMoore.onClick.AddListener(OnBtnGetMooreClick);
		monoData.btnPurchase.onClick.AddListener(OnBtnPurchaseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGetMoore.onClick.RemoveListener(OnBtnGetMooreClick);
		monoData.btnPurchase.onClick.RemoveListener(OnBtnPurchaseClick);
	}
}
