#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryWindowController : AWindowController
{
	private MonoLotteryWindowController monoData;

	private ModelLottery modelLottery;

	private List<int> lotteryList = new List<int>();

	private LotteryItemBase showView;

	private int defSel;

	private int curLotteyId;

	private bool isPassive = true;

	protected override void OnOpen()
	{
		if (modelLottery == null)
		{
			modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		GetLotteryList();
		if (Data != null)
		{
			int id = ((LotteryMainParameterData)Data).id;
			_ = 0;
			isPassive = true;
		}
		Signals.Get<LotteryRefreshTab>().AddListener(RefreshTab);
		Signals.Get<LotteryRefreshResources>().AddListener(RefreshResourcebar);
	}

	protected override void OnClose()
	{
		Signals.Get<LotteryRefreshResources>().RemoveListener(RefreshResourcebar);
		Signals.Get<LotteryRefreshTab>().AddListener(RefreshTab);
		ClearData();
		isPassive = false;
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lottery, enable: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		RefreshUI();
	}

	private void RefreshTab(int index)
	{
		if (index <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < lotteryList.Count; i++)
		{
			if (lotteryList.get_Item(i) == index)
			{
				num = i;
				break;
			}
		}
		monoData.scrollTab.SetSelect(num);
	}

	private void GetLotteryList()
	{
		lotteryList.Clear();
		foreach (LotteryCollectReward data in PbConfigManager.GetTables().TbLotteryCollectReward.DataList)
		{
			foreach (int targetId in data.TargetIdList)
			{
				if (modelLottery.CheckLotteryIsOpen(targetId))
				{
					modelLottery.SetCollectRewardDotCount(data.Id);
				}
			}
			if (data.TargetIdList.Count == 1 && modelLottery.CheckLotteryIsOpen(data.TargetIdList.get_Item(0)))
			{
				lotteryList.Add(data.TargetIdList.get_Item(0));
			}
		}
	}

	private void ClearData()
	{
		lotteryList.Clear();
		ClearShowView();
		curLotteyId = -1;
	}

	private void RefreshUI()
	{
		RefreshScrollTab();
	}

	private void RefreshScrollTab()
	{
		monoData.scrollTab.Clear();
		monoData.scrollTab.SetSelectChangeCallback(ScrollTabChange);
		monoData.scrollTab.UpdateScrollView(lotteryList, defSel);
		monoData.scrollTab.SetSelect(defSel);
	}

	private void ScrollTabChange(int oldIndex, int newIndex)
	{
		defSel = newIndex;
		modelLottery.SetNewDot(lotteryList.get_Item(defSel));
		CreateShowView(lotteryList.get_Item(defSel), isPassive);
		RefreshResourcebar();
	}

	private void CreateShowView(int lotteryId, bool ispassive)
	{
		ClearShowView();
		isPassive = false;
		if (curLotteyId == lotteryId)
		{
			ispassive = false;
		}
		curLotteyId = lotteryId;
		LotteryMould lotteryMould = PbConfigManager.GetTables().TbLotteryMould.Get(lotteryId);
		if (lotteryMould == null)
		{
			return;
		}
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject(lotteryMould.ScreenId, monoData.transLottery);
		if (gameObject == null)
		{
			CSnapLogInstance.Error("!!! 致命异常 当前path不存在 id：" + lotteryMould.ScreenId);
			return;
		}
		gameObject.SetActive(value: true);
		showView = gameObject.GetComponent<LotteryItemBase>();
		int parentid = 0;
		foreach (LotteryCollectReward data in PbConfigManager.GetTables().TbLotteryCollectReward.DataList)
		{
			if (data.TargetIdList.Contains(lotteryId))
			{
				parentid = data.Id;
				break;
			}
		}
		if (Data != null && (LotteryMainParameterData)Data != null)
		{
			showView.SetItemID(lotteryId, ispassive, parentid, showModel: true);
		}
		else
		{
			showView.SetItemID(lotteryId, isPassive: false, parentid, showModel: true);
		}
	}

	private void ClearShowView()
	{
		if (showView != null)
		{
			AssetFacade4Lobby.DestroyGameObject(showView.gameObject);
			showView = null;
		}
	}

	private void RefreshResourcebar()
	{
		int num = lotteryList.get_Item(defSel);
		monoData.ComTitleBar.ClearResourceBar();
		List<LotteryCollectReward> dataList = PbConfigManager.GetTables().TbLotteryCollectReward.DataList;
		int key = 0;
		foreach (LotteryCollectReward item in dataList)
		{
			if (item.TargetIdList.Contains(num))
			{
				key = item.Id;
				break;
			}
		}
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(num);
		if (lotteryTable == null)
		{
			return;
		}
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(key);
		if (lotteryCollectReward.FirstGift.Count > 0)
		{
			int num2 = lotteryCollectReward.FirstGift.get_Item(0);
			if (ModelFacade4All.GetModel<ModelItem>().CheckIsEnough(num2, 1L))
			{
				monoData.ComTitleBar.SetResBarItemId(num2);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < lotteryTable.TicketCost.Length; i++)
		{
			hashSet.Add(lotteryTable.TicketCost[i][0]);
		}
		hashSet.Add(2);
		List<int> list = hashSet.ToList();
		for (int j = 0; j < list.Count; j++)
		{
			int itemID = list.get_Item(j);
			monoData.ComTitleBar.SetResBarItemId(itemID);
		}
		monoData.ComTitleBar.ResBarApply();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
