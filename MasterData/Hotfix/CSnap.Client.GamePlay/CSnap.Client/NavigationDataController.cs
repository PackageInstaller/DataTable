#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class NavigationDataController
{
	public float CommonEnemyLifeTime = -1f;

	public float CommonEnemyFieldOfView = 60f;

	public float CommonEnemyRadius = 10f;

	private int maxTreasureBoxCount;

	private int currentTreasureBoxCount;

	private bool isStrongHoldDirty;

	public Dictionary<uint, short> StrongHoldData = new Dictionary<uint, short>();

	private Action<int, int> BoxCountChangeCallback;

	private IMatcher match = Matcher.AllOf(ComponentIndex<Game, BlipPropertScouterComponent>.value);

	public Dictionary<uint, BlipElement> PlayerDic = new Dictionary<uint, BlipElement>();

	public Dictionary<uint, EnemyBlipElement> EnemyDic = new Dictionary<uint, EnemyBlipElement>();

	public Dictionary<uint, TurretBlipElement> TurretDic = new Dictionary<uint, TurretBlipElement>();

	public Dictionary<uint, InteractBlipElement> InteractDic = new Dictionary<uint, InteractBlipElement>();

	public Dictionary<uint, DropItemBlipElement> DropItemDic = new Dictionary<uint, DropItemBlipElement>();

	public MissionBlipElement MissionBlip = new MissionBlipElement();

	public Entity LocalPlayerEntity;

	public Entity ObserverEntity;

	public GenericTeamId LocalTeamId = GenericTeamId.NoTeam;

	protected bool ShowAll;

	protected bool ShowPlayerNumber;

	public bool ShowDeadRadar;

	public bool Ready;

	private World _world;

	private EGameMode _gameMode = EGameMode.GM_None;

	private float intervalTime = 1f;

	private Vector3 targetPostion = Vector3.zero;

	private Vector3 targetRotation = Vector3.zero;

	public bool IsStrongHoldChange
	{
		get
		{
			return isStrongHoldDirty;
		}
		set
		{
			isStrongHoldDirty = value;
		}
	}

	private EGameMode GameMode
	{
		get
		{
			if (_gameMode == EGameMode.GM_None)
			{
				GameStateComponent gameStateComponent = _world?.GetSingletonComponent<GameStateComponent>(createNew: false);
				if (gameStateComponent != null)
				{
					_gameMode = gameStateComponent.GameMode;
				}
			}
			return _gameMode;
		}
	}

	public void InitEvent()
	{
		if (LevelUtils.ChecKWorldValid(_world))
		{
			IMessageSystem service = _world.GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service?.AddListenerCB<uint>(7900u, CreateStrongHold);
				service?.AddListenerCB<uint>(7901u, RemoveStrongHold);
				service?.AddListenerCB<uint, short>(7902u, RefreshStrongHold);
				service?.AddListenerCB<uint>(7000u, CreatePlayer);
				service?.AddListenerCB<uint>(7001u, RemovePlayer);
				service?.AddListenerCB<uint>(7005u, CreateEnemy);
				service?.AddListenerCB<uint>(7006u, RemoveEnemy);
				service?.AddListenerCB<uint, uint>(7007u, TakenDamagEnemy);
				service?.AddListenerCB<uint>(7100u, CreateTurret);
				service?.AddListenerCB<uint>(7101u, RemoveTurret);
				service?.AddListenerCB<uint>(7102u, TakenDamagTurret);
				service.AddListenerCB<uint, uint>(8100u, OnCameraFollowEntityChanged);
				service?.AddListenerCB<uint>(6510u, CreateInteract);
				service?.AddListenerCB<uint, int>(6511u, ChangeInteractState);
				service?.AddListenerCB<uint>(6512u, RemoveInteract);
				service?.AddListenerCB<uint>(6513u, RemoveInteract);
			}
		}
	}

	public void RemoveEvent()
	{
		if (LevelUtils.ChecKWorldValid(_world))
		{
			IMessageSystem service = _world.GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service?.RemoveListenerCB<uint>(7900u, CreateStrongHold);
				service?.RemoveListenerCB<uint>(7901u, RemoveStrongHold);
				service?.RemoveListenerCB<uint, short>(7902u, RefreshStrongHold);
				service?.RemoveListenerCB<uint>(7000u, CreatePlayer);
				service?.RemoveListenerCB<uint>(7001u, RemovePlayer);
				service?.RemoveListenerCB<uint>(7005u, CreateEnemy);
				service?.RemoveListenerCB<uint>(7006u, RemoveEnemy);
				service?.RemoveListenerCB<uint, uint>(7007u, TakenDamagEnemy);
				service?.RemoveListenerCB<uint>(7100u, CreateTurret);
				service?.RemoveListenerCB<uint>(7101u, RemoveTurret);
				service?.RemoveListenerCB<uint>(7102u, TakenDamagTurret);
				service?.RemoveListenerCB<uint, uint>(8100u, OnCameraFollowEntityChanged);
				service?.RemoveListenerCB<uint>(6510u, CreateInteract);
				service?.RemoveListenerCB<uint, int>(6511u, ChangeInteractState);
				service?.RemoveListenerCB<uint>(6512u, RemoveInteract);
				service?.RemoveListenerCB<uint>(6513u, RemoveInteract);
			}
		}
	}

	public void CreatePlayer(uint dataEntityId)
	{
		if (!PlayerDic.TryGetValue(dataEntityId, out var value))
		{
			value = new BlipElement();
			value.Init();
			value.EntityID = dataEntityId;
			PlayerDic.Add(dataEntityId, value);
		}
	}

	public void RemovePlayer(uint dataEntityId)
	{
		if (PlayerDic.ContainsKey(dataEntityId))
		{
			PlayerDic.Remove(dataEntityId);
		}
	}

	public void CreateEnemy(uint dataEntityId)
	{
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(dataEntityId);
		bool flag = false;
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		if (component.InstanceInfo.MiniMapIcon > 0)
		{
			flag = true;
		}
		if (!flag)
		{
			MonsterInstanceIdComponent component2 = entity.GetComponent<MonsterInstanceIdComponent, Game>();
			if (component2 != null && component2.StaticSpawnPoint)
			{
				flag = true;
			}
		}
		uint teamGroupId = TeamUtils.GetTeamGroupId(_world, entity);
		eMapMonsterType eMapMonsterType2 = eMapMonsterType.None;
		if (component.InstanceInfo.MiniMapIcon > 0)
		{
			eMapMonsterType2 = eMapMonsterType.WildMonster;
		}
		else if (GameModeUtils.IsARAMorARAMRankMode(_world))
		{
			if (TeamUtils.GetTeamCamp(_world, entity) != ECamp.Player)
			{
				eMapMonsterType2 = eMapMonsterType.ARAM_Neutral;
			}
			else
			{
				eMapMonsterType2 = ((teamGroupId == LocalTeamId.TeamId) ? eMapMonsterType.ARAM_Friend : eMapMonsterType.ARAM_Enemy);
			}
		}
		else if (GameConfigManager.GetCurModeConfigData(_world).MonsterIndicatorId != 0)
		{
			eMapMonsterType2 = eMapMonsterType.Normal;
		}
		switch (eMapMonsterType2)
		{
		case eMapMonsterType.None:
			return;
		case eMapMonsterType.Normal:
			if (!flag)
			{
				return;
			}
			break;
		}
		if (!EnemyDic.TryGetValue(dataEntityId, out var value))
		{
			value = new EnemyBlipElement();
			value.Init();
			if (eMapMonsterType2 == eMapMonsterType.WildMonster)
			{
				value.SetCommonConfig(CommonEnemyLifeTime, -1f, CommonEnemyRadius);
			}
			else
			{
				value.SetCommonConfig(CommonEnemyLifeTime, CommonEnemyFieldOfView, CommonEnemyRadius);
			}
			value.EntityID = dataEntityId;
			Vector3? vector = ((entity == null) ? ((Vector3?)null) : entity.GetComponent<TransformPositionComponent>()?.LogicPosition.ToVector3());
			value.Position = ((!vector.HasValue) ? default(Vector3) : vector.Value);
			value.GroupId = teamGroupId;
			value.MonsterType = eMapMonsterType2;
			value.IndicatorId = GameConfigManager.GetCurModeConfigData(_world).MonsterIndicatorId;
			value.IconId = component.InstanceInfo.MiniMapIcon;
			value.ShowLv = component.InstanceInfo.MiniMapShowLv;
			EnemyDic.Add(dataEntityId, value);
		}
	}

	private void RemoveEnemy(uint dataEntityID)
	{
		if (EnemyDic.ContainsKey(dataEntityID))
		{
			EnemyDic.get_Item(dataEntityID).ClearAll();
			EnemyDic.Remove(dataEntityID);
		}
	}

	private void TakenDamagEnemy(uint dataEntityID, uint casterEntityID)
	{
		if (EnemyDic.ContainsKey(dataEntityID))
		{
			EnemyDic.get_Item(dataEntityID).SetTakeDamageInfo(isTeamate: TeamUtils.IsLocalTeamMate(_world, _world.GetEntity(casterEntityID)), takeDamageFrame: _world.CommandFrame);
		}
	}

	public void CreateTurret(uint dataEntityId)
	{
		if (TurretDic.TryGetValue(dataEntityId, out var value))
		{
			value.isDead = false;
			bool flag = false;
			foreach (TurretBlipElement value2 in TurretDic.Values)
			{
				if (value2.GroupId == value.GroupId && value2.isDead)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return;
			}
			{
				foreach (TurretBlipElement value3 in TurretDic.Values)
				{
					if (value3.GroupId == value.GroupId)
					{
						value3.CanAttack = false;
					}
				}
				return;
			}
		}
		value = new TurretBlipElement();
		value.Init();
		value.isDead = false;
		value.EntityID = dataEntityId;
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(dataEntityId);
		TurretAvatarInfoComponent component = entity.GetComponent<TurretAvatarInfoComponent, Game>();
		if (component != null)
		{
			bool isTeamMate = TeamUtils.IsLocalTeamMate(MonoSingleton<UIViewManager>.Instance.GetWorld(), entity);
			int guideId = 0;
			Turret turret = PbConfigManager.GetTables().TbTurret.Get(component.UniqueID);
			if (turret != null)
			{
				guideId = turret.GuideID;
			}
			value.GuideId = guideId;
			value.GroupId = component.GroupId;
			value.IsTeamMate = isTeamMate;
			value.Index = component.Index;
			value.IsMainBase = component.IsMainBase;
			Vector3? vector = ((entity == null) ? ((Vector3?)null) : entity.GetComponent<TransformPositionComponent>()?.LogicPosition.ToVector3());
			value.Position = ((!vector.HasValue) ? default(Vector3) : vector.Value);
			TurretDic.Add(dataEntityId, value);
		}
	}

	private void RemoveTurret(uint dataEntityID)
	{
		if (!TurretDic.ContainsKey(dataEntityID))
		{
			return;
		}
		TurretBlipElement turretBlipElement = TurretDic.get_Item(dataEntityID);
		turretBlipElement.isDead = true;
		foreach (TurretBlipElement value in TurretDic.Values)
		{
			if (value.GroupId == turretBlipElement.GroupId)
			{
				value.CanAttack = true;
			}
		}
	}

	private void TakenDamagTurret(uint dataEntityID)
	{
		if (TurretDic.ContainsKey(dataEntityID))
		{
			TurretDic.get_Item(dataEntityID).TakeDamageFrame = _world.CommandFrame;
		}
	}

	private void CreateInteract(uint dataEntityID)
	{
		if (InteractDic.TryGetValue(dataEntityID, out var value))
		{
			return;
		}
		value = new InteractBlipElement();
		value.Init();
		value.EntityID = dataEntityID;
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(dataEntityID);
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor != null)
		{
			value.SetData(combatActor.GetInstanceXls().SubType, combatActor.GetInstanceXls().ShowMap, combatActor.GetInstanceXls().ShowMapIcon, combatActor.GetInstanceXls().IconRender);
		}
		CombatActorInteract combatActor2 = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor2 != null)
		{
			Vector3? vector = combatActor2.GetLogicPos().ToVector3();
			if (!vector.HasValue)
			{
				Debug.LogError($"[NavigationDataController] 无法获取 dataEntityID：{dataEntityID} TransformPositionComponent 组件。");
			}
			value.Position = ((!vector.HasValue) ? default(Vector3) : vector.Value);
			InteractDic.Add(dataEntityID, value);
		}
		if (value.HasFlags(eInteractDisplayType.DISPLAY_COUNT))
		{
			AddBoxCount();
		}
	}

	private void ChangeInteractState(uint dataEntityID, int stateAttachId)
	{
		if (InteractDic.ContainsKey(dataEntityID))
		{
			InteractStateAttach interactStateAttach = PbConfigManager.GetTables().TbInteractStateAttach.Get(stateAttachId);
			if (interactStateAttach.TimeChangeState.Count > 2)
			{
				Interact3DUIDataComponent component = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(dataEntityID).GetComponent<Interact3DUIDataComponent, Game>();
				InteractDic.get_Item(dataEntityID).SetTimer(component.StartTime, component.TotalTime);
			}
			else
			{
				InteractDic.get_Item(dataEntityID).ClearTimer();
			}
			InteractDic.get_Item(dataEntityID).ChangeIcon(interactStateAttach.MapIcon);
		}
	}

	private void RemoveInteract(uint dataEntityID)
	{
		if (InteractDic.ContainsKey(dataEntityID))
		{
			if (InteractDic.get_Item(dataEntityID).HasFlags(eInteractDisplayType.DISPLAY_COUNT))
			{
				RemoveBoxCount();
			}
			InteractDic.Remove(dataEntityID);
		}
	}

	private void OnCameraFollowEntityChanged(uint oldEntityId, uint newEntityId)
	{
		Entity entity = _world.GetEntity(newEntityId);
		if (entity != null)
		{
			ObserverEntity = PawnUtil.GetPlayerEntityByRoleEntity(_world, entity);
		}
		else
		{
			ObserverEntity = LocalPlayerEntity;
		}
	}

	private void CreateDropItem(uint dataEntityID)
	{
		if (!DropItemDic.TryGetValue(dataEntityID, out var value))
		{
			value = new DropItemBlipElement();
			value.Init();
			value.EntityID = dataEntityID;
			DropItemDic.Add(dataEntityID, value);
		}
	}

	private void RemoveDropItem(uint dataEntityID)
	{
		if (DropItemDic.ContainsKey(dataEntityID))
		{
			DropItemDic.Remove(dataEntityID);
		}
	}

	private void CreateStrongHold(uint dataEntityId)
	{
		if (!StrongHoldData.ContainsKey(dataEntityId))
		{
			StrongHoldData.Add(dataEntityId, 0);
		}
		isStrongHoldDirty = true;
	}

	private void RemoveStrongHold(uint dataEntityId)
	{
		if (StrongHoldData.ContainsKey(dataEntityId))
		{
			StrongHoldData.Remove(dataEntityId);
			isStrongHoldDirty = true;
		}
	}

	private void RefreshStrongHold(uint dataEntityId, short flag)
	{
		if (StrongHoldData.ContainsKey(dataEntityId))
		{
			StrongHoldData.set_Item(dataEntityId, flag);
		}
		else
		{
			StrongHoldData.Add(dataEntityId, flag);
		}
		isStrongHoldDirty = true;
	}

	private void AddBoxCount()
	{
		maxTreasureBoxCount++;
		currentTreasureBoxCount++;
		BoxCountChangeCallback?.Invoke(maxTreasureBoxCount, currentTreasureBoxCount);
	}

	private void RemoveBoxCount()
	{
		currentTreasureBoxCount--;
		BoxCountChangeCallback?.Invoke(maxTreasureBoxCount, currentTreasureBoxCount);
	}

	public void SetBoxCountChangeCallback(Action<int, int> callback)
	{
		BoxCountChangeCallback = callback;
		BoxCountChangeCallback?.Invoke(maxTreasureBoxCount, currentTreasureBoxCount);
	}

	public void ClearBoxCountChangeCallback()
	{
		BoxCountChangeCallback = null;
	}

	public void Initialize(World world)
	{
		maxTreasureBoxCount = 0;
		currentTreasureBoxCount = 0;
		_world = world;
		InitMapData();
		InitEvent();
	}

	public void Shutdown()
	{
		RemoveEvent();
		PlayerDic.Clear();
		ClearBoxCountChangeCallback();
	}

	protected void InitMapData()
	{
		GameConst gameConst = PbConfigManager.GetTables()?.TbGameConst.Get(60008);
		if (gameConst != null && gameConst.IntData > 0)
		{
			CommonEnemyFieldOfView = gameConst.IntData;
		}
		GameConst gameConst2 = PbConfigManager.GetTables()?.TbGameConst.Get(60009);
		if (gameConst2 != null && gameConst2.IntData > 0)
		{
			CommonEnemyLifeTime = gameConst2.IntData;
		}
	}

	public void Update(World world, Context context, float delta)
	{
		Ready = false;
		LocalPlayerEntity = PawnUtil.LocalPlayerEntity(world);
		if (LocalPlayerEntity != null)
		{
			LocalTeamId = TeamUtils.GetGenericTeamId(world, LocalPlayerEntity);
			Ready = true;
			ApplySpectatorModes();
			UpdatePlayers(delta);
			UpdateEnemys(delta);
		}
	}

	protected void UpdatePlayers(float delta)
	{
		if (LocalPlayerEntity == null || ObserverEntity == null)
		{
			return;
		}
		uint playerCampOnEnity = GetPlayerCampOnEnity(LocalPlayerEntity);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			Log.Error("[NavigationDataController]  world == null,return ");
			return;
		}
		foreach (BlipElement value in PlayerDic.Values)
		{
			if (value == null)
			{
				Log.Error("[NavigationDataController]  PlayerDic.Values value blipElement null,请检查玩家添加或者移除时序");
				continue;
			}
			Entity entity = world.GetEntity(value.EntityID);
			if (entity == null || entity.HasTag(4) || (!entity.HasTag(3) && !entity.HasTag(1003)))
			{
				continue;
			}
			Vector3 worldPosition = GetWorldPosition(entity);
			value.SetIsDead(!IsAlive(entity));
			PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
			if (component != null)
			{
				int num = ((int?)component?.PlayerIndex) ?? (-1);
				uint groupId = component.GroupId;
				bool flag = playerCampOnEnity == groupId;
				bool flag2 = !flag && entity != LocalPlayerEntity;
				bool flag3 = IsSpottedByEnemy(entity, playerCampOnEnity);
				if ((flag && !flag2) | ShowAll | flag3 | (value.IsDead && value.IsSpotted))
				{
					value.SetIsSpotted(value: true);
					value.SetIsSelected(ObserverEntity != null && ObserverEntity == entity && entity != LocalPlayerEntity);
				}
				else
				{
					value.SetIsSpotted(value: false);
				}
				if (!string.IsNullOrEmpty(value.PlayerName))
				{
					string playerName = component.PlayerName;
					value.SetPlayerName(playerName);
				}
				int playerTeam = GetPlayerTeam(groupId, playerCampOnEnity);
				value.SetPlayerTeam(playerTeam);
				value.SetIsOnLocalTeam(flag);
				value.SetIsPlayer(entity == LocalPlayerEntity);
				value.SetPlayerRoleId(GetPlayerCurRoleId(world, entity));
				if (!value.IsDead)
				{
					value.Position = worldPosition;
				}
				value.Angle = GetWorldRotation(entity);
				if (ShowPlayerNumber)
				{
					value.SetPlayerIndex(num + 1);
				}
				else
				{
					value.SetPlayerIndex(-1);
				}
			}
		}
	}

	protected void UpdateEnemys(float delta)
	{
		if (LocalPlayerEntity == null || ObserverEntity == null)
		{
			return;
		}
		uint playerCampOnEnity = GetPlayerCampOnEnity(LocalPlayerEntity);
		GetWorldPosition(ObserverEntity);
		foreach (EnemyBlipElement value in EnemyDic.Values)
		{
			Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(value.EntityID);
			if (entity != null && PawnUtil.IsMonster(entity))
			{
				Vector3? vector = entity.GetComponent<TransformPositionComponent>()?.LogicPosition.ToVector3();
				if (vector.HasValue)
				{
					targetPostion = new Vector3(vector.Value.x, vector.Value.y, vector.Value.z);
				}
				else
				{
					Log.Error($"[CombatActor]:{entity?.ID} GetWorldPosition but baseCombatActor null");
				}
				bool flag = TeamUtils.IsTeamMate(LocalPlayerEntity, entity);
				bool flag2 = IsSpottedByEnemy(entity, playerCampOnEnity);
				bool isSpotted = flag | ShowAll | flag2 | (value.IsDead && value.IsSpotted);
				value.SetIsSpotted(isSpotted);
				intervalTime += delta;
				if (intervalTime > 1f)
				{
					intervalTime = 0f;
				}
				value.Position = targetPostion;
			}
		}
	}

	protected int GetPlayerTeam(uint camp, uint localTeamNumber)
	{
		int result = -1;
		if (LocalPlayerEntity == null)
		{
			return result;
		}
		if (camp == localTeamNumber)
		{
			bool flag = false;
			switch (camp)
			{
			case 1u:
				result = (((localTeamNumber == 1) | flag) ? 6 : 7);
				break;
			case 2u:
				result = (((localTeamNumber == 2) | flag) ? 5 : 7);
				break;
			default:
				result = 0;
				break;
			case 0u:
				break;
			}
		}
		else
		{
			result = 7;
		}
		return result;
	}

	protected virtual void ApplySpectatorModes()
	{
		ShowAll = false;
		ShowPlayerNumber = true;
		ShowDeadRadar = false;
		if (LocalPlayerEntity != null && !IsAlive(LocalPlayerEntity) && ObserverEntity != null && ObserverEntity != LocalPlayerEntity)
		{
			ShowDeadRadar = true;
			ShowAll = true;
		}
	}

	public Vector3 GetWorldPosition(Entity entity)
	{
		targetPostion.x = 0f;
		targetPostion.y = 0f;
		targetPostion.z = 0f;
		if (entity != null)
		{
			CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
			if (combatActor != null && combatActor is CombatActorPlayer combatActorPlayer)
			{
				float3 playerPosition = combatActorPlayer.GetPlayerPosition();
				targetPostion.x = playerPosition.x;
				targetPostion.y = playerPosition.y;
				targetPostion.z = playerPosition.z;
			}
		}
		return targetPostion;
	}

	public Vector3 GetWorldRotation(Entity entity)
	{
		targetRotation.x = 0f;
		targetRotation.y = 0f;
		targetRotation.z = 0f;
		if (entity != null)
		{
			CombatActorPlayer combatActorPlayer = entity.GetCombatActorPlayer();
			if (combatActorPlayer != null)
			{
				float3 playerRotation = combatActorPlayer.GetPlayerRotation();
				targetRotation.x = playerRotation.x;
				targetRotation.y = playerRotation.y;
				targetRotation.z = playerRotation.z;
			}
		}
		return targetRotation;
	}

	protected uint GetPlayerCurRoleId(World world, Entity entity)
	{
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, entity);
		if (playerControlRole != null)
		{
			RoleAvatarInfoComponent component = playerControlRole.GetComponent<RoleAvatarInfoComponent>();
			if (component != null)
			{
				return component.m_PlayerRoleId;
			}
		}
		return 0u;
	}

	protected uint GetPlayerCampOnEnity(Entity entity)
	{
		return entity.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId ?? 0;
	}

	protected bool IsSpottedByEnemy(Entity entity, uint localGroupId)
	{
		BlipPropertScouterComponent component = entity.GetComponent<BlipPropertScouterComponent, Game>();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		PlayerCurrentRoleComponent component2 = entity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component2 != null && GamePlayStaticUtils.GetFinalPropertyValue(world, component2.CurrentRoleEntityId, EPropertyEnum.ExposedInMapMark, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) > 0f)
		{
			return true;
		}
		if (component != null && component.SpottedFlag == 1 && component.IsDiscoveredBy((int)localGroupId))
		{
			return true;
		}
		return false;
	}

	public Vector3 GetLocalPlayerPos()
	{
		return GetWorldPosition(LocalPlayerEntity);
	}

	public Vector3 GetObserverPlayerPos()
	{
		return GetWorldPosition(ObserverEntity);
	}

	public Vector3 GetLocalPlayerRotation()
	{
		return GetWorldRotation(LocalPlayerEntity);
	}

	public Vector3 GetObserverPlayerRotation()
	{
		return GetWorldRotation(ObserverEntity);
	}

	public bool IsAlive(Entity entity)
	{
		return entity.GetCombatActorPlayer().IsAlive();
	}

	protected Entity GetObserverEntity(World worl, Entity roleEntity)
	{
		RoleAvatarInfoComponent component = roleEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component != null && component.PlayerEntityId != 0)
		{
			return worl.GetEntity(component.PlayerEntityId);
		}
		return null;
	}
}
