using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LookAtCameraTacticsManager : NewCameraTacticsBase
{
	private struct CameraHandle
	{
		public HashSet<int> markList;

		public AssetOperation handler;
	}

	private struct CameraBlendData
	{
		public float MaxLimitVAngel;

		public float MinLimitVAngel;

		public float FieldOfView;

		public float fLookaheadSmoothing;

		public float fXDamping;

		public float fYDamping;

		public float fZDamping;

		public float fScreenX;

		public float fScreenY;

		public float fCameraDistance;

		public float fDeadZoneWidth;

		public float fDeadZoneHeight;

		public float fDeadZoneDepth;

		public float fSoftZoneWidth;

		public float fSoftZoneHeight;

		public float fBiasX;

		public float fBiasY;

		public float cLookaheadSmoothing;

		public float cHorizontalDamping;

		public float cVerticalDamping;

		public float cScreenX;

		public float cScreenY;

		public float cDeadZoneWidth;

		public float cDeadZoneHeight;

		public float cSoftZoneWidth;

		public float cSoftZoneHeight;

		public float cBiasX;

		public float cBiasY;
	}

	private string m_lastCameraPath = "";

	private CinemachineComposer m_composer;

	private GameObject m_node;

	private bool m_isSkillLock;

	private float m_SmoothTime;

	private Dictionary<string, CameraHandle> m_lookAtVisualCameraDic = new Dictionary<string, CameraHandle>(16);

	private List<Transform> m_lockTargetNodeList = new List<Transform>(8);

	private Transform m_lockTargetNode;

	private bool forbidLockLook;

	private int lookAtInitindex;

	private int index;

	private AnimationCurve m_lookAtCameraFadeInCurve;

	private AnimationCurve m_lookAtCameraFadeOutCurve;

	private AnimationCurve m_customCurve;

	private float m_customTime;

	private bool m_customNeedTransformForce;

	private EntityHandle m_tempLookAtTarget;

	private int m_pendingRestoreLookAtTarget = -1;

	private AnimationCurve m_pendingRestoreLookAtCurve;

	private float m_pendingRestoreLookAtTime;

	private bool m_pendingRestoreLookAtNeedTransformForce;

	private bool m_pendingRestoreLookAtUpdateForce;

	private List<int> m_battleEntitiyIds;

	private bool m_isInBattle;

	private List<int> m_monsterList = new List<int>(8);

	protected float p_dragSensitivity = 0.05f;

	protected Vector2 p_startPosition;

	protected int p_touchId;

	private bool m_isSelfBlending;

	private AnimationCurve m_blendingCurve;

	private float m_blendTotalTime;

	private float m_blendTime;

	private CameraBlendData m_blendFromData;

	private CameraBlendData m_blendToData;

	private List<int> selectEntityId = new List<int>(10);

	public bool isLookAt => lookAtTarget != -1;

	public Vector3 DefaultComposerOffset { get; private set; }

	public float DefaultComposerDampingX { get; private set; }

	public float DefaultComposerDampingY { get; private set; }

	public int lookAtTarget { get; private set; } = -1;

	public CinemachineCameraLookAt lookAtComponent { get; private set; }

	public AnimationCurve lookAtCameraFadeInCurve => m_lookAtCameraFadeInCurve;

	public AnimationCurve lookAtCameraFadeOutCurve => m_lookAtCameraFadeOutCurve;

	private List<int> m_selectableList
	{
		get
		{
			List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
			m_monsterList.Clear();
			foreach (EntityHandle item in allMonsters)
			{
				AliveData data = item.GetData<AliveData>();
				if (data.active && data.banishProperty.canBeSelected)
				{
					m_monsterList.Add(item.entity.data.entityId);
				}
			}
			return m_monsterList;
		}
	}

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		isAutoDispose = true;
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		cineMachineCamera.Follow = CameraManager.GetFollowNode().transform;
		cineMachineCamera.LookAt = CameraManager.GetLookAtNode().transform;
		DefaultCameraPriorityType = ECameraPriorityType.LookAtCamera;
		lookAtComponent = cinemachineCameraPrefab.GetComponent<CinemachineCameraLookAt>();
		m_lookAtCameraFadeInCurve = BattleConfigManager.Data.lookAtCameraFadeInCurve.ChangeToAnimationCurve();
		m_lookAtCameraFadeOutCurve = BattleConfigManager.Data.lookAtCameraFadeOutCurve.ChangeToAnimationCurve();
		m_battleEntitiyIds = BattleManager.battleNormalCenter.GetInMyFightMonsterIdList();
	}

	public void StoreLookAtVisualCamera(List<string> lookAtCameraList, int entityId)
	{
		if (lookAtCameraList.Count == 0)
		{
			return;
		}
		foreach (string lookAtCamera in lookAtCameraList)
		{
			if (!m_lookAtVisualCameraDic.TryGetValue(lookAtCamera, out var value))
			{
				string address = "Program/Camera/" + lookAtCamera + ".prefab";
				value.handler = AssetManager.Instance.LoadAssetAsync<GameObject>(address, EAssetOperationModule.Camera);
				value.markList = AzurCollectionPool<HashSet<int>, int>.Get();
				m_lookAtVisualCameraDic.set_Item(lookAtCamera, value);
			}
			m_lookAtVisualCameraDic.get_Item(lookAtCamera).markList.Add(entityId);
		}
	}

	public void RemoveLookAtVisualCamera(List<string> lookAtCameraList, int entityId)
	{
		if (lookAtCameraList.Count == 0)
		{
			return;
		}
		foreach (string lookAtCamera in lookAtCameraList)
		{
			if (m_lookAtVisualCameraDic.TryGetValue(lookAtCamera, out var value))
			{
				value.markList.Remove(entityId);
				if (value.markList.Count == 0)
				{
					value.handler.Dispose();
					m_lookAtVisualCameraDic.Remove(lookAtCamera);
				}
			}
		}
	}

	private GameObject GetLookAtVisualCamera(string lookAtCamera)
	{
		if (m_lookAtVisualCameraDic.TryGetValue(lookAtCamera, out var value) && value.handler.IsDone)
		{
			return value.handler.GetAsset<GameObject>();
		}
		return null;
	}

	public static GameObject GetLookAtVisualCameraFrom(string lookAtCameraPath)
	{
		if (!(CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager))
		{
			return null;
		}
		return lookAtCameraTacticsManager.GetLookAtVisualCamera(lookAtCameraPath);
	}

	private void ReleaseAllLookAtVisualCamera()
	{
		foreach (KeyValuePair<string, CameraHandle> item in m_lookAtVisualCameraDic)
		{
			item.Value.handler.Dispose();
		}
		m_lookAtVisualCameraDic.Clear();
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		m_composer = cineMachineCamera.GetCinemachineComponent<CinemachineComposer>();
	}

	protected override void InitializeDefaultParam()
	{
		base.InitializeDefaultParam();
		if (m_composer != null)
		{
			DefaultComposerOffset = m_composer.m_TrackedObjectOffset;
			DefaultComposerDampingX = m_composer.m_HorizontalDamping;
			DefaultComposerDampingY = m_composer.m_VerticalDamping;
		}
		else
		{
			DefaultComposerOffset = Vector3.zero;
			DefaultComposerDampingX = 0f;
			DefaultComposerDampingY = 0f;
		}
	}

	public override void Update()
	{
		base.Update();
		TryRestorePendingLookAtCamera();
		if (m_pendingRestoreLookAtTarget != -1 || !enable)
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(lookAtTarget);
		if (CheckCloseLookAt(entity))
		{
			EndLookAtCamera(m_lookAtCameraFadeOutCurve, BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
		}
		if (isLookAt && lookAtTarget != -1 && !PreCheckCloseLookAt(entity) && entity.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive)
		{
			lookAtTarget = -1;
			PlayerEntity playerEntity = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
			if (playerEntity != null && playerEntity.IsValid())
			{
				playerEntity.data.lookAtLockTarget = null;
			}
			SetSkillTargetLock();
		}
	}

	private bool PreCheckCloseLookAt(EntityHandle entity)
	{
		if (CheckCloseLookAt(entity))
		{
			if (m_selectableList.Count > 0)
			{
				AliveEntity aliveEntity = LockUtility.GetLookAtTarget(EntityManager.ControllingEntity, m_isInBattle)?.GetEntity<AliveEntity>();
				if (aliveEntity != null)
				{
					LockEntityChange(aliveEntity.data.entityId);
				}
				else
				{
					EndLookAtCamera(m_lookAtCameraFadeOutCurve, BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
				}
			}
			else
			{
				EndLookAtCamera(m_lookAtCameraFadeOutCurve, BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
			}
			return true;
		}
		return false;
	}

	private bool CheckCloseLookAt(EntityHandle entity)
	{
		if (entity == null)
		{
			return true;
		}
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 == null)
		{
			return true;
		}
		if (BattleManager.GetFinalKilled())
		{
			return true;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return true;
		}
		float num = Vector3.Distance(aliveEntity.transform.position, entity2.transform.position);
		float num2 = BattleConfigManager.Data.lookAtCameraMaxDistance * LockUtility.GetLookAtLockDistanceFactor(entity2);
		return num > num2;
	}

	protected virtual void On_DragStartHandle(Gesture gesture)
	{
		if (p_touchId == 0)
		{
			p_touchId = gesture.GetFingerId();
			p_startPosition = gesture.position;
		}
	}

	protected virtual void On_DragEndHandle(Gesture gesture)
	{
		if (p_touchId == gesture.GetFingerId())
		{
			Vector2 vector = gesture.position - p_startPosition;
			if (Math.Abs(vector.x) > p_dragSensitivity * (float)Screen.width)
			{
				SelectEnemy(vector.x > 0f);
			}
			p_touchId = 0;
		}
	}

	protected virtual void On_PinchHandle(Gesture gesture)
	{
		m_SmoothTime += gesture.deltaPinch;
		if (!(Mathf.Abs(m_SmoothTime) < BattleConfigManager.Data.lookAtCameraScrollSensitivity))
		{
			m_SmoothTime = 0f;
			SelectEnemy(gesture.deltaPinch > 0f);
		}
	}

	private void OnSwitchLockTarget(float dv)
	{
		SelectEnemy(dv < 0f);
	}

	protected virtual void SelectEnemy(bool isRight)
	{
		if (CameraManager.IsCurrentCamera(ECameraType.SkillTimeline) || CameraManager.IsCurrentCamera(ECameraType.PetCatch) || CameraManager.IsCurrentCamera(ECameraType.UltimateSkill))
		{
			return;
		}
		selectEntityId.Clear();
		foreach (EntityHandle allItem in EntityManager.GetAllItems())
		{
			AliveEntity entity = allItem.GetEntity<AliveEntity>();
			if (entity.IsValid())
			{
				AliveData data = entity.data;
				if (data.aliveState == EEntityAliveState.Alive && data.banishProperty.canBeSelected && LockUtility.IsEnemy(EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.campType, data.campType) && BattleManager.IsInBattle(allItem))
				{
					selectEntityId.Add(allItem.entity.data.entityId);
				}
			}
		}
		selectEntityId.AddRange(m_selectableList);
		RemoveSelectEntityBehindCamera();
		PlayerEntity playerEntity = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity == null || playerEntity.data.lookAtLockTarget == null)
		{
			return;
		}
		EntityHandle lookAtLockTarget = playerEntity.data.lookAtLockTarget;
		AliveEntity aliveEntity = null;
		if (m_lockTargetNodeList.Count > 1)
		{
			int num = lookAtInitindex + ((!isRight) ? 1 : (-1));
			if (num >= 0 && num < m_lockTargetNodeList.Count)
			{
				m_lockTargetNode = m_lockTargetNodeList.get_Item(num);
				lookAtInitindex = num;
				StartLookAtCamera(lookAtLockTarget, m_lookAtCameraFadeInCurve, BattleConfigManager.Data.lookAtCameraFadeInTime * 0.001f, needTransformForce: true, updateForce: true);
				LookAtNotice(isLookAt: true);
				return;
			}
		}
		if (selectEntityId.Count > 0)
		{
			SortSelectEntityIdFromLeftToRight();
			bool flag = false;
			int num2 = selectEntityId.FindIndex((int v) => v == lookAtTarget);
			for (int num3 = 0; num3 < selectEntityId.Count - 1; num3++)
			{
				if (isRight)
				{
					num2 = ((num2 - 1 >= 0) ? (num2 - 1) : 0);
				}
				else
				{
					num2 = ((num2 + 1 < selectEntityId.Count) ? (num2 + 1) : (selectEntityId.Count - 1));
				}
				AliveEntity aliveEntity2 = EntityManager.GetEntity(selectEntityId.get_Item(num2))?.GetEntity<AliveEntity>();
				if (aliveEntity2 != null && aliveEntity2.IsValid() && aliveEntity2.isAlive && aliveEntity2.data.campType != ECampType.Player)
				{
					aliveEntity = aliveEntity2;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		else
		{
			EndLookAtCamera(m_lookAtCameraFadeOutCurve, BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
		}
		if (aliveEntity != null)
		{
			LockEntityChange(aliveEntity.data.entityId, !isRight);
		}
	}

	private void RemoveSelectEntityBehindCamera()
	{
		Camera camera = CameraManager.mainCamera;
		if (camera == null)
		{
			return;
		}
		AliveEntity controlling = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		selectEntityId.RemoveAll((int entityId) =>
		{
			AliveEntity aliveEntity = EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
			if (aliveEntity == null || !aliveEntity.IsValid())
			{
				return true;
			}
			if (controlling != null)
			{
				float num = Vector3.Distance(controlling.transform.position, aliveEntity.transform.position);
				float num2 = BattleConfigManager.Data.lookAtCameraMaxDistance * LockUtility.GetLookAtLockDistanceFactor(aliveEntity);
				if (num > num2)
				{
					return true;
				}
			}
			Vector3 vector = camera.WorldToViewportPoint(GetSelectEntityViewPosition(aliveEntity));
			return vector.z <= 0f || vector.x < 0f || vector.x > 1f || vector.y < 0f || vector.y > 1f;
		});
	}

	private void SortSelectEntityIdFromLeftToRight()
	{
		Camera camera = CameraManager.mainCamera;
		if (camera == null)
		{
			return;
		}
		selectEntityId.Sort((int a, int b) =>
		{
			AliveEntity aliveEntity = EntityManager.GetEntity(a)?.GetEntity<AliveEntity>();
			AliveEntity aliveEntity2 = EntityManager.GetEntity(b)?.GetEntity<AliveEntity>();
			if (aliveEntity == null || !aliveEntity.IsValid())
			{
				return 1;
			}
			if (aliveEntity2 == null || !aliveEntity2.IsValid())
			{
				return -1;
			}
			Vector3 vector = camera.WorldToViewportPoint(GetSelectEntityViewPosition(aliveEntity));
			Vector3 vector2 = camera.WorldToViewportPoint(GetSelectEntityViewPosition(aliveEntity2));
			return vector.x.CompareTo(vector2.x);
		});
		if (Macro.displayPlayerTargetSelectionDebugLog)
		{
			LogSelectEntityViewportX(camera);
		}
	}

	private void LogSelectEntityViewportX(Camera camera)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append("[注视目标横向排序]");
		for (int i = 0; i < selectEntityId.Count; i++)
		{
			AliveEntity aliveEntity = EntityManager.GetEntity(selectEntityId.get_Item(i))?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				Vector3 vector = camera.WorldToViewportPoint(GetSelectEntityViewPosition(aliveEntity));
				stringBuilder.AppendFormat("\n  {0}. id:{1} name:{2} viewportX:{3:F3}", i + 1, aliveEntity.data.entityId, GetSelectEntityDebugName(aliveEntity), vector.x);
			}
		}
	}

	private static Vector3 GetSelectEntityViewPosition(AliveEntity entity)
	{
		Vector3 result = entity.data.transform.position + 0.8f * Vector3.up;
		Collider collider = (entity.model as ICollider)?.GetCollider(0);
		if ((bool)collider && collider.enabled)
		{
			result = collider.bounds.center;
		}
		return result;
	}

	private static string GetSelectEntityDebugName(AliveEntity entity)
	{
		if (entity == null)
		{
			return "null";
		}
		if (!string.IsNullOrEmpty(entity.data.configName))
		{
			return entity.data.configName;
		}
		if (entity.data.transform?.gameObject != null && !string.IsNullOrEmpty(entity.data.transform.gameObject.name))
		{
			return entity.data.transform.gameObject.name;
		}
		return entity.data.entityType.ToString();
	}

	public override void UpdateLookAtNode()
	{
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		AliveEntity aliveEntity = EntityManager.GetEntity(lookAtTarget)?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			AliveEntity aliveEntity2 = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity2 != null)
			{
				lookAtNode.transform.position = aliveEntity2.transform.position;
				lookAtNode.transform.rotation = aliveEntity2.transform.rotation;
			}
		}
		else
		{
			Vector3 position = m_lockTargetNode.position;
			CameraManager.GetFollowNode();
			Vector3 position2 = position;
			lookAtNode.transform.position = position2;
			lookAtNode.transform.rotation = aliveEntity.transform.rotation;
		}
		UpdateBlending(Time.deltaTime);
	}

	public override void SetEnabled(bool isEnable)
	{
		StartLookAtCamera(updateForce: false);
	}

	public void SetSelfEnable(bool isEnable)
	{
		base.SetEnabled(isEnable);
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		ScreenTouch.On_Pinch -= On_PinchHandle;
		ScreenTouch.On_DragStart -= On_DragStartHandle;
		ScreenTouch.On_DragEnd -= On_DragEndHandle;
		InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EMainSwitchLockTarget, OnSwitchLockTarget);
		LookAtNotice(isLookAt: false);
		lookAtTarget = -1;
		PlayerEntity playerEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity != null && playerEntity.IsValid())
		{
			playerEntity.data.lookAtLockTarget = null;
		}
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		if (AppConfigManager.IsMobilePlatform)
		{
			ScreenTouch.On_DragStart += On_DragStartHandle;
			ScreenTouch.On_DragEnd += On_DragEndHandle;
		}
		else
		{
			ScreenTouch.On_Pinch += On_PinchHandle;
		}
		InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EMainSwitchLockTarget, OnSwitchLockTarget);
		StartLookAtCamera(updateForce: false);
		LookAtNotice(isLookAt: true);
		if (CameraManager.GetLastTactics() is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
		{
			newBigWorldCameraTacticsManager.RotateCam();
		}
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		ExternalManager.Destroy(m_node);
	}

	public override void OnEnterBattle()
	{
		base.OnEnterBattle();
		m_isInBattle = true;
	}

	public override void OnExitBattle()
	{
		base.OnExitBattle();
		ClearPendingRestoreLookAtCamera();
		m_isInBattle = false;
	}

	public void LockEntityChange(int entityID, bool right = true)
	{
		ClearPendingRestoreLookAtCamera();
		LookAtNotice(isLookAt: false);
		EntityHandle entity = EntityManager.GetEntity(entityID);
		if (entity.entity is ItemEntity)
		{
			SetItemLockTargetNode(entity);
		}
		else if (entity.entity is MonsterEntity)
		{
			SetMonsterLockTargetNode(right, entity);
		}
		if (m_lockTargetNode != null)
		{
			StartLookAtCamera(entity, m_lookAtCameraFadeInCurve, BattleConfigManager.Data.lookAtCameraFadeInTime * 0.001f, needTransformForce: true, updateForce: true);
			LookAtNotice(isLookAt: true);
		}
	}

	private void SetItemLockTargetNode(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		AliveEntity entity2 = entity.data.owner.GetEntity<AliveEntity>();
		if (entity2 == null || entity.data.aliveState != EEntityAliveState.Alive || entity2.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		TDUnit unitConfig = entity2.data.unitConfig;
		if (!(unitConfig == null) && unitConfig.looaAtCamera.Count != 0)
		{
			m_lockTargetNodeList.Clear();
			m_lockTargetNode = entity.model.GetTransform("HitPoint");
			if (m_lockTargetNode == null)
			{
				m_lockTargetNode = entity.model.transform;
			}
			if (m_lockTargetNode == null)
			{
				MJLog.LogError("{0}的item 找不到默认HitPoint，请找相关策划【达达】处理", handle.GetData<AliveData>().configId);
			}
		}
	}

	private void SetMonsterLockTargetNode(bool right, EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity == null || entity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		TDUnit unitConfig = entity.data.unitConfig;
		if (unitConfig == null || unitConfig.looaAtCamera.Count == 0)
		{
			return;
		}
		m_lockTargetNodeList.Clear();
		if (unitConfig.GetBeHitPoint() != null && unitConfig.GetBeHitPoint().Count > 0)
		{
			lookAtInitindex = ((!right) ? (unitConfig.GetBeHitPoint().Count - 1) : 0);
			for (int i = 0; i < unitConfig.GetBeHitPoint().Count; i++)
			{
				string name = unitConfig.GetBeHitPoint().get_Item(i);
				Transform transform = entity.model.GetTransform(name);
				if (transform != null)
				{
					m_lockTargetNodeList.Add(transform);
				}
			}
			m_lockTargetNode = m_lockTargetNodeList.get_Item(lookAtInitindex);
		}
		else
		{
			m_lockTargetNode = entity.model.GetTransform("HitPoint");
		}
		if (m_lockTargetNode == null)
		{
			MJLog.LogError("单位模型 {0} 找不到默认HitPoint，请找相关策划【阿卞】处理", unitConfig.id);
		}
	}

	public void SetLookAtTarget(int entityID)
	{
		lookAtTarget = entityID;
	}

	private GameObject GetLookAtCameraParamCf(EntityHandle entity)
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (entity.entity.data.entityType == EEntityType.Item)
		{
			aliveEntity = entity.GetEntity<ItemEntity>()?.data?.owner.GetEntity<AliveEntity>();
		}
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			return null;
		}
		TDUnit unitConfig = aliveEntity.data.unitConfig;
		if (unitConfig == null)
		{
			return null;
		}
		List<string> looaAtCamera = unitConfig.looaAtCamera;
		if (looaAtCamera.Count == 0)
		{
			return null;
		}
		int num = 0;
		if (aliveEntity is MonsterEntity monsterEntity)
		{
			num = monsterEntity.data.lookAtCameraIndex;
		}
		GameObject lookAtVisualCamera = GetLookAtVisualCamera(looaAtCamera.get_Item(num));
		if (lookAtVisualCamera == null)
		{
			return null;
		}
		return lookAtVisualCamera;
	}

	public void SetLookAtCameraParam(EntityHandle entity)
	{
		GameObject lookAtCameraParamCf = GetLookAtCameraParamCf(entity);
		if (lookAtCameraParamCf == null)
		{
			return;
		}
		CinemachineVirtualCamera component = lookAtCameraParamCf.GetComponent<CinemachineVirtualCamera>();
		if (component == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上没有cinemachine {1},请重新配", lookAtCameraParamCf.name);
			return;
		}
		component.InvalidateComponentPipeline();
		CinemachineComposer cinemachineComponent = component.GetCinemachineComponent<CinemachineComposer>();
		if (cinemachineComponent == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上cinemachine {1} 的Aim不是composer", lookAtCameraParamCf.name);
			return;
		}
		CinemachineFramingTransposer cinemachineComponent2 = component.GetCinemachineComponent<CinemachineFramingTransposer>();
		if (cinemachineComponent2 == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上cinemachine {1} 的Aim不是FramingTranspose", lookAtCameraParamCf.name);
			return;
		}
		CinemachineCameraLookAt component2 = lookAtCameraParamCf.GetComponent<CinemachineCameraLookAt>();
		if (component2 != null && lookAtComponent != null)
		{
			lookAtComponent.m_MaxLimitVAngel = component2.m_MaxLimitVAngel;
			lookAtComponent.m_MinLimitVAngel = component2.m_MinLimitVAngel;
		}
		cineMachineCamera.m_Lens.FieldOfView = component.m_Lens.FieldOfView;
		transposer.m_TrackedObjectOffset = cinemachineComponent2.m_TrackedObjectOffset;
		transposer.m_LookaheadTime = cinemachineComponent2.m_LookaheadTime;
		transposer.m_LookaheadSmoothing = cinemachineComponent2.m_LookaheadSmoothing;
		transposer.m_LookaheadIgnoreY = cinemachineComponent2.m_LookaheadIgnoreY;
		transposer.m_XDamping = cinemachineComponent2.m_XDamping;
		transposer.m_YDamping = cinemachineComponent2.m_YDamping;
		transposer.m_ZDamping = cinemachineComponent2.m_ZDamping;
		transposer.m_TargetMovementOnly = cinemachineComponent2.m_TargetMovementOnly;
		transposer.m_ScreenX = cinemachineComponent2.m_ScreenX;
		transposer.m_ScreenY = cinemachineComponent2.m_ScreenY;
		transposer.m_CameraDistance = cinemachineComponent2.m_CameraDistance;
		transposer.m_DeadZoneWidth = cinemachineComponent2.m_DeadZoneWidth;
		transposer.m_DeadZoneHeight = cinemachineComponent2.m_DeadZoneHeight;
		transposer.m_DeadZoneDepth = cinemachineComponent2.m_DeadZoneDepth;
		transposer.m_UnlimitedSoftZone = cinemachineComponent2.m_UnlimitedSoftZone;
		transposer.m_SoftZoneWidth = cinemachineComponent2.m_SoftZoneWidth;
		transposer.m_SoftZoneHeight = cinemachineComponent2.m_SoftZoneHeight;
		transposer.m_BiasX = cinemachineComponent2.m_BiasX;
		transposer.m_BiasY = cinemachineComponent2.m_BiasY;
		transposer.m_CenterOnActivate = cinemachineComponent2.m_CenterOnActivate;
		m_composer.m_TrackedObjectOffset = cinemachineComponent.m_TrackedObjectOffset;
		m_composer.m_LookaheadTime = cinemachineComponent.m_LookaheadTime;
		m_composer.m_LookaheadSmoothing = cinemachineComponent.m_LookaheadSmoothing;
		m_composer.m_LookaheadIgnoreY = cinemachineComponent.m_LookaheadIgnoreY;
		m_composer.m_HorizontalDamping = cinemachineComponent.m_HorizontalDamping;
		m_composer.m_VerticalDamping = cinemachineComponent.m_VerticalDamping;
		m_composer.m_ScreenX = cinemachineComponent.m_ScreenX;
		m_composer.m_ScreenY = cinemachineComponent.m_ScreenY;
		m_composer.m_DeadZoneWidth = cinemachineComponent.m_DeadZoneWidth;
		m_composer.m_DeadZoneHeight = cinemachineComponent.m_DeadZoneHeight;
		m_composer.m_SoftZoneWidth = cinemachineComponent.m_SoftZoneWidth;
		m_composer.m_SoftZoneHeight = cinemachineComponent.m_SoftZoneHeight;
		m_composer.m_BiasX = cinemachineComponent.m_BiasX;
		m_composer.m_BiasY = cinemachineComponent.m_BiasY;
		InitializeDefaultParam();
	}

	public void SetLookAtCameraBlendParam(EntityHandle entity)
	{
		GameObject lookAtCameraParamCf = GetLookAtCameraParamCf(entity);
		if (lookAtCameraParamCf == null)
		{
			return;
		}
		CinemachineVirtualCamera component = lookAtCameraParamCf.GetComponent<CinemachineVirtualCamera>();
		if (component == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上没有cinemachine {1},请重新配", lookAtCameraParamCf.name);
			return;
		}
		component.InvalidateComponentPipeline();
		CinemachineComposer cinemachineComponent = component.GetCinemachineComponent<CinemachineComposer>();
		if (cinemachineComponent == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上cinemachine {1} 的Aim不是composer", lookAtCameraParamCf.name);
			return;
		}
		CinemachineFramingTransposer cinemachineComponent2 = component.GetCinemachineComponent<CinemachineFramingTransposer>();
		if (cinemachineComponent2 == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上cinemachine {1} 的Aim不是FramingTranspose", lookAtCameraParamCf.name);
			return;
		}
		CinemachineCameraLookAt component2 = lookAtCameraParamCf.GetComponent<CinemachineCameraLookAt>();
		if (component2 != null && lookAtComponent != null)
		{
			m_blendFromData.MaxLimitVAngel = lookAtComponent.m_MaxLimitVAngel;
			m_blendToData.MaxLimitVAngel = component2.m_MaxLimitVAngel;
			m_blendFromData.MinLimitVAngel = lookAtComponent.m_MinLimitVAngel;
			m_blendToData.MinLimitVAngel = component2.m_MinLimitVAngel;
		}
		m_blendFromData.FieldOfView = cineMachineCamera.m_Lens.FieldOfView;
		m_blendToData.FieldOfView = component.m_Lens.FieldOfView;
		transposer.m_TrackedObjectOffset = cinemachineComponent2.m_TrackedObjectOffset;
		transposer.m_LookaheadTime = cinemachineComponent2.m_LookaheadTime;
		transposer.m_TargetMovementOnly = cinemachineComponent2.m_TargetMovementOnly;
		transposer.m_UnlimitedSoftZone = cinemachineComponent2.m_UnlimitedSoftZone;
		transposer.m_CenterOnActivate = cinemachineComponent2.m_CenterOnActivate;
		transposer.m_LookaheadIgnoreY = cinemachineComponent2.m_LookaheadIgnoreY;
		m_blendFromData.fLookaheadSmoothing = transposer.m_LookaheadSmoothing;
		m_blendToData.fLookaheadSmoothing = cinemachineComponent2.m_LookaheadSmoothing;
		m_blendFromData.fXDamping = transposer.m_XDamping;
		m_blendToData.fXDamping = cinemachineComponent2.m_XDamping;
		m_blendFromData.fYDamping = transposer.m_YDamping;
		m_blendToData.fYDamping = cinemachineComponent2.m_YDamping;
		m_blendFromData.fZDamping = transposer.m_ZDamping;
		m_blendToData.fZDamping = cinemachineComponent2.m_ZDamping;
		m_blendFromData.fScreenX = transposer.m_ScreenX;
		m_blendToData.fScreenX = cinemachineComponent2.m_ScreenX;
		m_blendFromData.fScreenY = transposer.m_ScreenY;
		m_blendToData.fScreenY = cinemachineComponent2.m_ScreenY;
		m_blendFromData.fCameraDistance = transposer.m_CameraDistance;
		m_blendToData.fCameraDistance = cinemachineComponent2.m_CameraDistance;
		m_blendFromData.fDeadZoneWidth = transposer.m_DeadZoneWidth;
		m_blendToData.fDeadZoneWidth = cinemachineComponent2.m_DeadZoneWidth;
		m_blendFromData.fDeadZoneHeight = transposer.m_DeadZoneHeight;
		m_blendToData.fDeadZoneHeight = cinemachineComponent2.m_DeadZoneHeight;
		m_blendFromData.fDeadZoneDepth = transposer.m_DeadZoneDepth;
		m_blendToData.fDeadZoneDepth = cinemachineComponent2.m_DeadZoneDepth;
		m_blendFromData.fSoftZoneWidth = transposer.m_SoftZoneWidth;
		m_blendToData.fSoftZoneWidth = cinemachineComponent2.m_SoftZoneWidth;
		m_blendFromData.fSoftZoneHeight = transposer.m_SoftZoneHeight;
		m_blendToData.fSoftZoneHeight = cinemachineComponent2.m_SoftZoneHeight;
		m_blendFromData.fBiasX = transposer.m_BiasX;
		m_blendToData.fBiasX = cinemachineComponent2.m_BiasX;
		m_blendFromData.fBiasY = transposer.m_BiasY;
		m_blendToData.fBiasY = cinemachineComponent2.m_BiasY;
		m_composer.m_TrackedObjectOffset = cinemachineComponent.m_TrackedObjectOffset;
		m_composer.m_LookaheadTime = cinemachineComponent.m_LookaheadTime;
		m_composer.m_LookaheadIgnoreY = cinemachineComponent.m_LookaheadIgnoreY;
		m_blendFromData.cLookaheadSmoothing = m_composer.m_LookaheadSmoothing;
		m_blendToData.cLookaheadSmoothing = cinemachineComponent.m_LookaheadSmoothing;
		m_blendFromData.cHorizontalDamping = m_composer.m_HorizontalDamping;
		m_blendToData.cHorizontalDamping = cinemachineComponent.m_HorizontalDamping;
		m_blendFromData.cVerticalDamping = m_composer.m_VerticalDamping;
		m_blendToData.cVerticalDamping = cinemachineComponent.m_VerticalDamping;
		m_blendFromData.cScreenX = m_composer.m_ScreenX;
		m_blendToData.cScreenX = cinemachineComponent.m_ScreenX;
		m_blendFromData.cScreenY = m_composer.m_ScreenY;
		m_blendToData.cScreenY = cinemachineComponent.m_ScreenY;
		m_blendFromData.cDeadZoneWidth = m_composer.m_DeadZoneWidth;
		m_blendToData.cDeadZoneWidth = cinemachineComponent.m_DeadZoneWidth;
		m_blendFromData.cDeadZoneHeight = m_composer.m_DeadZoneHeight;
		m_blendToData.cDeadZoneHeight = cinemachineComponent.m_DeadZoneHeight;
		m_blendFromData.cSoftZoneWidth = m_composer.m_SoftZoneWidth;
		m_blendToData.cSoftZoneWidth = cinemachineComponent.m_SoftZoneWidth;
		m_blendFromData.cSoftZoneHeight = m_composer.m_SoftZoneHeight;
		m_blendToData.cSoftZoneHeight = cinemachineComponent.m_SoftZoneHeight;
		m_blendFromData.cBiasX = m_composer.m_BiasX;
		m_blendToData.cBiasX = cinemachineComponent.m_BiasX;
		m_blendFromData.cBiasY = m_composer.m_BiasY;
		m_blendToData.cBiasY = cinemachineComponent.m_BiasY;
		InitializeDefaultParam();
	}

	public void SwitchLookAtCamera(EntityHandle entity, AnimationCurve curve, float time)
	{
		ClearBlending();
		m_isSelfBlending = true;
		m_blendingCurve = curve;
		m_blendTime = 0f;
		m_blendTotalTime = time / 1000f;
		StartLookAtCamera(updateForce: true, isBlending: true);
	}

	private void UpdateBlending(float deltaTime)
	{
		if (m_isSelfBlending)
		{
			m_blendTime += deltaTime;
			float time = m_blendTime / m_blendTotalTime;
			float t = m_blendingCurve.Evaluate(time);
			if (m_blendTime > m_blendTotalTime)
			{
				t = 1f;
			}
			if (lookAtComponent != null)
			{
				lookAtComponent.m_MaxLimitVAngel = Mathf.Lerp(m_blendFromData.MaxLimitVAngel, m_blendToData.MaxLimitVAngel, t);
				lookAtComponent.m_MinLimitVAngel = Mathf.Lerp(m_blendFromData.MinLimitVAngel, m_blendToData.MinLimitVAngel, t);
			}
			cineMachineCamera.m_Lens.FieldOfView = Mathf.Lerp(m_blendFromData.FieldOfView, m_blendToData.FieldOfView, t);
			transposer.m_LookaheadSmoothing = Mathf.Lerp(m_blendFromData.fLookaheadSmoothing, m_blendToData.fLookaheadSmoothing, t);
			transposer.m_XDamping = Mathf.Lerp(m_blendFromData.fXDamping, m_blendToData.fXDamping, t);
			transposer.m_YDamping = Mathf.Lerp(m_blendFromData.fYDamping, m_blendToData.fYDamping, t);
			transposer.m_ZDamping = Mathf.Lerp(m_blendFromData.fZDamping, m_blendToData.fZDamping, t);
			transposer.m_ScreenX = Mathf.Lerp(m_blendFromData.fScreenX, m_blendToData.fScreenX, t);
			transposer.m_ScreenY = Mathf.Lerp(m_blendFromData.fScreenY, m_blendToData.fScreenY, t);
			transposer.m_CameraDistance = Mathf.Lerp(m_blendFromData.fCameraDistance, m_blendToData.fCameraDistance, t);
			transposer.m_DeadZoneWidth = Mathf.Lerp(m_blendFromData.fDeadZoneWidth, m_blendToData.fDeadZoneWidth, t);
			transposer.m_DeadZoneHeight = Mathf.Lerp(m_blendFromData.fDeadZoneHeight, m_blendToData.fDeadZoneHeight, t);
			transposer.m_DeadZoneDepth = Mathf.Lerp(m_blendFromData.fDeadZoneDepth, m_blendToData.fDeadZoneDepth, t);
			transposer.m_SoftZoneWidth = Mathf.Lerp(m_blendFromData.fSoftZoneWidth, m_blendToData.fSoftZoneWidth, t);
			transposer.m_SoftZoneHeight = Mathf.Lerp(m_blendFromData.fSoftZoneHeight, m_blendToData.fSoftZoneHeight, t);
			transposer.m_BiasX = Mathf.Lerp(m_blendFromData.fBiasX, m_blendToData.fBiasX, t);
			transposer.m_BiasY = Mathf.Lerp(m_blendFromData.fBiasY, m_blendToData.fBiasY, t);
			m_composer.m_LookaheadSmoothing = Mathf.Lerp(m_blendFromData.cLookaheadSmoothing, m_blendToData.cLookaheadSmoothing, t);
			m_composer.m_HorizontalDamping = Mathf.Lerp(m_blendFromData.cHorizontalDamping, m_blendToData.cHorizontalDamping, t);
			m_composer.m_VerticalDamping = Mathf.Lerp(m_blendFromData.cVerticalDamping, m_blendToData.cVerticalDamping, t);
			m_composer.m_ScreenX = Mathf.Lerp(m_blendFromData.cScreenX, m_blendToData.cScreenX, t);
			m_composer.m_ScreenY = Mathf.Lerp(m_blendFromData.cScreenY, m_blendToData.cScreenY, t);
			m_composer.m_DeadZoneWidth = Mathf.Lerp(m_blendFromData.cDeadZoneWidth, m_blendToData.cDeadZoneWidth, t);
			m_composer.m_DeadZoneHeight = Mathf.Lerp(m_blendFromData.cDeadZoneHeight, m_blendToData.cDeadZoneHeight, t);
			m_composer.m_SoftZoneWidth = Mathf.Lerp(m_blendFromData.cSoftZoneWidth, m_blendToData.cSoftZoneWidth, t);
			m_composer.m_SoftZoneHeight = Mathf.Lerp(m_blendFromData.cSoftZoneHeight, m_blendToData.cSoftZoneHeight, t);
			m_composer.m_BiasX = Mathf.Lerp(m_blendFromData.cBiasX, m_blendToData.cBiasX, t);
			m_composer.m_BiasY = Mathf.Lerp(m_blendFromData.cBiasY, m_blendToData.cBiasY, t);
			if (m_blendTime > m_blendTotalTime)
			{
				ClearBlending();
			}
		}
	}

	private void ClearBlending()
	{
		m_isSelfBlending = false;
		m_blendingCurve = null;
		m_blendTime = 0f;
		m_blendTotalTime = 0f;
	}

	public void RequestRestoreLookAtCamera(EntityHandle entity, AnimationCurve curve, float time, bool needTransformForce, bool updateForce = false)
	{
		ClearPendingRestoreLookAtCamera();
		AliveEntity aliveEntity = entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.aliveState == EEntityAliveState.Alive)
		{
			m_pendingRestoreLookAtTarget = aliveEntity.data.entityId;
			m_pendingRestoreLookAtCurve = curve;
			m_pendingRestoreLookAtTime = time;
			m_pendingRestoreLookAtNeedTransformForce = needTransformForce;
			m_pendingRestoreLookAtUpdateForce = updateForce;
			TryRestorePendingLookAtCamera();
			if (m_pendingRestoreLookAtTarget != -1)
			{
				SetSelfEnable(isEnable: false);
			}
		}
	}

	private void TryRestorePendingLookAtCamera()
	{
		if (m_pendingRestoreLookAtTarget != -1)
		{
			EntityHandle entity = EntityManager.GetEntity(m_pendingRestoreLookAtTarget);
			AliveEntity aliveEntity = entity?.GetEntity<AliveEntity>();
			if (aliveEntity == null || aliveEntity.data.aliveState != EEntityAliveState.Alive)
			{
				ClearPendingRestoreLookAtCamera();
			}
			else if (aliveEntity.data.banishProperty.canBeSelected)
			{
				AnimationCurve pendingRestoreLookAtCurve = m_pendingRestoreLookAtCurve;
				float pendingRestoreLookAtTime = m_pendingRestoreLookAtTime;
				bool pendingRestoreLookAtNeedTransformForce = m_pendingRestoreLookAtNeedTransformForce;
				bool pendingRestoreLookAtUpdateForce = m_pendingRestoreLookAtUpdateForce;
				ClearPendingRestoreLookAtCamera();
				StartLookAtCamera(entity, pendingRestoreLookAtCurve, pendingRestoreLookAtTime, pendingRestoreLookAtNeedTransformForce, pendingRestoreLookAtUpdateForce);
			}
		}
	}

	private void ClearPendingRestoreLookAtCamera()
	{
		m_pendingRestoreLookAtTarget = -1;
		m_pendingRestoreLookAtCurve = null;
		m_pendingRestoreLookAtTime = 0f;
		m_pendingRestoreLookAtNeedTransformForce = false;
		m_pendingRestoreLookAtUpdateForce = false;
	}

	public void StartLookAtCamera(EntityHandle entity, AnimationCurve curve, float time, bool needTransformForce, bool updateForce = false)
	{
		ClearPendingRestoreLookAtCamera();
		m_customCurve = curve;
		m_customTime = time;
		m_customNeedTransformForce = needTransformForce;
		m_tempLookAtTarget = entity;
		entity.GetEntity<AliveEntity>();
		StartLookAtCamera(updateForce);
		if (CameraManager.openDebugLog)
		{
			CameraManager.AppendActivityMessage("LookAtCameraTacticsManager:StartLookAtCamera");
		}
	}

	private void StartLookAtCamera(bool updateForce, bool isBlending = false)
	{
		if (m_tempLookAtTarget == null)
		{
			return;
		}
		AliveEntity aliveEntity = m_tempLookAtTarget?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		if (!aliveEntity.data.banishProperty.canBeSelected)
		{
			if (lookAtTarget == aliveEntity.data.entityId)
			{
				lookAtTarget = -1;
				PlayerEntity playerEntity = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
				if (playerEntity != null && playerEntity.IsValid())
				{
					playerEntity.data.lookAtLockTarget = null;
				}
			}
			return;
		}
		bool flag = lookAtTarget != -1 && !updateForce;
		if ((CameraManager.IsCurrentCamera(ECameraType.LookAt) & flag) && aliveEntity.data.entityId == lookAtTarget)
		{
			return;
		}
		if (isBlending)
		{
			SetLookAtCameraBlendParam(m_tempLookAtTarget);
			UpdateBlending(0f);
		}
		else
		{
			SetLookAtCameraParam(m_tempLookAtTarget);
		}
		lookAtTarget = aliveEntity.data.entityId;
		PlayerEntity playerEntity2 = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity2 != null && playerEntity2.data.lookAtLockTarget != m_tempLookAtTarget)
		{
			playerEntity2.data.lookAtLockTarget = m_tempLookAtTarget;
		}
		cineMachineCamera.LookAt = CameraManager.GetLookAtNode().transform;
		cineMachineCamera.Follow = CameraManager.GetFollowNode().transform;
		UpdateLookAtNode();
		if (m_customNeedTransformForce)
		{
			NewCameraTacticsBase tactics = CameraManager.GetTactics();
			if (tactics != null && !tactics.cineMachineCamera.IsNull() && !cineMachineCamera.IsNull())
			{
				Transform transform = tactics.cineMachineCamera.transform;
				cineMachineCamera.ForceCameraPosition(transform.position, transform.rotation);
			}
		}
		blendDefinitionCustom = new BlendDefinitionCustom
		{
			IsValid = true,
			m_Style = CinemachineBlendDefinition.Style.Custom,
			m_Time = m_customTime,
			m_CustomCurve = m_customCurve
		};
		blendHintDefinitionCustom = new BlendHintDefinitionCustom
		{
			inheritPosition = m_customNeedTransformForce,
			blendType = CinemachineVirtualCameraBase.BlendHint.CylindricalPosition,
			IsValid = true
		};
		SetSelfEnable(isEnable: true);
	}

	public void EndLookAtCamera(AnimationCurve curve, float time, bool force = false)
	{
		ClearPendingRestoreLookAtCamera();
		if (p_isBlending && !force)
		{
			return;
		}
		if (!CameraManager.IsCurrentCamera(ECameraType.LookAt))
		{
			lookAtTarget = -1;
			return;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		Transform transform = cineMachineCamera.transform;
		tactics.CompleteRotateCam();
		tactics.cineMachineCamera.ForceCameraPosition(transform.position, transform.rotation);
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		if (m_node == null)
		{
			m_node = new GameObject("lookAtSwitchExitNode");
		}
		cineMachineCamera.LookAt = m_node.transform;
		m_node.transform.position = lookAtNode.transform.position;
		m_node.transform.rotation = lookAtNode.transform.rotation;
		blendDefinitionCustom = new BlendDefinitionCustom
		{
			IsValid = true,
			m_Style = CinemachineBlendDefinition.Style.Custom,
			m_Time = time,
			m_CustomCurve = curve
		};
		blendHintDefinitionCustom = new BlendHintDefinitionCustom
		{
			IsValid = true,
			blendType = CinemachineVirtualCameraBase.BlendHint.ScreenSpaceAimWhenTargetsDiffer,
			inheritPosition = true
		};
		SetSelfEnable(isEnable: false);
		lookAtTarget = -1;
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity != null && playerEntity.IsValid())
		{
			playerEntity.data.lookAtLockTarget = null;
		}
	}

	public void SetSkillTargetLock()
	{
		ClearPendingRestoreLookAtCamera();
		if (forbidLockLook || cameraState == ECameraState.Background)
		{
			return;
		}
		if (!isLookAt)
		{
			if (CameraManager.IsCurrentCamera(ECameraType.SkillTimeline) || CameraManager.IsCurrentCamera(ECameraType.UltimateSkill) || CameraManager.IsCurrentCamera(ECameraType.Rider) || CameraManager.IsCurrentCamera(ECameraType.LookAtBossBigCourage) || CameraManager.IsCurrentCamera(ECameraType.BossBigCourage) || CameraManager.IsCurrentCamera(ECameraType.RunAwayLookDown) || CameraManager.IsCurrentCamera(ECameraType.PlayAble))
			{
				return;
			}
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				EntityHandle entityHandle = LockUtility.GetLookAtTarget(EntityManager.ControllingEntity, m_isInBattle);
				AliveEntity aliveEntity2 = entityHandle?.GetEntity<AliveEntity>();
				if (aliveEntity2 != null && !(GetLookAtCameraParamCf(entityHandle) == null))
				{
					aliveEntity.GetPlayer().GetEntity<AliveEntity>().data.lookAtLockTarget = entityHandle;
					LockEntityChange(aliveEntity2.data.entityId);
				}
			}
		}
		else
		{
			EndLookAtCamera(m_lookAtCameraFadeOutCurve, BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
		}
	}

	public static void SetForbidLockLook(bool forbid, bool closeLookAt)
	{
		if (CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager)
		{
			if (forbid)
			{
				lookAtCameraTacticsManager.ClearPendingRestoreLookAtCamera();
			}
			if (lookAtCameraTacticsManager.isLookAt & closeLookAt)
			{
				lookAtCameraTacticsManager.EndLookAtCamera(lookAtCameraTacticsManager.m_lookAtCameraFadeOutCurve, BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
			}
			lookAtCameraTacticsManager.forbidLockLook = forbid;
		}
	}

	public static void SetEndLookAtCamera()
	{
		if (CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager)
		{
			lookAtCameraTacticsManager.ClearPendingRestoreLookAtCamera();
			if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
			{
				lookAtCameraTacticsManager.EndLookAtCamera(lookAtCameraTacticsManager.m_lookAtCameraFadeOutCurve, BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f, force: true);
			}
			else
			{
				lookAtCameraTacticsManager.SetSelfEnable(isEnable: false);
			}
		}
	}

	private void LookAtNotice(bool isLookAt)
	{
		if (isLookAt)
		{
			Entity entity = EntityManager.GetEntity(lookAtTarget)?.entity;
			if (entity != null)
			{
				if (entity is MonsterEntity monsterEntity)
				{
					PlayerEntity entity2 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
					CameraLookAtNoticeArgs cameraLookAtNoticeArgs = ClassManager.Get<CameraLookAtNoticeArgs>();
					cameraLookAtNoticeArgs.entityId = lookAtTarget;
					cameraLookAtNoticeArgs.monsterType = (int)monsterEntity.data.monsterType;
					cameraLookAtNoticeArgs.isLookAt = true;
					cameraLookAtNoticeArgs.lockBoneName = m_lockTargetNode.name;
					entity2?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs);
				}
				if (entity is ItemEntity)
				{
					PlayerEntity entity3 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
					CameraLookAtNoticeArgs cameraLookAtNoticeArgs2 = ClassManager.Get<CameraLookAtNoticeArgs>();
					cameraLookAtNoticeArgs2.entityId = lookAtTarget;
					cameraLookAtNoticeArgs2.monsterType = 3;
					cameraLookAtNoticeArgs2.isLookAt = true;
					cameraLookAtNoticeArgs2.lockBoneName = m_lockTargetNode.name;
					entity3?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs2);
				}
			}
		}
		else if (CameraManager.GetTacticsType() != ECameraType.LookAtBossBigCourage)
		{
			PlayerEntity entity4 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			CameraLookAtNoticeArgs cameraLookAtNoticeArgs3 = ClassManager.Get<CameraLookAtNoticeArgs>();
			cameraLookAtNoticeArgs3.isLookAt = false;
			entity4?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs3);
		}
	}

	public override void Dispose()
	{
		ScreenTouch.On_Pinch -= On_PinchHandle;
		ScreenTouch.On_DragStart -= On_DragStartHandle;
		ScreenTouch.On_DragEnd -= On_DragEndHandle;
		InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EMainSwitchLockTarget, OnSwitchLockTarget);
		base.Dispose();
		ClearPendingRestoreLookAtCamera();
		ReleaseAllLookAtVisualCamera();
		lookAtTarget = 0;
		m_tempLookAtTarget = null;
		selectEntityId.Clear();
	}

	public Vector3 GetLockTargetNodePosition()
	{
		if (EntityManager.GetEntity(lookAtTarget)?.GetEntity<AliveEntity>() == null)
		{
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				return aliveEntity.transform.position;
			}
		}
		else if ((bool)m_lockTargetNode)
		{
			return m_lockTargetNode.position;
		}
		return Vector3.zero;
	}
}
