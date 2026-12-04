using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITower : UIBaseWindow
{
	protected class UIB_UITower
	{
		public GameObject topLeftBack { get; protected set; }

		public ExButton button_01 { get; protected set; }

		public ExButton button_02 { get; protected set; }

		public RectTransform layerPos { get; protected set; }

		public GameObject towerLayer { get; protected set; }

		public ExText textLayer { get; protected set; }

		public ExButton buttonMonster { get; protected set; }

		public ExButton buttonEnter { get; protected set; }

		public GameObject commonFormation { get; protected set; }

		public GameObject mould { get; protected set; }

		public Transform fX { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExButton>("button_01", out var value2);
			button_01 = value2;
			__binding.TryGetVariableValue<ExButton>("button_02", out var value3);
			button_02 = value3;
			__binding.TryGetVariableValue<RectTransform>("layerPos", out var value4);
			layerPos = value4;
			__binding.TryGetVariableValue<GameObject>("towerLayer", out var value5);
			towerLayer = value5;
			__binding.TryGetVariableValue<ExText>("textLayer", out var value6);
			textLayer = value6;
			__binding.TryGetVariableValue<ExButton>("buttonMonster", out var value7);
			buttonMonster = value7;
			__binding.TryGetVariableValue<ExButton>("buttonEnter", out var value8);
			buttonEnter = value8;
			__binding.TryGetVariableValue<GameObject>("commonFormation", out var value9);
			commonFormation = value9;
			__binding.TryGetVariableValue<GameObject>("mould", out var value10);
			mould = value10;
			__binding.TryGetVariableValue<Transform>("fX", out var value11);
			fX = value11;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITower",
		layer = EUILayer.Normal
	};

	private Dictionary<int, RectTransform> _layerPos;

	private ListScrollAdapter<UIN_TowerLayer> _towerLayers;

	private ListScrollAdapter<UIN_TowerMonsterHead> _towerMonsters;

	private List<TowerLayerData> _currentAreaLayerDatas = new List<TowerLayerData>();

	private UIN_TowerFormationTeam _formationTeam;

	private int _tower;

	private int _currentArea;

	private int _selectIndex;

	private TowerLayerData _selectLayerData;

	private BattleTeamPOD _monsterTeamPOD;

	private UIEffectEntityView effectEntity;

	private uint waitEffectTimer;

	private int _refreshEffectVersion;

	private bool _isEnteringChallenge;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_UITower _uD_UITower => _data as UD_UITower;

	protected UIB_UITower ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITower();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_towerLayers = InitListScroll<UIN_TowerLayer>(ui.towerLayer, OnTowerLayerChanged);
		_towerLayers.InitSelector(UnitSelectType.ByExToggle, OnTowerLayersSelected);
		_towerMonsters = InitListScroll<UIN_TowerMonsterHead>(ui.mould, OnTowerMonstersChanged);
		_formationTeam = InitChildNode<UIN_TowerFormationTeam>(ui.commonFormation);
		_layerPos = new Dictionary<int, RectTransform>();
		for (int i = 0; i < ui.layerPos.childCount; i++)
		{
			RectTransform value = ui.layerPos.GetChild(i) as RectTransform;
			int key = i + 1;
			_layerPos.Add(key, value);
		}
	}

	protected override void OnShow(UIBaseData data)
	{
		_isEnteringChallenge = false;
		_tower = _uD_UITower.tower;
		int selectLayer = _uD_UITower.selectLayer;
		if (selectLayer > 0)
		{
			CfgTowerFloor cfgTowerFloor = TableCenter.towerFloor.Get(selectLayer);
			_currentArea = cfgTowerFloor.Area;
		}
		else
		{
			_currentArea = Singleton<TowerModule>.Instance.GetCurrentFloorArea(_tower);
		}
		RefreshView(selectLayer);
		ui.buttonEnter.interactable = true;
	}

	protected override void OnHide()
	{
		_refreshEffectVersion++;
		HidePointEffect();
		ClearWaitEffectTimer();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		int selectLayer = _selectLayerData?.cfgCid ?? 0;
		return UD_UITower.NewFromPool().Sync(_tower, selectLayer);
	}

	protected override void AddUGUIListener()
	{
		ui.button_01.onClick.AddListener(OnButton01Click);
		ui.button_02.onClick.AddListener(OnButton02Click);
		ui.buttonEnter.onClick.AddListener(OnButtonEnter);
		ui.buttonMonster.onClick.AddListener(OnButtonMonster);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnTowerLayersSelected(int index, UIN_TowerLayer node, bool isOn)
	{
		if (isOn)
		{
			_selectIndex = index;
			RefreshSelectLayer();
		}
	}

	private void OnTowerLayerChanged(UIN_TowerLayer cell, int index)
	{
		if (_layerPos.TryGetValue(index + 1, out var value))
		{
			cell.gameObject.transform.SetParent(value, worldPositionStays: false);
		}
		cell.Show(_currentAreaLayerDatas.get_Item(index));
	}

	private void RefreshView(int selectLayer = 0)
	{
		_currentAreaLayerDatas.Clear();
		Singleton<TowerModule>.Instance.GetTowerDatasByArea(_tower, _currentArea, _currentAreaLayerDatas);
		_selectIndex = 0;
		for (int i = 0; i < _currentAreaLayerDatas.Count; i++)
		{
			TowerLayerData towerLayerData = _currentAreaLayerDatas.get_Item(i);
			if (selectLayer > 0)
			{
				if (towerLayerData.cfgCid == selectLayer)
				{
					_selectIndex = i;
					break;
				}
			}
			else
			{
				if (!towerLayerData.IsCanChallenge())
				{
					break;
				}
				_selectIndex = i;
			}
		}
		_towerLayers.RefillCells(_currentAreaLayerDatas.Count, _selectIndex);
		RefreshSelectLayer();
		ui.button_01.SetActive(_currentArea < Singleton<TowerModule>.Instance.GetMaxFloorArea(_tower));
		ui.button_02.SetActive(_currentArea > 1);
	}

	private void RefreshSelectLayer()
	{
		_selectLayerData = _currentAreaLayerDatas.get_Item(_selectIndex);
		if (_selectLayerData != null)
		{
			CfgTowerFloor cfgData = _selectLayerData.GetCfgData();
			ui.buttonEnter.SetActive(_selectLayerData.IsCanChallenge());
			ui.textLayer.text = cfgData.Name;
			if (cfgData.ClearReward.Count > 1)
			{
				cfgData.ClearReward.get_Item(0);
				cfgData.ClearReward.get_Item(1);
			}
			int monsterTeamGroup = _selectLayerData.GetCfgData().MonsterTeamGroup;
			CfgMonsterTeamGroup cfgMonsterTeamGroup = TableCenter.monsterTeamGroup.Get(monsterTeamGroup);
			if (cfgMonsterTeamGroup == null)
			{
				LogGame.LogError($"爬塔找不到怪物组ID={monsterTeamGroup} 怪物组配置");
			}
			if (cfgMonsterTeamGroup.MonsterTeamID.Count > 1)
			{
				LogGame.LogWarning($"MonsterteamGroup 表 id = {monsterTeamGroup}; 怪物队伍配置有误，怪物队伍长度超过1");
			}
			int formId = Singleton<FormationLastUsedModule>.Instance.Get("Tower", _tower, Singleton<FormationModule>.Instance.defaultFormId);
			_formationTeam.Show(cfgMonsterTeamGroup.MonsterTeamPower, formId);
			int monsterTeamID = cfgMonsterTeamGroup.MonsterTeamID.get_Item(0);
			_monsterTeamPOD = UnitFactory.CreateMonsterTeamPOD(monsterTeamID);
			_towerMonsters.RefillCells(_monsterTeamPOD.units.Count);
		}
	}

	private async UniTask EnterChallenge()
	{
		if (_isEnteringChallenge || _selectLayerData == null || !_selectLayerData.IsCanChallenge() || _formationTeam.formationData == null)
		{
			return;
		}
		_isEnteringChallenge = true;
		ui.buttonEnter.interactable = false;
		bool keepSettlementReturn = false;
		if (!Singleton<TowerModule>.Instance.TryPrepareSettlementReturn(_selectLayerData.cfgCid))
		{
			_isEnteringChallenge = false;
			ui.buttonEnter.interactable = true;
			return;
		}
		bool requestPrepared = true;
		try
		{
			if ((await TowerModule.NetCore.CS_climbingTower(_selectLayerData.cfgCid, _formationTeam.formationData.formId)).IsSuccess)
			{
				Singleton<FormationLastUsedModule>.Instance.SetPending("Tower", _tower, _formationTeam.formationData.formId);
				keepSettlementReturn = true;
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (requestPrepared)
			{
				Singleton<TowerModule>.Instance.CompleteChallengeRequest(keepSettlementReturn);
			}
			_isEnteringChallenge = false;
			ui.buttonEnter.interactable = true;
		}
	}

	private void HidePointEffect()
	{
		if (effectEntity != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(effectEntity);
			effectEntity = null;
		}
	}

	private void ClearWaitEffectTimer()
	{
		if (waitEffectTimer != 0)
		{
			waitEffectTimer.StopTimer();
			waitEffectTimer = 0u;
		}
	}

	private async UniTaskVoid RefreshViewEffect()
	{
		int version = ++_refreshEffectVersion;
		HidePointEffect();
		ClearWaitEffectTimer();
		EntityLoadState entityLoadState;
		try
		{
			effectEntity = Singleton<UIEffectManager>.Instance.CreateEntity(APIUITower.GetTowerRefreshEffectPath());
			entityLoadState = await Singleton<UIEffectManager>.Instance.LoadEntity(effectEntity, ui.fX);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			entityLoadState = EntityLoadState.Error;
		}
		if (version != _refreshEffectVersion || !isActive || isDisposed)
		{
			return;
		}
		if (entityLoadState == EntityLoadState.Error)
		{
			HidePointEffect();
			RefreshView();
			return;
		}
		effectEntity.ChangeSortingOrder(SortingLayer.NameToID("Middle"));
		waitEffectTimer = ManagerCenter.Timer.StartOneTimer(1.5f);
		try
		{
			await waitEffectTimer.AwaitTimer();
		}
		catch (OperationCanceledException)
		{
			return;
		}
		if (version == _refreshEffectVersion && isActive && !isDisposed)
		{
			RefreshView();
		}
	}

	private void OnButton02Click()
	{
		if (_currentArea > 1)
		{
			_currentArea--;
			RefreshViewEffect().Forget();
		}
	}

	private void OnButton01Click()
	{
		if (_currentArea < Singleton<TowerModule>.Instance.GetMaxFloorArea(_uD_UITower.tower))
		{
			_currentArea++;
			RefreshViewEffect().Forget();
		}
	}

	private void OnButtonEnter()
	{
		if (!_isEnteringChallenge)
		{
			EnterChallenge().Forget();
		}
	}

	private void OnButtonMonster()
	{
		if (_selectLayerData != null)
		{
			OpenUI<UITowerMonsterTips>(UD_TowerMonsterTips.Create(_selectLayerData.GetCfgData().MonsterTeamGroup));
		}
	}

	private void OnTowerMonstersChanged(UIN_TowerMonsterHead cell, int index)
	{
		BattleUnitPOD battleUnitPOD = _monsterTeamPOD.units.get_Item(index);
		cell.Show(battleUnitPOD.configID);
	}
}
