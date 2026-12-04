using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapRadar : UIBaseNode
{
	protected class UIB_UIN_SmallMap
	{
		public ExImage alert { get; protected set; }

		public ExText mapName { get; protected set; }

		public GameObject northMark { get; protected set; }

		public ExImage imageDay { get; protected set; }

		public ExImage imageNight { get; protected set; }

		public ExButton btnTime { get; protected set; }

		public ExButton btnMap { get; protected set; }

		public GameObject core { get; protected set; }

		public GameObject collect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("alert", out var value);
			alert = value;
			__binding.TryGetVariableValue<ExText>("mapName", out var value2);
			mapName = value2;
			__binding.TryGetVariableValue<GameObject>("northMark", out var value3);
			northMark = value3;
			__binding.TryGetVariableValue<ExImage>("imageDay", out var value4);
			imageDay = value4;
			__binding.TryGetVariableValue<ExImage>("imageNight", out var value5);
			imageNight = value5;
			__binding.TryGetVariableValue<ExButton>("btnTime", out var value6);
			btnTime = value6;
			__binding.TryGetVariableValue<ExButton>("btnMap", out var value7);
			btnMap = value7;
			__binding.TryGetVariableValue<GameObject>("core", out var value8);
			core = value8;
			__binding.TryGetVariableValue<GameObject>("collect", out var value9);
			collect = value9;
		}
	}

	private const float RefreshEntityDutation = 1f;

	private const float RefreshEntityPosDuration = 0.1f;

	private const float RefreshRoomDuration = 0.1f;

	private const float RefreshDayNightDuration = 60f;

	private UIN_MapRealTimeAround _mapCore;

	private UIN_CollectEntranceWithProgressBar _collectItem;

	private float _entityRefreshTimer;

	private float _entityPosRefreshTimer;

	private float _roomRefreshTimer;

	private bool _isFuncActive;

	private float _updateDayNightTimer;

	private Dictionary<int, Vector3> _waitRefreshEntityPos = new Dictionary<int, Vector3>();

	protected UIB_UIN_SmallMap ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action onPopChangeTime;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SmallMap();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_mapCore = InitChildNode<UIN_MapRealTimeAround>(ui.core);
		_collectItem = InitChildNode<UIN_CollectEntranceWithProgressBar>(ui.collect);
	}

	protected override void OnShow()
	{
		ManagerCenter.UI.onUIShowHide += OnUIShowHide;
		RefreshDayNight();
		if (Singleton<GameplayAreaManager>.Instance.curSceneArea.isSceneReady && !ManagerCenter.UI.IsWindowShowing<UIMap>())
		{
			ActiveAndRefresh();
		}
	}

	protected override void OnHide()
	{
		ManagerCenter.UI.onUIShowHide -= OnUIShowHide;
		_updateDayNightTimer = 0f;
		_waitRefreshEntityPos.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.btnMap.onClick.AddListener(OnClickBtnMap);
		ui.btnTime.onClick.AddListener(OnClickBtnTime);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.GameplayAreaSceneLoaded, OnSceneLoaded);
		uiMsgDispatcher.AddListener(MsgEventType.PlayerEntityTeleportIntraregional, OnTeleportIntraregional);
		uiMsgDispatcher.AddListener(MsgEventType.BeforeShowUIMap, OnBeforeShowUIMap);
		uiMsgDispatcher.AddListener(MsgEventType.ClockTimeChanged, OnClockTimeChanged);
		uiMsgDispatcher.AddListener<int, Vector3>(MsgEventType.EntityPosChangedByNavigation, OnEntityPosChanged);
	}

	private void OnEntityPosChanged(int entityId, Vector3 curUnityPos)
	{
		if (_isFuncActive)
		{
			_waitRefreshEntityPos.set_Item(entityId, curUnityPos);
		}
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		if (!_isFuncActive)
		{
			return;
		}
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		TViewEntity tViewEntity = curSceneArea?.GetPlayerAvatarEntity();
		if (tViewEntity != null && tViewEntity.isMoving)
		{
			FocusPlayer(tViewEntity);
		}
		UpdateRotation(curSceneArea.cameraCtrl.mainCamera);
		_entityRefreshTimer += unscaledDt;
		if (_entityRefreshTimer >= 1f)
		{
			_entityRefreshTimer = 0f;
			_mapCore.UpdateEntityRealtime(Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid);
		}
		_roomRefreshTimer += unscaledDt;
		if (_roomRefreshTimer >= 0.1f)
		{
			_roomRefreshTimer = 0f;
			_mapCore.UpdateRoom();
		}
		_updateDayNightTimer += unscaledDt;
		if (_updateDayNightTimer > 60f)
		{
			_updateDayNightTimer = 0f;
			RefreshDayNight();
		}
		_entityPosRefreshTimer += unscaledDt;
		if (!(_entityPosRefreshTimer > 0.1f))
		{
			return;
		}
		_entityPosRefreshTimer = 0f;
		if (_waitRefreshEntityPos.Count <= 0)
		{
			return;
		}
		foreach (var (entityId, curUnityPos) in _waitRefreshEntityPos)
		{
			_mapCore.UpdateEntityPos(entityId, curUnityPos);
		}
		_waitRefreshEntityPos.Clear();
	}

	protected override void OnDispose()
	{
		onPopChangeTime = null;
	}

	private void OnSceneLoaded()
	{
		ActiveAndRefresh();
	}

	private void OnTeleportIntraregional()
	{
		ActiveAndRefresh();
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		if (windowType == typeof(UIMap) && !isShow && Singleton<GameplayAreaManager>.Instance.curSceneArea.isSceneReady)
		{
			ActiveAndRefreshDelay().Forget();
		}
	}

	private async UniTaskVoid ActiveAndRefreshDelay()
	{
		await UniTask.Yield();
		if (isActive && _mapCore != null && Singleton<GameplayAreaManager>.Instance.curSceneArea?.GetPlayerAvatarEntity() != null)
		{
			ActiveAndRefresh();
		}
	}

	private void FocusPlayer(TViewEntity playerEntity)
	{
		_mapCore.Focus(playerEntity.transform.dataPos);
	}

	private void UpdateRotation(Camera mainCamera)
	{
		Quaternion quaternion = Quaternion.Euler(0f, 0f, mainCamera.transform.rotation.eulerAngles.y);
		_mapCore.Rotate(quaternion);
		ui.northMark.transform.rotation = quaternion;
	}

	private void OnClickBtnMap()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10019) && GameScenePlayUtil.CheckSpeUIOperation())
		{
			UIMapUtil.OpenMap(Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid);
		}
	}

	private void OnBeforeShowUIMap()
	{
		Deactive();
	}

	private void ActiveAndRefresh()
	{
		_isFuncActive = true;
		Refresh().Forget();
	}

	private void Deactive()
	{
		_isFuncActive = false;
		_mapCore.ReleaseAll();
	}

	private async UniTaskVoid Refresh()
	{
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(curSceneArea.curRegionCid);
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(10023))
		{
			if (cfgRegionInstance.IsCollectValid(RegionEntityCollectType.SoulShade))
			{
				_collectItem.Show(cfgRegionInstance);
			}
			else
			{
				_collectItem.Show(null);
			}
		}
		else
		{
			_collectItem.Hide();
		}
		ui.mapName.text = cfgRegionInstance.Name;
		await _mapCore.Show(curSceneArea.curRegionCid);
		if (!_mapCore.isDisabled)
		{
			FocusPlayer(Singleton<GameplayAreaManager>.Instance.curSceneArea.GetPlayerAvatarEntity());
		}
	}

	private void RefreshDayNight()
	{
		bool flag = GameScenePlayUtil.IsNight();
		ui.imageDay.SetActive(!flag);
		ui.imageNight.SetActive(flag);
	}

	private void OnClockTimeChanged()
	{
		RefreshDayNight();
	}

	private void OnClickBtnTime()
	{
		if (GameScenePlayUtil.IsQuestControllingTime())
		{
			NoticeModule.ShowNoticeNoCall(20113);
		}
		else if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			NoticeModule.ShowNoticeNoCall(500017);
		}
		else
		{
			onPopChangeTime?.Invoke();
		}
	}
}
