using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestPanel : UIBaseNode
{
	protected class UIB_UIN_QuestPanel
	{
		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject panelInfo { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textLocation { get; protected set; }

		public ExText textDesc { get; protected set; }

		public ExButton btnSubmit { get; protected set; }

		public GameObject empty { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnTrack { get; protected set; }

		public ExButton btnCacelTrack { get; protected set; }

		public GameObject location { get; protected set; }

		public GameObject locationValue { get; protected set; }

		public ExLoopHorizontalScrollRect rewardGrid { get; protected set; }

		public GameObject questPanel { get; protected set; }

		public GameObject canFailNode { get; protected set; }

		public ExButton btnReset { get; protected set; }

		public GameObject tag_Warning { get; protected set; }

		public GameObject text_Warning { get; protected set; }

		public GameObject target { get; protected set; }

		public ExText textTitle { get; protected set; }

		public GameObject rewardTitle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value);
			loopVerticalScrollRect = value;
			__binding.TryGetVariableValue<GameObject>("panelInfo", out var value2);
			panelInfo = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textLocation", out var value4);
			textLocation = value4;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value5);
			textDesc = value5;
			__binding.TryGetVariableValue<ExButton>("btnSubmit", out var value6);
			btnSubmit = value6;
			__binding.TryGetVariableValue<GameObject>("empty", out var value7);
			empty = value7;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value8);
			costMoney = value8;
			__binding.TryGetVariableValue<ExButton>("btnTrack", out var value9);
			btnTrack = value9;
			__binding.TryGetVariableValue<ExButton>("btnCacelTrack", out var value10);
			btnCacelTrack = value10;
			__binding.TryGetVariableValue<GameObject>("location", out var value11);
			location = value11;
			__binding.TryGetVariableValue<GameObject>("locationValue", out var value12);
			locationValue = value12;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("rewardGrid", out var value13);
			rewardGrid = value13;
			__binding.TryGetVariableValue<GameObject>("questPanel", out var value14);
			questPanel = value14;
			__binding.TryGetVariableValue<GameObject>("canFailNode", out var value15);
			canFailNode = value15;
			__binding.TryGetVariableValue<ExButton>("btnReset", out var value16);
			btnReset = value16;
			__binding.TryGetVariableValue<GameObject>("tag_Warning", out var value17);
			tag_Warning = value17;
			__binding.TryGetVariableValue<GameObject>("text_Warning", out var value18);
			text_Warning = value18;
			__binding.TryGetVariableValue<GameObject>("target", out var value19);
			target = value19;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value20);
			textTitle = value20;
			__binding.TryGetVariableValue<GameObject>("rewardTitle", out var value21);
			rewardTitle = value21;
		}
	}

	private LoopScrollAdapter<UIN_OneItem> questRewards;

	private LoopScrollAdapter<UIN_QuestTypeCell> _questTypeCells;

	private ListScrollAdapter<UIN_QuestTarget> _questTarget;

	private UIN_CostMoney costMoney;

	private CfgQuest selectedQuestData;

	private List<int> selectedQuestDataTargets = ListPool<int>.Get();

	private List<int> selectedQuestDataRewards = ListPool<int>.Get();

	private List<QuestType> _showQuestTypes = new List<QuestType>();

	private Dictionary<QuestType, List<int>> _questDataByType = new Dictionary<QuestType, List<int>>();

	private int _selectedQuestCidForRefresh;

	private int _toQuestCid;

	private QuestType _toQuestType;

	private bool _isRequesting;

	protected UIB_UIN_QuestPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_questTypeCells = InitLoopScroll<UIN_QuestTypeCell>(ui.loopVerticalScrollRect, OnQuestTypeCellChanged);
		questRewards = InitLoopScroll<UIN_OneItem>(ui.rewardGrid, OnRewardChanged);
		_questTarget = InitListScroll<UIN_QuestTarget>(ui.target, OnQuestTargetChanged);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		SetEmptyActive(emptyActive: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_toQuestCid = 0;
		_toQuestType = QuestType.None;
		_selectedQuestCidForRefresh = 0;
	}

	protected override void AddUGUIListener()
	{
		ui.btnSubmit.onClick.AddListener(OnClickBtnSubmit);
		ui.btnReset.onClick.AddListener(OnClickBtnReset);
		ui.btnTrack.onClick.AddListener(OnClickBtnTrack);
		ui.btnCacelTrack.onClick.AddListener(OnClickBtnCancelTrack);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.QuestTrackUpdate, OnQuestStartTrack);
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestStateChange);
		uiMsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, OnQuestAdd);
		uiMsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommit);
		uiMsgDispatcher.AddListener(MsgEventType.QuestGiveUp, OnQuestGiveUp);
	}

	protected override void OnDispose()
	{
		selectedQuestData = null;
		_questTarget = null;
		if (selectedQuestDataTargets != null)
		{
			ListPool<int>.Put(selectedQuestDataTargets);
		}
		selectedQuestDataTargets = null;
		if (selectedQuestDataRewards != null)
		{
			ListPool<int>.Put(selectedQuestDataRewards);
		}
		selectedQuestDataRewards = null;
		_showQuestTypes.Clear();
		_questDataByType.Clear();
	}

	public void Show(int toQuestCid, QuestType toQuestType = QuestType.None)
	{
		_toQuestCid = toQuestCid;
		_toQuestType = toQuestType;
		Show();
		ShowList(toQuestCid, toQuestType);
	}

	private void OnQuestStartTrack()
	{
		RefreshQuestList();
	}

	private void OnQuestStateChange(QuestPOD questPOD)
	{
		RefreshQuestList();
	}

	private void OnQuestAdd(List<QuestPOD> questList)
	{
		RefreshQuestList();
	}

	private void OnQuestCommit(List<int> questCids)
	{
		RefreshQuestList();
	}

	private void OnQuestGiveUp()
	{
		RefreshQuestList();
	}

	private void SetEmptyActive(bool emptyActive)
	{
		ui.empty.SetActive(emptyActive);
		ui.panelInfo.SetActive(!emptyActive);
	}

	private void ShowList(int toQuestCid, QuestType toQuestType)
	{
		InitDataList();
		int selectedTypeIndex = GetSelectedTypeIndex(toQuestCid, toQuestType, out var selectedQuestCid);
		_selectedQuestCidForRefresh = selectedQuestCid;
		_questTypeCells.RefillCells(_showQuestTypes.Count, selectedTypeIndex);
		SetEmptyActive(_showQuestTypes.Count == 0);
		if (selectedQuestCid > 0)
		{
			bool showWaring = QuestModule.IsYeild2HigherPriorityLayer(selectedQuestCid);
			ShowDetails(TableCenter.quest.Get(selectedQuestCid), showWaring);
		}
		_toQuestCid = 0;
		_toQuestType = QuestType.None;
		_selectedQuestCidForRefresh = 0;
		if (_showQuestTypes.Count == 0)
		{
			selectedQuestData = null;
			SetWarningActive(isActive: false);
		}
	}

	private int GetSelectedTypeIndex(int questCid, QuestType questType, out int selectedQuestCid)
	{
		selectedQuestCid = 0;
		if (_showQuestTypes.Count == 0)
		{
			return 0;
		}
		if (questCid > 0)
		{
			for (int i = 0; i < _showQuestTypes.Count; i++)
			{
				QuestType key = _showQuestTypes.get_Item(i);
				if (_questDataByType.get_Item(key).Contains(questCid))
				{
					selectedQuestCid = questCid;
					return i;
				}
			}
		}
		if (questType != QuestType.None)
		{
			int num = _showQuestTypes.IndexOf(questType);
			if (num >= 0)
			{
				selectedQuestCid = _questDataByType.get_Item(questType).get_Item(0);
				return num;
			}
		}
		selectedQuestCid = _questDataByType.get_Item(_showQuestTypes.get_Item(0)).get_Item(0);
		return 0;
	}

	private void AddOneData(int cid, bool isCommited = false)
	{
		CfgQuest cfgQuest = TableCenter.quest.Get(cid);
		if (cfgQuest != null && !cfgQuest.IsHide && (!isCommited || cfgQuest.CommitedIsShow) && Singleton<QuestModule>.Instance.GetParent(cfgQuest.Id) <= 0 && APIUIQuest.ShowQuestType.Contains(cfgQuest.Type))
		{
			if (!_questDataByType.TryGetValue(cfgQuest.Type, out var value))
			{
				value = new List<int>();
				_questDataByType.Add(cfgQuest.Type, value);
			}
			if (!value.Contains(cid))
			{
				value.Add(cid);
			}
		}
	}

	private void InitDataList()
	{
		_showQuestTypes.Clear();
		_questDataByType.Clear();
		QuestModuleData quest = GameDataCenter.PlayerData.quest;
		if (quest == null)
		{
			return;
		}
		foreach (QuestData currentQuest in quest.currentQuests)
		{
			AddOneData(currentQuest.cid);
		}
		foreach (int committedQuest in quest.committedQuests)
		{
			AddOneData(committedQuest, isCommited: true);
		}
		foreach (QuestType item in APIUIQuest.ShowQuestType)
		{
			if (_questDataByType.TryGetValue(item, out var value) && value.Count != 0)
			{
				if (value.Count > 1)
				{
					value.Sort(SortDataList);
				}
				_showQuestTypes.Add(item);
			}
		}
	}

	private int SortDataList(int qcid1, int qcid2)
	{
		bool flag = Singleton<QuestModule>.Instance.IsTrackingQuest(qcid1);
		bool flag2 = Singleton<QuestModule>.Instance.IsTrackingQuest(qcid2);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(qcid1);
		QuestStatusAll questStatus2 = Singleton<QuestModule>.Instance.GetQuestStatus(qcid2);
		bool flag3 = questStatus == QuestStatusAll.Finished;
		bool flag4 = questStatus2 == QuestStatusAll.Finished;
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		bool flag5 = questStatus == QuestStatusAll.Committed;
		bool flag6 = questStatus2 == QuestStatusAll.Committed;
		if (flag5 != flag6)
		{
			if (!flag5)
			{
				return -1;
			}
			return 1;
		}
		CfgQuest cfgQuest = TableCenter.quest.Get(qcid1);
		CfgQuest cfgQuest2 = TableCenter.quest.Get(qcid2);
		if (cfgQuest.SortOrder != cfgQuest2.SortOrder)
		{
			if (cfgQuest.SortOrder >= cfgQuest2.SortOrder)
			{
				return 1;
			}
			return -1;
		}
		if (qcid1 <= qcid2)
		{
			return 1;
		}
		return -1;
	}

	private void OnQuestTypeCellChanged(UIN_QuestTypeCell cell, int index)
	{
		QuestType questType = _showQuestTypes.get_Item(index);
		List<int> list = _questDataByType.get_Item(questType);
		int selectedQuestIndex = -1;
		if (_selectedQuestCidForRefresh > 0)
		{
			selectedQuestIndex = list.IndexOf(_selectedQuestCidForRefresh);
		}
		cell.Show(questType, list, selectedQuestIndex, OnQuestCellSelected);
	}

	private void OnQuestCellSelected(int questCid, bool showWaring)
	{
		CfgQuest cfgSelectedQuest = TableCenter.quest.Get(questCid);
		ShowDetails(cfgSelectedQuest, showWaring);
	}

	private void ShowDetails(CfgQuest cfgSelectedQuest, bool showWaring)
	{
		selectedQuestData = null;
		selectedQuestDataTargets.Clear();
		if (cfgSelectedQuest == null)
		{
			ShowDetailsRewards();
			SetWarningActive(isActive: false);
			return;
		}
		selectedQuestData = cfgSelectedQuest;
		ui.textName.text = cfgSelectedQuest.Name;
		ui.textDesc.text = cfgSelectedQuest.Description;
		ReInitDetailTargets();
		ShowDetailsTarget();
		ShowDetailsLocationMap();
		ShowDetailsRewards();
		ShowDetailsCostMoney();
		RefreshMultiFunctionBtn();
		ShowDetailsBtnTrack();
		ShowDetailsBtnCancelTrack();
		ui.canFailNode.SetActive(cfgSelectedQuest.CanFail);
		SetWarningActive(showWaring);
		ui.textTitle.text = APIUIQuest.GetQuestTitle(cfgSelectedQuest.TargetType);
	}

	private void SetWarningActive(bool isActive)
	{
		ui.tag_Warning.SetActive(isActive);
		ui.text_Warning.SetActive(isActive);
	}

	private void ReInitDetailTargets()
	{
		if (selectedQuestData.ChildQuests.Count == 0)
		{
			selectedQuestDataTargets.Add(selectedQuestData.Id);
			return;
		}
		QuestProcessMode processMode = selectedQuestData.GetProcessMode();
		for (int i = 0; i < selectedQuestData.ChildQuests.Count; i++)
		{
			int num = selectedQuestData.ChildQuests.get_Item(i);
			QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(num);
			switch (processMode)
			{
			case QuestProcessMode.Serial:
				if (questStatus != QuestStatusAll.NotYetAccepted)
				{
					selectedQuestDataTargets.Add(num);
				}
				break;
			case QuestProcessMode.Parallel:
				if (questStatus != QuestStatusAll.Failed && questStatus != QuestStatusAll.GivenUp)
				{
					selectedQuestDataTargets.Add(num);
				}
				break;
			}
		}
		if (processMode != QuestProcessMode.Serial || selectedQuestDataTargets.Count != 0)
		{
			return;
		}
		int num2 = 0;
		for (int j = 0; j < selectedQuestData.ChildQuests.Count; j++)
		{
			int num3 = selectedQuestData.ChildQuests.get_Item(j);
			if (Singleton<QuestModule>.Instance.GetQuestStatus(num3) != QuestStatusAll.NotYetAccepted)
			{
				num2 = num3;
			}
		}
		if (num2 != 0)
		{
			selectedQuestDataTargets.Add(num2);
		}
	}

	private void ShowDetailsTarget()
	{
		if (_questTarget != null)
		{
			_questTarget.RefillCells(selectedQuestDataTargets.Count);
		}
	}

	private void OnQuestTargetChanged(UIN_QuestTarget item, int index)
	{
		if (selectedQuestDataTargets == null || index < 0 || index >= selectedQuestDataTargets.Count)
		{
			item.Hide();
		}
		else
		{
			item.Show(selectedQuestDataTargets.get_Item(index));
		}
	}

	private void ShowDetailsLocationMap()
	{
		bool flag = selectedQuestData.TargetRegion > 0;
		if (flag)
		{
			CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(selectedQuestData.TargetRegion);
			flag = cfgRegionInstance != null;
			if (flag)
			{
				ui.textLocation.text = cfgRegionInstance.Name;
			}
		}
		ui.location.SetActive(flag);
		ui.locationValue.SetActive(flag);
	}

	private void ShowDetailsRewards()
	{
		CfgRewardUtil.FillValidRewardPairs(selectedQuestData?.Reward, selectedQuestDataRewards);
		int num = selectedQuestDataRewards.Count / 2;
		ui.rewardGrid.gameObject.SetActive(num > 0);
		ui.rewardTitle.SetActive(num > 0);
		questRewards.RefillCells(num);
	}

	private void ShowDetailsCostMoney()
	{
		if (Singleton<QuestModule>.Instance.GetQuestStatus(selectedQuestData.Id) != QuestStatusAll.Finished || selectedQuestData.CommitCostItem.Count == 0)
		{
			costMoney.Hide();
		}
		else
		{
			costMoney.Show(selectedQuestData.CommitCostItem.get_Item(0), selectedQuestData.CommitCostItem.get_Item(1));
		}
	}

	private void RefreshMultiFunctionBtn()
	{
		QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(selectedQuestData.Id);
		ui.btnSubmit.SetActive(questStatus == QuestStatusAll.Finished);
		ui.btnReset.SetActive(questStatus == QuestStatusAll.Failed);
		ui.btnSubmit.interactable = !_isRequesting;
		ui.btnReset.interactable = !_isRequesting;
	}

	private void ShowDetailsBtnTrack()
	{
		QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(selectedQuestData.Id);
		bool active = (questStatus == QuestStatusAll.Accepted || questStatus == QuestStatusAll.Failed) && selectedQuestData.IsTraceable && !Singleton<QuestModule>.Instance.IsTrackingQuest(selectedQuestData.Id);
		ui.btnTrack.SetActive(active);
		ui.btnTrack.interactable = !_isRequesting;
	}

	private void ShowDetailsBtnCancelTrack()
	{
		bool active = Singleton<QuestModule>.Instance.IsTrackingQuest(selectedQuestData.Id);
		ui.btnCacelTrack.SetActive(active);
		ui.btnCacelTrack.interactable = !_isRequesting;
	}

	private void OnRewardChanged(UIN_OneItem item, int index)
	{
		List<int> list = selectedQuestDataRewards;
		int num = index * 2;
		if (list == null || num < 0 || num + 1 >= list.Count)
		{
			item.Hide();
		}
		else
		{
			item.Show(list.get_Item(num), list.get_Item(num + 1));
		}
	}

	private void OnClickBtnSubmit()
	{
		if (!_isRequesting && selectedQuestData != null && costMoney.CheckIsEnough())
		{
			SetRequesting(requesting: true);
			SendCommitQuests(selectedQuestData.Id, isBatch: false).Forget();
		}
	}

	private void OnClickBtnReset()
	{
		if (GameScenePlayUtil.CheckSpeUIOperation() && selectedQuestData != null && selectedQuestData.Id > 0 && Singleton<QuestModule>.Instance.GetQuestStatus(selectedQuestData.Id) == QuestStatusAll.Failed)
		{
			Singleton<QuestModule>.Instance.TeleportAndRetryQuest(selectedQuestData.Id);
		}
	}

	private void GoToMap(int questCid)
	{
		if (questCid > 0)
		{
			UIMapUtil.OpenMapByQuest(questCid);
		}
	}

	private async UniTaskVoid SendCommitQuests(int cid, bool isBatch)
	{
		List<int> list = ListPool<int>.Get();
		try
		{
			list.Add(cid);
			if ((await QuestModule.NetCore.CS_commitQuest(list, isBatch)).IsSuccess && !isDisposed && isActive)
			{
				int commintCid = ((!isBatch) ? cid : 0);
				RefreshAfterCommitResponse(commintCid);
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ListPool<int>.Put(list);
			SetRequesting(requesting: false);
		}
	}

	private void RefreshAfterCommitResponse(int commintCid)
	{
		RefreshQuestList();
	}

	private void OnClickBtnTrack()
	{
		if (!_isRequesting && selectedQuestData != null)
		{
			SetRequesting(requesting: true);
			SendTrackQuest(selectedQuestData.Id, isAdd: true).Forget();
		}
	}

	private async UniTaskVoid SendTrackQuest(int questCid, bool isAdd)
	{
		try
		{
			if (await Singleton<QuestModule>.Instance.CheckAndSetTrackQuest(questCid, isAdd) == QuestTrackResultType.Success && !isDisposed && isActive)
			{
				RefreshAfterTrackResponse();
				if (isAdd)
				{
					GoToMap(questCid);
				}
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			SetRequesting(requesting: false);
		}
	}

	private void RefreshAfterTrackResponse()
	{
		RefreshQuestList();
	}

	private void OnClickBtnCancelTrack()
	{
		if (!_isRequesting && selectedQuestData != null)
		{
			SetRequesting(requesting: true);
			SendTrackQuest(selectedQuestData.Id, isAdd: false).Forget();
		}
	}

	private void SetRequesting(bool requesting)
	{
		_isRequesting = requesting;
		if (!isDisposed && ui != null)
		{
			ui.btnSubmit.interactable = !requesting;
			ui.btnReset.interactable = !requesting;
			ui.btnTrack.interactable = !requesting;
			ui.btnCacelTrack.interactable = !requesting;
		}
	}

	private void RefreshQuestList()
	{
		int toQuestCid = selectedQuestData?.Id ?? 0;
		QuestType toQuestType = selectedQuestData?.Type ?? QuestType.None;
		ShowList(toQuestCid, toQuestType);
	}
}
