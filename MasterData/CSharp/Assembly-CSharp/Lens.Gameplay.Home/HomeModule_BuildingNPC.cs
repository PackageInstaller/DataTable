using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using DG.Tweening;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_BuildingNPC : BaseHomeModule
{
	public class Exchange_worldTimelineState
	{
		public const string None = "None";

		public const string Idle = "Idle";
	}

	public class BuildingNPCData
	{
		private const int TimelineGroupId = 6001;

		private const float TimelineReadyTimeoutSeconds = 2f;

		private const string TimelinePath = "Assets/ResourcesAssets/Timeline/UI/Exchange/ui_world/700008";

		private const string TimelineStateConfigPath = "UI/Exchange/ui_world/700008/timeline_exchange_world_stateMachine.asset";

		private const int TimelineActorUnitId = 101003;

		private const string TimelineBagPath = "[assets]/backpack";

		public int groupID;

		public uint buildGUID;

		public int npcSpawnerID;

		public ulong npcUnitID;

		public bool pathfinding;

		public WorldNpc npc;

		public Vector3 endPosition;

		public float endRotationY;

		public IHomeAOI homeAOI;

		public bool currentVisible = true;

		private double createSafetime;

		private int pathFindingTry;

		private TimelineModule m_timeline;

		private float m_timelineReadyStartTime;

		private AvatarBehaviour m_npcAvatar;

		private readonly List<SkinnedMeshRenderer> m_equipRenderers = new List<SkinnedMeshRenderer>();

		private Tween m_fadeInTween;

		private bool m_isTimelineNpcActive = true;

		public GameObject TimelineObj => m_timeline?.TimelineObj;

		public bool IsTimelineNpcActive => m_isTimelineNpcActive;

		public void DestroyNPC()
		{
			CleanupTimeline();
			if (homeAOI != null)
			{
				AzurWorld.HomeMgr.GroupAOIModule.UnregisterObject(homeAOI);
				homeAOI = null;
			}
			if (npc != null)
			{
				AzurWorld.worldNpcMgr.RemoveDynamicNpc(npc);
				npcUnitID = 0uL;
			}
			pathfinding = false;
		}

		public void CreateNPC()
		{
			if (groupID == 6001)
			{
				CleanupTimeline();
				RequestLoadTimeline();
				return;
			}
			if (npc != null)
			{
				DestroyNPC();
			}
			CleanupTimeline();
			Quaternion quaternion = Quaternion.Euler(new Vector3(0f, endRotationY, 0f));
			WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
			worldUnitCreateData.worldmapId = 0;
			worldUnitCreateData.spawnerId = npcSpawnerID;
			worldUnitCreateData.blueprintId = 0;
			worldUnitCreateData.pos = endPosition - quaternion * new Vector3(1f, 0f, 1f);
			worldUnitCreateData.rot = quaternion;
			worldUnitCreateData.alwaysShow = true;
			npc = AzurWorld.worldNpcMgr.CreateDynamicNpc(worldUnitCreateData);
			if (npc != null)
			{
				npcUnitID = npc.id;
			}
		}

		public void ApplyTimelinePose()
		{
			if (m_timeline != null && m_timeline.IsInitialized)
			{
				m_timeline.SetRootPosition(endPosition);
				m_timeline.SetRootRotation(Quaternion.Euler(0f, endRotationY, 0f));
			}
		}

		public void SetNPCVisible(bool visible, EEntityHideSource entityHideSource = EEntityHideSource.HomeBuilding)
		{
			if (currentVisible == visible)
			{
				return;
			}
			currentVisible = visible;
			if (visible && groupID == 6001)
			{
				m_timelineReadyStartTime = Time.realtimeSinceStartup;
			}
			if (npc != null)
			{
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(visible, npcUnitID, entityHideSource);
			}
			if (m_timeline != null && m_timeline.IsInitialized)
			{
				m_timeline.SetVisible(visible, visible);
				if (visible)
				{
					PlayFadeIn();
				}
			}
		}

		public void OnNPCCreated()
		{
			if (npc?.WorldInstance is NpcEntity npcEntity)
			{
				createSafetime = TimeUtility.NowClient;
				pathFindingTry = 10;
				pathfinding = true;
				WorldHelper.FadeInEntity(npcEntity.BindHandle);
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(isVisible: false, npc.id, EEntityHideSource.HomeNineAOI);
				PathFinding();
				BuildNpcHomeRole<WorldNpc> homeAoiObject = new BuildNpcHomeRole<WorldNpc>(npc);
				AzurWorld.HomeMgr.GroupAOIModule.RegisterObject(homeAoiObject);
				homeAOI = homeAoiObject;
			}
		}

		public void SetNpcInTimelineActive(bool active)
		{
			m_isTimelineNpcActive = active;
			GameObject gameObject = m_timeline?.GetHandle(EAssetType.Actor)?.Asset as GameObject;
			if (gameObject != null)
			{
				gameObject.ActiveTrans(active);
			}
		}

		private void RequestLoadTimeline()
		{
			if (groupID == 6001)
			{
				m_timelineReadyStartTime = Time.realtimeSinceStartup;
				m_timeline = new TimelineModule();
				m_timeline.InitTimeline(new InitLoadParams
				{
					TimelinePath = "Assets/ResourcesAssets/Timeline/UI/Exchange/ui_world/700008",
					StateConfigPath = "UI/Exchange/ui_world/700008/timeline_exchange_world_stateMachine.asset",
					InitState = "Idle",
					MainActor = new ActorLoadSpec
					{
						AssetType = EAssetType.Actor,
						UnitId = 101003
					}
				}, OnTimelineLoaded);
			}
		}

		private void OnTimelineLoaded()
		{
			if (m_timeline != null && m_timeline.IsInitialized)
			{
				ApplyTimelinePose();
				CacheFadeTargets();
				m_timeline.SetVisible(currentVisible);
				if (currentVisible)
				{
					PlayFadeIn();
				}
				m_timeline.Play("Idle");
			}
		}

		private void CacheFadeTargets()
		{
			m_equipRenderers.Clear();
			m_npcAvatar = null;
			GameObject gameObject = m_timeline?.GetHandle(EAssetType.Actor)?.Asset as GameObject;
			if (gameObject != null)
			{
				m_npcAvatar = gameObject.GetComponentInChildren<AvatarBehaviour>(includeInactive: true);
			}
			GameObject gameObject2 = m_timeline?.TimelineObj;
			if (!(gameObject2 == null))
			{
				CollectEquipRenderer(gameObject2.transform, "[assets]/backpack");
			}
		}

		private void CollectEquipRenderer(Transform root, string relativePath)
		{
			Transform transform = root.Find(relativePath);
			if (!(transform == null))
			{
				SkinnedMeshRenderer componentInChildren = transform.GetComponentInChildren<SkinnedMeshRenderer>(includeInactive: true);
				if (componentInChildren != null)
				{
					m_equipRenderers.Add(componentInChildren);
				}
			}
		}

		private void PlayFadeIn()
		{
			if (m_fadeInTween != null)
			{
				m_fadeInTween.Kill();
			}
			if (m_npcAvatar == null && m_equipRenderers.Count == 0)
			{
				CacheFadeTargets();
			}
			if ((bool)m_npcAvatar)
			{
				m_npcAvatar.renderBev.ApplyFade(0f, ERenderLayer.HomeBuildingNpc);
			}
			for (int i = 0; i < m_equipRenderers.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = m_equipRenderers.get_Item(i);
				if (skinnedMeshRenderer != null)
				{
					skinnedMeshRenderer.AZSetFade(0f, ERenderLayer.Timeline);
				}
			}
			float fade = 0f;
			m_fadeInTween = DOTween.To(() => fade, (float x) =>
			{
				fade = x;
				if ((bool)m_npcAvatar)
				{
					m_npcAvatar.renderBev.ApplyFade(fade, ERenderLayer.HomeBuildingNpc);
				}
				for (int j = 0; j < m_equipRenderers.Count; j++)
				{
					SkinnedMeshRenderer skinnedMeshRenderer2 = m_equipRenderers.get_Item(j);
					if (skinnedMeshRenderer2 != null)
					{
						skinnedMeshRenderer2.AZSetFade(fade, ERenderLayer.Timeline);
					}
				}
			}, 1f, 0.7f).SetEase(Ease.Linear);
		}

		public bool PlayTimelineState(string timelineState)
		{
			if (string.IsNullOrEmpty(timelineState) || m_timeline == null || !m_timeline.IsInitialized)
			{
				return false;
			}
			m_timeline.Play(timelineState);
			return true;
		}

		public bool PlayTimelineStateDirect(string timelineState)
		{
			if (string.IsNullOrEmpty(timelineState) || m_timeline == null || !m_timeline.IsInitialized)
			{
				return false;
			}
			m_timeline.ForcePlay(timelineState);
			return true;
		}

		private void CleanupTimeline()
		{
			if (m_fadeInTween != null)
			{
				m_fadeInTween.Kill();
				m_fadeInTween = null;
			}
			if ((bool)m_npcAvatar)
			{
				m_npcAvatar.renderBev.ApplyFade(1f, ERenderLayer.HomeBuildingNpc);
			}
			for (int i = 0; i < m_equipRenderers.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = m_equipRenderers.get_Item(i);
				if (skinnedMeshRenderer != null)
				{
					skinnedMeshRenderer.AZSetFade(1f, ERenderLayer.Timeline);
				}
			}
			m_equipRenderers.Clear();
			m_npcAvatar = null;
			if (m_timeline != null)
			{
				m_timeline.Destroy();
				m_timeline = null;
			}
			m_timelineReadyStartTime = Time.realtimeSinceStartup;
			m_isTimelineNpcActive = true;
		}

		public void PathFinding()
		{
			if (npc.WorldInstance is NpcEntity entity)
			{
				if (pathFindingTry <= 0)
				{
					pathfinding = false;
					npc.SetCurrentPos(endPosition);
					npc.SetCurrentRot(Quaternion.Euler(Vector3.up * endRotationY));
				}
				else
				{
					pathFindingTry--;
					entity.DoMoveToWorldPoint(endPosition, isCloseRVO: true).onKillCB.Add(OnPathFindingKill);
				}
			}
		}

		public bool IsReady()
		{
			if (groupID == 6001)
			{
				if (Time.realtimeSinceStartup - m_timelineReadyStartTime >= 2f)
				{
					return true;
				}
				if (m_timeline == null || !m_timeline.IsInitialized || m_timeline.IsLoading())
				{
					return false;
				}
				if (m_timeline.IsTransition())
				{
					return false;
				}
				return true;
			}
			if (npc == null)
			{
				return false;
			}
			if (npc.WorldInstance == null)
			{
				return false;
			}
			if (TimeUtility.NowClient - createSafetime < 10.0 && pathfinding)
			{
				return false;
			}
			return true;
		}

		private void OnPathFindingKill()
		{
			if (Vector3.SqrMagnitude(endPosition - npc.GetCurrentPos()) > 0.01f)
			{
				PathFinding();
				return;
			}
			pathfinding = false;
			npc.SetCurrentPos(endPosition);
			npc.SetCurrentRot(Quaternion.Euler(Vector3.up * endRotationY));
		}
	}

	private BuildingNPCData[] buildingNPCData;

	public static float OFFSET_FORWARD = 0f;

	public static float OFFSET_RIGHT = 1.32f;

	public static float OFFSET_UP = -0.035f;

	public static float OFFSET_EULERY = 3.48f;

	private double m_timerRecord;

	private bool m_isEditing;

	protected override string MODULE_NAME => "BuildingNPC";

	protected override void OnEnterHomeScene()
	{
		base.OnEnterHomeScene();
		List<List<int>> retList = AzurCollectionPool<List<List<int>>, List<int>>.Get();
		TDGameTable.GetData("HOME_BUILDING_ORDER_NPC").value.ToListList(ref retList);
		buildingNPCData = new BuildingNPCData[retList.Count];
		int num = 0;
		for (int i = 0; i < retList.Count; i++)
		{
			if (retList.get_Item(i).Count >= 2)
			{
				buildingNPCData[num++] = new BuildingNPCData
				{
					groupID = retList.get_Item(i).get_Item(0),
					npcSpawnerID = retList.get_Item(i).get_Item(1)
				};
			}
		}
		AzurCollectionPool<List<List<int>>, List<int>>.Release(retList);
		OnEventMessageHomeBuildSync();
	}

	protected override void OnExitHomeScene()
	{
		base.OnExitHomeScene();
		if (buildingNPCData != null)
		{
			for (int i = 0; i < buildingNPCData.Length; i++)
			{
				buildingNPCData[i]?.DestroyNPC();
			}
		}
		buildingNPCData = null;
	}

	protected override void OnRegisterSceneEvents()
	{
		base.OnRegisterSceneEvents();
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageHomeBuildSync);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		UIManager.RegisterEvent(EUIStatus.Opened, OnUIOpened);
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIClosed);
	}

	protected override void OnUnregisterSceneEvents()
	{
		base.OnUnregisterSceneEvents();
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageHomeBuildSync);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		UIManager.UnregisterEvent(EUIStatus.Opened, OnUIOpened);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIClosed);
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		ulong num = args.GetUlong(0);
		if (!args.GetBool(2))
		{
			return;
		}
		for (int i = 0; i < buildingNPCData.Length; i++)
		{
			if (buildingNPCData[i].npcUnitID == num && buildingNPCData[i].npc?.WorldInstance is NpcEntity)
			{
				buildingNPCData[i].OnNPCCreated();
				break;
			}
		}
	}

	private void OnUIOpened(EUIStatus id, VarList args)
	{
		if (!(args.GetString(0) != "pageHomePlayerEditNew"))
		{
			m_isEditing = true;
			SetVisible(visible: false);
		}
	}

	private void OnUIClosed(EUIStatus id, VarList args)
	{
		if (!(args.GetString(0) != "pageHomePlayerEditNew"))
		{
			m_isEditing = false;
			m_timerRecord = TimeUtility.NowClient;
			RefreshAllTimelinePoseFromBuilding();
		}
	}

	private void RefreshAllTimelinePoseFromBuilding()
	{
		if (this.buildingNPCData == null)
		{
			return;
		}
		for (int i = 0; i < this.buildingNPCData.Length; i++)
		{
			BuildingNPCData buildingNPCData = this.buildingNPCData[i];
			if (buildingNPCData == null || buildingNPCData.buildGUID == 0)
			{
				continue;
			}
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(buildingNPCData.buildGUID);
			if (homeBuild != null && !(homeBuild.followCenterNode == null))
			{
				if (ApplyBuildingPoseToNpcData(buildingNPCData, homeBuild))
				{
					buildingNPCData.SetNPCVisible(visible: false);
				}
				else
				{
					buildingNPCData.SetNPCVisible(visible: true);
				}
			}
		}
	}

	private static bool ApplyBuildingPoseToNpcData(BuildingNPCData data, BaseHomeBuild homeBuilding)
	{
		Vector3 position = homeBuilding.followCenterNode.position;
		Vector3 vector = Vector3.up * (homeBuilding.rotId * 90);
		Vector3 vector2 = vector + Vector3.up * OFFSET_EULERY;
		Quaternion quaternion = Quaternion.Euler(vector);
		position.y -= homeBuilding.followCenterNode.localPosition.y;
		Vector3 vector3 = position + quaternion * Vector3.forward * OFFSET_FORWARD + quaternion * Vector3.right * OFFSET_RIGHT + Vector3.up * OFFSET_UP;
		float y = vector2.y;
		if (data.endPosition.Equals(vector3) && Mathf.Approximately(y, data.endRotationY))
		{
			return false;
		}
		data.endRotationY = y;
		data.endPosition = vector3;
		return true;
	}

	private void OnEventMessageHomeBuildSync(EHomeStoreEvent id, VarList args)
	{
		List<uint> obj = args?.GetObject(0) as List<uint>;
		bool flag = false;
		foreach (uint item in obj)
		{
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(item);
			if (homeBuild != null)
			{
				if (homeBuild != null && homeBuild.HomeBuildGroupType == EHomeBuildGroupType.Order)
				{
					flag = true;
					break;
				}
				continue;
			}
			for (int i = 0; i < buildingNPCData.Length; i++)
			{
				if (buildingNPCData[i].buildGUID == item)
				{
					buildingNPCData[i].DestroyNPC();
					break;
				}
			}
		}
		if (flag)
		{
			OnEventMessageHomeBuildSync();
		}
	}

	private void OnEventMessageHomeBuildSync()
	{
		for (int i = 0; i < buildingNPCData.Length; i++)
		{
			List<int> allBuildGuidByGroupId = StoreManager.GetStore<HomeStore>().GetAllBuildGuidByGroupId(buildingNPCData[i].groupID);
			if (allBuildGuidByGroupId != null && allBuildGuidByGroupId.Count > 0)
			{
				uint num = (uint)allBuildGuidByGroupId.get_Item(0);
				BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(num);
				buildingNPCData[i].buildGUID = num;
				ApplyBuildingPoseToNpcData(buildingNPCData[i], homeBuild);
				buildingNPCData[i].CreateNPC();
			}
			else
			{
				buildingNPCData[i].DestroyNPC();
			}
		}
		if (!m_isEditing)
		{
			SetVisible(visible: true);
		}
	}

	public WorldNpc GetWorldNpcByGroupId(int groupId)
	{
		if (buildingNPCData == null)
		{
			return null;
		}
		for (int i = 0; i < buildingNPCData.Length; i++)
		{
			if (buildingNPCData[i].groupID == groupId)
			{
				return buildingNPCData[i].npc;
			}
		}
		return null;
	}

	public BuildingNPCData GetBuildingNpcDataByGroupId(int groupId)
	{
		if (buildingNPCData == null)
		{
			return null;
		}
		for (int i = 0; i < buildingNPCData.Length; i++)
		{
			if (buildingNPCData[i].groupID == groupId)
			{
				return buildingNPCData[i];
			}
		}
		return null;
	}

	public void PlayTimelineStateByGroupId(int groupId, string timelineState)
	{
		if (buildingNPCData == null || string.IsNullOrEmpty(timelineState))
		{
			return;
		}
		for (int i = 0; i < buildingNPCData.Length; i++)
		{
			if (buildingNPCData[i].groupID == groupId)
			{
				buildingNPCData[i].PlayTimelineState(timelineState);
				break;
			}
		}
	}

	public void PlayTimelineStateDirectByGroupId(int groupId, string timelineState)
	{
		if (buildingNPCData == null || string.IsNullOrEmpty(timelineState))
		{
			return;
		}
		for (int i = 0; i < buildingNPCData.Length; i++)
		{
			if (buildingNPCData[i].groupID == groupId)
			{
				buildingNPCData[i].PlayTimelineStateDirect(timelineState);
				break;
			}
		}
	}

	public void SetVisible(bool visible, EEntityHideSource entityHideSource = EEntityHideSource.HomeBuilding)
	{
		if (buildingNPCData != null)
		{
			for (int i = 0; i < buildingNPCData.Length; i++)
			{
				buildingNPCData[i].SetNPCVisible(visible, entityHideSource);
			}
		}
	}

	public bool OnIsReadyHomeOrderNpc()
	{
		if (TimeUtility.NowClient - m_timerRecord < 1.0)
		{
			return false;
		}
		int num = 6001;
		for (int i = 0; i < buildingNPCData.Length; i++)
		{
			if (buildingNPCData[i].groupID == num)
			{
				return buildingNPCData[i].IsReady();
			}
		}
		return true;
	}
}
