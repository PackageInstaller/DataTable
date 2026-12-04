#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using Newtonsoft.Json;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattlePvpbrawlScoreBoardPanelController : LobbyBasePanelController
{
	public class TurretInfo
	{
		public int GroupId;

		public int UniqueID;

		public int Index;

		public bool IsMainBase;

		public uint BindEntityId;

		public UIListPVPTowerTemplateItemView ItemView;

		public void DoFresh(float deltaTime)
		{
			ItemView?.hud_hp?.DoRefresh(deltaTime);
		}

		public void BindEntity(uint bindEntityId)
		{
			BindEntityId = bindEntityId;
			if ((bool)ItemView)
			{
				ItemView.hud_hp.Recycle();
				ItemView.hud_hp.OnCreate(bindEntityId);
			}
		}

		public void Recycle()
		{
			ItemView?.hud_hp.Recycle();
		}
	}

	private enum DragonType
	{
		Little,
		Big
	}

	private sealed class DragonHudSlotState
	{
		public DragonType Type;

		public GameObject Root;

		public BattleDragonLittleItem LittleView;

		public BattleDragonBigItem BigView;

		public uint EntityId;

		public bool IsAreaPinned;

		public float HideTimer = -1f;

		public bool Visible;

		public Action DamageHandler;
	}

	private sealed class DragonHudCoordinator
	{
		private const float DamageDisplaySeconds = 3f;

		private const float EntityRefreshInterval = 0.2f;

		private const string LogPrefix = "[DragonHUD]";

		private const bool EnableDragonHudLog = false;

		private readonly DragonHudSlotState[] _slots = new DragonHudSlotState[2];

		private World _world;

		private IGroup _dragonAreaGroup;

		private float _entityRefreshTimer;

		public void Initialize(World world, MonoBattlePvpbrawlScoreBoardPanelController monoData)
		{
			_world = world;
			SetupSlot(DragonType.Little, monoData?.goBattleDragonLittleItem);
			SetupSlot(DragonType.Big, monoData?.goBattleDragonBigItem);
			RefreshEntityBinding(force: true);
			UpdateAreaPinState();
		}

		public void Tick(float deltaTime)
		{
			if (_world == null)
			{
				return;
			}
			_entityRefreshTimer -= deltaTime;
			if (_entityRefreshTimer <= 0f)
			{
				RefreshEntityBinding(force: false);
				_entityRefreshTimer = 0.2f;
			}
			UpdateAreaPinState();
			DragonHudSlotState[] slots = _slots;
			foreach (DragonHudSlotState dragonHudSlotState in slots)
			{
				if (dragonHudSlotState == null)
				{
					continue;
				}
				if (dragonHudSlotState.HideTimer > 0f)
				{
					dragonHudSlotState.HideTimer -= deltaTime;
					if (dragonHudSlotState.HideTimer <= 0f)
					{
						dragonHudSlotState.HideTimer = -1f;
					}
				}
				UpdateVisibility(dragonHudSlotState);
			}
		}

		public void Dispose()
		{
			DragonHudSlotState[] slots = _slots;
			foreach (DragonHudSlotState dragonHudSlotState in slots)
			{
				if (dragonHudSlotState != null)
				{
					DetachDamageCallback(dragonHudSlotState);
					GetHudView(dragonHudSlotState)?.Recycle();
					if (dragonHudSlotState.Root != null)
					{
						dragonHudSlotState.Root.SetActive(value: false);
					}
					dragonHudSlotState.Root = null;
					dragonHudSlotState.LittleView = null;
					dragonHudSlotState.BigView = null;
					dragonHudSlotState.EntityId = 0u;
					dragonHudSlotState.HideTimer = -1f;
					dragonHudSlotState.IsAreaPinned = false;
					dragonHudSlotState.Visible = false;
				}
			}
			_dragonAreaGroup = null;
			_world = null;
		}

		private void SetupSlot(DragonType type, GameObject root)
		{
			DragonHudSlotState dragonHudSlotState = _slots[(int)type];
			if (dragonHudSlotState == null)
			{
				dragonHudSlotState = new DragonHudSlotState
				{
					Type = type
				};
				_slots[(int)type] = dragonHudSlotState;
			}
			DetachDamageCallback(dragonHudSlotState);
			dragonHudSlotState.Root = root;
			dragonHudSlotState.EntityId = 0u;
			dragonHudSlotState.IsAreaPinned = false;
			dragonHudSlotState.HideTimer = -1f;
			dragonHudSlotState.Visible = false;
			if (type == DragonType.Little)
			{
				dragonHudSlotState.LittleView = ((root == null) ? null : root.GetComponent<BattleDragonLittleItem>());
				dragonHudSlotState.BigView = null;
			}
			else
			{
				dragonHudSlotState.BigView = ((root == null) ? null : root.GetComponent<BattleDragonBigItem>());
				dragonHudSlotState.LittleView = null;
			}
			HUDHeadHpItemViewBse hudView = GetHudView(dragonHudSlotState);
			if (hudView == null && root != null)
			{
				Log.Error("[BattlePvpbrawlScoreBoardPanelController] 龙血条组件缺失，请检查 prefab 绑定");
			}
			else if (hudView != null)
			{
				hudView.Recycle();
				hudView.ParentActive = false;
				hudView.SetActive(bValue: false);
			}
			if (dragonHudSlotState.Root != null)
			{
				dragonHudSlotState.Root.SetActive(value: false);
			}
			AttachDamageCallback(dragonHudSlotState);
		}

		private void RefreshEntityBinding(bool force)
		{
			if (_world != null)
			{
				MonsterLevelPVPBossSingletonComponent singletonComponent = _world.GetSingletonComponent<MonsterLevelPVPBossSingletonComponent>();
				uint entityId = singletonComponent?.LittleBossEntityId ?? 0;
				uint entityId2 = singletonComponent?.BigBossEntityId ?? 0;
				TryBindSlot(DragonType.Little, entityId, force);
				TryBindSlot(DragonType.Big, entityId2, force);
			}
		}

		private void TryBindSlot(DragonType type, uint entityId, bool force)
		{
			DragonHudSlotState slot = GetSlot(type);
			if (slot == null || (!force && slot.EntityId == entityId))
			{
				return;
			}
			HUDHeadHpItemViewBse hudView = GetHudView(slot);
			if (hudView != null)
			{
				hudView.Recycle();
			}
			slot.EntityId = entityId;
			if (entityId == 0)
			{
				slot.HideTimer = -1f;
				slot.IsAreaPinned = false;
				UpdateVisibility(slot, force: true);
			}
			else if (!(hudView == null))
			{
				if (_world?.GetEntity(entityId) == null)
				{
					slot.EntityId = 0u;
					UpdateVisibility(slot, force: true);
				}
				else
				{
					hudView.OnCreate(entityId);
					AttachDamageCallback(slot);
					UpdateVisibility(slot, force: true);
				}
			}
		}

		private void UpdateVisibility(DragonHudSlotState slot, bool force = false)
		{
			if (slot == null)
			{
				return;
			}
			bool flag = slot.EntityId != 0 && (slot.IsAreaPinned || slot.HideTimer > 0f);
			if (flag)
			{
				flag = HasRemainingHealth(slot);
			}
			if (!force && slot.Visible == flag)
			{
				return;
			}
			slot.Visible = flag;
			if (slot.Root != null && slot.Root.activeSelf != flag)
			{
				slot.Root.SetActive(flag);
			}
			HUDHeadHpItemViewBse hudView = GetHudView(slot);
			if (!(hudView != null))
			{
				return;
			}
			hudView.ParentActive = flag;
			hudView.SetActive(flag);
			if (!flag)
			{
				if (hudView is BattleDragonLittleItem battleDragonLittleItem)
				{
					battleDragonLittleItem.ResetDamageEffect();
				}
				else if (hudView is BattleDragonBigItem battleDragonBigItem)
				{
					battleDragonBigItem.ResetDamageEffect();
				}
			}
		}

		private DragonHudSlotState GetSlot(DragonType type)
		{
			return _slots[(int)type];
		}

		private HUDHeadHpItemViewBse GetHudView(DragonHudSlotState slot)
		{
			if (slot == null)
			{
				return null;
			}
			if (slot.LittleView != null)
			{
				return slot.LittleView;
			}
			if (slot.BigView != null)
			{
				return slot.BigView;
			}
			return null;
		}

		private bool HasRemainingHealth(DragonHudSlotState slot)
		{
			if (_world == null || slot == null || slot.EntityId == 0)
			{
				return false;
			}
			if (_world.GetEntity(slot.EntityId) == null)
			{
				return false;
			}
			return GamePlayStaticUtils.GetFinalPropertyValue(_world, slot.EntityId, EPropertyEnum.Health) > 0f;
		}

		private void AttachDamageCallback(DragonHudSlotState slot)
		{
			if (slot == null)
			{
				return;
			}
			DragonHudSlotState dragonHudSlotState = slot;
			if (dragonHudSlotState.DamageHandler == null)
			{
				dragonHudSlotState.DamageHandler = () =>
				{
					HandleDamageEvent(slot);
				};
			}
			if (slot.LittleView != null)
			{
				slot.LittleView.OnDamage -= slot.DamageHandler;
				slot.LittleView.OnDamage += slot.DamageHandler;
			}
			if (slot.BigView != null)
			{
				slot.BigView.OnDamage -= slot.DamageHandler;
				slot.BigView.OnDamage += slot.DamageHandler;
			}
		}

		private void DetachDamageCallback(DragonHudSlotState slot)
		{
			if (slot != null && slot.DamageHandler != null)
			{
				if (slot.LittleView != null)
				{
					slot.LittleView.OnDamage -= slot.DamageHandler;
				}
				if (slot.BigView != null)
				{
					slot.BigView.OnDamage -= slot.DamageHandler;
				}
			}
		}

		private void UpdateAreaPinState()
		{
			if (_world == null)
			{
				SetSlotAreaPinned(DragonType.Little, pinned: false);
				SetSlotAreaPinned(DragonType.Big, pinned: false);
				return;
			}
			FastToolComponent singletonComponent = _world.GetSingletonComponent<FastToolComponent>(createNew: false);
			if (singletonComponent == null || singletonComponent.LocalRoleEntityId == 0)
			{
				SetSlotAreaPinned(DragonType.Little, pinned: false);
				SetSlotAreaPinned(DragonType.Big, pinned: false);
				return;
			}
			Entity[] dragonAreaEntities = GetDragonAreaEntities();
			bool flag = false;
			bool flag2 = false;
			if (dragonAreaEntities != null)
			{
				Entity[] array = dragonAreaEntities;
				foreach (Entity entity in array)
				{
					if (entity == null)
					{
						continue;
					}
					CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
					if (combatActor == null)
					{
						continue;
					}
					bool flag3 = combatActor.CheckSubLogicType(EInteractTypeEnum.BigDragonArea);
					bool flag4 = combatActor.CheckSubLogicType(EInteractTypeEnum.DragonArea);
					if (flag3 || flag4)
					{
						bool flag5 = true;
						if (flag3)
						{
							flag2 |= flag5;
						}
						if (flag4)
						{
							flag |= flag5;
						}
					}
				}
			}
			DragonHudSlotState slot = GetSlot(DragonType.Little);
			DragonHudSlotState slot2 = GetSlot(DragonType.Big);
			if ((!flag2 & flag) && slot != null && slot2 != null && slot2.EntityId != 0)
			{
				flag2 = true;
			}
			SetSlotAreaPinned(DragonType.Big, flag2);
			SetSlotAreaPinned(DragonType.Little, flag);
		}

		private bool SetSlotAreaPinned(DragonType type, bool pinned)
		{
			DragonHudSlotState slot = GetSlot(type);
			if (slot == null || slot.IsAreaPinned == pinned)
			{
				return false;
			}
			slot.IsAreaPinned = pinned;
			if (pinned)
			{
				slot.HideTimer = Mathf.Max(slot.HideTimer, 0f);
			}
			UpdateVisibility(slot, force: true);
			return true;
		}

		public Entity[] GetDragonAreaEntities()
		{
			if (_world == null)
			{
				return null;
			}
			if (_dragonAreaGroup == null)
			{
				Context context = _world.GetContexts()?.GetContext<Game>();
				if (context == null)
				{
					return null;
				}
				_dragonAreaGroup = context.GetGroup(Matcher<Game>.AllOf<BoundaryListenerComponent, InteractNetDataComponent>());
			}
			return _dragonAreaGroup.GetEntities();
		}

		private void HandleDamageEvent(DragonHudSlotState slot)
		{
			if (slot != null && slot.EntityId != 0)
			{
				slot.HideTimer = 3f;
				UpdateVisibility(slot, force: true);
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("DEVELOPMENT_BUILD")]
		private static void DebugLog(string message)
		{
		}
	}

	public bool m_SingleLine = true;

	private MonoBattlePvpbrawlScoreBoardPanelController monoData;

	private DragonHudCoordinator _dragonHudCoordinator;

	private const string TowerLv1IconPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv1.png";

	private const string TowerLv2IconPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv2.png";

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private UILayoutGroup _leftHeadLayout;

	private UILayoutGroup _rightHeadLayout;

	private List<TurretInfo> m_TurretInfo = new List<TurretInfo>(6);

	private Dictionary<int, TurretInfo> m_TurretDic = new Dictionary<int, TurretInfo>(6);

	private List<TraceData> m_listTraceData;

	private bool m_refreshList;

	private uint m_playerGroup;

	private List<int> m_listScore;

	private List<int> m_listLevel;

	private HashSet<uint> m_listTurretEntityId;

	private UIListPVPTowerTemplateItemView towerMainBase_1;

	private UIListPVPTowerTemplateItemView towerMainBase_2;

	protected NavigationDataController _navigationController;

	private uint m_PlayerGroup
	{
		get
		{
			if (m_playerGroup == 0)
			{
				World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
				if (world.IsOBMode)
				{
					return 0u;
				}
				Entity entity = PawnUtil.LocalPlayerEntity(world);
				if (entity == null)
				{
					return 0u;
				}
				m_playerGroup = entity.GetComponent<PlayerPropertyAvartarComponent>().GroupId;
			}
			return m_playerGroup;
		}
	}

	private uint m_enemyGroup
	{
		get
		{
			if (m_PlayerGroup != 1)
			{
				return 1u;
			}
			return 2u;
		}
	}

	protected override void OnInit()
	{
		_leftHeadLayout = monoData.listTeamHead.GetComponent<UILayoutGroup>();
		_rightHeadLayout = monoData.listTeamHead2.GetComponent<UILayoutGroup>();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			return;
		}
		m_listTraceData = CollectionPool<List<TraceData>, TraceData>.Get();
		m_listScore = CollectionPool<List<int>, int>.Get();
		m_listLevel = CollectionPool<List<int>, int>.Get();
		m_listTurretEntityId = CollectionPool<HashSet<uint>, uint>.Get();
		monoData.listOneTower1.SetIdleCallback(IdleTowerItem);
		monoData.listOneTower2.SetIdleCallback(IdleTowerItem);
		towerMainBase_1 = monoData.transFinalTowerItem1.GetComponent<UIListPVPTowerTemplateItemView>();
		towerMainBase_2 = monoData.transFinalTowerItem2.GetComponent<UIListPVPTowerTemplateItemView>();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			EnsureDragonHud(world);
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.AddListenerCB<uint>(7000u, OnPlayerCreate);
			service?.AddListenerCB<uint>(7001u, OnPlayerDead);
			service?.AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			service?.AddListenerCB<uint, uint>(5002u, OnCharacterChangeNotify);
			foreach (IEntityActor item in world.GetAllEntityActor())
			{
				EntityActor entityActor = item as EntityActor;
				if (entityActor != null && entityActor.OwnerEntity != null)
				{
					if (entityActor.OwnerEntity.GetComponent<PlayerPropertyAvartarComponent, Game>() != null)
					{
						OnPlayerCreate(entityActor.OwnerEntity.ID);
					}
					else if (entityActor.OwnerEntity.GetComponent<TurretAvatarInfoComponent, Game>() != null)
					{
						OnShowTurretSignal(new FAIHudInfo
						{
							OwnerEntityId = entityActor.OwnerEntity.ID
						});
					}
				}
			}
			m_refreshList = true;
			if (!m_SingleLine)
			{
				string export_TurretClient = GameConfigManager.GetCurSingleGameConfigData(world).Export_TurretClient;
				int num = -1;
				int num2 = -1;
				if (!string.IsNullOrEmpty(export_TurretClient))
				{
					if (LoadConfigs<TurretSpawnConfig>(export_TurretClient) is TurretSpawnConfig turretSpawnConfig)
					{
						foreach (TurretPointInfo turretPoint in turretSpawnConfig.TurretPointList)
						{
							if (turretPoint.LinkIndexLst != null && turretPoint.LinkIndexLst.Count != 0 && !turretPoint.IsMainBase)
							{
								continue;
							}
							TurretInfo turretInfo = new TurretInfo
							{
								GroupId = (int)turretPoint.Team,
								Index = turretPoint.Index,
								UniqueID = (int)turretPoint.Team * 1000 + turretPoint.Index,
								IsMainBase = turretPoint.IsMainBase
							};
							m_TurretInfo.Add(turretInfo);
							m_TurretDic.Add(turretInfo.UniqueID, turretInfo);
							if (turretPoint.IsMainBase)
							{
								if (turretInfo.GroupId == m_playerGroup)
								{
									turretInfo.ItemView = towerMainBase_1;
								}
								else
								{
									turretInfo.ItemView = towerMainBase_2;
								}
							}
							else if (turretInfo.GroupId == m_playerGroup)
							{
								if (num >= 0 && turretInfo.Index < num)
								{
									turretInfo.ItemView = monoData.listOneTower1.AddListItemFront().GetComponent<UIListPVPTowerTemplateItemView>();
									num = turretInfo.Index;
								}
								else
								{
									turretInfo.ItemView = monoData.listOneTower1.AddListItem().GetComponent<UIListPVPTowerTemplateItemView>();
									if (num < 0)
									{
										num = turretInfo.Index;
									}
								}
							}
							else if (num2 >= 0 && turretInfo.Index < num2)
							{
								turretInfo.ItemView = monoData.listOneTower2.AddListItemFront().GetComponent<UIListPVPTowerTemplateItemView>();
								num2 = turretInfo.Index;
							}
							else
							{
								turretInfo.ItemView = monoData.listOneTower2.AddListItem().GetComponent<UIListPVPTowerTemplateItemView>();
								if (num2 < 0)
								{
									num2 = turretInfo.Index;
								}
							}
							turretInfo.ItemView.SetDefault();
						}
					}
					else
					{
						Log.Error("LoadConfigs TurretSpawnConfig At " + export_TurretClient + "  fail!!!!!");
					}
				}
			}
		}
		Signals.Get<ShowTurretSignal>().AddListener(OnShowTurretSignal);
		Signals.Get<CloseTurretSignal>().AddListener(OnCloseTurretSignal);
		Signals.Get<DragonAreaBoundryChange>().AddListener(OnDragonAreaBoundryChange);
		Signals.Get<ReconnectBattleSignal>().AddListener(OnReconnectBattleSignal);
		Signals.Get<OnGMEPlayerAudioStatusChanged>().AddListener(OnGMEAudioStatusChanged);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	private IGameCfgScene LoadConfigs<T>(string assetPath) where T : IGameCfgScene
	{
		TextAsset textAsset = AssetFacade4Battle.LoadAsset<TextAsset>(assetPath);
		if ((object)textAsset == null)
		{
			Log.Error("[LevelProcess][GameConfigManager]ClientStaticSpawnSystem 无法获取编辑器配置文件!!,请检查路径:" + assetPath);
			return null;
		}
		if (textAsset != null && textAsset.text != null)
		{
			return JsonConvert.DeserializeObject<T>(textAsset.text, new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto
			});
		}
		Log.Error("[LevelProcess][GameConfigManager]:  Load  Fail,at assetPath:" + assetPath);
		return null;
	}

	private void IdleTowerItem(GameObject ob)
	{
		UIListPVPTowerTemplateItemView component = ob.GetComponent<UIListPVPTowerTemplateItemView>();
		if (component != null)
		{
			component.hud_hp.Recycle();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		_dragonHudCoordinator?.Dispose();
		_dragonHudCoordinator = null;
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			return;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB<uint>(7000u, OnPlayerCreate);
			service?.RemoveListenerCB<uint>(7001u, OnPlayerDead);
			service?.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			service?.RemoveListenerCB<uint, uint>(5002u, OnCharacterChangeNotify);
		}
		Signals.Get<ShowTurretSignal>().RemoveListener(OnShowTurretSignal);
		Signals.Get<CloseTurretSignal>().RemoveListener(OnCloseTurretSignal);
		Signals.Get<DragonAreaBoundryChange>().RemoveListener(OnDragonAreaBoundryChange);
		Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReconnectBattleSignal);
		Signals.Get<OnGMEPlayerAudioStatusChanged>().RemoveListener(OnGMEAudioStatusChanged);
		if (m_listTraceData != null)
		{
			foreach (TraceData listTraceDatum in m_listTraceData)
			{
				if (listTraceDatum.itemView != null)
				{
					listTraceDatum.itemView.hud_hp.Recycle();
				}
				GenericPool<TraceData>.Release(listTraceDatum);
			}
			CollectionPool<List<TraceData>, TraceData>.Release(m_listTraceData);
			m_listTraceData = null;
		}
		if (m_listScore != null)
		{
			CollectionPool<List<int>, int>.Release(m_listScore);
			m_listScore = null;
		}
		if (m_listLevel != null)
		{
			CollectionPool<List<int>, int>.Release(m_listLevel);
			m_listLevel = null;
		}
		if (m_listTurretEntityId != null)
		{
			CollectionPool<HashSet<uint>, uint>.Release(m_listTurretEntityId);
			m_listTurretEntityId = null;
		}
		foreach (TurretInfo item in m_TurretInfo)
		{
			item.Recycle();
		}
		m_TurretInfo.Clear();
		m_TurretDic.Clear();
		monoData.listOneTower1.Clear();
		monoData.listOneTower2.Clear();
	}

	protected override void OnShow()
	{
		if (!Anim.IsPlaying(AnimName_fadeIn))
		{
			AnimationState animationState = Anim.get_Item(AnimName_fadeIn);
			if (animationState != null && Anim.Play(AnimName_fadeIn, PlayMode.StopAll))
			{
				animationState.enabled = true;
				animationState.time = 0f;
				Anim.Sample();
			}
		}
	}

	protected override void OnHide()
	{
		if (!Anim.IsPlaying(AnimName_fadeOut))
		{
			AnimationState animationState = Anim.get_Item(AnimName_fadeOut);
			if (animationState != null && Anim.Play(AnimName_fadeOut, PlayMode.StopAll))
			{
				animationState.enabled = true;
				animationState.time = 0f;
				Anim.Sample();
			}
		}
	}

	private void OnPlayerCreate(uint playerEntityId)
	{
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (listTraceDatum.playerEntityId == playerEntityId)
			{
				if (listTraceDatum.itemView != null)
				{
					listTraceDatum.itemView.img_death.gameObject.SetActive(value: false);
				}
				return;
			}
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null)
		{
			Log.Error($"playerEntity Null {playerEntityId}");
			return;
		}
		PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent>();
		PlayerIdComponent component2 = entity.GetComponent<PlayerIdComponent>();
		if (entity.HasTag(1))
		{
			m_playerGroup = component.GroupId;
		}
		TraceData traceData = GenericPool<TraceData>.Get();
		traceData.playerEntityId = playerEntityId;
		traceData.playerUid = component2.PlayerId;
		traceData.groupId = component.GroupId;
		traceData.index = component.PlayerIndex;
		m_listTraceData.Add(traceData);
		m_refreshList = true;
	}

	private void OnPlayerDead(uint entityId)
	{
		for (int num = m_listTraceData.Count - 1; num >= 0; num--)
		{
			TraceData traceData = m_listTraceData.get_Item(num);
			if (traceData.playerEntityId == entityId)
			{
				if (traceData.itemView != null)
				{
					traceData.itemView.hud_hp.Recycle();
					traceData.itemView = null;
				}
				m_listTraceData.RemoveAt(num);
				GenericPool<TraceData>.Release(traceData);
			}
		}
		m_refreshList = true;
	}

	private void UpdateList()
	{
		if (!m_refreshList)
		{
			return;
		}
		m_refreshList = false;
		m_listTraceData.Sort(SortListTraceData);
		monoData.listTeamHead.IdleAll();
		monoData.listTeamHead2.IdleAll();
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (listTraceDatum.groupId == m_PlayerGroup)
			{
				CreatePlayerListItem(listTraceDatum, monoData.listTeamHead, isEnemy: false);
			}
			else
			{
				CreatePlayerListItem(listTraceDatum, monoData.listTeamHead2, isEnemy: true);
			}
		}
		_leftHeadLayout.RefreshLayout();
		_rightHeadLayout.RefreshLayout();
	}

	private void UpdateData()
	{
		if (m_listTraceData == null)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			if (!(listTraceDatum.itemView != null))
			{
				continue;
			}
			listTraceDatum.itemView.DoRefresh(deltaTime);
			Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, listTraceDatum.playerEntityId);
			if (playerControlRole != null)
			{
				PendingRespawnComponent component = playerControlRole.GetComponent<PendingRespawnComponent, Game>();
				if (component != null)
				{
					if (world.CommandFrame >= component.RespawnAtFrame)
					{
						listTraceDatum.itemView.img_death.gameObject.SetActive(value: false);
					}
					else
					{
						listTraceDatum.itemView.img_death.gameObject.SetActive(value: true);
						float num = (float)(component.RespawnAtFrame - world.CommandFrame) * world.ConstantCommandFrameInterval;
						if (num > 1f)
						{
							listTraceDatum.itemView.txt_countdown.SetText(IntToStringCache.ToStringCached(Mathf.CeilToInt(num)));
						}
						else
						{
							listTraceDatum.itemView.txt_countdown.SetText(num.ToString("F1"));
						}
					}
				}
				else
				{
					listTraceDatum.itemView.img_death.gameObject.SetActive(value: false);
				}
			}
			if (_navigationController != null)
			{
				_navigationController.PlayerDic.TryGetValue(listTraceDatum.playerEntityId, out var value);
				if (value.IsSpotted)
				{
					UIUtils.SetActive(listTraceDatum.itemView.go_spcStat, listTraceDatum.spcStat > ePlayerSpcStat.None);
				}
				else
				{
					UIUtils.SetActive(listTraceDatum.itemView.go_spcStat, flag: false);
				}
			}
		}
	}

	private int SortListTraceData(TraceData l, TraceData r)
	{
		return (int)(l.index - r.index);
	}

	private UIListPVPPlayerTemplateItemView CreatePlayerListItem(TraceData traceData, UIList_New uilist, bool isEnemy)
	{
		UIListPVPPlayerTemplateItemView component = uilist.AddListItem().GetComponent<UIListPVPPlayerTemplateItemView>();
		if (component == null)
		{
			Log.Error($"UIListPVPPlayerTemplateItemView Null {traceData.playerEntityId}");
			return null;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return null;
		}
		Entity entity = world.GetEntity(traceData.playerEntityId);
		if (entity == null)
		{
			Log.Error($"playerEntity Null {traceData.playerEntityId}");
			return null;
		}
		component.OnCreate(traceData.playerEntityId);
		if (component.hud_hp != null)
		{
			if (isEnemy)
			{
				component.hud_hp.SetHpColor("ff6f6f", 0.8f);
			}
			else if (entity.HasTag(1))
			{
				component.hud_hp.SetHpColor("00ffd9", 0.8f);
			}
			else
			{
				component.hud_hp.SetHpColor("00ffd9", 0.8f);
			}
		}
		traceData.itemView = component;
		return component;
	}

	private void OnCharacterChangeNotify(uint oldEntityID, uint newEntityID)
	{
		m_refreshList = true;
	}

	private void UpdatePVPData()
	{
		GameStateComponent singletonComponent = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>();
		if (singletonComponent != null)
		{
			int num = (int)(m_PlayerGroup - 1);
			int num2 = ((num != 1) ? 1 : 0);
			int value = ((num < singletonComponent.RoundTeamScoreList.Count) ? singletonComponent.RoundTeamScoreList.get_Item(num) : 0);
			int value2 = ((num2 < singletonComponent.RoundTeamScoreList.Count) ? singletonComponent.RoundTeamScoreList.get_Item(num2) : 0);
			monoData.txtSkillNum.SetText(IntToStringCache.ToStringCached(value));
			monoData.txtSkillNum2.SetText(IntToStringCache.ToStringCached(value2));
		}
	}

	private void OnShowTurretSignal(FAIHudInfo hudInfo)
	{
		if (m_SingleLine)
		{
			if (!m_listTurretEntityId.Contains(hudInfo.OwnerEntityId))
			{
				m_listTurretEntityId.Add(hudInfo.OwnerEntityId);
			}
			RefreshTurretIcon();
		}
		else
		{
			BindTurretEntity(hudInfo.OwnerEntityId);
		}
	}

	private void OnCloseTurretSignal(FAIHudInfo hudInfo)
	{
		if (m_SingleLine)
		{
			m_listTurretEntityId?.Remove(hudInfo.OwnerEntityId);
			RefreshTurretIcon();
		}
		else
		{
			FreeTurretEntity(hudInfo.OwnerEntityId);
		}
	}

	private void BindTurretEntity(uint turretEntityId)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			TurretAvatarInfoComponent turretAvatarInfoComponent = world.GetEntity(turretEntityId)?.GetComponent<TurretAvatarInfoComponent, Game>();
			int key = (int)(turretAvatarInfoComponent.GroupId * 1000 + turretAvatarInfoComponent.Index);
			if (m_TurretDic.TryGetValue(key, out var value))
			{
				value.BindEntity(turretEntityId);
			}
		}
	}

	private void FreeTurretEntity(uint turretEntityId)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			TurretAvatarInfoComponent turretAvatarInfoComponent = world.GetEntity(turretEntityId)?.GetComponent<TurretAvatarInfoComponent, Game>();
			if (m_TurretDic.TryGetValue(turretAvatarInfoComponent.UniqueID, out var value))
			{
				value.Recycle();
			}
		}
	}

	private void RefreshTurretIcon()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		uint num = 0u;
		uint num2 = 0u;
		foreach (uint item in m_listTurretEntityId)
		{
			TurretAvatarInfoComponent turretAvatarInfoComponent = world.GetEntity(item)?.GetComponent<TurretAvatarInfoComponent, Game>();
			if (turretAvatarInfoComponent == null)
			{
				continue;
			}
			if (turretAvatarInfoComponent.GroupId == m_playerGroup && num == 0)
			{
				num = item;
				Sprite sprite = AssetFacade4Battle.LoadSprite(turretAvatarInfoComponent.IsMainBase ? "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv2.png" : "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv1.png");
				if (towerMainBase_1 != null)
				{
					towerMainBase_1.img_team_tower.sprite = sprite;
					towerMainBase_1.hud_hp.Recycle();
					towerMainBase_1.hud_hp.OnCreate(num);
					if (towerMainBase_1.hud_hp != null)
					{
						towerMainBase_1.hud_hp.SetHpColor("00ffd9", 0.8f);
					}
				}
			}
			if (turretAvatarInfoComponent.GroupId != m_enemyGroup || num2 != 0)
			{
				continue;
			}
			num2 = item;
			Sprite sprite2 = AssetFacade4Battle.LoadSprite(turretAvatarInfoComponent.IsMainBase ? "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv2.png" : "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv1.png");
			if (towerMainBase_2 != null)
			{
				towerMainBase_2.img_team_tower.sprite = sprite2;
				towerMainBase_2.hud_hp.Recycle();
				towerMainBase_2.hud_hp.OnCreate(num2);
				if (towerMainBase_2.hud_hp != null)
				{
					towerMainBase_2.hud_hp.SetHpColor("ff6f6f", 0.8f);
				}
			}
		}
	}

	private void OnGMEAudioStatusChanged(bool open, uint playerUid)
	{
		if (m_listTraceData == null)
		{
			return;
		}
		for (int i = 0; i < m_listTraceData.Count; i++)
		{
			if (m_listTraceData.get_Item(i).playerUid == playerUid)
			{
				if (!(m_listTraceData.get_Item(i).itemView == null))
				{
					m_listTraceData.get_Item(i).itemView.SetVoiceIconVisibility(open);
				}
				break;
			}
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		float deltaTime = Time.deltaTime;
		UpdateList();
		UpdateData();
		UpdatePVPData();
		if (towerMainBase_1 != null)
		{
			towerMainBase_1.DoRefresh(deltaTime);
		}
		if (towerMainBase_2 != null)
		{
			towerMainBase_2.DoRefresh(deltaTime);
		}
		_dragonHudCoordinator?.Tick(deltaTime);
	}

	private void EnsureDragonHud(World world)
	{
		if (world != null && !(monoData == null))
		{
			if (_dragonHudCoordinator == null)
			{
				_dragonHudCoordinator = new DragonHudCoordinator();
			}
			_dragonHudCoordinator.Initialize(world, monoData);
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void OnBtnPlayerInfoClick()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePvpbrawlPlayerInfoPanelController");
	}

	private void OnDragonAreaBoundryChange(uint entityId)
	{
		if (_navigationController == null)
		{
			HudDataService service = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<HudDataService>("HudDataService");
			_navigationController = service.navigationController;
		}
		Entity entity = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(entityId);
		InteractModelDataComponent component = entity.GetComponent<InteractModelDataComponent, Game>();
		if (component == null || component.InstanceXls == null)
		{
			return;
		}
		BoundaryListenerComponent component2 = entity.GetComponent<BoundaryListenerComponent, Game>();
		if (component2 != null)
		{
			if (component.InstanceXls.SubType == 20)
			{
				OnInBoundaryListChange(component2.InBoundaryList, ePlayerSpcStat.InBigDragonArea);
			}
			else if (component.InstanceXls.SubType == 21)
			{
				OnInBoundaryListChange(component2.InBoundaryList, ePlayerSpcStat.InDragonArea);
			}
		}
	}

	private void OnReconnectBattleSignal(bool isSuccess)
	{
		if (_dragonHudCoordinator == null)
		{
			return;
		}
		Entity[] dragonAreaEntities = _dragonHudCoordinator.GetDragonAreaEntities();
		if (dragonAreaEntities == null)
		{
			return;
		}
		Entity[] array = dragonAreaEntities;
		foreach (Entity entity in array)
		{
			if (entity == null)
			{
				continue;
			}
			CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
			if (combatActor == null)
			{
				continue;
			}
			BoundaryListenerComponent component = entity.GetComponent<BoundaryListenerComponent, Game>();
			if (component != null)
			{
				if (combatActor.CheckSubLogicType(EInteractTypeEnum.BigDragonArea))
				{
					OnInBoundaryListChange(component.InBoundaryList, ePlayerSpcStat.InBigDragonArea);
				}
				else if (combatActor.CheckSubLogicType(EInteractTypeEnum.DragonArea))
				{
					OnInBoundaryListChange(component.InBoundaryList, ePlayerSpcStat.InDragonArea);
				}
			}
		}
	}

	private void OnInBoundaryListChange(VersionList<uint> newvalue, ePlayerSpcStat stat)
	{
		if (_navigationController == null || _navigationController.PlayerDic == null)
		{
			return;
		}
		foreach (TraceData listTraceDatum in m_listTraceData)
		{
			_navigationController.PlayerDic.TryGetValue(listTraceDatum.playerEntityId, out var value);
			if (newvalue.Contains(listTraceDatum.itemView.roleEntityId))
			{
				listTraceDatum.spcStat |= stat;
			}
			else
			{
				listTraceDatum.spcStat &= (ePlayerSpcStat)(short)(~(int)stat);
			}
			if (value.IsSpotted)
			{
				UIUtils.SetActive(listTraceDatum.itemView.go_spcStat, listTraceDatum.spcStat > ePlayerSpcStat.None);
			}
			else
			{
				UIUtils.SetActive(listTraceDatum.itemView.go_spcStat, flag: false);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattlePvpbrawlScoreBoardPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnPlayerInfo.onClick.AddListener(OnBtnPlayerInfoClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnPlayerInfo.onClick.RemoveListener(OnBtnPlayerInfoClick);
	}
}
