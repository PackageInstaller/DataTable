using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Core.MMap;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework.Managers;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class SkillTimelineBehavior : SkillBehaviorBase, ISkillTimeBehavior, ISkillLoopListener
{
	private EntityHandle m_unit;

	private ConfigSkillTimelineData m_data;

	private SkillProperty.Skill m_skill;

	private bool m_isStart;

	private ITimeline m_playableDirector;

	private int m_lookAt = -1;

	private SkillTimelineCameraTacticsManager camera;

	private AnimationCurve m_skillTimelineFadeOutToLookAtCurve;

	private AnimationCurve m_skillTimelineFadeOutCurve;

	private float m_time;

	private int m_CameraTacticsId = -1;

	private bool m_ArenaAudioTimelineStateActive;

	private List<int> m_hiddenUnits = new List<int>(8);

	private bool m_loggedBgEnd;

	private BlendDefinitionCustom? m_pendingCameraInterrupt;

	private bool m_listeningCameraInterrupt;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "SkillTimelineBehavior";

	public static event Action<SkillTimelineData.ESkillTimelineTag, BlendDefinitionCustom> CameraInterruptRequested;

	public static void RaiseCameraInterrupt(SkillTimelineData.ESkillTimelineTag tags, BlendDefinitionCustom blend)
	{
		CameraInterruptRequested?.Invoke(tags, blend);
	}

	private void ClearCameraInterrupt()
	{
		StopListenCameraInterrupt();
		camera = null;
		m_CameraTacticsId = -1;
	}

	private void ListenCameraInterrupt()
	{
		if (!m_listeningCameraInterrupt)
		{
			CameraInterruptRequested += OnCameraInterruptRequested;
			m_listeningCameraInterrupt = true;
		}
	}

	private void StopListenCameraInterrupt()
	{
		if (m_listeningCameraInterrupt)
		{
			CameraInterruptRequested -= OnCameraInterruptRequested;
			m_listeningCameraInterrupt = false;
			m_pendingCameraInterrupt = null;
		}
	}

	private void OnCameraInterruptRequested(SkillTimelineData.ESkillTimelineTag tags, BlendDefinitionCustom blend)
	{
		if (m_data.CanCancelCamera && !m_pendingCameraInterrupt.HasValue && camera != null && tags != SkillTimelineData.ESkillTimelineTag.None && (m_data.tags & tags) != SkillTimelineData.ESkillTimelineTag.None)
		{
			m_pendingCameraInterrupt = blend;
		}
	}

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		SetArenaAudioTimelineState(active: false);
		m_unit = unit;
		m_data = data.ReadAs<ConfigSkillTimelineData>();
		if (m_unit.entity is AliveEntity aliveEntity)
		{
			m_skill = aliveEntity.data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
		}
		m_skillTimelineFadeOutToLookAtCurve = BattleConfigManager.Data.skillTimelineFadeOutToLookAtCurve.ChangeToAnimationCurve();
		m_skillTimelineFadeOutCurve = BattleConfigManager.Data.skillTimelineFadeOutCurve.ChangeToAnimationCurve();
	}

	public override void Start()
	{
		ClearCameraInterrupt();
		base.Start();
		if (m_unit.GetData<AliveData>().isMainControl)
		{
			ServiceProxy.Instance.Get<StateUpdateService>().OnUpdate(0f);
		}
		m_lookAt = -1;
		m_isStart = false;
		m_time = 0f;
		m_loggedBgEnd = false;
		_ = m_unit.entity is AliveEntity;
		if (m_unit.entity is AliveEntity aliveEntity && aliveEntity.data.skillProperty.GetSkillBySlot(206) == m_skill && CameraManager.pettimelineFinalIgnore)
		{
			return;
		}
		bool flag = false;
		if (m_unit.entity is AliveEntity)
		{
			if (m_unit.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet && CameraManager.pettimelineFinalIgnore)
			{
				return;
			}
			if (m_unit.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
			{
				flag = true;
				if (CameraManager.herotimelineFinalIgnore && !KiboDuelAPI.IsInKiBoArena())
				{
					return;
				}
			}
		}
		if (CameraManager.timelineFinalIgnore)
		{
			return;
		}
		if (!m_data.fitTimelineBySide && string.IsNullOrEmpty(m_data.timelinePath))
		{
			MJLog.LogError("技能timeline镜头为空", ELogModule.Entity);
		}
		else if (m_data.fitTimelineBySide && (string.IsNullOrEmpty(m_data.leftTimelinePath) || string.IsNullOrEmpty(m_data.rightTimelinePath)))
		{
			MJLog.LogError("技能timeline镜头为空", ELogModule.Entity);
		}
		else
		{
			if (KiboDuelAPI.IsInKiBoArena() && (m_skill == null || !m_skill.needPlayTimeline))
			{
				return;
			}
			if (CameraManager.IsCurrentCamera(ECameraType.LookAt) && CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager)
			{
				m_lookAt = lookAtCameraTacticsManager.lookAtTarget;
			}
			if (CameraManager.IsCurrentCamera(ECameraType.PetCommon) && CameraManager.GetTactics(ECameraType.PetCommon) is PetUltimateSkillCommonTacticsManager petUltimateSkillCommonTacticsManager)
			{
				m_lookAt = petUltimateSkillCommonTacticsManager.LookAt;
			}
			bool flag2 = false;
			if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
			{
				flag2 = newBigWorldCameraTacticsManager.currentconfig.type == EWorldCameraType.BossBattle;
			}
			if (!m_data.enableInLookAt && ((m_lookAt != -1) | flag2))
			{
				return;
			}
			SkillTimelineData.EHideUnitFlag hideUnitFlags = (SkillTimelineData.EHideUnitFlag)m_data.hideUnitFlags;
			if (hideUnitFlags != SkillTimelineData.EHideUnitFlag.None)
			{
				int entityId = m_unit.entity.data.entityId;
				List<EntityHandle> allEntities = EntityManager.GetAllEntities();
				for (int i = 0; i < allEntities.Count; i++)
				{
					if (allEntities.get_Item(i)?.entity is AliveEntity aliveEntity2 && aliveEntity2.IsValid() && aliveEntity2.data.entityId != entityId)
					{
						EEntityType entityType = aliveEntity2.data.entityType;
						if (((hideUnitFlags & SkillTimelineData.EHideUnitFlag.Hero) != 0 && entityType == EEntityType.Hero) || ((hideUnitFlags & SkillTimelineData.EHideUnitFlag.Pet) != 0 && entityType == EEntityType.Pet) || ((hideUnitFlags & SkillTimelineData.EHideUnitFlag.Mount) != 0 && entityType == EEntityType.Mount))
						{
							aliveEntity2.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
							m_hiddenUnits.Add(aliveEntity2.data.entityId);
						}
					}
				}
			}
			string timelinePath;
			if (flag && m_data.fitTimelineBySide)
			{
				Vector3 forward = CameraManager.mainCamera.transform.forward;
				forward.y = 0f;
				Vector3 forward2 = m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform().forward;
				forward2.y = 0f;
				bool flag3 = Vector3.Dot(Vector3.Cross(forward2.normalized, forward.normalized), Vector3.up) < 0f;
				timelinePath = (flag3 ? m_data.rightTimelinePath : m_data.leftTimelinePath);
			}
			else
			{
				timelinePath = m_data.timelinePath;
			}
			SetArenaAudioTimelineState(active: true);
			m_cancellationTokenSource = new CancellationTokenSource();
			UniTask.Void(async () =>
			{
				ITimeline playableDirector = await TimelineManager.StoreNGet(timelinePath, m_unit.entity.data.entityId, m_cancellationTokenSource.Token);
				m_playableDirector = playableDirector;
				StartTimeline();
			});
		}
	}

	private void StartTimeline()
	{
		AliveData data = m_unit.GetData<AliveData>();
		if ((!data.isMainControl && !data.skillSyncInfo.hasSkillTimeLinePosInfo) || m_isStart || m_playableDirector?.gameObject == null)
		{
			return;
		}
		NewCameraTacticsBase newCameraTacticsBase = CameraManager.GetTactics(ECameraType.SkillTimeline);
		if (newCameraTacticsBase != null && newCameraTacticsBase.cameraState == ECameraState.Close && !newCameraTacticsBase.cineMachineCamera.enabled)
		{
			CameraManager.RemoveTacticsWithType(ECameraType.SkillTimeline);
			newCameraTacticsBase = null;
		}
		int num = (m_data.forceHighestPriority ? 100 : 2);
		if ((newCameraTacticsBase == null || newCameraTacticsBase.cineMachineCamera.Priority <= num) && m_playableDirector?.gameObject != null)
		{
			GameObject cinemachineCameraPrefab = m_playableDirector.gameObject.GetComponentInChildren<CinemachineVirtualCamera>()?.gameObject;
			CameraManager.RemoveTacticsWithType(ECameraType.SkillTimeline);
			camera = CameraManager.CreateTactics<SkillTimelineCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.SkillTimeline, isAutoDispose: false, isSetParent: false);
		}
		if (camera == null)
		{
			Debug.LogErrorFormat("技能timeline镜头找不到镜头路\ufffd? {0}", m_data.timelinePath);
			SetArenaAudioTimelineState(active: false);
			return;
		}
		m_CameraTacticsId = camera.cameraTacticsId;
		Transform transform = (m_unit.entity as AliveEntity).model.GetTransform("HitPoint");
		_ = transform != null;
		if (transform == null)
		{
			transform = m_unit.GetEntity<AliveEntity>().transform.GetRawTransform();
		}
		camera.SetCameraOwner(transform);
		camera.cineMachineCamera.Follow = (m_data.needFollow ? m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform() : null);
		m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform();
		m_playableDirector.Validate();
		if (data.isMainControl)
		{
			ServiceProxy.Instance.Get<SkillService>().SendSkillTimelinePosInfo(data.UUID, skillId, data.transform.position, data.transform.rotation.eulerAngles);
		}
		else if (data.skillSyncInfo.hasSkillTimeLinePosInfo)
		{
			data.transform.SetPositionAndRotation(data.skillSyncInfo.skillTimeLinePosInfo.pos, Quaternion.Euler(data.skillSyncInfo.skillTimeLinePosInfo.rotation));
		}
		m_playableDirector.Bind(m_unit.GetEntity<AliveEntity>().data.transform.GetRawTransform(), m_data.timelineBindType, Vector3.zero, Vector3.zero, canBreak: false, null, EndTimeline);
		m_playableDirector.SetTime(0f);
		m_playableDirector.autoFree = false;
		m_isStart = true;
		camera.blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = CinemachineBlendDefinition.Style.Custom,
			m_Time = (float)m_data.curveTime * 0.001f,
			m_CustomCurve = m_data.curve.ChangeToAnimationCurve(),
			IsValid = true
		};
		camera.SetPriority(num);
		camera.SetTimeline(m_playableDirector);
		camera.SetEnabled(isEnable: true);
		if (m_data.CanCancelCamera)
		{
			ListenCameraInterrupt();
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		AliveData data = m_unit.GetData<AliveData>();
		if (!data.isMainControl && data.skillSyncInfo.hasSkillTimeLinePosInfo && !m_isStart)
		{
			StartTimeline();
		}
		if (m_unit.GetData<AliveData>().GetBackgroundState() != EEntityBackgroundState.Controlling)
		{
			if (!m_loggedBgEnd)
			{
				m_loggedBgEnd = true;
			}
			End();
		}
		else
		{
			if (!m_isStart)
			{
				return;
			}
			if (m_playableDirector != null)
			{
				m_time += deltaTime * BattleTimelineSpeedManager.GetSpeed();
				m_playableDirector.SetTime(m_time);
			}
			if (!m_data.CanCancelCamera || frame - ((ISkillBehavior)this).startFrame < m_data.CancelCameraFrame)
			{
				return;
			}
			if (m_pendingCameraInterrupt.HasValue && camera != null)
			{
				CloseCamera(m_pendingCameraInterrupt);
				return;
			}
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
			if (tactics != null && camera != null && !IsLookAt())
			{
				float f = tactics.inputProvider.MyGetAxisValue(0);
				float f2 = tactics.inputProvider.MyGetAxisValue(1);
				if (Mathf.Abs(f) > 0.5f || Mathf.Abs(f2) > 0.5f)
				{
					CloseCamera();
				}
			}
		}
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		for (int i = 0; i < m_hiddenUnits.Count; i++)
		{
			if (EntityManager.GetEntity(m_hiddenUnits.get_Item(i))?.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
			{
				aliveEntity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
			}
		}
		m_hiddenUnits.Clear();
		EndTimeline();
	}

	public override void OnReset()
	{
		EndTimeline();
		base.OnReset();
		m_skill = null;
	}

	private void EndTimeline()
	{
		SetArenaAudioTimelineState(active: false);
		TryClearTokenSource(m_playableDirector);
		ITimeline playableDirector = m_playableDirector;
		m_playableDirector = null;
		m_isStart = false;
		CloseCamera();
		if (playableDirector?.gameObject != null)
		{
			playableDirector.ForceFree();
		}
	}

	private void SetArenaAudioTimelineState(bool active)
	{
		if (m_ArenaAudioTimelineStateActive != active)
		{
			m_ArenaAudioTimelineStateActive = active;
			if (active)
			{
				KiboDuelAPI.EnterKiboArenaAudioState(EKiboArenaAudioState.Timeline, this);
			}
			else
			{
				KiboDuelAPI.ExitKiboArenaAudioState(EKiboArenaAudioState.Timeline, this);
			}
		}
	}

	private bool IsLookAt()
	{
		return EntityManager.GetEntity(m_lookAt)?.entity is AliveEntity;
	}

	private void CloseCamera(BlendDefinitionCustom? requestedBlend = null)
	{
		if (camera == null || camera.cameraTacticsId != m_CameraTacticsId)
		{
			ClearCameraInterrupt();
			return;
		}
		SkillTimelineCameraTacticsManager skillTimelineCameraTacticsManager = camera;
		ClearCameraInterrupt();
		EntityHandle entity = EntityManager.GetEntity(m_lookAt);
		int num;
		float num2;
		if (!requestedBlend.HasValue)
		{
			num = (IsLookAt() ? 1 : 0);
			if (num != 0)
			{
				num2 = BattleConfigManager.Data.skillTimelineFadeOutToLookAtTime * 0.001f;
				goto IL_0072;
			}
		}
		else
		{
			num = 0;
		}
		num2 = BattleConfigManager.Data.skillTimelineFadeOutTime * 0.001f;
		goto IL_0072;
		IL_0072:
		float time = num2;
		AnimationCurve customCurve = ((num != 0) ? m_skillTimelineFadeOutToLookAtCurve : m_skillTimelineFadeOutCurve);
		CinemachineVirtualCameraBase.BlendHint blendType = ((num != 0) ? CinemachineVirtualCameraBase.BlendHint.ScreenSpaceAimWhenTargetsDiffer : CinemachineVirtualCameraBase.BlendHint.None);
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		if (num != 0)
		{
			(CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager).RequestRestoreLookAtCamera(entity, m_skillTimelineFadeOutToLookAtCurve, BattleConfigManager.Data.skillTimelineFadeOutToLookAtTime * 0.001f, needTransformForce: true, updateForce: true);
		}
		if (m_unit.GetEntity<AliveEntity>().data.characterControlProperty.IsInWater())
		{
			skillTimelineCameraTacticsManager.cineMachineCamera.ForceCameraPosition(CameraManager.mainCamera.transform.position, CameraManager.mainCamera.transform.rotation);
		}
		else if (!requestedBlend.HasValue)
		{
			tactics.cineMachineCamera.ForceCameraPosition(skillTimelineCameraTacticsManager.cineMachineCamera.transform.position, skillTimelineCameraTacticsManager.cineMachineCamera.transform.rotation);
		}
		skillTimelineCameraTacticsManager.blendDefinitionCustom = requestedBlend ?? new BlendDefinitionCustom
		{
			m_Style = CinemachineBlendDefinition.Style.Custom,
			m_Time = time,
			m_CustomCurve = customCurve,
			IsValid = true
		};
		skillTimelineCameraTacticsManager.blendHintDefinitionCustom = new BlendHintDefinitionCustom
		{
			inheritPosition = !requestedBlend.HasValue,
			blendType = blendType,
			IsValid = true
		};
		skillTimelineCameraTacticsManager.SetEnabled(isEnable: false);
		tactics?.inputProvider?.SetEnable(enable: true);
		skillTimelineCameraTacticsManager.SetTimeline(null);
	}

	public void ResetTime(int frame)
	{
		m_time -= (float)frame * TimeManager.fixedDeltaTime;
	}
}
