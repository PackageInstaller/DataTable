using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Gameplay.Modules.HomeDorm.Runtime;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.DormProcess;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Gameplay.Modules.HomeDorm;

public class HomeDormManager : BasePlay<EHomeDormEvents>
{
	private bool m_hasInitRoleFurnitureInteraction;

	private HomeDormRole m_dormRole;

	private Dictionary<int, EntityHandle> m_dormFurniture;

	private List<int> m_dormFurnitureIds;

	private float m_nowTime;

	private int m_UpdateResetRolePositionTimerId;

	public uint preVisitBuildGuid;

	private GameObject m_characterFakeLightDirGo;

	private GameObject m_characterShadowReceiveSetterGo;

	private AssetOperation m_perspectiveMaterialHandle;

	public int changeDormSceneHeroId = -1;

	public uint changeDormSceneItemId;

	private bool m_isAfterChangeDormSceneLoaded;

	private bool m_isAfterChangeDormSceneLoadingPageClosed;

	private Transform rootNode;

	private List<DormPropsFade> dormPropsFadeList;

	private int updateDormPropsFadeTimerId = -1;

	public bool IsInDorm { get; private set; }

	public int LastInteractionFurnitureId { get; private set; }

	public int CurInteractionFurnitureId { get; private set; }

	public uint recentActivateSceneItemId { get; private set; }

	public void SetInteractFurnitureId(int furnitureId)
	{
		LastInteractionFurnitureId = CurInteractionFurnitureId;
		CurInteractionFurnitureId = furnitureId;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		OnRegisterEvents();
		m_UpdateResetRolePositionTimerId = 0;
	}

	public void OnEnterDorm()
	{
		OnSetPlayerProperty(isOpen: false);
		QualitySettings.skinWeights = SkinWeights.Unlimited;
		SetPlayerAndCameraOnEnterHomeDorm();
		EnablePlayerEntityFakeLightFeature();
		ShortcutGuidePC(isActive: true);
		OnEnterSpecialDorm();
	}

	private void OnEnterSpecialDorm()
	{
		OnEnterPeiPeiDorm();
	}

	public int OnInitDorm()
	{
		IsInDorm = true;
		int roleId = OnGetCurRoleId();
		int result = 1 + OnGetAllFurnitureIdList().Count;
		OnCreateDormRole(roleId);
		OnCreateDormAllFurniture();
		m_hasInitRoleFurnitureInteraction = false;
		preVisitBuildGuid = RefreshPreVisitBuildGuid();
		return result;
	}

	public int OnGetLoadCount()
	{
		int num = 0;
		if (m_dormRole?.Entity != null)
		{
			num++;
		}
		if (m_dormFurniture != null)
		{
			num += m_dormFurniture.Count;
		}
		return num;
	}

	public void OnExitDorm()
	{
		OnSetPlayerProperty(isOpen: true);
		if (IsInDorm)
		{
			OnExitSpecialDorm();
			AzurWorld.DormProcessMgr.Stop();
			IsInDorm = false;
			QualitySettings.skinWeights = SkinWeights.FourBones;
			DisablePlayerEntityFakeLightFeature();
			OnClearDormRole();
			OnClearDormAllFurniture();
			LastInteractionFurnitureId = 0;
			CurInteractionFurnitureId = 0;
			TimerMgr.instance.Stop(m_UpdateResetRolePositionTimerId);
			m_UpdateResetRolePositionTimerId = 0;
			ShortcutGuidePC(isActive: false);
			m_perspectiveMaterialHandle.Dispose();
		}
	}

	private void OnExitSpecialDorm()
	{
		OnExitPeiPeiDorm();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		OnUnregisterEvents();
		OnExitDorm();
		TimerMgr.instance.Stop(m_UpdateResetRolePositionTimerId);
		m_UpdateResetRolePositionTimerId = 0;
	}

	public void OnFurnitureRefreshOver()
	{
		OnSceneRefreshOver();
	}

	public void OnRoleEntityRefreshOver()
	{
		OnSceneRefreshOver();
	}

	private void OnSceneRefreshOver()
	{
		if (m_dormRole == null || m_dormRole.Entity == null || !m_dormRole.Entity.IsValid())
		{
			return;
		}
		Dictionary<int, EntityHandle> dormFurniture = m_dormFurniture;
		if ((dormFurniture == null || dormFurniture.Count != 0) && !(m_dormFurnitureIds?.Count < m_dormFurniture?.Count))
		{
			if (!m_hasInitRoleFurnitureInteraction)
			{
				OnRandomNextInteraction();
				m_hasInitRoleFurnitureInteraction = true;
			}
			else
			{
				SetAnimAndPosOfCurRoleFurnitureInteraction();
			}
		}
	}

	public HomeDormRole OnGetDormRole()
	{
		return m_dormRole;
	}

	public HomeDormStore GetHomeDormStore()
	{
		return StoreManager.GetStore<HomeDormStore>();
	}

