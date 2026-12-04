#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryMainWindowController : AWindowController
{
	private const string BEACHITEMPATH = "LotteryBeachItem";

	private MonoLotteryMainWindowController monoData;

	private ModelLottery _modelLottery;

	private List<int> _lotteryList;

	private int _curLotteryID;

	private int _curLotteryGrpID;

	private LotteryItemBase _lotteryItem;

	private int defselelct_child = 1;

	private int defselelct_parent;

	private Dictionary<int, bool> showDic = new Dictionary<int, bool>();

	private Dictionary<int, List<int>> msgDic = new Dictionary<int, List<int>>();

	private List<LotteryShowStruct> showList = new List<LotteryShowStruct>();

	private int _curShowChildId;

	protected override void OnOpen()
	{
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		RoleDetailsGoController.Instance.ClearAll();
		if (Data != null)
		{
			int id = ((LotteryMainParameterData)Data).id;
			if (id <= 0)
			{
				_curLotteryID = 0;
			}
			else
			{
				_curLotteryID = id;
			}
		}
		_modelLottery.CheckLotteryOpen();
		_lotteryList = _modelLottery.GetOpenLotteryList();
		_lotteryList.Sort(_modelLottery.Sort);
		if (_lotteryList.Count == 0)
		{
			int lastLotteryOpen = _modelLottery.GetLastLotteryOpen();
			if (lastLotteryOpen <= 0)
			{
				CSnapLogInstance.Error("!!! 致命 当前没有开启的转盘 同时保底失效");
				return;
			}
			_lotteryList.Add(lastLotteryOpen);
		}
		Signals.Get<LotteryRefreshResources>().AddListener(RefreshResourcebar);
		Signals.Get<LotteryRefreshTab>().AddListener(RefreshTab);
	}

	protected override void OnClose()
	{
		ClearData();
		if (_curLotteryID > 0)
		{
			_modelLottery.SetNewDot(_curLotteryID);
		}
		Signals.Get<LotteryRefreshResources>().RemoveListener(RefreshResourcebar);
		Signals.Get<LotteryRefreshTab>().RemoveListener(RefreshTab);
	}

	protected override void OnReset()
	{
		GetCollectionReward();
		RefreshScrollTab();
		if (defselelct_parent == -1)
		{
			defselelct_parent = 0;
			defselelct_child = 1;
		}
		ScrollTabChange2(-1, defselelct_parent);
		monoData.scrollTab.ScrollTo(defselelct_parent + defselelct_child);
		monoData.scrollTab.SetSelect(defselelct_parent + defselelct_child);
	}

	private void GetCollectionReward()
	{
		foreach (LotteryCollectReward data in PbConfigManager.GetTables().TbLotteryCollectReward.DataList)
		{
			foreach (int targetId in data.TargetIdList)
			{
				if (_modelLottery.CheckLotteryIsOpen(targetId))
				{
					_modelLottery.SetCollectRewardDotCount(data.Id);
				}
			}
			if (data.TargetIdList.Count <= 1)
			{
				continue;
			}
			List<int> list = new List<int>();
			foreach (int targetId2 in data.TargetIdList)
			{
				if (_lotteryList.Contains(targetId2))
				{
					list.Add(targetId2);
				}
			}
			if (list.Count > 0)
			{
				if (_curShowChildId == data.Id)
				{
					showDic.Add(data.Id, value: true);
				}
				else
				{
					showDic.Add(data.Id, value: false);
				}
				msgDic.Add(data.Id, list);
			}
		}
	}

	private void ClearData()
	{
		showDic.Clear();
		msgDic.Clear();
		showList.Clear();
		_curLotteryID = 0;
		ClearShowView();
	}

	private void RefreshTab(int lotteryID)
	{
		int num = -1;
		for (int i = 0; i < showList.Count; i++)
		{
			if (showList.get_Item(i).LotteryID == lotteryID)
			{
				num = i;
				break;
			}
		}
		if (num > 0)
		{
			monoData.scrollTab.SetSelect(num);
		}
	}

	private void RefreshScrollTab()
	{
		showList.Clear();
		foreach (KeyValuePair<int, bool> item in showDic)
		{
			showList.Add(new LotteryShowStruct(isparent: true, item.Key, -1));
			if (!item.Value)
			{
				continue;
			}
			foreach (int item2 in msgDic.get_Item(item.Key))
			{
				showList.Add(new LotteryShowStruct(isparent: false, item.Key, item2));
			}
		}
		monoData.scrollTab.Clear();
		defselelct_parent = showList.FindIndex((LotteryShowStruct testItem) => testItem.LotteryCollectRewardID == _curShowChildId);
		monoData.scrollTab.UpdateScrollView(showList, defselelct_parent);
		monoData.scrollTab.SetSelectChangeCallback(ScrollTabChange2);
	}

	private void ScrollTabChange2(int oldIndex, int newIndex)
	{
		if (oldIndex > -1)
		{
			_modelLottery.SetNewDot(_curLotteryID);
		}
		if (newIndex < 0)
		{
			return;
		}
		LotteryShowStruct lotteryShowStruct = showList.get_Item(newIndex);
		if (lotteryShowStruct.isParent)
		{
			if (!showDic.get_Item(lotteryShowStruct.LotteryCollectRewardID))
			{
				showDic.set_Item(lotteryShowStruct.LotteryCollectRewardID, true);
				if (showDic.ContainsKey(_curShowChildId))
				{
					showDic.set_Item(_curShowChildId, false);
				}
				_curShowChildId = lotteryShowStruct.LotteryCollectRewardID;
				RefreshScrollTab();
				ClearShowView();
			}
		}
		else
		{
			_curLotteryID = lotteryShowStruct.LotteryID;
			_curLotteryGrpID = lotteryShowStruct.LotteryCollectRewardID;
			bool isPassive = oldIndex == -1 && Data == null;
			defselelct_child = newIndex - defselelct_parent;
			RefreshUI(isPassive);
		}
	}

	private void RefreshUI(bool isPassive)
	{
		RefreshResourcebar();
		if (_lotteryItem == null || _lotteryItem.curLotteryID != _curLotteryID)
		{
			ClearShowView();
			_lotteryItem = GetShowView();
		}
		_lotteryItem.SetParentID(_curLotteryGrpID);
		_lotteryItem.SetItemID(_curLotteryID, isPassive, _curShowChildId);
	}

	private void RefreshResourcebar()
	{
		monoData.ComTitleBar.ClearResourceBar();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_curLotteryID);
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(_curLotteryGrpID);
		if (lotteryCollectReward.FirstGift.Count > 0)
		{
			int num = lotteryCollectReward.FirstGift.get_Item(0);
			if (ModelFacade4All.GetModel<ModelItem>().CheckIsEnough(num, 1L))
			{
				monoData.ComTitleBar.SetResBarItemId(num);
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

	private void ClearShowView()
	{
		if (_lotteryItem != null)
		{
			AssetFacade4Lobby.DestroyGameObject(_lotteryItem.gameObject);
			_lotteryItem = null;
		}
	}

	private LotteryItemBase GetShowView()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_curLotteryID);
		if (lotteryTable == null)
		{
			CSnapLogInstance.Error("!!! 致命异常 当前id配置不存在 id：" + _curLotteryID);
			return null;
		}
		string empty = string.Empty;
		if (string.IsNullOrEmpty(lotteryTable.Prefab))
		{
			CSnapLogInstance.Error("!!! 致命异常 当前Prefab配置不存在 id：" + _curLotteryID);
			empty = "LotteryBeachItem";
		}
		else
		{
			empty = lotteryTable.Prefab;
		}
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject(empty, monoData.transLottery);
		if (gameObject == null)
		{
			CSnapLogInstance.Error("!!! 致命异常 当前path不存在 id：" + empty);
			return null;
		}
		gameObject.SetActive(value: true);
		LotteryItemBase component = gameObject.GetComponent<LotteryItemBase>();
		if (component == null)
		{
			CSnapLogInstance.Error("!!! 致命异常 当前go不存在LotteryItemBase ");
			return null;
		}
		return component;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
