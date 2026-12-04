#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class HUDPanelController : ABattlePanelController
{
	private MonoHUDPanelController monoData;

	private List<HUDGroupItemView> CurrentAIHudList;

	private HashSet<uint> m_WaitForCreateLst = new HashSet<uint>();

	private Dictionary<int, List<HUDGroupItemView>> m_dicHUDAIPool;

	private List<HUDBodyPartHpItemView> bodyPartHpItemViews;

	private List<HUDBodyPartHpItemView> m_listHUDBodyPartPool;

	private List<HUDGroupEnemy> listPlayerHUDItem;

	private List<HUDGroupEnemy> m_listHUDPlayerPool;

	private World m_World;

	private PoolService m_PoolService;

	private IAsyncRaycastService m_AsyncRaycastService;

	private IPhysicsService _physicsService;

	private CullingGroupManager _cullingGroupManager;

	public int MaxAIHudItemCount = 10;

	private HudState _hudState = HudState.TimelineHideUI;

	private bool _isShuttingDown;

	private RaycastHit[] cacheRaycastHits = new RaycastHit[3];

	private Camera _worldCamera;

	private bool _worldCameraValid;

	private bool _isCastingRay;

	private readonly Dictionary<int, uint> _colliderId2EntityId = new Dictionary<int, uint>(512);

	private uint _idMSCache;

	private readonly WaitForEndOfFrame _yieldEndOfFrame = new WaitForEndOfFrame();

	protected override bool ExecuteWhenDisconnected => false;

	protected override void OnOpen()
	{
		base.OnOpen();
		_isShuttingDown = false;
		m_World = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_worldCamera = Camera.main;
		_worldCameraValid = _worldCamera != null;
		m_PoolService = m_World.GetService<IService>("NewPoolService") as PoolService;
		m_AsyncRaycastService = m_World.GetService<IAsyncRaycastService>("RaycastCommandService");
		CurrentAIHudList = CollectionPool<List<HUDGroupItemView>, HUDGroupItemView>.Get();
		m_dicHUDAIPool = CollectionPool<Dictionary<int, List<HUDGroupItemView>>, KeyValuePair<int, List<HUDGroupItemView>>>.Get();
		bodyPartHpItemViews = CollectionPool<List<HUDBodyPartHpItemView>, HUDBodyPartHpItemView>.Get();
		m_listHUDBodyPartPool = CollectionPool<List<HUDBodyPartHpItemView>, HUDBodyPartHpItemView>.Get();
		listPlayerHUDItem = CollectionPool<List<HUDGroupEnemy>, HUDGroupEnemy>.Get();
		m_listHUDPlayerPool = CollectionPool<List<HUDGroupEnemy>, HUDGroupEnemy>.Get();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		AddLateUpdate();
		IMessageSystem service = m_World.GetService<IMessageSystem>("MessageService");
		service?.AddListenerCB<uint>(7000u, OnPlayerCreate);
		service?.AddListenerCB<uint>(7001u, OnPlayerDeath);
		Signals.Get<ShowAIHudSignal>().AddListener(ShowAIHud);
		Signals.Get<CloseAIHudSignal>().AddListener(CloseAIHud);
		Signals.Get<ShowAIBattleStateHudSignal>().AddListener(ShowAIBattleStateHud);
		Signals.Get<CloseAIBattleStateHudSignal>().AddListener(CloseAIBattleStateHud);
		Signals.Get<ShowBodyPartHudSignal>().AddListener(RegisterBodyPartHudItemView);
		Signals.Get<CloseBodyPartHudSignal>().AddListener(UnRegisterBodyPartHudItemView);
		Signals.Get<ClearBodyPartHudSignal>().AddListener(ClearBodyPartHudItemView);
		Signals.Get<ShoppingStateSignal>().AddListener(OnShoppingStateSignal);
		Camera main = Camera.main;
		_cullingGroupManager = MonoSingleton<CullingGroupManager>.Instance;
		_cullingGroupManager.SetupCullingGroup(CullingGroupType.HUD, main, main.transform);
		_physicsService = m_World.GetService<IPhysicsService>(EServiceType.PhysicsService);
		CreateHUDBeforeOpen();
	}

	protected override void OnClose()
	{
		_isShuttingDown = true;
		StopAllCoroutines();
		_worldCamera = null;
		_worldCameraValid = false;
		IMessageSystem messageSystem = m_World?.GetService<IMessageSystem>("MessageService");
		messageSystem?.RemoveListenerCB<uint>(7000u, OnPlayerCreate);
		messageSystem?.RemoveListenerCB<uint>(7001u, OnPlayerDeath);
		Signals.Get<ShowAIHudSignal>().RemoveListener(ShowAIHud);
		Signals.Get<CloseAIHudSignal>().RemoveListener(CloseAIHud);
		Signals.Get<ShowAIBattleStateHudSignal>().RemoveListener(ShowAIBattleStateHud);
		Signals.Get<CloseAIBattleStateHudSignal>().RemoveListener(CloseAIBattleStateHud);
		Signals.Get<ShowBodyPartHudSignal>().RemoveListener(RegisterBodyPartHudItemView);
		Signals.Get<CloseBodyPartHudSignal>().RemoveListener(UnRegisterBodyPartHudItemView);
		Signals.Get<ClearBodyPartHudSignal>().RemoveListener(ClearBodyPartHudItemView);
		Signals.Get<ShoppingStateSignal>().RemoveListener(OnShoppingStateSignal);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		if (CurrentAIHudList != null)
		{
			foreach (HUDGroupItemView currentAIHud in CurrentAIHudList)
			{
				currentAIHud.Recycle();
				m_PoolService.GetDefault().Release(currentAIHud.gameObject);
			}
			CollectionPool<List<HUDGroupItemView>, HUDGroupItemView>.Release(CurrentAIHudList);
			CurrentAIHudList = null;
		}
		m_WaitForCreateLst.Clear();
		StopAllCoroutines();
		if (m_dicHUDAIPool != null)
		{
			foreach (KeyValuePair<int, List<HUDGroupItemView>> item in m_dicHUDAIPool)
			{
				foreach (HUDGroupItemView item2 in item.Value)
				{
					m_PoolService.GetDefault().Release(item2.gameObject);
				}
				CollectionPool<List<HUDGroupItemView>, HUDGroupItemView>.Release(item.Value);
			}
			CollectionPool<Dictionary<int, List<HUDGroupItemView>>, KeyValuePair<int, List<HUDGroupItemView>>>.Release(m_dicHUDAIPool);
			m_dicHUDAIPool = null;
		}
		if (bodyPartHpItemViews != null)
		{
			foreach (HUDBodyPartHpItemView bodyPartHpItemView in bodyPartHpItemViews)
			{
				bodyPartHpItemView.Recycle();
				m_PoolService.GetDefault().Release(bodyPartHpItemView.gameObject);
			}
			CollectionPool<List<HUDBodyPartHpItemView>, HUDBodyPartHpItemView>.Release(bodyPartHpItemViews);
			bodyPartHpItemViews = null;
		}
		if (m_listHUDBodyPartPool != null)
		{
			foreach (HUDBodyPartHpItemView item3 in m_listHUDBodyPartPool)
			{
				m_PoolService.GetDefault().Release(item3.gameObject);
			}
			m_listHUDBodyPartPool = null;
		}
		if (listPlayerHUDItem != null)
		{
			foreach (HUDGroupEnemy item4 in listPlayerHUDItem)
			{
				item4.Recycle();
				m_PoolService.GetDefault().Release(item4.gameObject);
			}
			CollectionPool<List<HUDGroupEnemy>, HUDGroupEnemy>.Release(listPlayerHUDItem);
			listPlayerHUDItem = null;
		}
		if (m_listHUDPlayerPool != null)
		{
			foreach (HUDGroupEnemy item5 in m_listHUDPlayerPool)
			{
				m_PoolService.GetDefault().Release(item5.gameObject);
			}
			m_listHUDPlayerPool = null;
		}
		HUDGroupItemView.ClearEntityId2HudCache();
		RemoveLateUpdate();
		m_World = null;
		m_PoolService = null;
		_cullingGroupManager.TearDownCullingGroup(CullingGroupType.HUD);
		_colliderId2EntityId.Clear();
		_isCastingRay = false;
	}

	protected override void OnReset()
	{
	}

	private void CreateHUDBeforeOpen()
	{
		foreach (IEntityActor item in MonoSingleton<UIViewManager>.Instance.GetWorld().GetAllEntityActor())
		{
			EntityActor entityActor = item as EntityActor;
			if (!(entityActor != null) || entityActor.OwnerEntity == null)
			{
				continue;
			}
			if (PawnUtil.IsMonster(entityActor.OwnerEntity))
			{
				MonsterHudLogicSocket monsterHudLogicSocket = entityActor.FindLogicSocket<MonsterHudLogicSocket>();
				if (monsterHudLogicSocket != null && !monsterHudLogicSocket.BMeshLoadComplete)
				{
					continue;
				}
			}
			FAIHudInfo info = new FAIHudInfo
			{
				OwnerEntityId = entityActor.OwnerEntity.ID
			};
			ShowAIHud(info);
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
		_isShuttingDown = true;
		StopAllCoroutines();
		_cullingGroupManager.TearDownCullingGroup(CullingGroupType.HUD);
		_colliderId2EntityId.Clear();
		_isCastingRay = false;
	}

	private void ShowAIBattleStateHud(FAIHudInfo info)
	{
		foreach (HUDGroupItemView currentAIHud in CurrentAIHudList)
		{
			if (currentAIHud.CacheOwnerEntityId == info.OwnerEntityId)
			{
				currentAIHud.SetActive(bValue: true);
				break;
			}
		}
	}

	private void CloseAIBattleStateHud(FAIHudInfo info)
	{
		foreach (HUDGroupItemView currentAIHud in CurrentAIHudList)
		{
			if (currentAIHud.CacheOwnerEntityId == info.OwnerEntityId)
			{
				currentAIHud.SetActive(bValue: false);
				break;
			}
		}
	}

	private void CloseAIHud(FAIHudInfo info)
	{
		m_WaitForCreateLst.Remove(info.OwnerEntityId);
		for (int num = CurrentAIHudList.Count - 1; num >= 0; num--)
		{
			HUDGroupItemView hUDGroupItemView = CurrentAIHudList.get_Item(num);
			if (info.OwnerEntityId == hUDGroupItemView.CacheOwnerEntityId)
			{
				_cullingGroupManager.RemoveElement(CullingGroupType.HUD, hUDGroupItemView.ID);
				MonsterInfoComponent monsterInfoComponent = hUDGroupItemView.OwnerEntity?.GetComponent<MonsterInfoComponent, Game>();
				if (monsterInfoComponent != null)
				{
					if (m_dicHUDAIPool.TryGetValue(monsterInfoComponent.TypeInfo.HudDisplay, out var value))
					{
						value.Add(hUDGroupItemView);
					}
					else
					{
						value = CollectionPool<List<HUDGroupItemView>, HUDGroupItemView>.Get();
						value.Add(hUDGroupItemView);
						m_dicHUDAIPool.set_Item(monsterInfoComponent.TypeInfo.HudDisplay, value);
					}
				}
				else if (LevelUtils.ChecKWorldValid(m_World))
				{
					m_PoolService.GetDefault().Release(hUDGroupItemView.gameObject);
				}
				hUDGroupItemView.Recycle();
				hUDGroupItemView.SetActive(bValue: false);
				CurrentAIHudList.RemoveAt(num);
				break;
			}
		}
		_colliderId2EntityId.Clear();
	}

	private void ShowAIHud(FAIHudInfo info)
	{
		if (!_isShuttingDown && m_World != null && LevelUtils.ChecKWorldValid(m_World) && MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId) && !m_WaitForCreateLst.Contains(info.OwnerEntityId))
		{
			m_WaitForCreateLst.Add(info.OwnerEntityId);
			StartCoroutine(StartShowAIHud(info));
		}
	}

	private IEnumerator StartShowAIHud(FAIHudInfo info)
	{
		yield return _yieldEndOfFrame;
		try
		{
			if (_isShuttingDown || CurrentAIHudList == null)
			{
				yield break;
			}
			foreach (HUDGroupItemView currentAIHud in CurrentAIHudList)
			{
				if (currentAIHud.CacheOwnerEntityId == info.OwnerEntityId)
				{
					yield break;
				}
			}
			Entity entity = null;
			if (m_World != null)
			{
				entity = m_World.GetEntity(info.OwnerEntityId);
			}
			if (entity == null)
			{
				yield break;
			}
			entity.HasTag(1018);
			if (entity.HasTag(1003))
			{
				MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent>();
				if (component == null)
				{
					yield break;
				}
				bool isTeamMate = TeamUtils.IsLocalTeamMate(m_World, entity);
				Color color = UIUtils.StringToColor(isTeamMate ? "00ffd9" : "ff6f6f");
				m_WaitForCreateLst.Add(info.OwnerEntityId);
				CreateHUDItemView(component.TypeInfo.HudDisplay, info.OwnerEntityId, (HUDGroupItemView itemView) =>
				{
					if (itemView != null)
					{
						itemView.SetIsAlly(isTeamMate);
						itemView.SetHPColor(color);
						itemView.OwnerEntity.HasTag(1018);
					}
					m_WaitForCreateLst.Remove(info.OwnerEntityId);
				});
			}
			else if (entity.HasTag(1009))
			{
				InteractNetDataComponent component2 = entity.GetComponent<InteractNetDataComponent>();
				if (component2 == null)
				{
					yield break;
				}
				InteractInstance interactInstance = PbConfigManager.GetTables().TbInteractInstance.Get(component2.InstanceId);
				if (interactInstance != null)
				{
					m_WaitForCreateLst.Add(info.OwnerEntityId);
					CreateHUDItemView(interactInstance.HudDisplay, info.OwnerEntityId, (HUDGroupItemView t) =>
					{
						m_WaitForCreateLst.Remove(info.OwnerEntityId);
					});
				}
			}
			else if (entity.HasTag(3))
			{
				m_WaitForCreateLst.Add(info.OwnerEntityId);
				CreatePlayerHUDItemView(entity.ID);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("An error occurred in Coroutine: " + ex.ToString() + " !!!!");
		}
	}

	private void CreateHUDItemView(int id, uint entityId, Action<HUDGroupItemView> callback)
	{
		if (!IsEntityActorReadyForHUD(entityId))
		{
			StartCoroutine(RetryCreateHUDItemView(id, entityId, callback, 20));
		}
		else
		{
			CreateHUDItemViewInternal(id, entityId, callback);
		}
	}

	private bool IsEntityActorReadyForHUD(uint entityId)
	{
		if (m_World == null)
		{
			return false;
		}
		Entity entity = m_World.GetEntity(entityId);
		if (entity == null)
		{
			return false;
		}
		EntityActor entityActor = entity.GetEntityActor<IEntityActor>() as EntityActor;
		if (entityActor == null)
		{
			return false;
		}
		if (entity.HasTag(1003))
		{
			MonsterHudLogicSocket monsterHudLogicSocket = entityActor.FindLogicSocket<MonsterHudLogicSocket>();
			if (monsterHudLogicSocket != null)
			{
				return monsterHudLogicSocket.BMeshLoadComplete;
			}
			return false;
		}
		return true;
	}

	private IEnumerator RetryCreateHUDItemView(int id, uint entityId, Action<HUDGroupItemView> callback, int attempts)
	{
		while (attempts-- > 0)
		{
			if (_isShuttingDown)
			{
				yield break;
			}
			if (HUDGroupItemView.TryGetHudByEntityId(entityId, out var hud))
			{
				callback?.Invoke(hud);
				yield break;
			}
			if (IsEntityActorReadyForHUD(entityId))
			{
				CreateHUDItemViewInternal(id, entityId, callback);
				yield break;
			}
			yield return _yieldEndOfFrame;
		}
		m_WaitForCreateLst.Remove(entityId);
		callback?.Invoke(null);
	}

	private void CreateHUDItemViewInternal(int id, uint entityId, Action<HUDGroupItemView> callback)
	{
		if (HUDGroupItemView.TryGetHudByEntityId(entityId, out var hud))
		{
			callback?.Invoke(hud);
			return;
		}
		if (id == 0)
		{
			if (callback != null)
			{
				callback(null);
			}
			return;
		}
		GameObject hudItemGO = null;
		HUDGroupItemView itemView = null;
		if (m_dicHUDAIPool.TryGetValue(id, out var value) && value.Count > 0)
		{
			itemView = value.get_Item(0);
			value.RemoveAt(0);
			itemView.OnCreate(entityId);
			CurrentAIHudList.Add(itemView);
			_cullingGroupManager.AddElement(itemView);
			itemView.SetActive(bValue: true);
			if (callback != null)
			{
				callback(itemView);
			}
			return;
		}
		HudCommonConfig pbHUD = PbConfigManager.GetTables().TbHudCommonConfig.Get(id);
		if (pbHUD == null)
		{
			Log.Error("TbHudCommonConfig Null {0}", id);
			if (callback != null)
			{
				callback(null);
			}
			return;
		}
		m_PoolService.GetDefault().SpawnAsync(pbHUD.PrefabPath, (GameObject t, object data) =>
		{
			hudItemGO = t;
			if (hudItemGO == null)
			{
				Log.Error("[HUDPanel] " + pbHUD.PrefabPath + " Null");
			}
			else
			{
				itemView = hudItemGO.GetComponent<HUDGroupItemView>();
				if (itemView != null)
				{
					itemView.transform.SetParent(monoData.groupEnemy, worldPositionStays: false);
					itemView.OnCreate(entityId);
					CurrentAIHudList.Add(itemView);
					_cullingGroupManager.AddElement(itemView);
					itemView.SetActive(bValue: true);
					if (callback != null)
					{
						callback(t.GetComponent<HUDGroupItemView>());
					}
				}
				else
				{
					Log.Error(hudItemGO.name + " HUDGroupItemView Null");
				}
			}
		}, null, monoData.groupEnemy);
	}

	private void OnPlayerCreate(uint playerEntityId)
	{
		CreatePlayerHUDItemView(playerEntityId);
	}

	private void CreatePlayerHUDItemView(uint playerEntityId)
	{
		Log.Publish($"[HUDPanelController] CreatePlayerHUDItemView begin playerEntityId:{playerEntityId}");
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		foreach (HUDGroupEnemy item in listPlayerHUDItem)
		{
			if (item.bindingPlayerEntityId == playerEntityId)
			{
				item.Recycle();
				Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, playerEntityId);
				if (playerControlRole != null)
				{
					item.OnCreate(playerControlRole.ID);
				}
				m_WaitForCreateLst.Remove(playerEntityId);
				return;
			}
		}
		Tables tables = PbConfigManager.GetTables();
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null || entity.HasTag(1))
		{
			return;
		}
		PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = PawnUtil.LocalPlayerEntity(world)?.GetComponent<PlayerPropertyAvartarComponent, Game>();
		if (component == null || playerPropertyAvartarComponent == null || component.GroupId == playerPropertyAvartarComponent.GroupId)
		{
			return;
		}
		Log.Publish($"[HUDPanelController] CreatePlayerHUDItemView before get HUDGroupEnemy prefab: PlayerEntityId: {playerEntityId}");
		Entity playerControlRole2 = GamePlayStaticUtils.GetPlayerControlRole(world, playerEntityId);
		if (playerControlRole2 == null)
		{
			return;
		}
		HUDGroupEnemy hUDGroupEnemy = null;
		if (m_listHUDPlayerPool.Count > 0)
		{
			Log.Publish($"[HUDPanelController] CreatePlayerHUDItemView get HUDGroupEnemy prefab from m_listHUDPlayerPool count:{m_listHUDPlayerPool.Count}: PlayerEntityId: " + playerEntityId);
			hUDGroupEnemy = m_listHUDPlayerPool.get_Item(0);
			m_listHUDPlayerPool.RemoveAt(0);
			listPlayerHUDItem.Add(hUDGroupEnemy);
			m_WaitForCreateLst.Remove(playerEntityId);
			hUDGroupEnemy.SetBindPlayerEntityId(entity.ID);
			hUDGroupEnemy.OnCreate(playerControlRole2.ID);
			_cullingGroupManager.AddElement(hUDGroupEnemy);
			hUDGroupEnemy.numberAreaCanvasGroup.alpha = 0f;
			ColorUtility.TryParseHtmlString("ff6f6f", out var color);
			hUDGroupEnemy.SetIsAlly(isAlly: false);
			hUDGroupEnemy.SetHPColor(color);
			_ = component.PlayerIndex % 5;
			hUDGroupEnemy.SetActive(bValue: true);
			return;
		}
		Log.Publish($"[HUDPanelController] CreatePlayerHUDItemView get HUDGroupEnemy prefab from SpawnAsync: PlayerEntityId: {playerEntityId}");
		HudCommonConfig hudCommonConfig = tables.TbHudCommonConfig.Get(1400);
		if (hudCommonConfig == null)
		{
			Log.Error("[HUDPanel] TbHudCommonConfig Null 1400");
			return;
		}
		Log.Publish($"[HUDPanelController] CreatePlayerHUDItemView ASK SpawnAsync HUDGroupEnemy prefab: PlayerEntityId: {playerEntityId}");
		GameObject gameObject = m_PoolService.GetDefault().Spawn(hudCommonConfig.PrefabPath, monoData.groupFriend).GetGameObject();
		if (gameObject == null)
		{
			Log.Error("[HUDPanel] HUDGroupPlayer Null");
			return;
		}
		hUDGroupEnemy = gameObject.GetComponent<HUDGroupEnemy>();
		if (hUDGroupEnemy != null)
		{
			hUDGroupEnemy.transform.SetParent(monoData.groupFriend);
			listPlayerHUDItem.Add(hUDGroupEnemy);
			m_WaitForCreateLst.Remove(playerEntityId);
			hUDGroupEnemy.SetBindPlayerEntityId(entity.ID);
			hUDGroupEnemy.OnCreate(playerControlRole2.ID);
			_cullingGroupManager.AddElement(hUDGroupEnemy);
			hUDGroupEnemy.numberAreaCanvasGroup.alpha = 0f;
			ColorUtility.TryParseHtmlString("ff6f6f", out var color2);
			hUDGroupEnemy.SetIsAlly(isAlly: false);
			hUDGroupEnemy.SetHPColor(color2);
			_ = component.PlayerIndex % 5;
			hUDGroupEnemy.SetActive(bValue: true);
		}
		else
		{
			Log.Error("[HUDPanel] HUDGroupEnemy Null");
		}
	}

	private void OnPlayerDeath(uint playerEntityId)
	{
		for (int num = listPlayerHUDItem.Count - 1; num >= 0; num--)
		{
			HUDGroupEnemy hUDGroupEnemy = listPlayerHUDItem.get_Item(num);
			if (hUDGroupEnemy.bindingPlayerEntityId == playerEntityId)
			{
				_cullingGroupManager.RemoveElement(CullingGroupType.HUD, hUDGroupEnemy.ID);
				hUDGroupEnemy.Recycle();
				hUDGroupEnemy.SetActive(bValue: false);
				m_listHUDPlayerPool.Add(hUDGroupEnemy);
				listPlayerHUDItem.RemoveAt(num);
			}
		}
		m_WaitForCreateLst.Remove(playerEntityId);
	}

	private void OnShoppingStateSignal(uint entityId)
	{
		foreach (HUDGroupEnemy item in listPlayerHUDItem)
		{
			if (item.bindingPlayerEntityId == entityId)
			{
				item.FreshShoppingState();
				break;
			}
		}
	}

	private void RegisterBodyPartHudItemView(FAIEPropertyEnumHudInfo hudInfo)
	{
		if (m_World?.GetEntity(hudInfo.OwnerEntityId) == null)
		{
			return;
		}
		HUDBodyPartHpItemView hUDBodyPartHpItemView = null;
		if (m_listHUDBodyPartPool.Count > 0)
		{
			hUDBodyPartHpItemView = m_listHUDBodyPartPool.get_Item(0);
			m_listHUDBodyPartPool.RemoveAt(0);
		}
		else
		{
			GameObject gameObject = m_PoolService.GetDefault().Spawn(hudInfo.HudName, null, worldPositionStays: true).GetGameObject();
			if (gameObject == null)
			{
				return;
			}
			hUDBodyPartHpItemView = gameObject.GetComponent<HUDBodyPartHpItemView>();
			hUDBodyPartHpItemView.transform.SetParent(transform, worldPositionStays: false);
		}
		hUDBodyPartHpItemView.Property1 = hudInfo.Property1;
		hUDBodyPartHpItemView.Property2 = hudInfo.Property2;
		hUDBodyPartHpItemView.SocketName = hudInfo.SocketName;
		hUDBodyPartHpItemView.IsLeft = hudInfo.IsLeft;
		hUDBodyPartHpItemView.SetActive(bValue: true);
		hUDBodyPartHpItemView.OnCreate(hudInfo.OwnerEntityId);
		bodyPartHpItemViews.Add(hUDBodyPartHpItemView);
		_cullingGroupManager.AddElement(hUDBodyPartHpItemView);
	}

	private void HandleBodyPartHudItemView(uint ownerEntityId, string socketName, bool clearAll = false)
	{
		if (bodyPartHpItemViews == null)
		{
			return;
		}
		for (int num = bodyPartHpItemViews.Count - 1; num >= 0; num--)
		{
			HUDBodyPartHpItemView hUDBodyPartHpItemView = bodyPartHpItemViews.get_Item(num);
			if (hUDBodyPartHpItemView != null && ownerEntityId == hUDBodyPartHpItemView.CacheOwnerEntityId && (clearAll || (string.IsNullOrEmpty(socketName) && socketName.Contains(hUDBodyPartHpItemView.SocketName))))
			{
				_cullingGroupManager.RemoveElement(CullingGroupType.HUD, hUDBodyPartHpItemView.ID);
				hUDBodyPartHpItemView.Recycle();
				hUDBodyPartHpItemView.SetActive(bValue: false);
				bodyPartHpItemViews.RemoveAt(num);
				m_listHUDBodyPartPool.Add(hUDBodyPartHpItemView);
				if (!clearAll)
				{
					break;
				}
			}
		}
	}

	private void UnRegisterBodyPartHudItemView(FAIEPropertyEnumHudInfo hudInfo)
	{
		HandleBodyPartHudItemView(hudInfo.OwnerEntityId, hudInfo.SocketName);
	}

	private void ClearBodyPartHudItemView(FAIHudInfo hudInfo)
	{
		HandleBodyPartHudItemView(hudInfo.OwnerEntityId, null, clearAll: true);
	}

	protected override void OnBattleLateUpdate()
	{
		float deltaTime = Time.deltaTime;
		HashSet<uint> hashSet = null;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		ETeam eTeam = ETeam.TeamPlayer1;
		if (entity != null)
		{
			if (entity.GetEntityActor<IEntityActor>() is IViewExtend viewExtend)
			{
				hashSet = viewExtend.GetEnemyEntitiesInFrustum();
			}
			eTeam = (ETeam)TeamUtils.GetTeamGroupId(world, entity.ID);
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < CurrentAIHudList.Count; i++)
		{
			flag2 = false;
			HUDGroupItemView hUDGroupItemView = CurrentAIHudList.get_Item(i);
			bool num = hUDGroupItemView.CullingGroupVisible || hUDGroupItemView.ForceDisplay || hUDGroupItemView.SpecialDisplay;
			if (hUDGroupItemView.CullingGroupVisible)
			{
				flag = true;
			}
			if (hUDGroupItemView.IsHudType(EHUDType.Turret) && hUDGroupItemView is HUDGroupTurret hUDGroupTurret)
			{
				bool flag3 = !hUDGroupTurret.HeadTransformValid || !_worldCameraValid || hUDGroupItemView.IsEntityInCameraView(hUDGroupTurret.HeadTransform, _worldCamera);
				if ((hashSet?.Contains(hUDGroupItemView.CacheOwnerEntityId) ?? false) & flag3)
				{
					flag2 = true;
					hUDGroupTurret.SetAlpha(1f);
					hUDGroupTurret.SpecialDisplay = true;
				}
				else
				{
					hUDGroupTurret.SetAlpha(0f);
					hUDGroupTurret.SpecialDisplay = false;
					hUDGroupTurret.HudState = HUDState.None;
				}
			}
			if ((num | flag2) || hUDGroupItemView.HudState != HUDState.None)
			{
				hUDGroupItemView.DoRefresh(deltaTime);
			}
		}
		for (int j = 0; j < bodyPartHpItemViews.Count; j++)
		{
			bodyPartHpItemViews.get_Item(j).DoRefresh(deltaTime);
		}
		flag2 = false;
		int k = 0;
		for (int count = listPlayerHUDItem.Count; k < count; k++)
		{
			flag2 = false;
			HUDGroupEnemy hUDGroupEnemy = listPlayerHUDItem.get_Item(k);
			uint bindingPlayerEntityId = hUDGroupEnemy.bindingPlayerEntityId;
			Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(m_World, bindingPlayerEntityId);
			if (playerControlRole != null)
			{
				uint iD = playerControlRole.ID;
				if (iD != hUDGroupEnemy.bindingRoleEntityId)
				{
					_cullingGroupManager.RemoveElement(CullingGroupType.HUD, hUDGroupEnemy.ID);
					hUDGroupEnemy.Recycle();
					hUDGroupEnemy.SetBindPlayerEntityId(bindingPlayerEntityId);
					hUDGroupEnemy.OnCreate(iD);
					_cullingGroupManager.AddElement(hUDGroupEnemy);
				}
				bool flag4 = !hUDGroupEnemy.HeadTransformValid || !_worldCameraValid || hUDGroupEnemy.IsEntityInCameraView(hUDGroupEnemy.HeadTransform, _worldCamera);
				if (((hashSet?.Contains(hUDGroupEnemy.CacheOwnerEntityId) ?? false) & flag4) || hUDGroupEnemy.ForceDisplay)
				{
					flag2 = true;
					hUDGroupEnemy.SetAlpha(1f);
					hUDGroupEnemy.SpecialDisplay = true;
				}
				else
				{
					hUDGroupEnemy.SetAlpha(0f);
					hUDGroupEnemy.SpecialDisplay = false;
					hUDGroupEnemy.HudState = HUDState.None;
				}
				if (flag2 || hUDGroupEnemy.HudState != HUDState.None)
				{
					hUDGroupEnemy.DoRefresh(deltaTime);
				}
				if (hUDGroupEnemy.CullingGroupVisible || hUDGroupEnemy.ForceDisplay || hUDGroupEnemy.SpecialDisplay)
				{
					flag = true;
				}
			}
			else
			{
				hUDGroupEnemy.SetAlpha(0f);
			}
		}
		if (flag && !_isCastingRay)
		{
			if (CameraUtil.GetCameraEntityActor(m_World) is CameraEntityActor4Client cameraEntityActor4Client)
			{
				_idMSCache = DSConnectionBlackBoard.GameMapId;
				float3 worldCameraForward = cameraEntityActor4Client.GetWorldCameraForward();
				float3 worldCameraPosition = cameraEntityActor4Client.GetWorldCameraPosition();
				int layerMask = UnityLayersUtil.GetLayerMask(PhysicsLayerDefine.GetAttackCheckFlag(eTeam));
				RaycastCommand command = new RaycastCommand(worldCameraPosition.ToVector3(), worldCameraForward.ToVector3(), 45f, layerMask);
				m_AsyncRaycastService.RaycastAsync(command, OnRaycastCallback);
			}
			_isCastingRay = true;
		}
	}

	private void OnRaycastCallback(RaycastCommand command, RaycastHit hit)
	{
		_isCastingRay = false;
		if (m_World == null || _idMSCache != DSConnectionBlackBoard.GameMapId)
		{
			return;
		}
		if (hit.collider != null)
		{
			GameObject gameObject = hit.collider.gameObject;
			if (UnityLayersUtil.IsObstacleItem(gameObject.layer) && gameObject.CompareTag(ObstacleItemHitTag.ObstacleItemTransparentTag))
			{
				Array.Clear(cacheRaycastHits, 0, cacheRaycastHits.Length);
				int num = Physics.RaycastNonAlloc(hit.point + command.direction * 0.1f, command.direction, cacheRaycastHits, math.max(command.distance - hit.distance - 0.1f, 0.1f), command.queryParameters.layerMask);
				if (num > 0)
				{
					Array.Sort(cacheRaycastHits, 0, num, RaycastHitDistanceComparer.Instance);
					HandleContinueRaycastHits(num, cacheRaycastHits);
				}
				return;
			}
		}
		TriggerOnAimedByHit(hit);
	}

	private void HandleContinueRaycastHits(int size, RaycastHit[] hits)
	{
		if (size > cacheRaycastHits.Length)
		{
			size = cacheRaycastHits.Length;
		}
		for (int i = 0; i < size; i++)
		{
			RaycastHit hit = hits[i];
			if (!(hit.collider != null) || !UnityLayersUtil.IsObstacleItem(hit.collider.gameObject.layer) || !hit.collider.gameObject.CompareTag(ObstacleItemHitTag.ObstacleItemTransparentTag))
			{
				TriggerOnAimedByHit(hit);
				break;
			}
		}
	}

	private void TriggerOnAimedByHit(RaycastHit hit)
	{
		if (hit.colliderInstanceID == 0)
		{
			return;
		}
		HUDGroupItemView hud2;
		if (!_colliderId2EntityId.TryGetValue(hit.colliderInstanceID, out var value))
		{
			ColliderActorBinder component = hit.collider.GetComponent<ColliderActorBinder>();
			if (component != null && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
			{
				value = component.OwnerEntityActor.OwnerEntity.ID;
				_colliderId2EntityId.Add(hit.colliderInstanceID, value);
				if (HUDGroupItemView.TryGetHudByEntityId(value, out var hud))
				{
					hud.OnAimed();
				}
			}
		}
		else if (HUDGroupItemView.TryGetHudByEntityId(value, out hud2))
		{
			hud2.OnAimed();
		}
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
			monoData = GetComponent<MonoHUDPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
