using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapEntityInfoPanel : UIBaseNode
{
	protected class UIB_UIN_MapEntityInfoPanel
	{
		public ExImage npcIcon { get; protected set; }

		public ExText textNpcName { get; protected set; }

		public ExText textNpcDesc { get; protected set; }

		public GameObject questTarget { get; protected set; }

		public GameObject offeredQuest { get; protected set; }

		public ExButton btnTeleport { get; protected set; }

		public ExButton buttonTrack { get; protected set; }

		public ExButton buttonStopTrack { get; protected set; }

		public GameObject questTargetPanel { get; protected set; }

		public GameObject offeredQuestPanel { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("npcIcon", out var value);
			npcIcon = value;
			__binding.TryGetVariableValue<ExText>("textNpcName", out var value2);
			textNpcName = value2;
			__binding.TryGetVariableValue<ExText>("textNpcDesc", out var value3);
			textNpcDesc = value3;
			__binding.TryGetVariableValue<GameObject>("questTarget", out var value4);
			questTarget = value4;
			__binding.TryGetVariableValue<GameObject>("offeredQuest", out var value5);
			offeredQuest = value5;
			__binding.TryGetVariableValue<ExButton>("btnTeleport", out var value6);
			btnTeleport = value6;
			__binding.TryGetVariableValue<ExButton>("buttonTrack", out var value7);
			buttonTrack = value7;
			__binding.TryGetVariableValue<ExButton>("buttonStopTrack", out var value8);
			buttonStopTrack = value8;
			__binding.TryGetVariableValue<GameObject>("questTargetPanel", out var value9);
			questTargetPanel = value9;
			__binding.TryGetVariableValue<GameObject>("offeredQuestPanel", out var value10);
			offeredQuestPanel = value10;
		}
	}

	private int _regionCid;

	public MapUIEntityData _entityData;

	private List<MapUIEntityData> _allEntityDataList;

	private ListScrollAdapter<UIN_MapEntityQuestItem> _questTargetList;

	private ListScrollAdapter<UIN_MapEntityQuestShowItem> _offeredQuestList;

	private List<int> _questsRefer2Entity = new List<int>();

	private Action<int> _onClickQuestItem;

	private HashSet<int> _tempMainQuestSet = new HashSet<int>();

	protected UIB_UIN_MapEntityInfoPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action<MapUIEntityData, int> onClickQuestItem;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapEntityInfoPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_questTargetList = InitListScroll<UIN_MapEntityQuestItem>(ui.questTarget, OnUpdateQuestRefer2Entity);
		_offeredQuestList = InitListScroll<UIN_MapEntityQuestShowItem>(ui.offeredQuest, OnUpdateOfferedQuest);
		_onClickQuestItem = OnClickQuestItem;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_allEntityDataList = null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnTeleport.onClick.AddListener(OnClickBtnTeleport);
		ui.buttonTrack.onClick.AddListener(OnClickButtonTrack);
		ui.buttonStopTrack.onClick.AddListener(OnClickButtonStopTrack);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int, int>(MsgEventType.TrackEntityChanged, OnTrackEntityChanged);
	}

	protected override void OnDispose()
	{
		onClickQuestItem = null;
	}

	public void Show(int regionCid, MapUIEntityData entity, List<MapUIEntityData> entityDataList)
	{
		Show();
		_regionCid = regionCid;
		_entityData = entity;
		_allEntityDataList = entityDataList;
		CfgMapUiEntity cfgMapUiEntity = TableCenter.mapUiEntity.Get(_entityData.mapUIEntityCid);
		ui.npcIcon.gameObject.SetActive(!string.IsNullOrEmpty(cfgMapUiEntity.HeadIcon));
		if (!string.IsNullOrEmpty(cfgMapUiEntity.HeadIcon))
		{
			SetImageSprite(ui.npcIcon, cfgMapUiEntity.HeadIcon_fullPath);
		}
		ui.textNpcName.text = cfgMapUiEntity.Name;
		ui.textNpcDesc.text = cfgMapUiEntity.Describe;
		_questsRefer2Entity.Clear();
		_tempMainQuestSet.Clear();
		foreach (int key in GameDataCenter.PlayerData.quest.currentQuests.keys)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(key);
			if (cfgQuest.TargetRegion != _regionCid)
			{
				continue;
			}
			bool flag = false;
			foreach (int item2 in cfgQuest.TargetShowEntity)
			{
				if (item2 == _entityData.entityMcid)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				int item = key;
				if (TableCenter.quest.child2ParentMap.TryGetValue(key, out var value))
				{
					item = value;
				}
				_tempMainQuestSet.Add(item);
			}
		}
		_questsRefer2Entity.AddRange(_tempMainQuestSet);
		_tempMainQuestSet.Clear();
		_questTargetList.RefillCells(_questsRefer2Entity.Count);
		ui.questTargetPanel.SetActive(_questsRefer2Entity.Count > 0);
		_offeredQuestList.RefillCells((_entityData.quests != null) ? _entityData.quests.Count : 0);
		ui.offeredQuestPanel.SetActive(_entityData.quests != null && _entityData.quests.Count > 0);
		ui.btnTeleport.gameObject.SetActive(entity.isCheckPoint && entity.isCheckPointActive);
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		RefreshTrackButtons(curSceneArea?.curRegionCid ?? 0, (curSceneArea?.GetTrackingEntity()?.id).GetValueOrDefault());
	}

	private void RefreshTrackButtons(int playerRegionCid, int trackingEntityId)
	{
		bool flag = _regionCid == playerRegionCid && _entityData.entityId == trackingEntityId;
		ui.buttonTrack.gameObject.SetActive((!_entityData.isCheckPoint || !_entityData.isCheckPointActive) && !flag);
		ui.buttonStopTrack.gameObject.SetActive(flag);
	}

	private void OnUpdateQuestRefer2Entity(UIN_MapEntityQuestItem cell, int index)
	{
		cell.Show(_questsRefer2Entity.get_Item(index), _onClickQuestItem);
	}

	private void OnUpdateOfferedQuest(UIN_MapEntityQuestShowItem cell, int index)
	{
		cell.Show(_entityData.quests.get_Item(index));
	}

	private void OnClickQuestItem(int questCid)
	{
		onClickQuestItem?.Invoke(_entityData, questCid);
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
		if (_regionCid == curSceneArea.curRegionCid)
		{
			curSceneArea.MarkTrackingEntity(0);
		}
	}

	private void OnTrackEntityChanged(int playerRegionCid, int entityId)
	{
		RefreshTrackButtons(playerRegionCid, entityId);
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
