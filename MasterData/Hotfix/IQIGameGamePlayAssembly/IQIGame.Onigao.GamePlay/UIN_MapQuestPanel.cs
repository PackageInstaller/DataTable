using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapQuestPanel : UIBaseNode
{
	protected class UIB_UIN_MapQuestPanel
	{
		public ExText textTitle { get; protected set; }

		public GameObject canFailNode { get; protected set; }

		public ExText textDesc { get; protected set; }

		public GameObject questReward { get; protected set; }

		public ExButton buttonTrack { get; protected set; }

		public ExButton buttonStopTrack { get; protected set; }

		public ExButton btnTeleport { get; protected set; }

		public ExText textTargetTitle { get; protected set; }

		public GameObject mouldTarget { get; protected set; }

		public GameObject reward { get; protected set; }

		public ExImage imgRewardShow { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTitle", out var value);
			textTitle = value;
			__binding.TryGetVariableValue<GameObject>("canFailNode", out var value2);
			canFailNode = value2;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value3);
			textDesc = value3;
			__binding.TryGetVariableValue<GameObject>("questReward", out var value4);
			questReward = value4;
			__binding.TryGetVariableValue<ExButton>("buttonTrack", out var value5);
			buttonTrack = value5;
			__binding.TryGetVariableValue<ExButton>("buttonStopTrack", out var value6);
			buttonStopTrack = value6;
			__binding.TryGetVariableValue<ExButton>("btnTeleport", out var value7);
			btnTeleport = value7;
			__binding.TryGetVariableValue<ExText>("textTargetTitle", out var value8);
			textTargetTitle = value8;
			__binding.TryGetVariableValue<GameObject>("mouldTarget", out var value9);
			mouldTarget = value9;
			__binding.TryGetVariableValue<GameObject>("reward", out var value10);
			reward = value10;
			__binding.TryGetVariableValue<ExImage>("imgRewardShow", out var value11);
			imgRewardShow = value11;
		}
	}

	private int _regionCid;

	private MapUIEntityData _entityData;

	private int _questCid;

	private List<MapUIEntityData> _allEntityDataList;

	private ListScrollAdapter<UIN_MapQuestTarget> _questTargetList;

	private ListScrollAdapter<UIN_MapQuestRewardItem> _questRewardList;

	private List<int> _showQuestRewards = ListPool<int>.Get();

	private readonly List<int> _targetQuestCids = new List<int>();

	protected UIB_UIN_MapQuestPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapQuestPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_questTargetList = InitListScroll<UIN_MapQuestTarget>(ui.mouldTarget, OnRefreshQuestTarget);
		_questRewardList = InitListScroll<UIN_MapQuestRewardItem>(ui.questReward, OnRefreshQuestRewardItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnTeleport.onClick.AddListener(OnClickBtnTeleport);
		ui.buttonTrack.onClick.AddListener(OnClickButtonTrack);
		ui.buttonStopTrack.onClick.AddListener(OnClickButtonStopTrack);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.QuestTrackUpdate, OnQuestDataChanged);
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestStateChange);
		uiMsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, OnQuestAdd);
		uiMsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommit);
		uiMsgDispatcher.AddListener(MsgEventType.QuestGiveUp, OnQuestDataChanged);
		uiMsgDispatcher.AddListener<int, int>(MsgEventType.TrackEntityChanged, OnTrackEntityChanged);
	}

	protected override void OnDispose()
	{
		_targetQuestCids.Clear();
		if (_showQuestRewards != null)
		{
			ListPool<int>.Put(_showQuestRewards);
		}
		_showQuestRewards = null;
	}

	public void Show(int regionCid, MapUIEntityData entityData, int questCid, List<MapUIEntityData> entityDataList)
	{
		Show();
		_regionCid = regionCid;
		_entityData = entityData;
		_questCid = questCid;
		_allEntityDataList = entityDataList;
		CfgQuest cfgQuest = TableCenter.quest.Get(_questCid);
		ui.textTitle.text = cfgQuest.Name;
		ui.canFailNode.SetActive(cfgQuest.CanFail);
		ui.textDesc.text = cfgQuest.Description;
		ui.textTargetTitle.text = APIUIMap.GetMapQuestTitle(cfgQuest.Type);
		bool flag = APIUIMap.TryGetQuestRewardShowImgPath(cfgQuest.RewardShowType, out var path);
		ui.imgRewardShow.SetActive(flag);
		if (flag)
		{
			SetImageSprite(ui.imgRewardShow, path);
		}
		RefreshQuestTargets();
		CfgRewardUtil.FillValidRewardPairs(cfgQuest?.Reward, _showQuestRewards);
		int num = _showQuestRewards.Count / 2;
		ui.reward.SetActive(num > 0);
		_questRewardList.RefillCells(num);
		ui.btnTeleport.gameObject.SetActive(entityData.isCheckPoint);
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		RefreshTrackButtons(curSceneArea?.curRegionCid ?? 0, (curSceneArea?.GetTrackingEntity()?.id).GetValueOrDefault());
	}

	private void RefreshQuestTargets()
	{
		_targetQuestCids.Clear();
		Singleton<QuestModule>.Instance.GetProcessingChildQuest(_questCid, _targetQuestCids, out var lastIfNoResult);
		if (_targetQuestCids.Count == 0 && lastIfNoResult != 0)
		{
			_targetQuestCids.Add(lastIfNoResult);
		}
		ui.textTargetTitle.gameObject.SetActive(_targetQuestCids.Count > 0);
		_questTargetList.RefillCells(_targetQuestCids.Count);
	}

	private void OnRefreshQuestTarget(UIN_MapQuestTarget cell, int index)
	{
		if (index < 0 || index >= _targetQuestCids.Count)
		{
			cell.Hide();
		}
		else
		{
			cell.Show(_targetQuestCids.get_Item(index));
		}
	}

	private void OnQuestDataChanged()
	{
		RefreshQuestTargets();
	}

	private void OnQuestStateChange(QuestPOD questPOD)
	{
		if (questPOD.cid == _questCid)
		{
			RefreshQuestTargets();
		}
	}

	private void OnQuestAdd(List<QuestPOD> questList)
	{
		RefreshQuestTargets();
	}

	private void OnQuestCommit(List<int> questCids)
	{
		RefreshQuestTargets();
	}

	private void OnRefreshQuestRewardItem(UIN_MapQuestRewardItem cell, int index)
	{
		int itemCid = _showQuestRewards.get_Item(index * 2);
		int itemNum = _showQuestRewards.get_Item(index * 2 + 1);
		cell.Show(itemCid, itemNum);
	}

	private void RefreshTrackButtons(int playerRegionCid, int trackingEntityId)
	{
		bool flag = _regionCid == playerRegionCid && _entityData.entityId == trackingEntityId;
		ui.buttonTrack.gameObject.SetActive((!_entityData.isCheckPoint || !_entityData.isCheckPointActive) && !flag);
		ui.buttonStopTrack.gameObject.SetActive(flag);
	}

	private void OnClickButtonTrack()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10020))
		{
			UIMapUtil.Track(_entityData, _regionCid, _allEntityDataList).Forget();
		}
	}

	private void OnClickButtonStopTrack()
	{
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		if (curSceneArea != null && _regionCid == curSceneArea.curRegionCid)
		{
			curSceneArea.MarkTrackingEntity(0);
		}
	}

	private void OnTrackEntityChanged(int playerRegionCid, int entityId)
	{
		if (_entityData != null)
		{
			RefreshTrackButtons(playerRegionCid, entityId);
		}
	}

	private void OnClickBtnTeleport()
	{
		if (!_entityData.isCheckPointActive)
		{
			NoticeModule.ShowNotice(500013).Forget();
		}
		else
		{
			NoticeModule.ShowNotice(500001, OnConfirmTeleport);
		}
	}

	private void OnConfirmTeleport()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10020) && TableCenter.regionInstance.Get(_regionCid) != null)
		{
			GameScenePlayUtil.TeleportInGame(_regionCid, _entityData.entityMcid).Forget();
		}
	}
}
