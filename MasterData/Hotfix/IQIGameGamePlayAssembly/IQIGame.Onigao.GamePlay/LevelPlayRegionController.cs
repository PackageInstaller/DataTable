using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayRegionController : TRegionController
{
	private bool _entityUIVisible;

	private int _defaultUIVersion;

	private int _entityUIVersion;

	private bool _lotteryOwnsPhasing;

	public LevelPlayController levelPlayCtrl => parent as LevelPlayController;

	public LevelPlaySceneCtrl sceneCtrl { get; private set; }

	public LevelPlayEntityCtrl entityCtrl { get; private set; }

	public LevelPlayDisplayObjCtrl displayObjCtrl { get; private set; }

	public MapRoomController mapRoomCtrl { get; private set; }

	public LevelEntityAdditionalViewCtrl entityAdditionalViewCtrl { get; private set; }

	public LevelPlayerCharacterCtrl playerCharacterCtrl { get; private set; }

	public LevelPlayCameraCtrl cameraCtrl { get; private set; }

	public LevelPlayNavigationCtrl navigationCtrl { get; private set; }

	public LevelPlayAreaCtrl areaCtrl { get; private set; }

	public LevelPlayMediaCtrl mediaCtrl { get; private set; }

	public LevelPlayMiniGameCtrl miniGameCtrl { get; private set; }

	public LevelPlayEffectCtrl effectCtrl { get; private set; }

	public LevelPlayElevatorFenceCtrl elevatorFenceCtrl { get; private set; }

	public LevelPlayPostprocessCtrl postprocessCtrl { get; private set; }

	public UILevelInput uilevelInput { get; private set; }

	public LevelRegionPackConfig cfgRegionPack { get; private set; }

	public DynLevelRegion levelRegion { get; private set; }

	public bool isSceneReady { get; private set; }

	public bool isValid { get; private set; }

	public CfgScene cfgScene
	{
		get
		{
			if (levelRegion.customCfgScene == null)
			{
				return cfgRegionPack.cfgScene;
			}
			return levelRegion.customCfgScene;
		}
	}

	public LevelPlayRegionController()
	{
		CreateSubCtrls();
	}

	protected override void OnModuleGameplayInit()
	{
		AddListeners();
		isValid = true;
	}

	protected override void OnRegionSceneLoaded()
	{
	}

	protected virtual void CreateSubCtrls()
	{
		playerCharacterCtrl = AddSubController<LevelPlayerCharacterCtrl>();
		sceneCtrl = AddSubController<LevelPlaySceneCtrl>();
		entityCtrl = AddSubController<LevelPlayEntityCtrl>();
		displayObjCtrl = AddSubController<LevelPlayDisplayObjCtrl>();
		mapRoomCtrl = AddSubController<MapRoomController>();
		entityAdditionalViewCtrl = AddSubController<LevelEntityAdditionalViewCtrl>();
		cameraCtrl = AddSubController<LevelPlayCameraCtrl>();
		navigationCtrl = AddSubController<LevelPlayNavigationCtrl>();
		areaCtrl = AddSubController<LevelPlayAreaCtrl>();
		effectCtrl = AddSubController<LevelPlayEffectCtrl>();
		mediaCtrl = AddSubController<LevelPlayMediaCtrl>();
		miniGameCtrl = AddSubController<LevelPlayMiniGameCtrl>();
		elevatorFenceCtrl = AddSubController<LevelPlayElevatorFenceCtrl>();
		postprocessCtrl = AddSubController<LevelPlayPostprocessCtrl>();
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
		MsgDispatcher.AddListener<int, int>(MsgEventType.Level_ChangeSceneAsset, OnChangeSceneAsset);
		MsgDispatcher.AddListener<bool>(MsgEventType.LotterySceneShow, OnLotterySceneShow);
		MsgDispatcher.AddListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
		MsgDispatcher.AddListener<int, int>(MsgEventType.Level_StartGuideBattle, OnStartGuideBattle);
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
		MsgDispatcher.RemoveListener<int, int>(MsgEventType.Level_ChangeSceneAsset, OnChangeSceneAsset);
		MsgDispatcher.RemoveListener<bool>(MsgEventType.LotterySceneShow, OnLotterySceneShow);
		MsgDispatcher.RemoveListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
		MsgDispatcher.RemoveListener<int, int>(MsgEventType.Level_StartGuideBattle, OnStartGuideBattle);
	}

	public async UniTask EnterRegion(LevelRegionPOD regionPOD)
	{
		cfgRegionPack = await LevelDataUtil.GetGamePlayConfig(regionPOD.cid);
		levelRegion = DynLevelRegion.CreateByPOD(regionPOD, cfgRegionPack);
		DispatchInnerEvent(TControllerEvent.OnModuleGameplayInit);
		sceneCtrl.SetInitData();
		await sceneCtrl.FirstEnterScene();
		DispatchInnerEvent(TControllerEvent.OnSceneLoaded);
		await ShowDefautUI();
		isSceneReady = true;
		MsgDispatcher.Broadcast(MsgEventType.GameplayAreaSceneLoaded);
		if (!levelPlayCtrl.isLevelPlayStarted || levelPlayCtrl.regionCtrl.entityCtrl.heroEntities.Count == 1)
		{
			await CLevelLogicModule.NetCore.CS_ReadyToStart();
		}
	}

	protected override async UniTask OnShowDefautUI()
	{
		if (!isValid)
		{
			return;
		}
		int version = ++_defaultUIVersion;
		await ManagerCenter.UI.ShowWindowAsync<UIMain>();
		if (!isValid || version != _defaultUIVersion)
		{
			return;
		}
		await ManagerCenter.UI.ShowWindowAsync<UILevelMain>();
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
		_defaultUIVersion++;
		ManagerCenter.UI.CloseWindow<UIMain>();
		ManagerCenter.UI.CloseWindow<UILevelMain>();
		ManagerCenter.UI.CloseWindow<UIMainFormation>();
		SetEntityUIVisible(isVisible: false).Forget();
	}

	public async UniTask SetEntityUIVisible(bool isVisible)
	{
		if ((isVisible && !isValid) || _entityUIVisible == isVisible)
		{
			return;
		}
		_entityUIVisible = isVisible;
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
				LogGame.LogError("关卡实体 UI 打开失败，本次不再绑定输入或打开依赖 UI。");
				return;
			}
			uilevelInput = ManagerCenter.UI.GetEntityUI<UILevelInput>();
			playerCharacterCtrl.stateOperational.AddJoystickListener();
			await entityAdditionalViewCtrl.ShowDependentUI();
			if (isValid && version == _entityUIVersion)
			{
				await GameScenePlayUtil.RefreshEntityTrack();
			}
		}
		else
		{
			ManagerCenter.UI.CloseWindow<UILevelInput>();
			uilevelInput = null;
			entityAdditionalViewCtrl.HideTweenView();
			GameScenePlayUtil.HideQuestTrack();
		}
	}

	private void OnBattleStart(BattleEnterPOD pod)
	{
		_lotteryOwnsPhasing = false;
		entityCtrl.toInteractEntity = null;
		sceneCtrl.DisposeHUDNumber();
		levelPlayCtrl.levelPlayer.isPreparEnterBattle = false;
		HideSceneAndUI(GameplayVisibilityOwner.Battle);
		Singleton<LotterySceneModule>.Instance.LeaveScene(completeLotteryFlow: false).Forget();
		ManagerCenter.UI.CloseAllWindow();
	}

	private void OnBattleExit(int nMonsterGroup)
	{
		ShowSceneAndUI(GameplayVisibilityOwner.Battle).Forget();
		sceneCtrl.InitHUDNumber();
		playerCharacterCtrl.Reset();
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
			_lotteryOwnsPhasing = true;
			HideSceneAndUI(GameplayVisibilityOwner.Lottery);
			CLevelLogicModule.NetCore.CS_SwitchPhasingNoAwait(GameScenePhasing.NoEntity, 0, 0, 0, 0f);
			return;
		}
		bool lotteryOwnsPhasing = _lotteryOwnsPhasing;
		_lotteryOwnsPhasing = false;
		if (lotteryOwnsPhasing)
		{
			CLevelLogicModule.NetCore.CS_SwitchPhasingNoAwait(GameScenePhasing.Main, 0, 0, 0, 0f);
		}
		ShowSceneAndUI(GameplayVisibilityOwner.Lottery).Forget();
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		if (createConfig.isFullScreen)
		{
			if (isShow && curVisualFullScreenCount > 0)
			{
				CLevelLogicModule.NetCore.CS_TryPauseLevelOnSingleMode(isPause: true);
			}
			else if (!isShow && curVisualFullScreenCount <= 0)
			{
				CLevelLogicModule.NetCore.CS_TryPauseLevelOnSingleMode(isPause: false);
			}
		}
	}

	private void OnStartGuideBattle(int cid, int conectingLoadingType)
	{
		if (conectingLoadingType != 0)
		{
			Singleton<LoadingModule>.Instance.StartLoading((LoadingModule.LoadingType)conectingLoadingType, null);
		}
		ProcessGuideBattle(cid).Forget();
	}

	private async UniTaskVoid ProcessGuideBattle(int cid)
	{
		BattleEndData battleEndData = await Singleton<BattleManager>.Instance.CreateLocalFakeBattle(cid);
		CLevelLogicModule.NetCore.CS_RepoGuideBattleEnd(battleEndData.successTeam);
	}

	protected override void OnHideScene()
	{
		cameraCtrl.SetCameraActive(value: false);
		entityCtrl.GetMainCharacter().SwitchSceneLocation(PlayerAvatarSceneLocationType.OutOfRange).Forget();
		sceneCtrl.SetBaseObjActive(isActive: false);
	}

	protected override async UniTask OnShowScene()
	{
		sceneCtrl.SetBaseObjActive(isActive: true);
		cameraCtrl.SetCameraActive(value: true);
		await entityCtrl.GetMainCharacter().SwitchSceneLocation(PlayerAvatarSceneLocationType.Home);
	}

	protected override async UniTask ShowSceneAndUI(GameplayVisibilityOwner owner = GameplayVisibilityOwner.None)
	{
		if (isValid)
		{
			await ShowScene(owner);
			if (isValid)
			{
				await ShowDefautUI(owner);
			}
		}
	}

	private void OnStorySwitchPhasingToStageZone()
	{
		_lotteryOwnsPhasing = false;
		entityCtrl.GetMainCharacter().SetVisible(value: false);
	}

	private void OnStorySwitchPhasingToMain()
	{
		entityCtrl.GetMainCharacter().SetVisible(value: true);
	}

	public async UniTask PrepareMiniGame()
	{
		HideDefautUI(GameplayVisibilityOwner.MiniGame);
		ManagerCenter.UI.CloseAllWindow();
		await levelPlayCtrl.SwitchPhasing(GameScenePhasing.OnlyAreaEntity);
		await entityCtrl.GetMainCharacter().SwitchSceneLocation(PlayerAvatarSceneLocationType.OutOfRange);
	}

	public async UniTask RecoverSceneAfterMiniGame(Vector3 mainPos, float rotationY)
	{
		await ShowDefautUI(GameplayVisibilityOwner.MiniGame);
		await entityCtrl.GetMainCharacter().SwitchSceneLocation(PlayerAvatarSceneLocationType.Home);
		await levelPlayCtrl.SwitchPhasing(GameScenePhasing.Main, mainPos, rotationY);
	}

	public void OnTeamWipe(long playerId, long leaderHeroId)
	{
		foreach (KeyValuePair<int, LevelCharacterEntity> heroEntity in entityCtrl.heroEntities)
		{
			if (heroEntity.Value.dynLevelHero.id == leaderHeroId)
			{
				heroEntity.Value.GetAnimationComponent().PlayDie();
				break;
			}
		}
		DynLevelPlayer levelPlayer = levelPlayCtrl.levelPlayer;
		if (playerId == levelPlayer.id)
		{
			playerCharacterCtrl.Standby(StandbyStateLockReason.TeamWipe);
			UILevelGameOver.ShowAfterCameraEnable().Forget();
		}
	}

	private void OnChangeSceneAsset(int regionCid, int sceneCid)
	{
		if (levelRegion.cid == regionCid)
		{
			levelRegion.ChangeCustomScene(sceneCid);
		}
	}

	public override void Dispose()
	{
		isValid = false;
		RemoveListeners();
		HideDefautUI();
		base.Dispose();
	}

	protected override void OnDispose()
	{
		playerCharacterCtrl?.EndFsm();
		playerCharacterCtrl = null;
		sceneCtrl = null;
		entityCtrl = null;
		displayObjCtrl = null;
		entityAdditionalViewCtrl = null;
		cameraCtrl = null;
		navigationCtrl = null;
		areaCtrl = null;
		mediaCtrl = null;
		miniGameCtrl = null;
		uilevelInput = null;
	}
}
