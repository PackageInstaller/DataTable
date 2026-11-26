using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LookAtBossBigCourageTacticsManager : NewCameraTacticsBase
{
	private string m_lastCameraPath = "";

	private CinemachineComposer m_composer;

	private GameObject m_node;

	private bool m_isSkillLock;

	private float m_SmoothTime;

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

	public bool isLookAt => lookAtTarget != -1;

	public Vector3 DefaultComposerOffset { get; private set; }

	public float DefaultComposerDampingX { get; private set; }

	public float DefaultComposerDampingY { get; private set; }

	public int lookAtTarget { get; private set; }

	public CinemachineCameraLookAt lookAtComponent { get; private set; }

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		cineMachineCamera.Follow = CameraManager.GetFollowNode().transform;
		cineMachineCamera.LookAt = CameraManager.GetLookAtNode().transform;
		DefaultCameraPriorityType = ECameraPriorityType.LookAtCamera;
		lookAtComponent = cinemachineCameraPrefab.GetComponent<CinemachineCameraLookAt>();
		m_lookAtCameraFadeInCurve = BattleConfigManager.Data.lookAtCameraFadeInCurve.ChangeToAnimationCurve();
		m_lookAtCameraFadeOutCurve = BattleConfigManager.Data.lookAtCameraFadeOutCurve.ChangeToAnimationCurve();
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
		if (enable)
		{
			EntityHandle entity = EntityManager.GetEntity(lookAtTarget);
			if (CheckCloseLookAt(entity))
			{
				EndLookAtCamera(BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
			}
		}
	}

	private bool CheckCloseLookAt(EntityHandle entity)
	{
		if (entity == null)
		{
			return true;
		}
		if (entity.GetEntity<AliveEntity>() == null || !BattleManager.IsInBattle(entity))
		{
			return true;
		}
		if (BattleManager.GetFinalKilled())
		{
			return true;
		}
		return false;
	}

	public override void UpdateLookAtNode()
	{
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		EntityHandle entity = EntityManager.GetEntity(lookAtTarget);
		AliveEntity aliveEntity = null;
		if (entity != null && entity.IsValid())
		{
			aliveEntity = entity.entity as AliveEntity;
		}
		if (aliveEntity == null)
		{
			Entity entity2 = EntityManager.ControllingEntity.GetEntity<Entity>();
			if (entity2 != null)
			{
				lookAtNode.transform.position = entity2.transform.position;
				lookAtNode.transform.rotation = entity2.transform.rotation;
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
		LookAtNotice(isLookAt: false);
		lookAtTarget = -1;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid())
			{
				entity.GetPlayer().GetEntity<PlayerEntity>().data.lookAtLockTarget = null;
			}
		}
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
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
		lookAtTarget = -1;
		m_isSkillLock = false;
	}

	public override void OnExitBattle()
	{
		base.OnExitBattle();
		EndLookAtCamera(BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f);
		m_isSkillLock = false;
	}

	public void LockEntityChange(int entityID, float fadeInTime, bool right = true)
	{
		LookAtNotice(isLookAt: false);
		EntityHandle entity = EntityManager.GetEntity(entityID);
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 == null || entity2.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		TDUnit unitConfig = entity2.data.unitConfig;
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
				Transform transform = entity2.model.GetTransform(name);
				if (transform != null)
				{
					m_lockTargetNodeList.Add(transform);
				}
			}
			m_lockTargetNode = m_lockTargetNodeList.get_Item(lookAtInitindex);
		}
		else
		{
			m_lockTargetNode = entity2.model.GetTransform("HitPoint");
		}
		if (m_lockTargetNode != null)
		{
			StartLookAtCamera(entity, m_lookAtCameraFadeInCurve, fadeInTime * 0.001f, needTransformForce: true, updateForce: true);
			LookAtNotice(isLookAt: true);
		}
		else
		{
			MJLog.LogError("单位模型 {0} 找不到默认HitPoint，请找相关策划【阿卞】处理", unitConfig.id);
		}
	}

	private void SetLookAtCameraParam(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		TDUnit unitConfig = entity2.data.unitConfig;
		if (unitConfig == null)
		{
			return;
		}
		List<string> looaAtCamera = unitConfig.looaAtCamera;
		if (looaAtCamera.Count == 0)
		{
			return;
		}
		int configId = entity2.data.configId;
		int num = 0;
		if (entity2 is MonsterEntity monsterEntity)
		{
			num = monsterEntity.data.lookAtCameraIndex;
		}
		GameObject lookAtVisualCameraFrom = LookAtCameraTacticsManager.GetLookAtVisualCameraFrom(looaAtCamera.get_Item(num));
		if (lookAtVisualCameraFrom == null)
		{
			return;
		}
		CinemachineVirtualCamera component = lookAtVisualCameraFrom.GetComponent<CinemachineVirtualCamera>();
		if (component == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上没有cinemachine {1},请重新配", configId, looaAtCamera);
			return;
		}
		component.InvalidateComponentPipeline();
		CinemachineComposer cinemachineComponent = component.GetCinemachineComponent<CinemachineComposer>();
		if (cinemachineComponent == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上cinemachine {1} 的Aim不是composer", configId, looaAtCamera);
			return;
		}
		CinemachineFramingTransposer cinemachineComponent2 = component.GetCinemachineComponent<CinemachineFramingTransposer>();
		if (cinemachineComponent2 == null)
		{
			MJLog.LogError("单位 {0} lookAt镜头上cinemachine {1} 的Aim不是FramingTranspose", configId, looaAtCamera);
			return;
		}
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

	private void StartLookAtCamera(EntityHandle entity, AnimationCurve curve, float time, bool needTransformForce, bool updateForce = false)
	{
		m_customCurve = curve;
		m_customTime = time;
		m_customNeedTransformForce = needTransformForce;
		m_tempLookAtTarget = entity;
		StartLookAtCamera(updateForce);
		if (CameraManager.openDebugLog)
		{
			CameraManager.AppendActivityMessage("LookAtCameraTacticsManager:StartLookAtCamera");
		}
	}

	private void StartLookAtCamera(bool updateForce)
	{
		if (m_tempLookAtTarget == null)
		{
			return;
		}
		AliveEntity entity = m_tempLookAtTarget.GetEntity<AliveEntity>();
		if (entity == null || entity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		bool flag = lookAtTarget != -1 && !updateForce;
		if (!(CameraManager.IsCurrentCamera(ECameraType.LookAtBossBigCourage) & flag) || entity.data.entityId != lookAtTarget)
		{
			SetLookAtCameraParam(m_tempLookAtTarget);
			lookAtTarget = entity.data.entityId;
			PlayerEntity playerEntity = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
			if (playerEntity != null && playerEntity.data.lookAtLockTarget != m_tempLookAtTarget)
			{
				playerEntity.data.lookAtLockTarget = m_tempLookAtTarget;
			}
			cineMachineCamera.LookAt = CameraManager.GetLookAtNode().transform;
			cineMachineCamera.Follow = CameraManager.GetFollowNode().transform;
			UpdateLookAtNode();
			if (m_customNeedTransformForce)
			{
				Transform transform = CameraManager.GetTactics().cineMachineCamera.transform;
				cineMachineCamera.ForceCameraPosition(transform.position, transform.rotation);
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
	}

	public void EndLookAtCamera(float time, bool force = false)
	{
		if (p_isBlending && !force)
		{
			return;
		}
		if (!CameraManager.IsCurrentCamera(ECameraType.LookAtBossBigCourage))
		{
			lookAtTarget = -1;
			if (force)
			{
				SetSelfEnable(isEnable: false);
				PlayerEntity playerEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
				if (playerEntity != null && playerEntity.IsValid())
				{
					playerEntity.data.lookAtLockTarget = null;
				}
			}
			return;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		Transform transform = cineMachineCamera.transform;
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
			m_CustomCurve = m_lookAtCameraFadeOutCurve
		};
		blendHintDefinitionCustom = new BlendHintDefinitionCustom
		{
			IsValid = true,
			blendType = CinemachineVirtualCameraBase.BlendHint.ScreenSpaceAimWhenTargetsDiffer,
			inheritPosition = true
		};
		SetSelfEnable(isEnable: false);
		lookAtTarget = -1;
		PlayerEntity playerEntity2 = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity2 != null && playerEntity2.IsValid())
		{
			playerEntity2.data.lookAtLockTarget = null;
		}
	}

	private void LookAtNotice(bool isLookAt)
	{
		if (isLookAt)
		{
			Entity entity = EntityManager.GetEntity(lookAtTarget)?.entity;
			if (entity != null && entity is MonsterEntity monsterEntity)
			{
				PlayerEntity entity2 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
				CameraLookAtNoticeArgs cameraLookAtNoticeArgs = ClassManager.Get<CameraLookAtNoticeArgs>();
				cameraLookAtNoticeArgs.entityId = lookAtTarget;
				cameraLookAtNoticeArgs.monsterType = (int)monsterEntity.data.monsterType;
				cameraLookAtNoticeArgs.isLookAt = true;
				cameraLookAtNoticeArgs.lockBoneName = m_lockTargetNode.name;
				entity2?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs);
			}
		}
		else if (CameraManager.GetTacticsType() != ECameraType.LookAt)
		{
			PlayerEntity entity3 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			CameraLookAtNoticeArgs cameraLookAtNoticeArgs2 = ClassManager.Get<CameraLookAtNoticeArgs>();
			cameraLookAtNoticeArgs2.isLookAt = false;
			entity3?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs2);
		}
	}
}
