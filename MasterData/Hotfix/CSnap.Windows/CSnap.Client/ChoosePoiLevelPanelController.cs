#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ChoosePoiLevelPanelController : APanelController
{
	private MonoChoosePoiLevelPanelController monoData;

	private bool _isRightPanelShow;

	private Animation _rightPanelAni;

	private const string RightPanelAniAniClip_In = "Ani_ChoosePoiLevelWindowController_Window_In";

	private const string RightPanelAniAniClip_Out = "Ani_ChoosePoiLevelWindowController_Window_Out";

	private World _world;

	private IMessageSystem _messageSystem;

	private uint _mPlayerId;

	private int _curGroupId = 1;

	private int _curLevelId = 10011001;

	private List<int> _validList;

	private int _selectLevelId;

	private SceneGameModeConfig select_data;

	private bool _isCur = true;

	private uint _holdingPlayerId;

	private uint _holdingLevelId;

	private List<ChoosePoiMapItem> mapCellList;

	private List<int> _enemyList;

	private List<RewardData> _rewardList;

	private HudState _hudState = HudState.PlayerDead | HudState.GameResultHideUI;

	protected override void OnOpen()
	{
		Signals.Get<ChoosePoiParamSignal>().AddListener(ChoosePoiParamSignal);
		_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_messageSystem = _world.GetService<IMessageSystem>("MessageService");
		_messageSystem?.AddListenerCB(6507u, OnBossStageArrive);
		Entity entity = PawnUtil.LocalPlayerEntity(_world);
		if (entity != null)
		{
			_mPlayerId = entity.ID;
		}
		NotifyWindowState(isOpen: true);
		monoData.txtTitle.SetText("选择地区");
		_rightPanelAni = monoData.contentRight.GetComponent<Animation>();
		PlayRightPanelAni(isShow: false, force: true);
		_enemyList = CollectionPool<List<int>, int>.Get();
		_rewardList = CollectionPool<List<RewardData>, RewardData>.Get();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		Signals.Get<ChoosePoiParamSignal>().RemoveListener(ChoosePoiParamSignal);
		_messageSystem?.RemoveListenerCB(6507u, OnBossStageArrive);
		NotifyWindowState(isOpen: false);
		CollectionPool<List<int>, int>.Release(_validList);
		_validList = null;
		CollectionPool<List<int>, int>.Release(_enemyList);
		_enemyList = null;
		CollectionPool<List<RewardData>, RewardData>.Release(_rewardList);
		_rewardList = null;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	protected override void OnShow()
	{
		InitView();
	}

	protected override void OnHide()
	{
	}

	private void InitMapItem()
	{
		mapCellList = CollectionPool<List<ChoosePoiMapItem>, ChoosePoiMapItem>.Get();
		monoData.templateMaplevel.transform.SetParent(monoData.contentLayout);
		UIUtils.SetActive(monoData.templateMaplevel.gameObject, flag: true);
		mapCellList.Add(Object.Instantiate(monoData.templateMaplevel, monoData.contentLayout).GetComponent<ChoosePoiMapItem>());
		mapCellList.Add(monoData.templateMaplevel.GetComponent<ChoosePoiMapItem>());
		mapCellList.Add(Object.Instantiate(monoData.templateMaplevel, monoData.contentLayout).GetComponent<ChoosePoiMapItem>());
	}

	private void InitView(bool forceUpdate = true)
	{
		_curLevelId = (int)LevelUtils.GetSceneAndModeId(_world);
		_validList = CollectionPool<List<int>, int>.Get();
		List<PVETowerStageGroupConfig> dataList = PbConfigManager.GetTables().TbPVETowerStageGroupConfig.DataList;
		PVETowerStageGroupConfig pVETowerStageGroupConfig = null;
		foreach (PVETowerStageGroupConfig item in dataList)
		{
			if (!(pVETowerStageGroupConfig = item).StageGroup.ContainsKey(_curLevelId))
			{
				continue;
			}
			_curGroupId = pVETowerStageGroupConfig.Id;
			foreach (KeyValuePair<int, int> item2 in pVETowerStageGroupConfig.StageGroup)
			{
				if (item2.Value == 0)
				{
					_validList.Add(item2.Key);
				}
			}
		}
		if (_validList.Count == 0)
		{
			CSnapLogInstance.Error("##### POI error: 当前没有可跳转关卡");
			return;
		}
		for (int i = 0; i < _validList.Count; i++)
		{
			if (_holdingLevelId == _validList.get_Item(i))
			{
				mapCellList.get_Item(i).SetData(_validList.get_Item(i), pVETowerStageGroupConfig.StageGroup.get_Item(_validList.get_Item(i)), GetPlayerIndex(_holdingPlayerId), !forceUpdate);
			}
			else
			{
				mapCellList.get_Item(i).SetData(_validList.get_Item(i), pVETowerStageGroupConfig.StageGroup.get_Item(_validList.get_Item(i)));
			}
		}
		if (_validList.Count < 3)
		{
			for (int j = _validList.Count; j < 3; j++)
			{
				mapCellList.get_Item(j).SetData(0, 0);
			}
		}
	}

	private void RefreshRightPanel(int levelId)
	{
		if (levelId == 0)
		{
			PlayRightPanelAni(isShow: false);
			return;
		}
		PlayRightPanelAni(isShow: true);
		select_data = PbConfigManager.GetTables().TbGameModesConfig.Get(levelId);
		BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(select_data.IdScene);
		Texture texture = AssetFacade4Battle.LoadAsset<Texture>(baseSceneConfig.Icon);
		if (texture != null)
		{
			monoData.rawimgBg.texture = texture;
		}
		bool flag = PbConfigManager.GetTables().TbPVETowerStageGroupConfig.Get(_curGroupId).StageGroup.get_Item(_curLevelId) == 0;
		UIUtils.SetActive(monoData.goTag, flag);
		monoData.txtName.SetText((ulong)baseSceneConfig.Name.Value);
		_enemyList.Clear();
		_enemyList.Add(1);
		_enemyList.Add(2);
		_enemyList.Add(3);
		monoData.scrollEnemy.UpdateScrollView(_enemyList);
		_rewardList.Clear();
		foreach (KeyValuePair<int, int> displayDrop in select_data.DisplayDrops)
		{
			_rewardList.Add(new RewardData((uint)displayDrop.Key, displayDrop.Value));
		}
		monoData.scrollDrops.UpdateScrollView(_rewardList);
		RefreshVotingStat();
	}

	private void PlayRightPanelAni(bool isShow, bool force = false)
	{
		if (force)
		{
			_isRightPanelShow = isShow;
			monoData.contentRight.GetComponent<CanvasGroup>().blocksRaycasts = isShow;
			string animation = (_isRightPanelShow ? "Ani_ChoosePoiLevelWindowController_Window_In" : "Ani_ChoosePoiLevelWindowController_Window_Out");
			AnimationState animationState = _rightPanelAni.get_Item(animation);
			if (animationState != null)
			{
				animationState.time = animationState.length;
				_rightPanelAni.Play(animation);
			}
			{
				foreach (ChoosePoiMapItem mapCell in mapCellList)
				{
					mapCell.SetMapActive(_isRightPanelShow);
				}
				return;
			}
		}
		if (_isRightPanelShow == isShow)
		{
			return;
		}
		_isRightPanelShow = isShow;
		monoData.contentRight.GetComponent<CanvasGroup>().blocksRaycasts = isShow;
		string animation2 = (_isRightPanelShow ? "Ani_ChoosePoiLevelWindowController_Window_In" : "Ani_ChoosePoiLevelWindowController_Window_Out");
		_rightPanelAni.Play(animation2);
		foreach (ChoosePoiMapItem mapCell2 in mapCellList)
		{
			mapCell2.SetMapActive(_isRightPanelShow);
		}
	}

	private void RefreshVotingStat()
	{
		if (_isCur)
		{
			GetVoteNum(_mPlayerId);
			monoData.txtEnter.SetText(162uL);
			UIUtils.SetActive(monoData.btnConfirm.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnConfirm.gameObject, flag: false);
			monoData.txtConfirmGray.SetText(278uL);
		}
		else
		{
			UIUtils.SetActive(monoData.btnConfirm.gameObject, flag: false);
			monoData.txtConfirmGray.SetText(276uL);
		}
	}

	private void NotifyWindowState(bool isOpen)
	{
	}

	private int GetVoteNum(uint playerId)
	{
		_world.GetEntity(playerId);
		return 0;
	}

	private int GetPlayerIndex(uint playerId)
	{
		Entity entity = _world.GetEntity(playerId);
		if (entity != null)
		{
			PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
			if (component != null)
			{
				return (int)(component.PlayerIndex + 1);
			}
		}
		return 0;
	}

	private void OnBtnReturnClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("ChoosePoiLevelPanelController");
	}

	private void OnBtnConfirmClick()
	{
		_ = monoData.btnConfirm.isGrey;
	}

	private void OnRemoveInteractActor(uint _entityId)
	{
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetEntity(_entityId);
		if (entity == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor != null)
		{
			InteractInstance instanceXls = combatActor.GetInstanceXls();
			if (instanceXls != null && instanceXls != null && instanceXls.SubType == 5)
			{
				OnBtnReturnClick();
			}
		}
	}

	private void ChoosePoiParamSignal(int selectLevelId)
	{
		_selectLevelId = selectLevelId;
		RefreshRightPanel(_selectLevelId);
	}

	private void OnVotingStateChange(uint playerId, uint poiId)
	{
		_holdingPlayerId = playerId;
		_holdingLevelId = poiId;
		_isCur = _mPlayerId == playerId;
		InitView();
	}

	private void OnBossStageArrive()
	{
		OnBtnReturnClick();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoChoosePoiLevelPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnReturn.onClick.AddListener(OnBtnReturnClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		InitMapItem();
	}

	protected override void RemoveListeners()
	{
		monoData.btnReturn.onClick.RemoveListener(OnBtnReturnClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		CollectionPool<List<ChoosePoiMapItem>, ChoosePoiMapItem>.Release(mapCellList);
	}
}