	private void ShortcutGuidePC(bool isActive)
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return;
		}
		List<int> list = new List<int> { 5, 7 };
		ShortcutGuidePcManager.ShowSingleShortcut(36, isActive, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(221, isActive, isGray: false);
		foreach (int item in list)
		{
			if (isActive)
			{
				ShortcutGuidePcManager.ShowSingleShortcut(item, isAdd: false, isGray: false);
			}
		}
	}

	private void OnRegisterEvents()
	{
		RegisterEvent(EHomeDormEvents.RoleEntityChange, OnEventMessageRoleEntityChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroFurnitureChange, OnHeroFurnitureChange);
		EventAdapter<EHomeDormStoreEvent>.instance.RegisterEvent(EHomeDormStoreEvent.HomeDormRolePajamasChange, OnHomeDormRolePajamasChange);
		RegisterEvent(EHomeDormEvents.BeforeHomeDormRoleInteractionCameraChangeBehavior, OnBeforeHomeDormRoleInteractionCameraChangeBehavior);
		RegisterEvent(EHomeDormEvents.AfterHomeDormRoleInteractionCameraChangeBehavior, OnAfterHomeDormRoleInteractionCameraChangeBehavior);
		EventAdapter<EHomeDormStoreEvent>.instance.RegisterEvent(EHomeDormStoreEvent.HomeDormSceneItemActivate, OnHomeDormSceneItemActivate);
	}

	private void OnUnregisterEvents()
	{
		UnregisterEvent(EHomeDormEvents.RoleEntityChange, OnEventMessageRoleEntityChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroFurnitureChange, OnHeroFurnitureChange);
		EventAdapter<EHomeDormStoreEvent>.instance.UnregisterEvent(EHomeDormStoreEvent.HomeDormRolePajamasChange, OnHomeDormRolePajamasChange);
		UnregisterEvent(EHomeDormEvents.BeforeHomeDormRoleInteractionCameraChangeBehavior, OnBeforeHomeDormRoleInteractionCameraChangeBehavior);
		UnregisterEvent(EHomeDormEvents.AfterHomeDormRoleInteractionCameraChangeBehavior, OnAfterHomeDormRoleInteractionCameraChangeBehavior);
		EventAdapter<EHomeDormStoreEvent>.instance.UnregisterEvent(EHomeDormStoreEvent.HomeDormSceneItemActivate, OnHomeDormSceneItemActivate);
	}

	private void OnEventMessageRoleEntityChange(EHomeDormEvents id, VarList args)
	{
		OnRoleEntityRefreshOver();
	}

	private void OnHeroFurnitureChange(EWorldEvent eWorldEvent, VarList args)
	{
	}

	private void OnHomeDormRolePajamasChange(EHomeDormStoreEvent eHomeDormStoreEvent, VarList args)
	{
		ulong heroGuid = args.GetUlong(0);
		if (AzurWorld.heroMgr.GetHero(heroGuid) != null)
		{
			int heroId = AzurWorld.heroMgr.GetHero(heroGuid).configId;
			WorldAdapter.ShowBlackMaskPro(0.1f, 1.5f, 0.3f, forbidInput: true, pauseTime: false);
			TimerMgr.instance.Once((float deltaTime) =>
			{
				OnClearDormRole();
				OnCreateDormRole(heroId);
			}, 0.15f);
		}
	}

	public uint RefreshPreVisitBuildGuid()
	{
		ulong num = StoreManager.GetStore<HomeDormStore>().OnGetDormRoleGuid();
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			uint key = buildData.Key;
			HomeBuildData value = buildData.Value;
			if (value.GetBuildType() != WorldMapBuildType.WmbtDorm)
			{
				continue;
			}
			foreach (KeyValuePair<uint, ulong> item in value.HomeDormIndex2HeroGuid)
			{
				ulong value2 = item.Value;
				if (num == value2)
				{
					return key;
				}
			}
		}
		return 0u;
	}

	public EntityHandle OnGetFurnitureEntity(int furnitureId)
	{
		if (m_dormFurniture != null && m_dormFurniture.TryGetValue(furnitureId, out var value))
		{
			return value;
		}
		return null;
	}

	public EntityHandle OnGetCurInteractionFurniture()
	{
		return OnGetFurnitureEntity(CurInteractionFurnitureId);
	}

	private List<int> OnGetAllFurnitureIdList()
	{
		if (m_dormFurnitureIds == null)
		{
			m_dormFurnitureIds = new List<int>();
		}
		m_dormFurnitureIds.Clear();
		int heroId = OnGetCurRoleId();
		int sceneId = AzurWorld.Instance.CurWorldId / 10 * 10;
		m_dormFurnitureIds.TryAddRange(TDHomeDormFurnitureTable.GetFurnitureIdList(heroId, sceneId));
		return m_dormFurnitureIds;
	}

	public int OnGetFurnitureCount()
	{
		return m_dormFurnitureIds?.Count ?? 0;
	}

	public int OnGetCurRoleId()
	{
		return StoreManager.GetStore<HomeDormStore>().OnGetDormRoleId();
	}

	private void OnCreateDormRole(int roleId)
	{
		if (m_dormRole == null)
		{
			OnCreateDormPajamaRole(roleId);
		}
	}

	private void OnClearDormRole(bool immediately = false)
	{
		if (m_dormRole != null)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(m_dormRole, immediately: true);
			m_dormRole = null;
		}
	}

	private void OnCreateDormPajamaRole(int roleId)
	{
		if (m_dormRole != null)
		{
			if (m_dormRole.RoleId == roleId)
			{
				return;
			}
			OnClearDormRole();
		}
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(roleId);
		if (data == null)
		{
			MJLog.LogError("[ProxyPrepareTask][HomeDorm] 缺少宿舍角色场景配置，roleId:{0}，无法完成预加载", roleId, ELogModule.Home);
			return;
		}
		ulong guid = AzurWorld.heroMgr.GetHeroByConfigId(roleId).guid;
		uint heroDormSceneItemId = StoreManager.GetStore<HomeDormStore>().homeDormHeroBackGroundData.GetHeroDormSceneItemId(guid);
		int heroSpawnerIdByItemId = data.GetHeroSpawnerIdByItemId(heroDormSceneItemId);
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(heroSpawnerIdByItemId);
		if (data2 == null)
		{
			MJLog.LogError("[家园宿舍] spawnerId:{0} 无对应WorldSpawner配置 ", heroSpawnerIdByItemId, ELogModule.Home);
			return;
		}
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.spawnerId = data2.id;
		worldUnitCreateData.pos = new Vector3(131.983f, 20.16395f, 130.726f);
		worldUnitCreateData.aiId = data.heroIndoorAiTree;
		worldUnitCreateData.fsmId = 0;
		worldUnitCreateData.blueprintId = 0;
		worldUnitCreateData.alwaysShow = true;
		HomeDormRole homeDormRole = AzurWorld.worldUnitMgr.CreateWorldUnit<HomeDormRole>(worldUnitCreateData, EWorldObjectType.HomeDormRole);
		if (homeDormRole != null)
		{
			homeDormRole.Populate(roleId);
			homeDormRole.AddComponent<HomeRoleDailyTopicComponent>().Populate(roleId);
			m_dormRole = homeDormRole;
		}
	}

	private void OnBeforeHomeDormRoleInteractionCameraChangeBehavior(EHomeDormEvents eHomeDormEvents, VarList varList)
	{
		if (m_dormRole?.Entity?.entity is WorldEntity worldEntity)
		{
			worldEntity.avatarBehaviour.renderBev.ApplyEnable(val: false, ERenderLayer.HomeDorm);
		}
	}

	private void OnAfterHomeDormRoleInteractionCameraChangeBehavior(EHomeDormEvents eHomeDormEvents, VarList varList)
	{
		if (m_dormRole?.Entity?.entity is WorldEntity worldEntity)
		{
			worldEntity.avatarBehaviour.renderBev.CancelEnable(ERenderLayer.HomeDorm);
		}
	}

	private void OnHomeDormSceneItemActivate(EHomeDormStoreEvent eHomeDormStoreEvent, VarList varList)
	{
		uint num = varList.GetUint(0);
		recentActivateSceneItemId = num;
		if (recentActivateSceneItemId == 0)
		{
			return;
		}
		int num2 = -1;
		foreach (KeyValuePair<int, TDHomeDormScene> item in TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance())
		{
			int key = item.Key;
			if (item.Value.unlockItem.Contains((int)recentActivateSceneItemId))
			{
				num2 = key;
				break;
			}
		}
		if (num2 == -1)
		{
			MJLog.LogError("[家园宿舍] 解锁道具itemId:{0}，未找到目标英雄", recentActivateSceneItemId, ELogModule.Home);
			return;
		}
		Azur.Gameplay.PlayerModule.HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(num2);
		if (heroByConfigId == null)
		{
			MJLog.LogError("[家园宿舍] heroId:{0}，未找到目标英雄数据", num2, ELogModule.Home);
			return;
		}
		ulong guid = heroByConfigId.guid;
		if (IsInDorm)
		{
			if (UIManager.GetPage("PageShopUI") == null)
			{
				RequestChangeHeroDormScene(guid, preVisitBuildGuid, recentActivateSceneItemId, isChangeInDormScene: true);
				recentActivateSceneItemId = 0u;
			}
			else
			{
				UIManager.RegisterEvent(EUIStatus.Closed, OnPageShopUIClosed);
			}
			return;
		}
		uint num3 = 0u;
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			HomeBuildData value = buildData.Value;
			if (value.GetBuildType() == WorldMapBuildType.WmbtDorm && value.HomeDormIndex2HeroGuid.ContainsValue(guid))
			{
				num3 = value.guid;
				break;
			}
		}
		if (num3 != 0)
		{
			RequestChangeHeroDormScene(guid, num3, recentActivateSceneItemId, isChangeInDormScene: false);
			recentActivateSceneItemId = 0u;
		}
	}

	public void OnDisposeFurniture()
	{
		OnClearDormAllFurniture();
	}

	private void OnCreateDormAllFurniture()
	{
		OnClearDormAllFurniture();
		_ = AzurWorld.Instance.CurWorldId / 10;
		if (m_dormFurniture == null)
		{
			m_dormFurniture = new Dictionary<int, EntityHandle>(10);
		}
		foreach (int item in OnGetAllFurnitureIdList())
		{
			OnCreateDormFurniture(item);
		}
	}

	private void OnClearDormAllFurniture(bool immediately = true)
	{
		if (m_dormFurniture == null || m_dormFurniture.Count == 0)
		{
			return;
		}
		foreach (EntityHandle value in m_dormFurniture.Values)
		{
			EntityManager.RemoveEntityWithEntityId(value.GetEntity<HomeDormFurnitureEntity>().EntityId);
		}
		m_dormFurniture.Clear();
	}

	private void OnClearDormFurniture(int furnitureId, bool immediately = true)
	{
		if (m_dormFurniture != null && m_dormFurniture.Count != 0 && m_dormFurniture.TryGetValue(furnitureId, out var value))
		{
			EntityManager.RemoveEntityWithEntityId(value.GetEntity<HomeDormFurnitureEntity>().EntityId);
			m_dormFurniture.Remove(furnitureId);
		}
	}

	private void OnCreateDormFurniture(int furnitureId)
	{
		if (m_dormFurniture == null)
		{
			m_dormFurniture = new Dictionary<int, EntityHandle>(10);
		}
		if (m_dormFurniture.ContainsKey(furnitureId))
		{
			return;
		}
		TDHomeDormFurniture data = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(furnitureId);
		if (data == null)
		{
			MJLog.LogError("{0}: 未发现家具，furnitureId:{1}", "HomeDormLog_Furniture", furnitureId);
			return;
		}
		EntityManager.CreateHomeDormFurnitureEntity(furnitureId, data.objId, (EntityHandle entity) =>
		{
			m_dormFurniture.Add(furnitureId, entity);
			if (m_dormFurniture.Count == m_dormFurnitureIds.Count)
			{
				OnFurnitureRefreshOver();
			}
		});
	}

	public List<int> OnGetDefaultFurniture(int roleConfigId)
	{
		int num = AzurWorld.Instance.CurWorldId / 10 * 10;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDHomeDormFurniture> item in TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance())
		{
			TDHomeDormFurniture value = item.Value;
			if (value.heroId == roleConfigId && value.sceneId == num && !value.isFurniture)
			{
				list.Add(value.id);
			}
		}
		return list;
	}

	public void OnSetFurnitureVisible(bool isVisible, int furnitureId, EEntityHideSource source)
	{
		HomeDormFurnitureEntity homeDormFurnitureEntity = OnGetFurnitureEntity(furnitureId)?.GetEntity<HomeDormFurnitureEntity>();
		if (homeDormFurnitureEntity != null)
		{
			AzurWorld.visbleMgr.SetHomeEntityVisible(isVisible, homeDormFurnitureEntity.EntityId, source);
		}
	}

	public void OnRandomNextInteraction(bool needBlack = false)
	{
		if (needBlack)
		{
			WorldAdapter.ShowBlackMaskPro(0f, 2f, 0.3f, forbidInput: true, pauseTime: false);
		}
		if (m_dormRole?.Entity != null)
		{
			int num = OnGetRandomNextInteractionFurnitureId();
			if (num > 0)
			{
				LastInteractionFurnitureId = CurInteractionFurnitureId;
				CurInteractionFurnitureId = num;
				ChangeOutSpecialFurnitureCallback();
				ChangeIntoSpecialFurnitureCallback();
				ResetLastInteractionFurnitureAnim();
				SetAnimAndPosOfCurRoleFurnitureInteraction();
				SetHomeDormRoleLookAtIkEnableStatus();
			}
		}
	}

	public void OnOrderedNextInteraction(bool needBlack = false)
	{
		if (needBlack)
		{
			WorldAdapter.ShowBlackMaskPro(0f, 2f, 0.3f, forbidInput: true, pauseTime: false);
		}
		if (m_dormRole?.Entity != null && OnGetRandomNextInteractionFurnitureId() > 0)
		{
			int orderedNextInteractionFurnitureId = GetOrderedNextInteractionFurnitureId();
			if (orderedNextInteractionFurnitureId != CurInteractionFurnitureId)
			{
				LastInteractionFurnitureId = CurInteractionFurnitureId;
				CurInteractionFurnitureId = orderedNextInteractionFurnitureId;
				ChangeOutSpecialFurnitureCallback();
				ChangeIntoSpecialFurnitureCallback();
				ResetLastInteractionFurnitureAnim();
				SetAnimAndPosOfCurRoleFurnitureInteraction();
				SetHomeDormRoleLookAtIkEnableStatus();
			}
		}
	}

	public void OnOrderedNextInteractionExceptDoubleInteractFurniture(bool needBlack = false)
	{
		if (m_dormRole?.Entity == null || OnGetRandomNextInteractionFurnitureId() <= 0)
		{
			return;
		}
		int orderedNextInteractionFurnitureIdExceptDoubleInteractFurniture = GetOrderedNextInteractionFurnitureIdExceptDoubleInteractFurniture();
		if (orderedNextInteractionFurnitureIdExceptDoubleInteractFurniture != -1)
		{
			LastInteractionFurnitureId = CurInteractionFurnitureId;
			CurInteractionFurnitureId = orderedNextInteractionFurnitureIdExceptDoubleInteractFurniture;
			if (needBlack)
			{
				WorldAdapter.ShowBlackMaskPro(0f, 2f, 0.3f, forbidInput: true, pauseTime: false);
			}
			ChangeOutSpecialFurnitureCallback();
			ChangeIntoSpecialFurnitureCallback();
			ResetLastInteractionFurnitureAnim();
			SetAnimAndPosOfCurRoleFurnitureInteraction();
			SetHomeDormRoleLookAtIkEnableStatus();
		}
	}

	public void Switch2TargetFurniture(int furnitureId, bool needBlack = false)
	{
		if (!IsHasTargetFurniture(furnitureId))
		{
			MJLog.LogError("宿舍没有该id:{0}的家具", furnitureId, ELogModule.Home);
		}
		else if (furnitureId != CurInteractionFurnitureId)
		{
			LastInteractionFurnitureId = CurInteractionFurnitureId;
			CurInteractionFurnitureId = furnitureId;
			if (needBlack)
			{
				WorldAdapter.ShowBlackMaskPro(0f, 2f, 0.3f, forbidInput: true, pauseTime: false);
			}
			ChangeOutSpecialFurnitureCallback();
			ChangeIntoSpecialFurnitureCallback();
			ResetLastInteractionFurnitureAnim();
			SetAnimAndPosOfCurRoleFurnitureInteraction();
			SetHomeDormRoleLookAtIkEnableStatus();
		}
	}

	private void ChangeOutSpecialFurnitureCallback()
	{
		if (TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(LastInteractionFurnitureId).type == 3)
		{
			ResetBathroomSilhouetteFeature();
		}
		int dormStoryId = OnGetDormStoryIdByFurniture(LastInteractionFurnitureId);
		int fragId = OnGetCurDormTimelineDefaultFragId();
		OnPlayDormProcessFragIndex(dormStoryId, fragId);
	}

	private void ChangeIntoSpecialFurnitureCallback()
	{
		TDHomeDormFurniture data = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(CurInteractionFurnitureId);
		if (data.type == 3)
		{
			SetBathroomSilhouetteFeature();
		}
		_ = data.type;
		_ = 3;
	}

	private void ResetLastInteractionFurnitureAnim()
	{
		if (LastInteractionFurnitureId != CurInteractionFurnitureId)
		{
			(OnGetFurnitureEntity(LastInteractionFurnitureId)?.GetEntity<HomeDormFurnitureEntity>())?.OnSetAnimState("idle");
		}
	}

	private void SetAnimAndPosOfCurRoleFurnitureInteraction()
	{
		if (m_dormRole?.Entity != null)
		{
			HomeDormFurnitureEntity entity = OnGetCurInteractionFurniture().GetEntity<HomeDormFurnitureEntity>();
			if (entity?.EntityData != null && m_dormRole?.Entity?.entity is WorldEntity worldEntity)
			{
				entity.EntityData.OnGetRolePosRot(out var pos, out var rot);
				Vector3 npcPosition = entity.transform.GetRawTransform().TransformPoint(pos);
				Quaternion rotation = entity.transform.GetRawTransform().rotation * Quaternion.Euler(rot);
				worldEntity.SetRotation(rotation);
				worldEntity.characterMovement.SetNpcPosition(npcPosition);
				OnSetRoleShow();
				m_dormRole.OnRefreshRegisterInteract();
				int dormStoryId = OnGetDormStoryIdByFurniture(CurInteractionFurnitureId);
				OnPlayDormProcessFragIndex(dormStoryId);
			}
		}
	}

	protected int OnGetRandomNextInteractionFurnitureId(bool hadChange = true)
	{
		if (m_dormFurniture == null || m_dormFurniture.Count == 0)
		{
			return 0;
		}
		if (m_dormFurniture.Count == 1)
		{
			return m_dormFurniture.First().Key;
		}
		int count = m_dormFurniture.Count;
		List<int> list = new List<int>(count);
		List<int> list2 = new List<int>(count);
		int num = 0;
		foreach (KeyValuePair<int, EntityHandle> item in m_dormFurniture)
		{
			HomeDormFurnitureEntity entity = item.Value.GetEntity<HomeDormFurnitureEntity>();
			TDHomeDormFurniture configFurniture = entity.EntityData.ConfigFurniture;
			if ((configFurniture.type != 0 || configFurniture.objId == 0) && configFurniture.type != 2)
			{
				int interactWeight = entity.EntityData.ConfigFurniture.interactWeight;
				num += interactWeight;
				list2.Add(item.Key);
				list.Add(interactWeight);
			}
		}
		int num2 = RandomUtility.Range(0, num);
		int num3 = 0;
		num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			num += list.get_Item(i);
			if (num2 <= num)
			{
				num3 = i;
				break;
			}
		}
		int num4 = list2.get_Item(num3);
		if (hadChange && num4 == CurInteractionFurnitureId)
		{
			num4 = list2.get_Item((num3 + 1) % list2.Count);
		}
		while (!IsTargetFurnitureCanInteract(num4))
		{
			num3++;
			num4 = list2.get_Item(num3 % list2.Count);
		}
		return num4;
	}

	private int GetOrderedNextInteractionFurnitureId()
	{
		if (m_dormFurniture == null || m_dormFurniture.Count == 0)
		{
			return 0;
		}
		if (m_dormFurniture.Count == 1)
		{
			return m_dormFurniture.First().Key;
		}
		int num = -1;
		for (int i = 0; i < m_dormFurnitureIds.Count; i++)
		{
			if (m_dormFurnitureIds.get_Item(i) == CurInteractionFurnitureId)
			{
				num = i;
				break;
			}
		}
		int num2;
		for (num2 = (num + 1) % m_dormFurnitureIds.Count; num2 != num; num2 = (num2 + 1) % m_dormFurnitureIds.Count)
		{
			int furnitureId = m_dormFurnitureIds.get_Item(num2);
			if (IsTargetFurnitureCanInteract(furnitureId))
			{
				break;
			}
		}
		return m_dormFurnitureIds.get_Item(num2);
	}

	public bool IsHasNextInteractionFurnitureExceptDoubleInteractFurniture()
	{
		return GetOrderedNextInteractionFurnitureIdExceptDoubleInteractFurniture() != -1;
	}

	private int GetOrderedNextInteractionFurnitureIdExceptDoubleInteractFurniture()
	{
		if (m_dormFurniture == null || m_dormFurniture.Count == 0)
		{
			return 0;
		}
		if (m_dormFurniture.Count == 1)
		{
			return m_dormFurniture.First().Key;
		}
		int num = -1;
		for (int i = 0; i < m_dormFurnitureIds.Count; i++)
		{
			if (m_dormFurnitureIds.get_Item(i) == CurInteractionFurnitureId)
			{
				num = i;
				break;
			}
		}
		for (int num2 = (num + 1) % m_dormFurnitureIds.Count; num2 != num; num2 = (num2 + 1) % m_dormFurnitureIds.Count)
		{
			int num3 = m_dormFurnitureIds.get_Item(num2);
			bool flag = IsTargetFurnitureCanInteract(num3);
			bool flag2 = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(num3).type == 2;
			if (flag && !flag2)
			{
				return num3;
			}
		}
		return -1;
	}

	private bool IsTargetFurnitureCanInteract(int furnitureId)
	{
		HomeDormFurnitureEntity homeDormFurnitureEntity = m_dormFurniture.get_Item(furnitureId)?.GetEntity<HomeDormFurnitureEntity>();
		if (homeDormFurnitureEntity == null)
		{
			return false;
		}
		if (!homeDormFurnitureEntity.EntityData.ConfigFurniture.isFurniture)
		{
			return true;
		}
		if (homeDormFurnitureEntity.EntityData.ConfigFurniture.type == 0)
		{
			return false;
		}
		return true;
	}

	public void OnPlayInteractionAnimation(string animName)
	{
		if (m_dormRole?.Entity != null)
		{
			WorldPlayAnimationArgs worldPlayAnimationArgs = ClassManager.Get<WorldPlayAnimationArgs>();
			worldPlayAnimationArgs.operateType = EWorldPlayAnimationOperateType.Start;
			worldPlayAnimationArgs.animName = animName;
			m_dormRole.Entity.entity.Transmit(ETransmitType.WorldPlayAnimation, worldPlayAnimationArgs);
			worldPlayAnimationArgs.Free();
		}
	}

	public bool OnIsShowBranch(int branchId)
	{
		HomeDormFurnitureEntity homeDormFurnitureEntity = OnGetCurInteractionFurniture()?.GetEntity<HomeDormFurnitureEntity>();
		if (homeDormFurnitureEntity?.EntityData == null)
		{
			return false;
		}
		return homeDormFurnitureEntity.EntityData.ConfigFurniture.type != 3;
	}

	private void OnSetRoleShow()
	{
	}

	public TDHomeDormFurniture OnGetFurnitureConfig()
	{
		HomeDormFurnitureEntity homeDormFurnitureEntity = OnGetCurInteractionFurniture()?.GetEntity<HomeDormFurnitureEntity>();
		if (homeDormFurnitureEntity != null && homeDormFurnitureEntity.IsValid())
		{
			return homeDormFurnitureEntity.EntityData.ConfigFurniture;
		}
		return default;
	}

	private void SetHomeDormRoleLookAtIkEnableStatus()
	{
		if (m_dormRole != null)
		{
			m_dormRole.SetLookAtIkEnableStatus(isEnable: false);
		}
	}

	public bool IsHasTargetFurniture(int furnitureId)
	{
		return m_dormFurnitureIds.Contains(furnitureId);
	}

	private void SetPlayerAndCameraOnEnterHomeDorm()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	private void OnCutWorldEnd(EGameFlowEvent eGameFlowEvent, VarList varList)
	{
		if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
		{
			newBigWorldCameraTacticsManager.ResetCameraDirectionToCharacterOrientation();
		}
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	private void EnablePlayerEntityFakeLightFeature()
	{
		Transform rawTransform = EntityManager.ControllingEntity.entity.transform.GetRawTransform();
		if (!(rawTransform == null))
		{
			if (m_characterFakeLightDirGo != null)
			{
				UnityEngine.Object.Destroy(m_characterFakeLightDirGo);
				m_characterFakeLightDirGo = null;
			}
			CharacterFakeLightDir characterFakeLightDir = new GameObject("CharacterFakeLightDir").transform.gameObject.AddComponent<CharacterFakeLightDir>();
			characterFakeLightDir.transform.parent = rawTransform.FindInChildrenTransform("Spine", includeHidden: true) ?? rawTransform;
			characterFakeLightDir.transform.ResetLocal();
			characterFakeLightDir.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
			characterFakeLightDir.SetCharacterList(rawTransform.FindInChildrenTransform("Global", includeHidden: true).parent.gameObject);
			characterFakeLightDir.isGlobal = false;
			characterFakeLightDir.fakeLightMode = CharacterFakeLightDir.EFakeLightMode.Mul;
			characterFakeLightDir.lightColor = new Color(0.85f, 0.85f, 0.85f, 1f);
			m_characterFakeLightDirGo = characterFakeLightDir.gameObject;
			if (m_characterShadowReceiveSetterGo != null)
			{
				UnityEngine.Object.Destroy(m_characterShadowReceiveSetterGo);
				m_characterShadowReceiveSetterGo = null;
			}
			CharacterShadowReceiveSetter characterShadowReceiveSetter = new GameObject("CharacterShadowReceiveSetter").transform.gameObject.AddComponent<CharacterShadowReceiveSetter>();
			characterShadowReceiveSetter.transform.parent = rawTransform.FindInChildrenTransform("Global", includeHidden: true).parent;
			characterShadowReceiveSetter.transform.ResetLocal();
			characterShadowReceiveSetter.characterList.Clear();
			characterShadowReceiveSetter.characterList.Add(rawTransform.FindInChildrenTransform("Global", includeHidden: true).parent.gameObject);
			m_characterShadowReceiveSetterGo = characterShadowReceiveSetter.gameObject;
		}
	}

	private void DisablePlayerEntityFakeLightFeature()
	{
		if (!(EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform() == null))
		{
			if (m_characterFakeLightDirGo != null)
			{
				UnityEngine.Object.Destroy(m_characterFakeLightDirGo);
				m_characterFakeLightDirGo = null;
			}
			if (m_characterShadowReceiveSetterGo != null)
			{
				UnityEngine.Object.Destroy(m_characterShadowReceiveSetterGo);
				m_characterShadowReceiveSetterGo = null;
			}
		}
	}

	private void SetBathroomSilhouetteFeature()
	{
		OnGetDormRole().Entity.entity.transform.GetRawTransform().localScale = GetDormRoleScaleInBathRoom();
		foreach (ScriptableRendererFeature rendererFeature in AzurPipelineQualityIDs.CurrentRendererData.rendererFeatures)
		{
			if (rendererFeature is SilhouetteRenderFeature)
			{
				rendererFeature.SetActive(active: true);
				break;
			}
		}
		m_perspectiveMaterialHandle = AssetManager.Instance.LoadAssetSync<Material>("Config/Home/PerspectiveMaterial.mat", EAssetOperationModule.Home);
		if (m_perspectiveMaterialHandle.Success)
		{
			Material asset = m_perspectiveMaterialHandle.GetAsset<Material>();
			Renderer[] componentsInChildren = m_dormRole.Entity.entity.transform.GetRawTransform().GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer obj in componentsInChildren)
			{
				obj.materials = obj.materials.Append(asset).ToArray();
			}
		}
		else
		{
			MJLog.LogError("[家园宿舍] 浴室剪影功能 Config/Home/PerspectiveMaterial.mat 资源加载失败", ELogModule.Home);
		}
	}

	private void ResetBathroomSilhouetteFeature()
	{
		ResetBathroomPerspectiveMaterial();
		OnGetDormRole().Entity.entity.transform.GetRawTransform().localScale = Vector3.one;
	}

	private void ResetBathroomPerspectiveMaterial()
	{
		foreach (ScriptableRendererFeature rendererFeature in AzurPipelineQualityIDs.CurrentRendererData.rendererFeatures)
		{
			if (rendererFeature is SilhouetteRenderFeature)
			{
				rendererFeature.SetActive(active: false);
				break;
			}
		}
		if (!m_perspectiveMaterialHandle.Success)
		{
			return;
		}
		List<Material> list = new List<Material>();
		Material asset = m_perspectiveMaterialHandle.GetAsset<Material>();
		Renderer[] componentsInChildren = m_dormRole.Entity.entity.transform.GetRawTransform().GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			list.Clear();
			for (int j = 0; j < renderer.materials.Length; j++)
			{
				if (renderer.materials[j].shader != asset.shader)
				{
					list.Add(renderer.materials[j]);
				}
			}
			renderer.materials = list.ToArray();
		}
		list = null;
		m_perspectiveMaterialHandle.Dispose();
	}

	private Vector3 GetDormRoleScaleInBathRoom()
	{
		return new Vector3(1.25f, 1.25f, 1.25f);
	}

	private void DisposeAfterChangeDormSceneData()
	{
		m_isAfterChangeDormSceneLoaded = false;
		m_isAfterChangeDormSceneLoadingPageClosed = false;
	}

	public void RequestChangeHeroDormScene(ulong heroGuid, uint buildGuid, uint itemId, bool isChangeInDormScene, Action callback = null)
	{
		CSChangeHeroBackGround cSChangeHeroBackGround = ProtoFactory.Get<CSChangeHeroBackGround>();
		cSChangeHeroBackGround.heroId = heroGuid;
		cSChangeHeroBackGround.buildGuid = buildGuid;
		cSChangeHeroBackGround.itemid = itemId;
		cSChangeHeroBackGround.isChange = isChangeInDormScene;
		int configId = AzurWorld.heroMgr.GetHero(heroGuid).configId;
		changeDormSceneHeroId = configId;
		changeDormSceneItemId = itemId;
		bool isInDorm = IsInDorm;
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeHeroBackGround, cSChangeHeroBackGround, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				if (isInDorm && AzurWorld.HomeDormMgr.OnGetCurRoleId() == changeDormSceneHeroId)
				{
					UIManager.RegisterEvent(EUIStatus.Closed, OnLoadingPageClosed);
					EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
				}
				else
				{
					string dormSceneNameByItemId = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(changeDormSceneHeroId).GetDormSceneNameByItemId(changeDormSceneItemId);
					WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_home_dorm_scene_change", dormSceneNameByItemId));
				}
				callback?.Invoke();
			}
		});
	}

	private void OnSceneLoaded(EWorldEvent eWorldEvent, VarList varList)
	{
		m_isAfterChangeDormSceneLoaded = true;
		if (m_isAfterChangeDormSceneLoadingPageClosed)
		{
			OnSceneLoadedAndLoadingPageClosed();
		}
	}

	private void OnLoadingPageClosed(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "loading"))
		{
			m_isAfterChangeDormSceneLoadingPageClosed = true;
			if (m_isAfterChangeDormSceneLoaded)
			{
				OnSceneLoadedAndLoadingPageClosed();
			}
		}
	}

	private void OnSceneLoadedAndLoadingPageClosed()
	{
		DisposeAfterChangeDormSceneData();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnLoadingPageClosed);
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(changeDormSceneHeroId);
		TDHomeDormScene.DormSceneIdInfo dormSceneIdInfoByItemId = data.GetDormSceneIdInfoByItemId(changeDormSceneItemId);
		int daySceneId = dormSceneIdInfoByItemId.daySceneId;
		int nightSceneId = dormSceneIdInfoByItemId.nightSceneId;
		if (daySceneId == AzurWorld.Instance.CurWorldId || nightSceneId == AzurWorld.Instance.CurWorldId)
		{
			string dormSceneNameByItemId = data.GetDormSceneNameByItemId(changeDormSceneItemId);
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_home_dorm_scene_change", dormSceneNameByItemId));
		}
	}

	private void OnPageShopUIClosed(EUIStatus euiStatus, VarList varList)
	{
		if (varList.GetString(0) != "PageShopUI" || recentActivateSceneItemId == 0 || !IsInDorm)
		{
			return;
		}
		int num = -1;
		foreach (KeyValuePair<int, TDHomeDormScene> item in TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance())
		{
			int key = item.Key;
			if (item.Value.unlockItem.Contains((int)recentActivateSceneItemId))
			{
				num = key;
				break;
			}
		}
		if (num == -1)
		{
			MJLog.LogError("[家园宿舍] 解锁道具itemId:{0}，未找到目标英雄", recentActivateSceneItemId, ELogModule.Home);
			return;
		}
		Azur.Gameplay.PlayerModule.HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(num);
		if (heroByConfigId == null)
		{
			MJLog.LogError("[家园宿舍] heroId:{0}，未找到目标英雄数据", num, ELogModule.Home);
			return;
		}
		ulong guid = heroByConfigId.guid;
		uint num2 = 0u;
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			HomeBuildData value = buildData.Value;
			if (value.GetBuildType() == WorldMapBuildType.WmbtDorm && value.HomeDormIndex2HeroGuid.ContainsValue(guid))
			{
				num2 = value.guid;
				break;
			}
		}
		if (num2 != 0)
		{
			RequestChangeHeroDormScene(guid, num2, recentActivateSceneItemId, isChangeInDormScene: true);
			recentActivateSceneItemId = 0u;
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageShopUIClosed);
		}
	}

	public void OnPlayCurDormProcessFragId(int fragId)
	{
		int dormStoryId = OnGetCurDormTimelineId();
		OnPlayDormProcessFragIndex(dormStoryId, fragId);
	}

	public void OnPlayCurDormProcessDefaultFrag()
	{
		int dormStoryId = OnGetCurDormTimelineId();
		int fragId = OnGetCurDormTimelineDefaultFragId();
		OnPlayDormProcessFragIndex(dormStoryId, fragId);
	}

	public void OnPlayCurDormProcessWorldFrag()
	{
		int dormStoryId = OnGetCurDormTimelineId();
		int fragId = OnGetCurDormTimelineWorldFragId();
		OnPlayDormProcessFragIndex(dormStoryId, fragId);
	}

	public void OnPlayDormProcessFragIndex(int dormStoryId, int fragId = 1)
	{
		if (AzurWorld.DormProcessMgr.StoryId != dormStoryId)
		{
			AzurWorld.DormProcessMgr.Stop();
			DormProcessDynaParam dormProcessDynaParam = ClassManager.Get<DormProcessDynaParam>();
			dormProcessDynaParam.StoryId = dormStoryId;
			GameObject gameObject = m_dormRole?.Entity?.GetEntity<WorldEntity>().transform.gameObject.transform.GetChild(0).gameObject;
			DormProcessCharacterTrackParam dormProcessCharacterTrackParam = new DormProcessCharacterTrackParam
			{
				Target = gameObject
			};
			if (gameObject == null)
			{
				MJLog.LogError("HomeDormLog: roleTarget = null");
			}
			dormProcessDynaParam.OnAddTrackParam(dormProcessCharacterTrackParam);
			RelativeTransform transform = OnGetCurInteractionFurniture().GetEntity<HomeDormFurnitureEntity>().transform;
			if (transform == null)
			{
				MJLog.LogError("HomeDormLog: furtureTarget = null");
			}
			DormProcessDormFurnitureTrackParam dormProcessDormFurnitureTrackParam = new DormProcessDormFurnitureTrackParam
			{
				Target = transform.gameObject
			};
			dormProcessDynaParam.OnAddTrackParam(dormProcessDormFurnitureTrackParam);
			DormProcessDormCameraTrackParam dormProcessDormCameraTrackParam = new DormProcessDormCameraTrackParam
			{
				IsHasPos = true,
				CameraPos = transform.position,
				CameraRot = transform.rotation.eulerAngles
			};
			dormProcessDynaParam.OnAddTrackParam(dormProcessDormCameraTrackParam);
			dormProcessDynaParam.OnStoryEndEvent = (int storyId) =>
			{
			};
			dormProcessDynaParam.OnFragEndEvent = (int fragIndex) =>
			{
			};
			AzurWorld.DormProcessMgr.PlayStory(dormStoryId, dormProcessDynaParam);
		}
		else
		{
			AzurWorld.DormProcessMgr.StoryOpenFragId(dormStoryId, fragId);
		}
	}

	public TDHomeDormFurniture OnGetHomeDormFurnitureCfg(int furnitureId)
	{
		return TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(furnitureId);
	}

	public int OnGetDormStoryIdByFurniture(int furnitureId)
	{
		TDHomeDormFurniture value = OnGetHomeDormFurnitureCfg(furnitureId);
		if (value == null)
		{
			return 0;
		}
		return value.editorId;
	}

	public int OnGetCurDormTimelineId()
	{
		TDHomeDormFurniture value = OnGetHomeDormFurnitureCfg(CurInteractionFurnitureId);
		if (value == null)
		{
			return 0;
		}
		return value.editorId;
	}

	public int OnGetCurDormTimelineDefaultFragId()
	{
		TDHomeDormFurniture value = OnGetHomeDormFurnitureCfg(CurInteractionFurnitureId);
		if (value == null)
		{
			return 0;
		}
		return value.defaultFragId;
	}

	public int OnGetCurDormTimelineWorldFragId()
	{
		TDHomeDormFurniture value = OnGetHomeDormFurnitureCfg(CurInteractionFurnitureId);
		if (value == null)
		{
			return 0;
		}
		return value.worldFragId;
	}

	private void OnSetPlayerProperty(bool isOpen)
	{
		PlayerEntity playerEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity != null)
		{
			playerEntity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.DoubleJump, isOpen);
			playerEntity.data.characterControlProperty.openObstacleCrossing = isOpen;
		}
	}

	private void OnEnterPeiPeiDorm()
	{
		if ((object)rootNode == null)
		{
			rootNode = GameObject.Find("[RootNode]").transform;
		}
		dormPropsFadeList = rootNode.GetComponentsInChildren<DormPropsFade>().ToList();
		updateDormPropsFadeTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			UpdateDormPropsFade();
		}, 0f);
	}

	private void UpdateDormPropsFade()
	{
		bool flag = false;
		foreach (DormPropsFade dormPropsFade in dormPropsFadeList)
		{
			Vector3 position = dormPropsFade.transform.position;
			Vector3 position2 = EntityManager.ControllingEntity.entity.transform.position;
			if (Math.Abs(position.x - position2.x) < 1f && Math.Abs(position.z - position2.z) < 1f)
			{
				flag = true;
				break;
			}
		}
		foreach (DormPropsFade dormPropsFade2 in dormPropsFadeList)
		{
			dormPropsFade2.SetFade(flag ? 0.5f : 1f);
		}
	}

	private void OnExitPeiPeiDorm()
	{
		TimerMgr.instance.Stop(updateDormPropsFadeTimerId);
		updateDormPropsFadeTimerId = -1;
		if (dormPropsFadeList != null)
		{
			foreach (DormPropsFade dormPropsFade in dormPropsFadeList)
			{
				dormPropsFade.SetFade(1f);
				UnityEngine.Object.DestroyImmediate(dormPropsFade);
			}
			dormPropsFadeList.Clear();
		}
		dormPropsFadeList = null;
		rootNode = null;
	}
}
