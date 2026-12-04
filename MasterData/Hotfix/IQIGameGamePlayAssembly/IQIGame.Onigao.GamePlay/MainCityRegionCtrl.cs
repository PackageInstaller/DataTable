using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityRegionCtrl : TRegionController, IConditionEnviromentPropFetcher
{
	private bool _entityUIVisible;

	private bool _entityUIReady;

	private int _defaultUIVersion;

	private int _entityUIVersion;

	private readonly List<MainCityNormalEntity> _pendingMoveEntities = new List<MainCityNormalEntity>();

	internal bool hasPendingMoveServices => _pendingMoveEntities.Count > 0;

	internal bool canProcessMoveServices
	{
		get
		{
			if (isValid && isSceneReady && _entityUIReady && !isShowingSceneAndUI && entityCtrl.playerAvatarEntity.isSceneLocationReady)
			{
				return !gamepadCtrl.isLock;
			}
			return false;
		}
	}

	public MainCityController mainCityCtrl => parent as MainCityController;

	public MainCitySceneCtrl sceneCtrl { get; private set; }

	public MainCityEntityCtrl entityCtrl { get; private set; }

	public MainCityCameraCtrl cameraCtrl { get; private set; }

	public MainCityGamepadCtrl gamepadCtrl { get; private set; }

	public MainCityNavigationCtrl navigationCtrl { get; private set; }

	public MainCityEffectCtrl effectCtrl { get; private set; }

	public MainCityEntityViewCtrl entityViewCtrl { get; private set; }

	public MainCityMediaCtrl mediaCtrl { get; private set; }

	public MainCityDisplayObjCtrl displayObjCtrl { get; private set; }

	public MapRoomController mapRoomCtrl { get; private set; }

	public UILevelInput uiInput { get; private set; }

	public UILightDialog uiLightDialog { get; private set; }

	public CfgRegionInstance cfgRegion { get; private set; }

	public CfgScene cfgScene { get; private set; }

	public MainCitySceneConfig sceneGameplayConfig { get; private set; }

	public bool isSceneReady { get; private set; }

	public DynMainCityRegion dynRegion { get; private set; }

	public int portalMcidOnEnter { get; private set; }

	public bool isValid { get; private set; }

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionEnviromentPropType type, IReadOnlyList<int> curValueParams)
	{
		switch (type)
		{
		case ConditionEnviromentPropType.ClientTimeDayHour:
			return Singleton<MainCityModule>.Instance.curDisplayTimeHour;
		case ConditionEnviromentPropType.Random:
		{
			int maxExclusive = curValueParams.get_Item(0);
			return UnityEngine.Random.Range(0, maxExclusive);
		}
		default:
			throw new Exception($"主城暂不支持的条件类型：1 - {type}。");
		}
	}

	public IConditionEntityPropTypeFetcher GetPropFetcherById(int id)
	{
		return entityCtrl.GetEntityByMcid(id);
	}

	public MainCityRegionCtrl()
	{
		sceneCtrl = AddSubController<MainCitySceneCtrl>();
		entityCtrl = AddSubController<MainCityEntityCtrl>();
		cameraCtrl = AddSubController<MainCityCameraCtrl>();
		gamepadCtrl = AddSubController<MainCityGamepadCtrl>();
		navigationCtrl = AddSubController<MainCityNavigationCtrl>();
		effectCtrl = AddSubController<MainCityEffectCtrl>();
		entityViewCtrl = AddSubController<MainCityEntityViewCtrl>();
		mediaCtrl = AddSubController<MainCityMediaCtrl>();
		displayObjCtrl = AddSubController<MainCityDisplayObjCtrl>();
		mapRoomCtrl = AddSubController<MapRoomController>();
	}

	protected override void OnModuleGameplayInit()
	{
		isValid = true;
	}

	protected override void OnRegionSceneLoaded()
	{
	}

	public async UniTask Enter(int regionCid, int portalMcid)
	{
		portalMcidOnEnter = portalMcid;
		AddListeners();
		cfgRegion = TableCenter.regionInstance.Get(regionCid);
		cfgScene = TableCenter.scene.Get(cfgRegion.SceneId);
		sceneCtrl.AddFirstPreloadAfterScene(PreLoad);
		await sceneCtrl.EnterScene();
		await ShowDefautUI();
		isSceneReady = true;
		DispatchInnerEvent(TControllerEvent.OnSceneLoaded);
		MsgDispatcher.Broadcast(MsgEventType.GameplayAreaSceneLoaded);
		entityCtrl.RefreshEntityQuestState();
	}

	private void AddListeners()
	{
		MsgDispatcher.AddListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnBattleStart);
		MsgDispatcher.AddListener<int>(MsgEventType.BattleView_Exit, OnBattleExit);
		MsgDispatcher.AddListener(MsgEventType.Story_EnterScene, OnStoryEnterScene);
		MsgDispatcher.AddListener(MsgEventType.Story_EnterUI, OnStoryEnterUI);
		MsgDispatcher.AddListener(MsgEventType.Story_ExitScene, OnStoryExitScene);
		MsgDispatcher.AddListener(MsgEventType.Story_ExitUI, OnStoryExitUI);
		MsgDispatcher.AddListener(MsgEventType.Story_SwitchPhasingToMain, OnStorySwitchPhasingToMain);
		MsgDispatcher.AddListener(MsgEventType.Story_SwitchPhasingToStageZone, OnStorySwitchPhasingToStageZone);
		MsgDispatcher.AddListener<bool>(MsgEventType.LotterySceneShow, OnLotterySceneShow);
	}

	private void RemoveListeners()
	{
		MsgDispatcher.RemoveListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnBattleStart);
		MsgDispatcher.RemoveListener<int>(MsgEventType.BattleView_Exit, OnBattleExit);
		MsgDispatcher.RemoveListener(MsgEventType.Story_EnterScene, OnStoryEnterScene);
		MsgDispatcher.RemoveListener(MsgEventType.Story_ExitScene, OnStoryExitScene);
		MsgDispatcher.RemoveListener(MsgEventType.Story_EnterUI, OnStoryEnterUI);
		MsgDispatcher.RemoveListener(MsgEventType.Story_ExitUI, OnStoryExitUI);
		MsgDispatcher.RemoveListener(MsgEventType.Story_SwitchPhasingToMain, OnStorySwitchPhasingToMain);
		MsgDispatcher.RemoveListener(MsgEventType.Story_SwitchPhasingToStageZone, OnStorySwitchPhasingToStageZone);
		MsgDispatcher.RemoveListener<bool>(MsgEventType.LotterySceneShow, OnLotterySceneShow);
	}

	public void OnPortalMcidOnEnterUsed()
	{
		portalMcidOnEnter = 0;
	}

	private async UniTask PreLoad()
	{
		string sceneGameplayCfg = PathConstant.GetSceneGameplayCfg(cfgRegion.GameplayConfig);
		sceneGameplayConfig = await Singleton<GameplayAreaModularConfigMgr>.Instance.LoadModularConfig<MainCitySceneConfig>(sceneGameplayCfg);
		MainCityRegionData value = null;
		GameDataCenter.PlayerData.mainCityData?.regions?.TryGetValue(Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid, out value);
		dynRegion = DynMainCityRegion.Create(cfgRegion, sceneGameplayConfig, value);
	}

	protected override async UniTask OnShowDefautUI()
	{
		if (!isValid)
		{
			return;
		}
		int version = ++_defaultUIVersion;
		await ManagerCenter.UI.ShowWindowAsync<UIMain>();
		if (isValid && version == _defaultUIVersion)
		{
			await ManagerCenter.UI.ShowWindowAsync<UIMainFormation>();
			if (isValid && version == _defaultUIVersion)
			{
				await SetEntityUIVisible(isVisible: true);
			}
		}
	}

	protected override void OnHideDefautUI()
	{
		_entityUIReady = false;
		_defaultUIVersion++;
		ManagerCenter.UI.CloseWindow<UIMain>();
		ManagerCenter.UI.CloseWindow<UIMainFormation>();
		SetEntityUIVisible(isVisible: false).Forget();
	}

	private void OnBattleStart(BattleEnterPOD pod)
	{
		HideSceneAndUI(GameplayVisibilityOwner.Battle);
		Singleton<LotterySceneModule>.Instance.LeaveScene(completeLotteryFlow: false).Forget();
		ManagerCenter.UI.CloseAllWindow();
	}

	private void OnBattleExit(int nMonsterGroup)
	{
		ShowSceneAndUI(GameplayVisibilityOwner.Battle).Forget();
	}

	private void OnStoryEnterScene()
	{
		HideScene(GameplayVisibilityOwner.Story);
		Singleton<LotterySceneModule>.Instance.LeaveScene(completeLotteryFlow: false).Forget();
	}

	private void OnStoryExitScene()
	{
		ShowScene(GameplayVisibilityOwner.Story).Forget();
	}

	private void OnStoryEnterUI()
	{
		HideDefautUI(GameplayVisibilityOwner.Story);
	}

	private void OnStoryExitUI()
	{
		ShowDefautUI(GameplayVisibilityOwner.Story).Forget();
	}

	private void OnLotterySceneShow(bool isShow)
	{
		if (isShow)
		{
			HideSceneAndUI(GameplayVisibilityOwner.Lottery);
		}
		else
		{
			ShowSceneAndUI(GameplayVisibilityOwner.Lottery).Forget();
		}
	}

	protected override void HideSceneAndUI(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		HideScene(owner);
		HideDefautUI(owner);
	}

	protected override void OnHideScene()
	{
		cameraCtrl.SetCameraActive(value: false);
		entityCtrl.playerAvatarEntity.SwitchSceneLocation(PlayerAvatarSceneLocationType.OutOfRange).Forget();
		sceneCtrl.SetBaseObjActive(isActive: false);
	}

	protected override async UniTask ShowSceneAndUI(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		if (isValid && dynRegion != null)
		{
			await ShowScene(owner);
			if (isValid && dynRegion != null)
			{
				await ShowDefautUI(owner);
			}
		}
	}

	protected override async UniTask OnShowScene()
	{
		sceneCtrl.SetBaseObjActive(isActive: true);
		cameraCtrl.SetCameraActive(value: true);
		await entityCtrl.playerAvatarEntity.SwitchSceneLocation(PlayerAvatarSceneLocationType.Home);
	}

	public void GetMapEntites(List<MainCityBaseEntity> result)
	{
		foreach (MainCityBaseEntity value in entityCtrl.entities.Values)
		{
			result.Add(value);
		}
	}

	public void CheckMove(MainCityPlayerAvatarEntity playerAvatar)
	{
		if (!canProcessMoveServices)
		{
			return;
		}
		Vector3 position = playerAvatar.transform.position;
		playerAvatar.EntityDisNowToPrev();
		List<MainCityBaseEntity> list = ListPool<MainCityBaseEntity>.Get();
		try
		{
			entityCtrl.QTQueryObjects(list, position);
			for (int i = 0; i < list.Count; i++)
			{
				MainCityBaseEntity mainCityBaseEntity = list.get_Item(i);
				float sqrMagnitude = (mainCityBaseEntity.unityPosOfData - position).sqrMagnitude;
				if (sqrMagnitude <= 25f)
				{
					playerAvatar.UpdateEntityDis(mainCityBaseEntity.id, sqrMagnitude);
				}
				if (mainCityBaseEntity is MainCityNormalEntity mainCityNormalEntity && mainCityNormalEntity.CaptureMoveService() && !_pendingMoveEntities.Contains(mainCityNormalEntity))
				{
					_pendingMoveEntities.Add(mainCityNormalEntity);
				}
			}
		}
		finally
		{
			ListPool<MainCityBaseEntity>.Put(list);
		}
	}

	public async UniTask SetEntityUIVisible(bool isVisible)
	{
		if ((isVisible && !isValid) || _entityUIVisible == isVisible || gamepadCtrl == null || entityViewCtrl == null)
		{
			return;
		}
		_entityUIVisible = isVisible;
		_entityUIReady = false;
		int version = ++_entityUIVersion;
		if (isVisible)
		{
			bool flag = await ManagerCenter.UI.ShowWindowAsync<UILevelInput>();
			if (!isValid || version != _entityUIVersion)
			{
				return;
			}
			if (!flag)
			{
				_entityUIVisible = false;
				LogGame.LogError("主城实体 UI 打开失败，本次不再绑定输入或打开依赖 UI。");
				return;
			}
			uiInput = ManagerCenter.UI.GetEntityUI<UILevelInput>();
			gamepadCtrl.AddJoystickListener();
			await entityViewCtrl.ShowDependentUI();
			if (isValid && version == _entityUIVersion)
			{
				await GameScenePlayUtil.RefreshEntityTrack();
				if (isValid && version == _entityUIVersion)
				{
					_entityUIReady = true;
				}
			}
		}
		else
		{
			ManagerCenter.UI.CloseWindow<UILevelInput>();
			uiInput = null;
			entityViewCtrl.HideTweenView();
			GameScenePlayUtil.HideQuestTrack();
		}
	}

	private void OnStorySwitchPhasingToStageZone()
	{
		entityCtrl.playerAvatarEntity.SetVisible(value: false);
	}

	private void OnStorySwitchPhasingToMain()
	{
		entityCtrl.playerAvatarEntity.SetVisible(value: true);
	}

	public async UniTask PrepareMiniGame()
	{
		HideDefautUI(GameplayVisibilityOwner.MiniGame);
		ManagerCenter.UI.CloseAllWindow();
		await Singleton<MainCityModule>.Instance.SwitchPhasing(GameScenePhasing.OnlyAreaEntity);
		await entityCtrl.playerAvatarEntity.SwitchSceneLocation(PlayerAvatarSceneLocationType.OutOfRange);
	}

	public async UniTask RecoverSceneAfterMiniGame(Vector3 mainPos, float rotationY)
	{
		await ShowDefautUI(GameplayVisibilityOwner.MiniGame);
		await entityCtrl.playerAvatarEntity.SwitchSceneLocation(PlayerAvatarSceneLocationType.Home);
		await Singleton<MainCityModule>.Instance.SwitchPhasing(GameScenePhasing.Main, mainPos, rotationY);
	}

	public void SyncPlayerPosToServer()
	{
		gamepadCtrl.SyncPlayerPosToServer();
	}

	public async UniTask DisplayCameraLookAtEntity(TViewEntity e, bool hideDefaultUI)
	{
		if (!(e is MainCityBaseEntity mainCityBaseEntity))
		{
			return;
		}
		if (!(mainCityBaseEntity is MainCityNormalEntity mainCityNormalEntity))
		{
			LogGame.LogError("摄像机朝向实体失败，目标实体（可能是触发服务的实体）不是可视化实体。");
			return;
		}
		Transform bindPoint = mainCityNormalEntity.GetComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint).GetBindPoint(EntityBindPointCommonType.Middle);
		if (!(bindPoint == null))
		{
			entityCtrl.playerAvatarEntity.SetVisible(value: false);
			if (hideDefaultUI)
			{
				HideDefautUI(GameplayVisibilityOwner.EntityInteraction);
			}
			Vector3 offset = -Vector3.Cross(Vector3.up, mainCityNormalEntity.transform.forward).normalized * 0.4f;
			offset.y += 0.05f;
			float offsetRotY = 24f;
			await cameraCtrl.LookAtGameObject(bindPoint, offset, offsetRotY);
		}
	}

	public async UniTask StopLookAtEntity()
	{
		cameraCtrl.StopLookAtGameObject();
		if (!entityCtrl.playerAvatarEntity.isVisible)
		{
			entityCtrl.playerAvatarEntity.SetVisible(value: true);
		}
		await ShowDefautUI(GameplayVisibilityOwner.EntityInteraction);
	}

	internal void ProcessPendingMoveServices()
	{
		if (!canProcessMoveServices)
		{
			return;
		}
		while (_pendingMoveEntities.Count > 0)
		{
			MainCityNormalEntity mainCityNormalEntity = _pendingMoveEntities.get_Item(0);
			_pendingMoveEntities.RemoveAt(0);
			if (!mainCityNormalEntity.TrySendPendingMoveService(out var anyExecDone))
			{
				_pendingMoveEntities.Insert(0, mainCityNormalEntity);
				break;
			}
			if (anyExecDone || !canProcessMoveServices)
			{
				break;
			}
		}
	}

	internal void UpdateAreaServices()
	{
		if (!canProcessMoveServices || entityCtrl.playerAvatarEntity.dynPlayerAvatarEntity.isOccupied)
		{
			return;
		}
		foreach (MainCityBaseEntity value in entityCtrl.entities.Values)
		{
			if (value is MainCityNormalEntity mainCityNormalEntity)
			{
				mainCityNormalEntity.UpdateAreaService();
			}
		}
	}

	public override void Dispose()
	{
		isValid = false;
		_pendingMoveEntities.Clear();
		RemoveListeners();
		HideDefautUI();
		base.Dispose();
	}

	protected override void OnDispose()
	{
		dynRegion?.Release();
		dynRegion = null;
	}
}
