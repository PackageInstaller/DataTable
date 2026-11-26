using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Azur.Gameplay.WorldAbility;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterEntity : WorldEntity
{
	public struct IndicatorInfo
	{
		public bool isShow;

		public Vector2 indicatorPosition;

		public float indicatorAngle;

		public float distance;

		public int state;
	}

	public static bool CanOpenMonsterState = true;

	[NonSerialized]
	public new MonsterData data;

	[NonSerialized]
	public new MonsterHandler handler;

	private EEntityScene m_monsterScene;

	private int m_cameraIndex = -1;

	private int m_BornShowProcessID;

	private bool m_IsDisappearing;

	private HashSet<VisibleConst.EBattleBloodShowReason> m_BattleBloodShowReasons = new HashSet<VisibleConst.EBattleBloodShowReason>();

	private ESkillPreloadTier m_skillPreloadTier;

	private bool m_skillPreloadDone;

	private bool m_cutToBattle;

	private int m_ShowBloodTimer = -1;

	private int m_RecoveringBloodShowProcessCount;

	public override string className => "MonsterEntity";

	public override float defaultUpdatePriorityDistance
	{
		get
		{
			MonsterData monsterData = data;
			if (monsterData != null && monsterData.config.enemyType == 1)
			{
				return 100f;
			}
			return base.defaultUpdatePriorityDistance;
		}
	}

	public bool IsInBattle => m_monsterScene == EEntityScene.Battle;

	public bool IsInBattleRelatedScene => IsBattleRelatedScene(m_monsterScene);

	public bool IsDisappearing => m_IsDisappearing;

	public static bool IsBattleRelatedScene(EEntityScene scene)
	{
		if (scene != EEntityScene.Battle && scene != EEntityScene.BattlePerform && scene != EEntityScene.FlightGameplay)
		{
			return scene == EEntityScene.CoolRunningGameplay;
		}
		return true;
	}

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as MonsterData;
		if (handler != null)
		{
			this.handler = handler as MonsterHandler;
		}
		base.Ctor(data, handler);
		GameRuntimeStats.monsterCount++;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		InitMoveType();
		InitRVOController();
		SetFlashEffectActive();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroLevelChange, OnEventPlayerLevelChange);
		AzurWorld.formationMgr.RegisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
		data.BelongGroup?.AddRelationChangeListen(OnRelationChangeListen);
	}

	private void OnRelationChangeListen(bool arg1, FightSetInfo arg2)
	{
		if (!data.isMainControl || arg1 || arg2.BattleRelationSetType != EBattleRelationSetType.Player)
		{
			return;
		}
		uint num = (uint)arg2.UUID;
		if (num == AzurWorld.playerMgr.myPlayerId)
		{
			Dictionary<int, FormationHero> formationHeroes = AzurWorld.playerMgr.myPlayerData.formationHeroes;
			if (formationHeroes == null)
			{
				return;
			}
			{
				foreach (FormationHero value in formationHeroes.Values)
				{
					data.hitRecordProperty.RemoveHitRecord(value.createData.heroGuid, HitRecordProperty.EClearEventType.ExitBattle);
				}
				return;
			}
		}
		Dictionary<ulong, OtherPlayerFormationHero> dictionary = AzurWorld.playerMgr.GetOtherPlayerData(num)?.formationHeroes;
		if (dictionary == null)
		{
			return;
		}
		foreach (OtherPlayerFormationHero value2 in dictionary.Values)
		{
			data.hitRecordProperty.RemoveHitRecord(value2.createData.heroGuid, HitRecordProperty.EClearEventType.ExitBattle);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		string modelPath = data.unitConfig.GetModelPath(data.SpecialParam);
		model = await ModelManager.Get(modelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: false, _token, isHighPriority: true);
		if (model == null)
		{
			MJLog.LogError(StringTool.Format("未成功加载模型：{0} unitConfig: {1} specialParam：{2}", modelPath, data.unitConfig.id, data.SpecialParam), ELogModule.EnemyGroup);
		}
		data.transform.Initialize(model.gameObject);
		useUnityRootMotion = false;
		await base.InitCom(_token);
		for (int i = 0; i < data.config.GetMoveType().Count; i++)
		{
			data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)data.config.GetMoveType().get_Item(i));
		}
		ControlProperty.EMoveType defaultMoveType = (ControlProperty.EMoveType)data.config.defaultMoveType;
		if (data.BelongGroup != null)
		{
			TDWorldEnemyGroup tDWorldEnemyGroup = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(data.BelongGroup.GroupID);
			if (tDWorldEnemyGroup.GetDefaultMoveType(data.BelongUnit.ObjIndex) > 0)
			{
				defaultMoveType = (ControlProperty.EMoveType)tDWorldEnemyGroup.GetDefaultMoveType(data.BelongUnit.ObjIndex);
			}
		}
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		data.controlProperty.SetDefaultMoveType(defaultMoveType);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
		MonsterHandler monsterHandler = handler;
		monsterHandler.customElementExecuteRuleHandler = (BaseHandler.CustomElementExecuteDelegate)Delegate.Combine(monsterHandler.customElementExecuteRuleHandler, new BaseHandler.CustomElementExecuteDelegate(CustomElementExecuteRuleHandler));
		data.aliveProperty.SetPreBreakThresholdPercent((float)data.config.breakPoint / 10000f);
		OnSetStarColor(data.ColorfulId);
	}

	public override void SetAnimatorInfo()
	{
		data.animator.SetOverrideTypeId(0);
		data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
		data.animator.cullingMode = AnimatorCullingMode.CullCompletely;
		data.animator.speed = 1f;
		if (data.config.weaponOverride > 0)
		{
			data.animator.SetOverrideTypeId(data.config.weaponOverride, refreshClip: true);
		}
		else
		{
			data.animator.SetOverrideTypeId(101);
		}
	}

	private bool CustomElementExecuteRuleHandler(IElement element)
	{
		if (element.affectedEntityType != EEntityTypeFilter.NONE && !EntityUtility.CheckAffectedEntityType(data.entityType, element.affectedEntityType))
		{
			return false;
		}
		if (data.BelongGroup != null)
		{
			return WorldHelper.CanElementEffect(data.BelongGroup, element);
		}
		return true;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await InitBattleSystem(_token);
		await base.InitSystem(_token);
		await AddSystem(ClassManager.Get<EntityTagAbilitySystem>(), _token);
		await AddSystem(ClassManager.Get<MonsterWorldAlertSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldWaitColliderLoadSystem>(), _token);
		await AddSystem(ClassManager.Get<HudSystem>(), _token);
		await AddSystem(ClassManager.Get<EntityTipSystem>(), _token);
		await AddSystem(ClassManager.Get<RailMoveSystem>(), _token);
		if (data.config.weaponDefault > 0)
		{
			await AddSystem(ClassManager.Get<WeaponSystem>(), _token);
		}
		if (data.config.IsMultipleHp())
		{
			await AddSystem(ClassManager.Get<MonsterMultipleHpSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<SwimSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		state.updateMode = EFsmUpdateMode.EntityUpdate;
	}

	private async UniTask InitBattleSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<LookAtSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<FXRandomSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCounterActionSystem>(), _token);
		await AddSystem(ClassManager.Get<MonsterTargetListSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		if (Macro.MONSTER_EFFECT_LOW_QUALITY && AppConfigManager.IsMobilePlatform)
		{
			await AddSystem(ClassManager.Get<MonsterEffectQualitySystem>(), _token);
		}
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		if (data.config.isCanBreak)
		{
			await AddSystem(ClassManager.Get<WeakBreakSystem>(), _token);
			await AddSystem(ClassManager.Get<WeaknessPointToBreakSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<ExitBattleSystem>(), _token);
		await AddSystem(ClassManager.Get<MonsterControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveBoneShakerSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveHitSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<MonsterCatchSystem>(), _token);
		await AddSystem(ClassManager.Get<MonsterSearchSystem>(), _token);
		await AddSystem(ClassManager.Get<ChangeMaterialParamSystem>(), _token);
	}

	protected override void InitService()
	{
		base.InitService();
		NetBehaviourInit();
	}

	public async UniTask CutToBattleAsync(CancellationToken? _token = null)
	{
		if (m_monsterScene == EEntityScene.Battle)
		{
			MJLog.LogError("check why Monster Battle Twice");
			return;
		}
		if (Macro.MONSTER_SKILL_DISTANCE_PRELOAD && !m_skillPreloadDone)
		{
			if (m_skillPreloadTier < ESkillPreloadTier.Full)
			{
				RequestSkillPreload(ESkillPreloadTier.Full);
			}
			await UniTask.WaitUntil(() => m_skillPreloadDone, PlayerLoopTiming.Update, _token.GetValueOrDefault());
		}
		else if (Macro.MONSTER_SKILL_BATTLE_PRELOAD)
		{
			PreloadComponent preloadCom = EntityManager.GetPreloadComponent(data.entityId);
			bool preloadSkillCreated = false;
			preloadCom.childPreload = PreloadSkillComponent.Create(data, () =>
			{
				preloadSkillCreated = true;
			}, preloadCom.Priority);
			if (!preloadSkillCreated)
			{
				await UniTask.WaitUntil(() => preloadSkillCreated, PlayerLoopTiming.Update, _token.GetValueOrDefault());
			}
			if (SkillUtility.GameModeSkillPreloader.HasGameModeSkillToPreload)
			{
				await SkillUtility.GameModeSkillPreloader.PreloadCurrentGameModeSkills(EEntityType.Monster, data.entityId, data.controllerHash, preloadSkillAnimation: false, preloadCom, _token.GetValueOrDefault());
			}
		}
		await AddSkillSystem(_token);
		data.SetBattlefieldBornPosition(transform.position);
		data.SetBattlefieldBornForward(transform.forward);
		RemoveSystem<MonsterTouchIntoBattleSystem>();
		ChangeToSceneState(EEntityScene.Battle);
		await UniTask.Yield(_token.Value);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.MonsterSceneStateChange, VarList.Get() < 1 < data.entityId);
		await UniTask.Yield(_token.Value);
		state.SetBool(state.globalData.InBattle, v: true);
		data.animator.useLod = false;
		data.animator.blackBoard.isBattle = true;
		data.animator.SetBool(AnimParamHash.InBattle, value: true);
		data.animator.SetCullingMode(AnimatorCullingMode.AlwaysAnimate, ECullingModeLayer.Battle);
		if (data.config.weaponOverride <= 0)
		{
			data.animator.SetOverrideTypeId(0);
		}
		CutInBattleAnimator();
		if (data.summonProperty.IsSummon())
		{
			data.SetPlayerNetworkState(ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(data.UUID));
			RefreshEnemyGroupControlState();
		}
		else
		{
			RefreshEnemyGroupControlState();
		}
		if (data.aliveState == EEntityAliveState.Alive)
		{
			SetBattleBloodShow(show: true, VisibleConst.EBattleBloodShowReason.InBattle);
		}
		await UniTask.Yield(_token.Value);
		if (EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && LockUtility.IsEnemy(data.campType, aliveEntity.data.campType))
		{
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
			string unlockBossCameraPath = data.unitConfig.GetUnlockBossCameraPath();
			int unlockBossCameraPriority = data.unitConfig.unlockBossCameraPriority;
			EWorldCameraType type = EWorldCameraType.BossBattle;
			if (newBigWorldCameraTacticsManager != null)
			{
				m_cameraIndex = newBigWorldCameraTacticsManager.ChangeWorldCameraParams(type, unlockBossCameraPath, unlockBossCameraPriority);
			}
		}
		avatarBehaviour.renderBev.ApplyUpdateWhenOffscreen(val: true, EUpdateWhenOffscreenLayer.Battle);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		if ((bool)biologyAvatar)
		{
			SetAssetLoadPriority(biologyAvatar);
		}
		worldData.SetCollisionType(data.config.collisionType);
		AzurWorld.RVOMgr.RefreshRVOCtrl(worldData.RVOCtrl, (EColliderDefinitionType)worldData.collisionType);
		SetMovementHighLevel(isHighLevel: true, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
	}

	public void CutToBattle()
	{
		if (m_monsterScene == EEntityScene.Battle)
		{
			MJLog.LogError("check why Monster Battle Twice");
		}
		else if (Macro.MONSTER_SKILL_DISTANCE_PRELOAD)
		{
			if (m_skillPreloadDone)
			{
				RealCutToBattle();
				return;
			}
			if (m_skillPreloadTier < ESkillPreloadTier.Full)
			{
				RequestSkillPreload(ESkillPreloadTier.Full);
			}
			m_cutToBattle = true;
		}
		else if (Macro.MONSTER_SKILL_BATTLE_PRELOAD)
		{
			PreloadComponent preloadComponent = EntityManager.GetPreloadComponent(data.entityId);
			preloadComponent.childPreload = PreloadSkillComponent.Create(data, PreloadModelSkill, preloadComponent.Priority);
		}
		else
		{
			RealCutToBattle();
		}
	}

	private void PreloadModelSkill()
	{
		if (!SkillUtility.GameModeSkillPreloader.HasGameModeSkillToPreload)
		{
			RealCutToBattle();
			return;
		}
		int currentGameModeHeroId = SkillUtility.GameModeSkillPreloader.CurrentGameModeHeroId;
		if (TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(currentGameModeHeroId) == null)
		{
			RealCutToBattle();
			return;
		}
		PreloadComponent preloadComponent = EntityManager.GetPreloadComponent(data.entityId);
		List<int> passiveSkillList = TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(currentGameModeHeroId).battleInfo).GetPassiveSkillList();
		PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
		preloadSkillComponent.Priority = preloadComponent.Priority;
		preloadSkillComponent.PreloadSkills(passiveSkillList, data.entityId, preloadSkillAnimation: false, data.controllerHash, RealCutToBattle);
		preloadComponent.childPreload.childPreload = preloadSkillComponent;
	}

	private void RealCutToBattle()
	{
		AddSkillSystem();
		data.SetBattlefieldBornPosition(transform.position);
		data.SetBattlefieldBornForward(transform.forward);
		RemoveSystem<MonsterTouchIntoBattleSystem>();
		ChangeToSceneState(EEntityScene.Battle);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.MonsterSceneStateChange, VarList.Get() < 1 < data.entityId);
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.abilityPath = "monsterBattle";
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph;
		moduleToEntityTagAbilityChange.moduleRid = data.entityId;
		Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		state.SetBool(state.globalData.InBattle, v: true);
		data.animator.useLod = false;
		data.animator.blackBoard.isBattle = true;
		data.animator.SetBool(AnimParamHash.InBattle, value: true);
		data.animator.SetCullingMode(AnimatorCullingMode.AlwaysAnimate, ECullingModeLayer.Battle);
		if (data.config.weaponOverride <= 0)
		{
			data.animator.SetOverrideTypeId(0);
		}
		CutInBattleAnimator();
		RefreshEnemyGroupControlState();
		if (data.aliveState == EEntityAliveState.Alive)
		{
			SetBattleBloodShow(show: true, VisibleConst.EBattleBloodShowReason.InBattle);
		}
		if (EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && LockUtility.IsEnemy(data.campType, aliveEntity.data.campType))
		{
			NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
			string unlockBossCameraPath = data.unitConfig.GetUnlockBossCameraPath();
			int unlockBossCameraPriority = data.unitConfig.unlockBossCameraPriority;
			EWorldCameraType type = EWorldCameraType.BossBattle;
			if (newBigWorldCameraTacticsManager != null)
			{
				m_cameraIndex = newBigWorldCameraTacticsManager.ChangeWorldCameraParams(type, unlockBossCameraPath, unlockBossCameraPriority);
			}
		}
		avatarBehaviour.renderBev.ApplyUpdateWhenOffscreen(val: true, EUpdateWhenOffscreenLayer.Battle);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		if ((bool)biologyAvatar)
		{
			SetAssetLoadPriority(biologyAvatar);
		}
		worldData.SetCollisionType(data.config.collisionType);
		AzurWorld.RVOMgr.RefreshRVOCtrl(worldData.RVOCtrl, (EColliderDefinitionType)worldData.collisionType);
		SetMovementHighLevel(isHighLevel: true, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
	}

	public async UniTask CutToWorldAsync(CancellationToken? token = null)
	{
		ChangeToSceneState(EEntityScene.World);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.MonsterSceneStateChange, VarList.Get() < 2 < data.entityId);
		await UniTask.Yield(token.Value);
		if (data.BelongGroup != null && data.BelongGroup.BattleContext.LeaveBattleReason == ELeaveBattleReason.MonsterLosePatience && data.BelongGroup.IsObjectControled)
		{
			SetBattleBloodShow(show: true, VisibleConst.EBattleBloodShowReason.HomingBack);
		}
		SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.InBattlePerform);
		SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.InBattle);
		state.SetBool(state.globalData.InBattle, v: false);
		data.animator.useLod = false;
		data.animator.blackBoard.isBattle = false;
		data.animator.SetBool(AnimParamHash.InBattle, value: false);
		data.animator.CancelCullingMode(ECullingModeLayer.Battle);
		if (data.config.weaponOverride <= 0)
		{
			data.animator.SetOverrideTypeId(101);
		}
		(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetWorldCameraParams(m_cameraIndex);
		m_cameraIndex = -1;
		await UniTask.Yield(token.Value);
		if (data.catchProperty != null)
		{
			data.catchProperty.SetCatchState(MonsterCatchProperty.ECatchState.Normal);
		}
		CutOutBattleAnimator();
		RefreshEnemyGroupControlState();
		await UniTask.Yield(token.Value);
		avatarBehaviour.renderBev.CancelUpdateWhenOffscreen(EUpdateWhenOffscreenLayer.Battle);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		if ((bool)biologyAvatar)
		{
			SetAssetLoadPriority(biologyAvatar);
		}
		SetMovementHighLevel(isHighLevel: false, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		worldData.SetCollisionType(data.config.worldCollisionType);
		AzurWorld.RVOMgr.RefreshRVOCtrl(worldData.RVOCtrl, (EColliderDefinitionType)worldData.collisionType);
	}

	public void CutToWorld()
	{
		ChangeToSceneState(EEntityScene.World);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.MonsterSceneStateChange, VarList.Get() < 2 < data.entityId);
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.abilityPath = "monsterBattle";
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph;
		moduleToEntityTagAbilityChange.moduleRid = data.entityId;
		Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		if (data.BelongGroup != null && data.BelongGroup.BattleContext.LeaveBattleReason == ELeaveBattleReason.MonsterLosePatience && data.BelongGroup.IsObjectControled)
		{
			SetBattleBloodShow(show: true, VisibleConst.EBattleBloodShowReason.HomingBack);
		}
		SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.InBattlePerform);
		SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.InBattle);
		state.SetBool(state.globalData.InBattle, v: false);
		data.animator.useLod = false;
		data.animator.blackBoard.isBattle = false;
		data.animator.SetBool(AnimParamHash.InBattle, value: false);
		data.animator.CancelCullingMode(ECullingModeLayer.Battle);
		if (data.config.weaponOverride <= 0)
		{
			data.animator.SetOverrideTypeId(101);
		}
		(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetWorldCameraParams(m_cameraIndex);
		m_cameraIndex = -1;
		if (data.catchProperty != null)
		{
			data.catchProperty.SetCatchState(MonsterCatchProperty.ECatchState.Normal);
		}
		CutOutBattleAnimator();
		RefreshEnemyGroupControlState();
		avatarBehaviour.renderBev.CancelUpdateWhenOffscreen(EUpdateWhenOffscreenLayer.Battle);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		if ((bool)biologyAvatar)
		{
			SetAssetLoadPriority(biologyAvatar);
		}
		SetMovementHighLevel(isHighLevel: false, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		worldData.SetCollisionType(data.config.worldCollisionType);
		AzurWorld.RVOMgr.RefreshRVOCtrl(worldData.RVOCtrl, (EColliderDefinitionType)worldData.collisionType);
	}

	public void CutToBattlePerform()
	{
		if (m_monsterScene == EEntityScene.World)
		{
			data.BelongGroup?.IncrementBattlePerformCount();
			ChangeToSceneState(EEntityScene.BattlePerform);
			worldData.SetCollisionType(data.config.collisionType);
			data.animator.CrossFadeInFixedTime("Engage_Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
			data.animator.blackBoard.isBattle = true;
			data.animator.SetBool(AnimParamHash.InBattle, value: true);
			state.SetBool(state.globalData.InBattle, v: true);
			state.ForceChangeState(EFsmStateType.EngageIdle);
			CutInBattleAnimator();
			RemoveSystem<MonsterWorldAlertSystem>();
			SetBattleBloodShow(show: true, VisibleConst.EBattleBloodShowReason.InBattlePerform);
			RefreshEnemyGroupControlState();
			SetMovementHighLevel(isHighLevel: true, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		}
	}

	public void CutOutBattlePerform()
	{
		if (m_monsterScene == EEntityScene.BattlePerform)
		{
			data.BelongGroup?.DecrementBattlePerformCount();
			ChangeToSceneState(EEntityScene.World);
			worldData.SetCollisionType(data.config.worldCollisionType);
			data.animator.blackBoard.isBattle = false;
			data.animator.SetBool(AnimParamHash.InBattle, value: false);
			state.SetBool(state.globalData.InBattle, v: false);
			CutOutBattleAnimator();
			AddSystem(ClassManager.Get<MonsterWorldAlertSystem>());
			SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.InBattlePerform);
			SetMovementHighLevel(isHighLevel: false, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		}
	}

	protected override void OnChangePlayerNetworkStateHandler()
	{
		base.OnChangePlayerNetworkStateHandler();
		RefreshEnemyGroupControlState();
	}

	public void CutToFlightGameplay()
	{
		if (m_monsterScene == EEntityScene.World)
		{
			ChangeToSceneState(EEntityScene.FlightGameplay);
			worldData.SetCollisionType(data.config.collisionType);
			data.animator.blackBoard.isBattle = true;
			data.animator.SetBool(AnimParamHash.InBattle, value: true);
			state.SetBool(state.globalData.InBattle, v: true);
			CutInBattleAnimator();
			SetMovementHighLevel(isHighLevel: true, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		}
	}

	public void CutOutFlightGameplay()
	{
		if (m_monsterScene == EEntityScene.World)
		{
			ChangeToSceneState(EEntityScene.FlightGameplay);
			worldData.SetCollisionType(data.config.collisionType);
			data.animator.CrossFadeInFixedTime("Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
			data.animator.blackBoard.isBattle = false;
			data.animator.SetBool(AnimParamHash.InBattle, value: false);
			state.SetBool(state.globalData.InBattle, v: false);
			CutOutBattleAnimator();
			SetMovementHighLevel(isHighLevel: false, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		}
	}

	public void CutToCoolRunningGameplay()
	{
		if (m_monsterScene == EEntityScene.World)
		{
			ChangeToSceneState(EEntityScene.CoolRunningGameplay);
			worldData.SetCollisionType(data.config.collisionType);
			data.animator.blackBoard.isBattle = true;
			data.animator.SetBool(AnimParamHash.InBattle, value: true);
			state.SetBool(state.globalData.InBattle, v: true);
			CutInBattleAnimator();
			SetMovementHighLevel(isHighLevel: true, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		}
	}

	public void CutOutCoolRunningGameplay()
	{
		if (m_monsterScene == EEntityScene.World)
		{
			ChangeToSceneState(EEntityScene.CoolRunningGameplay);
			worldData.SetCollisionType(data.config.collisionType);
			data.animator.CrossFadeInFixedTime("Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
			data.animator.blackBoard.isBattle = false;
			data.animator.SetBool(AnimParamHash.InBattle, value: false);
			state.SetBool(state.globalData.InBattle, v: false);
			CutOutBattleAnimator();
			SetMovementHighLevel(isHighLevel: false, WorldConst.EWorldEntityMovementHighLODSourceType.Battle);
		}
	}

	private void ChangeToSceneState(EEntityScene _state)
	{
		if (m_monsterScene == _state)
		{
			return;
		}
		if (m_monsterScene == EEntityScene.BattlePerform && _state == EEntityScene.Battle)
		{
			CutOutBattlePerform();
		}
		using MonsterChangeSceneStateTransmitArgs monsterChangeSceneStateTransmitArgs = ClassManager.Get<MonsterChangeSceneStateTransmitArgs>();
		monsterChangeSceneStateTransmitArgs.from = m_monsterScene;
		monsterChangeSceneStateTransmitArgs.to = _state;
		Transmit(ETransmitType.MonsterChangeSceneState, monsterChangeSceneStateTransmitArgs);
		monsterChangeSceneStateTransmitArgs.Free();
		m_monsterScene = _state;
		UpdateFrameUpdatePriorityByScene(_state);
		EntityManager.RefreshEntityTypeDegradeState(this);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MonsterSceneStateChange, VarList.Get() < data.entityId < (int)_state);
	}

	private void UpdateFrameUpdatePriorityByScene(EEntityScene scene)
	{
		if (IsBattleRelatedScene(scene))
		{
			forceFrameUpdatePriority = EFrameUpdatePriority.High;
			FrameUpdatePriority = EFrameUpdatePriority.High;
		}
		else
		{
			forceFrameUpdatePriority = EFrameUpdatePriority.MAX;
		}
	}

	public void OnAOILevelChanged(EAOILevel level)
	{
		if (!Macro.MONSTER_SKILL_DISTANCE_PRELOAD || level < EAOILevel.Level_0)
		{
			return;
		}
		MonsterData monsterData = data;
		if (monsterData == null || monsterData.config.enemyType != 1)
		{
			if (level <= EAOILevel.Level_0_1)
			{
				RequestSkillPreload(ESkillPreloadTier.Full);
			}
			else if (level <= EAOILevel.Level_0_2)
			{
				RequestSkillPreload(ESkillPreloadTier.Config);
			}
		}
	}

	private void RequestSkillPreload(ESkillPreloadTier targetTier)
	{
		if (m_skillPreloadTier >= targetTier)
		{
			return;
		}
		PreloadComponent preloadComponent = EntityManager.GetPreloadComponent(data.entityId);
		if (preloadComponent != null)
		{
			if (targetTier == ESkillPreloadTier.Config && m_skillPreloadTier < ESkillPreloadTier.Config)
			{
				PreloadSkillComponent skillPreload = PreloadSkillComponent.Create(data, null, LoadPriority.Mid, ESkillPreloadPhase.High);
				preloadComponent.AddSkillPreload(skillPreload);
			}
			if (targetTier == ESkillPreloadTier.Full && m_skillPreloadTier < ESkillPreloadTier.Full)
			{
				PreloadSkillComponent skillPreload2 = PreloadSkillComponent.Create(data, OnSkillResourcesDone, LoadPriority.Low, ESkillPreloadPhase.Low);
				preloadComponent.AddSkillPreload(skillPreload2);
			}
			m_skillPreloadTier = targetTier;
		}
	}

	private void OnSkillResourcesDone()
	{
		m_skillPreloadTier = ESkillPreloadTier.Ready;
		m_skillPreloadDone = true;
		if (m_cutToBattle)
		{
			PreloadModelSkill();
			m_cutToBattle = false;
		}
	}

	public void ResetMonsterState()
	{
		using (EntityExitBattleTriggerParams entityExitBattleTriggerParams = ClassManager.Get<EntityExitBattleTriggerParams>())
		{
			entityExitBattleTriggerParams.entity = _bindHandle;
			SmartTriggerManager.Trigger(ETriggerType.EntityExitBattle, entityExitBattleTriggerParams);
		}
		Transmit(ETransmitType.EntityExitBattle, null);
	}

	public void CutInBattleAnimator()
	{
		StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
		for (int i = 0; i < data.config.GetMoveType().Count; i++)
		{
			switch ((ControlProperty.EMoveType)data.config.GetMoveType().get_Item(i))
			{
			case ControlProperty.EMoveType.Ground:
				stateModeTypeMask |= StateModeTypeMask.KiboBattle3CGround | StateModeTypeMask.KiboBeHitGround;
				break;
			case ControlProperty.EMoveType.Air:
				stateModeTypeMask |= StateModeTypeMask.KiboBattle3CAir | StateModeTypeMask.KiboBeHitAir;
				break;
			case ControlProperty.EMoveType.WaterSurface:
				stateModeTypeMask |= StateModeTypeMask.KiboBattle3CAir | StateModeTypeMask.KiboBeHitAir;
				break;
			}
		}
		AnimatorControllerManager.SetPriority(data.controllerHash, data.entityId, stateModeTypeMask);
		string text = data.animatorTimelinePreloadPath ?? null;
		if (string.IsNullOrEmpty(text))
		{
			text = ((!AzurAssets.CheckLocationValid(data.unitConfig.animatorConfig[10])) ? data.unitConfig.animatorConfig[4] : data.unitConfig.animatorConfig[10]);
		}
		if (AzurAssets.CheckLocationValid(text))
		{
			AnimatorTimelineManager.AddStateMode(text, data.entityId, stateModeTypeMask);
		}
	}

	public void CutOutBattleAnimator()
	{
		StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
		for (int i = 0; i < data.config.GetMoveType().Count; i++)
		{
			switch ((ControlProperty.EMoveType)data.config.GetMoveType().get_Item(i))
			{
			case ControlProperty.EMoveType.Ground:
				stateModeTypeMask |= StateModeTypeMask.KiboBattle3CGround | StateModeTypeMask.KiboBeHitGround;
				break;
			case ControlProperty.EMoveType.Air:
				stateModeTypeMask |= StateModeTypeMask.KiboBattle3CAir | StateModeTypeMask.KiboBeHitAir;
				break;
			case ControlProperty.EMoveType.WaterSurface:
				stateModeTypeMask |= StateModeTypeMask.KiboBattle3CAir | StateModeTypeMask.KiboBeHitAir;
				break;
			}
		}
		AnimatorControllerManager.UnsetPriority(data.controllerHash, data.entityId, stateModeTypeMask);
	}

	public void SetBattleBloodShow(bool show, VisibleConst.EBattleBloodShowReason reason)
	{
		if (!IsValid())
		{
			return;
		}
		bool flag = m_BattleBloodShowReasons.Count > 0;
		if (show)
		{
			m_BattleBloodShowReasons.Add(reason);
		}
		else
		{
			m_BattleBloodShowReasons.Remove(reason);
		}
		if (m_BattleBloodShowReasons.Count > 0 == flag)
		{
			return;
		}
		if (m_BattleBloodShowReasons.Count > 0)
		{
			if (data.config.enemyType != 1)
			{
				GetAddSystem<FloatingBarSystem>();
			}
			GetSystem<HudSystem>().SetHudVisibleExceptBuff(isShow: false);
		}
		else
		{
			if (data.config.enemyType != 1)
			{
				RemoveSystem<FloatingBarSystem>();
			}
			GetSystem<HudSystem>().SetHudVisibleExceptBuff(isShow: true);
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public void BornToWorld()
	{
		GraduallyFade(visible: true, 1f);
	}

	public void BornToBattle(bool hasDelay = true, Action endCall = null)
	{
		AzurWorld.visbleMgr.SetEntityVisible(show: false, data.entityId, EEntityHideSource.MonsterBornFade);
		RecycleBornShowProcess();
		SerialProcess process = SerialProcess.GetProcess(null);
		if (hasDelay)
		{
			process.AddProcess(WaitProcess.GetProcess(2f));
		}
		process.AddProcess(FuncProcess.GetProcess(() =>
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, data.entityId, EEntityHideSource.MonsterBornFade);
			MediaPackUtility.MediaPackPlay("pre_common_monster_birth", _bindHandle, 1f, EEffectBindType.Local);
			if (!AzurWorld.StoryMgr.IsPlaying)
			{
				GraduallyFade(visible: true, 0.6f);
			}
		}));
		if (data.isMainControl)
		{
			process.AddProcess(WaitProcess.GetProcess(0.001f));
			process.AddProcess(FuncProcess.GetProcess(() =>
			{
				data.animator.CrossFadeInFixedTime("Walk_2", 0.25f);
			}));
			process.AddProcess(WaitProcess.GetProcess(0.8f));
			process.AddProcess(FuncProcess.GetProcess(() =>
			{
				data.animator.CrossFadeInFixedTime("Idle", 0.25f);
			}));
			process.AddProcess(WaitProcess.GetProcess(0.25f));
		}
		process.AddProcess(FuncProcess.GetProcess(CutToBattle));
		process.AddProcess(FuncProcess.GetProcess(endCall));
		process.AddProcess(FuncProcess.GetProcess(RecycleBornShowProcess));
		m_BornShowProcessID = AzurWorld.processMgr.StartProcess(process);
	}

	private void RecycleBornShowProcess()
	{
		if (m_BornShowProcessID > 0)
		{
			AzurWorld.processMgr.StopProcess(m_BornShowProcessID);
			m_BornShowProcessID = 0;
		}
	}

	public bool IsInBornToBattle()
	{
		return m_BornShowProcessID > 0;
	}

	public override void OnDead()
	{
		(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetWorldCameraParams(m_cameraIndex);
		m_cameraIndex = -1;
		if (data.gameplayTagContainer.HasTag("Monster.LosePatience"))
		{
			data.gameplayTagContainer.RemoveTag("Monster.LosePatience");
		}
		base.OnDead();
	}

	public EEntityScene GetMonsterScene()
	{
		return m_monsterScene;
	}

	public void SetFlashEffectActive(bool isActive = true)
	{
		if (!data.IsFlash)
		{
			return;
		}
		if (isActive)
		{
			if (data.flashParamMediaPackId == 0)
			{
				data.flashParamMediaPackId = MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH").value, _bindHandle, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
			}
		}
		else if (data.flashParamMediaPackId != 0)
		{
			MediaPackUtility.MediaPackRemove(BindHandle, data.flashParamMediaPackId);
			data.flashParamMediaPackId = 0;
		}
	}

	public void Disappear(float disappearTime)
	{
		if ((bool)characterMovement && (bool)characterMovement.collider)
		{
			characterMovement.collider.enabled = false;
		}
		GraduallyFade(visible: false, disappearTime);
		data.gameplayTagContainer.AddTag("Forbid");
		m_IsDisappearing = true;
	}

	private void SetAssetLoadPriority(BiologyAvatar biologyData)
	{
		int priority = (int)AssetLoadPriority.GetPriority("Battle_Monster_Model");
		biologyData?.SetAssetLoadPriority(priority);
	}

	private void OnEventPlayerLevelChange(EWorldEvent id, VarList args = null)
	{
		RefreshHubNameAndLevel();
	}

	private void OnSyncFormationServerData(EFormationEvent id, VarList args = null)
	{
		RefreshHubNameAndLevel();
	}

	private void RefreshHubNameAndLevel()
	{
		Transmit(ETransmitType.RefreshMonsterHUDNameAndLv, null);
	}

	public override void OnReset()
	{
		int entityId = data.entityId;
		if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
		{
			MJLog.LogError("[Debug] MonsterEntity被释放了0,id为： {0}", entityId, ELogModule.AOI);
		}
		AttackTokenManager.CancelRequest(BindHandle, ETokenType.Attack);
		SetFlashEffectActive(isActive: false);
		ServiceProxy.Instance.Get<AttributeService>().UnregisterEntityWatchers(_bindHandle);
		if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
		{
			MJLog.LogError("[Debug] MonsterEntity被释放了1,id为： {0}", entityId, ELogModule.AOI);
		}
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroLevelChange, OnEventPlayerLevelChange);
		AzurWorld.formationMgr.UnregisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
		data.BelongGroup?.RemoveRelationChangeListen(OnRelationChangeListen);
		NetBehaviourReset();
		m_BattleBloodShowReasons.Clear();
		if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
		{
			MJLog.LogError("[Debug] MonsterEntity被释放了2,id为： {0}", entityId, ELogModule.AOI);
		}
		if (m_IsDisappearing)
		{
			if ((bool)characterMovement && (bool)characterMovement.collider)
			{
				characterMovement.collider.enabled = true;
			}
			m_IsDisappearing = false;
		}
		if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
		{
			MJLog.LogError("[Debug] MonsterEntity被释放了3,id为： {0}", entityId, ELogModule.AOI);
		}
		RecycleBornShowProcess();
		(CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager).RemoveLookAtVisualCamera(data.unitConfig.looaAtCamera, data.entityId);
		(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetWorldCameraParams(m_cameraIndex);
		m_cameraIndex = -1;
		if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
		{
			MJLog.LogError("[Debug] MonsterEntity被释放了4,id为： {0}", entityId, ELogModule.AOI);
		}
		if (m_monsterScene == EEntityScene.BattlePerform)
		{
			data.BelongGroup?.DecrementBattlePerformCount();
		}
		ChangeToSceneState(EEntityScene.None);
		m_skillPreloadTier = ESkillPreloadTier.None;
		m_skillPreloadDone = false;
		m_cutToBattle = false;
		base.OnReset();
		data = null;
		handler = null;
		worldData = null;
		if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
		{
			MJLog.LogError("[Debug] MonsterEntity被释放了5,id为： {0}", entityId, ELogModule.AOI);
		}
		GameRuntimeStats.monsterCount--;
	}

	public override void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		if (syncServerDataType != ESyncServerDataType.EntityLevel)
		{
			return;
		}
		int level = (serverData as SyncLevelData).level;
		level = MyMath.Max(1, level);
		data.SetLevel(level);
		TDEnemyPack value = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData((data.EnemyPackId == 0) ? data.configId : data.EnemyPackId);
		int num = ((null != value) ? value.templateID : data.config.enemyType);
		int key = (3000 + num) * 1000 + level;
		TDTemplateValue baseValue = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data.unitPropertyConfig.baseAttributeId);
		TDTemplateValue extralValue = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, AttrInfo> dictionary = FormulaUtility.CalculateAttribute(baseValue, extralValue);
		if (data.config.IsMultipleHp())
		{
			data.aliveProperty.SetHpCount(data.config.GetHpIndex().Count);
			data.aliveProperty.SetHpIndex(0);
			if (dictionary.TryGetValue(5, out var value2))
			{
				data.SetMultipleHpInfo(value2, data.config.GetHpIndex());
				dictionary.set_Item(5, data.GetMultipleHpByHpIndex(0));
			}
		}
		else
		{
			dictionary.TryGetValue(5, out var _);
		}
		data.SetAllBasePropertyValue(dictionary);
		RefreshHubNameAndLevel();
	}

	public float GetColliderRadius()
	{
		CapsuleCollider component = transform.gameObject.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			Vector3 localScale = transform.localScale;
			float num = Math.Max(localScale.x, localScale.z);
			return component.radius * num;
		}
		return -1f;
	}

	public Vector3 GetColliderCenter()
	{
		CapsuleCollider component = transform.gameObject.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			return component.center;
		}
		return Vector3.zero;
	}

	public override void SetMovementControlType(EMovementDirectionType type)
	{
		data.controlProperty.SetMovementDirectionType(type);
		state.UpdateMovementDirectionType();
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent)
		{
			if (ai != null && ai.isRunning && ai.initialized)
			{
				ai.StopBehaviour();
			}
		}
		else if (ai != null && !ai.isRunning && ai.initialized)
		{
			ai.StartBehaviour();
		}
	}

	public void SetBornSkillShow()
	{
		Invoke(BornSkillShow, 0.1f);
	}

	private void BornSkillShow(float deltatime)
	{
		ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.SummonSkillShow);
	}

	public override void HandlePlayerInput()
	{
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent || data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
		{
			if (data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
			{
				EntityHandle player = GetPlayer();
				if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity?.entity.data.entityId != data.entityId)
				{
					state.globalData.movementInput = Vector2.zero;
				}
				else
				{
					state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
				}
				state.globalData.movementDirection = Vector3.right * state.globalData.movementInput.x;
				state.globalData.movementDirection += Vector3.forward * state.globalData.movementInput.y;
				if (data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(state.globalData.recordCameraValue);
				}
				else
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(CameraManager.mainCamera.transform);
				}
			}
			else
			{
				NavMeshAgent navmeshAgent = data.characterControlProperty.navmeshAgent;
				if (navmeshAgent != null && navmeshAgent.InPathing)
				{
					state.globalData.movementDirection = Vector3.forward;
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(navmeshAgent.nextPathPoint - transform.position);
				}
				else
				{
					state.globalData.movementDirection = Vector3.zero;
				}
			}
			data.inputVector = state.globalData.movementDirection.ToVector2XZ();
			Vector3 vector = transform.InverseTransformDirection(state.globalData.movementDirection);
			if (data.controlProperty.canMove)
			{
				data.animator.SetFloat(AnimParamHash.InputDir_X, vector.x);
				data.animator.SetFloat(AnimParamHash.InputDir_Y, vector.z);
			}
			if (data.controlProperty.interruptSkill && data.controlProperty.CanForceReceiveInputType(EInputEventType.Move) && state.globalData.movementDirection.magnitude > 0f)
			{
				using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
				skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
				skillEventTransmitArgs.inputControlType = EInputEventType.Move;
				Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
			}
			if (!data.controlProperty.canMove)
			{
				state.globalData.movementDirection = Vector3.zero;
			}
			data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, data.inputVector.magnitude);
			data.characterControlProperty.SetMovementDirection(state.globalData.movementDirection);
			data.moveProperty.SetMoveDirection(state.globalData.movementDirection);
			state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
			if (!(characterMovement == null))
			{
				Vector3 movementDirection = data.characterControlProperty.GetMovementDirection();
				if (movementDirection != Vector3.zero)
				{
					state.SetBool(state.globalData.Run, v: true);
					data.animator.SetBool(AnimParamHash.Running, value: true);
				}
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = data.animator.GetCurrentAnimatorStateInfo(0);
				data.animator.SetFloat(AnimParamHash.RunTimeProperty, (float)currentAnimatorStateInfo.normalizedTime);
				float magnitude = data.characterControlProperty.GetMovementDirection().magnitude;
				state.globalData.inputDirEaseX = Mathf.Lerp(state.globalData.inputDirEaseX, vector.x, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
				state.globalData.inputDirEaseY = Mathf.Lerp(state.globalData.inputDirEaseY, vector.z, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
				state.globalData.speedRate = Mathf.Lerp(state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
				if (movementDirection == Vector3.zero)
				{
					state.SetBool(state.globalData.Run, v: false);
					data.animator.SetBool(AnimParamHash.Running, value: false);
				}
				state.globalData.slopAngleEase = Mathf.Lerp(state.globalData.slopAngleEase, state.globalData.slopAngle, data.characterControlProperty.slopRotationAngle * Time.deltaTime);
				if (data.controlProperty.canMove)
				{
					data.animator.SetFloat(AnimParamHash.InputDirEase_X, state.globalData.inputDirEaseX);
					data.animator.SetFloat(AnimParamHash.InputDirEase_Y, state.globalData.inputDirEaseY);
				}
				data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(state.globalData.speedRate));
				data.moveProperty.OnAnyGround = data.characterControlProperty.IsGrounded();
				state.SetBool(state.globalData.OnGround, data.characterControlProperty.IsGrounded());
				data.animator.SetBool(AnimParamHash.OnGround, data.characterControlProperty.IsGrounded());
				data.animator.SetFloat(AnimParamHash.RunSpeedRate, data.aliveProperty.SpeedReviseRatio);
			}
		}
		else
		{
			_ = data.controlProperty.movementDirectionType;
			_ = 3;
		}
	}

	public IndicatorInfo GetIndicatorInfo(float widthScale = 0.4f, float heightScale = 0.3f)
	{
		Vector3 vector = (model.GetTransform("HitPoint") ? model.GetTransform("HitPoint").position : transform.position);
		Vector3 vector2 = CameraManager.mainCamera.WorldToViewportPoint(vector);
		Vector3 vector3 = Vector3.zero;
		float distance = float.MinValue;
		float indicatorAngle = 0f;
		bool flag = vector2.z < 0f;
		if (flag)
		{
			vector2.x = 1f - vector2.x;
			if ((double)vector2.y > 0.5)
			{
				vector2.y = 1f - vector2.y;
			}
			vector2.z = 0f - vector2.z;
		}
		bool flag2 = !flag && vector2.x > 0f && vector2.x < 1f && vector2.y > 0f && vector2.y < 1f;
		bool flag3 = true;
		if (EntityManager.ControllingEntity != null)
		{
			int num = TDGameTable.QueryInt(ConstType.INDICATOR_TYPE_DISTANCE_3);
			if ((distance = Vector3.Distance(vector, EntityManager.ControllingEntity.entity.transform.position)) > (float)num)
			{
				flag3 = false;
			}
		}
		if (!flag2 & flag3)
		{
			Vector2 normalized = new Vector2(vector2.x * 2f - 1f, vector2.y * 2f - 1f).normalized;
			Vector2 vector4 = new Vector2(Screen.width / 2, Screen.height / 2);
			float num2 = (float)Screen.width * widthScale;
			vector3 = vector4 + new Vector2(y: (float)Screen.height * heightScale * normalized.y, x: num2 * normalized.x);
			indicatorAngle = Mathf.Atan2(normalized.x, normalized.y) * 57.29578f;
		}
		return new IndicatorInfo
		{
			isShow = (!flag2 & flag3),
			indicatorPosition = vector3,
			indicatorAngle = indicatorAngle,
			distance = distance,
			state = (int)data.skillSyncInfo.curIndicatorState
		};
	}

	public bool CanBeChosen()
	{
		if (data != null)
		{
			return data.CanBeChosen;
		}
		return false;
	}

	internal void RestoreSummonMovementAfterCreateAck()
	{
		if (data.summonProperty.IsSummon() && data.isMainControl && data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled)
		{
			data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
			state?.UpdateMovementDirectionType();
		}
	}

	public void RefreshEnemyGroupControlState()
	{
		if (data.BelongGroup != null)
		{
			data.SetPlayerNetworkState((!data.BelongGroup.IsObjectControled) ? EPlayerNetworkState.RemoteControlled : EPlayerNetworkState.LocalControlled);
			if (data.playerNetworkState == EPlayerNetworkState.LocalControlled)
			{
				SetMovementControlType(EMovementDirectionType.AI);
			}
		}
		AddSkillSystem();
		GetSystem<AliveElementSystem>()?.SwitchControlState();
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode || Macro.IsBattleSimulator)
		{
			data.skillSyncInfo.SetSkillState(ESkillStateType.None);
			if (state != null)
			{
				EFsmStateType currentFsmStateType = state.currentFsmStateType;
				if ((currentFsmStateType == EFsmStateType.Skill || currentFsmStateType == EFsmStateType.JointStrikeSkill) && state.updateMode == EFsmUpdateMode.SkillUpdate)
				{
					state.updateMode = EFsmUpdateMode.EntityUpdate;
					if (data.animator != null)
					{
						data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
					}
				}
			}
			EntityManager.ClearSummonItems(data.UUID);
			EntityManager.ClearBullets(data.UUID);
			List<BaseElement> existElements = data.elementProperty.existElements;
			List<BaseElement> list = AzurCollectionPool<List<BaseElement>, BaseElement>.Get();
			List<int> switchControlRemoveElements = data.config.switchControlRemoveElements;
			if (switchControlRemoveElements != null)
			{
				foreach (BaseElement item in existElements)
				{
					foreach (int item2 in switchControlRemoveElements)
					{
						if (item2 == item.elementId)
						{
							list.Add(item);
						}
					}
				}
			}
			foreach (BaseElement item3 in list)
			{
				AliveElementSystem.FreeElementByUniqueID(item3.uniqueId, data.entityId);
			}
			list.Clear();
			AzurCollectionPool<List<BaseElement>, BaseElement>.Release(list);
			Transmit(ETransmitType.StopSkillEffect, null);
		}
		if (!data.isMainControl)
		{
			RemoveSystem<WorldAISystem>();
			RemoveSystem<WorldFSMSystem>();
			RemoveSystem<AliveGraphSystem>();
			RemoveSystem<DoMoveSystem>();
			ServiceProxy.Instance.Get<AttributeService>().UnregisterEntityWatchers(_bindHandle);
		}
		else
		{
			ServiceProxy.Instance.Get<AttributeService>().RegisterEntityWatchers(_bindHandle);
			if (GetSystem<DoMoveSystem>() == null)
			{
				AddSystem(ClassManager.Get<DoMoveSystem>());
			}
			if (m_monsterScene == EEntityScene.Battle)
			{
				RemoveSystem<WorldAISystem>();
				RemoveSystem<WorldFSMSystem>();
				if (GetSystem<AliveGraphSystem>() == null)
				{
					AddSystem(ClassManager.Get<AliveGraphSystem>());
				}
				if (ServiceProxy.Instance.Get<SkillService>().GetSkillDone(data.UUID, out var skillInfo))
				{
					ServiceProxy.Instance.Get<SkillService>().RemoveSkillDoneInfo(data.UUID);
					SkillProperty.Skill skill = data.skillProperty.GetSkill(skillInfo.skillId, ignoreMapped: true);
					if (skill == null || skill.skillPlayer == null)
					{
						return;
					}
					if (!skillInfo.isDone && skill.skillPlayer.interruptReplay)
					{
						List<BaseElement> existElements2 = data.elementProperty.existElements;
						List<BaseElement> list2 = AzurCollectionPool<List<BaseElement>, BaseElement>.Get();
						foreach (BaseElement item4 in existElements2)
						{
							if (item4.skillId == skillInfo.skillId)
							{
								list2.Add(item4);
							}
						}
						foreach (BaseElement item5 in list2)
						{
							AliveElementSystem.FreeElementByUniqueID(item5.uniqueId, data.entityId);
						}
						list2.Clear();
						AzurCollectionPool<List<BaseElement>, BaseElement>.Release(list2);
						state.ChangeState(EFsmStateType.Idle);
						if (!data.characterControlProperty.IsGrounded())
						{
							SetPosition(data.bornPos);
							SetRotation(data.bornRot);
						}
						SkillCDManager.SetSkillCoolTime(data, skillInfo.skillId, 0f);
						SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
						skillTransmitArgs.skillId = skillInfo.skillId;
						skillTransmitArgs.index = skillInfo.skillIndex;
						Transmit(ETransmitType.SkillStart, skillTransmitArgs);
						ClassManager.Free(skillTransmitArgs);
					}
				}
			}
			else if (m_monsterScene == EEntityScene.World || m_monsterScene == EEntityScene.BattlePerform)
			{
				RemoveSystem<AliveGraphSystem>();
				if (GetSystem<WorldFSMSystem>() == null)
				{
					AddSystem(ClassManager.Get<WorldFSMSystem>());
				}
				if (GetSystem<WorldAISystem>() == null)
				{
					AddSystem(ClassManager.Get<WorldAISystem>());
				}
			}
			SkillCDManager.ClearCD(data.UUID);
		}
		MoveToEndNoAlloc(GetSystem<AliveFsmSystem>());
		MoveToEndNoAlloc(GetSystem<AliveAnimatorSystem>());
		ServiceProxy.Instance.Get<PresentationService>().SyncPresentation(data.UUID, data.isMainControl);
	}

	public override void SetObjActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		bool show = data.controlProperty.show;
		base.SetObjActive(active, sourceType, hiddenType, priority, operaCount);
		if (show && !data.controlProperty.show)
		{
			GetSystem<MonsterWorldAlertSystem>()?.ResetEnterBattleRangeState();
		}
		int worldMapId = data.worldMapId;
		if (worldMapId == 0)
		{
			return;
		}
		bool flag = false;
		TDWorldmap value = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (value != null && value.expandParams.ContainsKey("specialRandomBornPos"))
		{
			flag = true;
		}
		else if (data.SpecialTypeParam > EMonsterSpecialType.Normal)
		{
			flag = true;
		}
		if (flag)
		{
			if (active && !show)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterDataAdd, VarList.Get() < worldMapId);
			}
			else if (!active & show)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterDataRemove, VarList.Get() < worldMapId);
			}
		}
	}

	public bool IsWaitingAppear()
	{
		return data.gameplayTagContainer.HasTag("Ecology.WaitAppear");
	}

	public bool IsCapturedByEEP()
	{
		return data.gameplayTagContainer.HasTag("Ecology.GroupBehavior");
	}

	private void NetBehaviourInit()
	{
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnEntityBasicInfoUpdate, OnReceiveBloodShow);
	}

	private void NetBehaviourReset()
	{
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnEntityBasicInfoUpdate, OnReceiveBloodShow);
		CloseRecoverBloodShow(isReset: true);
	}

	public void OnReceiveBloodShow(EServiceEvent id, VarList args)
	{
		if (args.GetUlong(0) == data.UUID && args.GetUint(1) == 5)
		{
			OpenRecoverBloodShow();
		}
	}

	public void OpenRecoverBloodShow()
	{
		AzurWorld.EnemyGroupMgr.OnMonsterEntityStartRecoverBloodShow();
		m_RecoveringBloodShowProcessCount++;
		if (data.aliveProperty.hpPercent >= 1f)
		{
			CloseRecoverBloodShow();
			return;
		}
		CheckForCancelBloodShowTimer();
		SetBattleBloodShow(show: true, VisibleConst.EBattleBloodShowReason.ServerHpRecover);
		int num = TDGameTable.GetDataByDefaultInt("FSM_FIGHT_TO_NORMAL_DEPARTURE_TIME", 10) + 2;
		m_ShowBloodTimer = Invoke((float d) =>
		{
			CloseRecoverBloodShow();
		}, num);
	}

	public void CloseRecoverBloodShow(bool isReset = false)
	{
		CheckForCancelBloodShowTimer();
		SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.ServerHpRecover);
		if (isReset)
		{
			if (m_RecoveringBloodShowProcessCount != 0)
			{
				AzurWorld.EnemyGroupMgr.OnMonsterEntityClearRecoverBloodShow(m_RecoveringBloodShowProcessCount);
				m_RecoveringBloodShowProcessCount = 0;
			}
		}
		else
		{
			AzurWorld.EnemyGroupMgr.OnMonsterEntityEndRecoverBloodShow();
			m_RecoveringBloodShowProcessCount--;
		}
	}

	private void CheckForCancelBloodShowTimer()
	{
		if (m_ShowBloodTimer != -1)
		{
			InvokeCancel(m_ShowBloodTimer);
			m_ShowBloodTimer = -1;
			AzurWorld.EnemyGroupMgr.OnMonsterEntityEndRecoverBloodShow();
			m_RecoveringBloodShowProcessCount--;
		}
	}
}
