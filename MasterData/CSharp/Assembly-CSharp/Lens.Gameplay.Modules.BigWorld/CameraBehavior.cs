using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Play;
using Cinemachine;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class CameraBehavior : SkillBehaviorBase
{
	private ECameraBehaviorType m_cameraBehaviorType;

	private ConfigCameraBehaviorData m_data;

	private bool m_start;

	private int m_leftFrame;

	private ISkillBehavior _skillBehaviorImplementation;

	private List<bool> m_changeState = new List<bool>();

	private NewCameraTacticsBase m_battleCamera;

	private int m_battleCameraTacticsId;

	private int m_currentIndex;

	private int m_currentFrame;

	private ConfigCameraBehaviorChangeData m_changeData;

	private AliveEntity m_aliveEntity;

	private int m_lookAtEntityId = -1;

	private List<int> m_interruptSkillTimelineFrames = new List<int>();

	private int m_interruptSkillTimelineFrameCursor;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "CameraBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_aliveEntity = unit.entity as AliveEntity;
		m_data = data.ReadAs<ConfigCameraBehaviorData>();
		m_cameraBehaviorType = m_data.cameraBehaviorType;
		m_changeState.Clear();
		for (int i = 0; i < m_data.cameraBehaviorChangeDatas.Count; i++)
		{
			m_changeState.Add(item: false);
		}
		m_changeData = m_data.cameraBehaviorChangeDatas[0];
	}

	public override void Start()
	{
		base.Start();
		ResetTimelineCameraInterruptSchedule();
		m_start = false;
		m_currentFrame = startFrame;
		for (int i = 0; i < m_changeState.Count; i++)
		{
			m_changeState.set_Item(i, false);
		}
		if (m_cameraBehaviorType == ECameraBehaviorType.Reset)
		{
			if (CameraManager.huizhengFinalIgnore || EntityManager.ControllingEntity.entity.data.lockTarget == null || CameraManager.IsCurrentCamera(ECameraType.LookAt))
			{
				return;
			}
			m_battleCamera = CameraManager.CreateTactics<NewBigWorldCameraTacticsManager>(ECameraType.NewWorld);
			m_battleCameraTacticsId = m_battleCamera.cameraTacticsId;
			m_start = true;
			m_battleCamera.ResetAllBehavior(m_changeData.animationCurve.ToMyCurve(), (float)m_changeData.intParam1 * 0.001f, unscaleTime: false);
			PlayDisStart();
			PlayRestRotateX();
			PlayRestRotateY();
		}
		else if (m_cameraBehaviorType == ECameraBehaviorType.Parameters)
		{
			m_start = true;
			if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
			{
				if (m_data.ignoreLookAt)
				{
					m_battleCamera = CameraManager.CreateTactics<NewBigWorldCameraTacticsManager>(ECameraType.NewWorld);
					if (CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager)
					{
						m_lookAtEntityId = lookAtCameraTacticsManager.lookAtTarget;
						lookAtCameraTacticsManager.EndLookAtCamera(m_data.cameraBehaviorChangeDatas[0].animationCurve.ChangeToAnimationCurve(), (float)m_data.cameraBehaviorChangeDatas[0].intParam1 * 0.001f);
					}
				}
				else
				{
					m_battleCamera = CameraManager.GetTactics(ECameraType.LookAt);
				}
			}
			else if (CameraManager.IsCurrentCamera(ECameraType.Rider))
			{
				m_battleCamera = CameraManager.CreateTactics<RiderCameraTacticsManager>(ECameraType.Rider);
			}
			else
			{
				m_battleCamera = CameraManager.CreateTactics<NewBigWorldCameraTacticsManager>(ECameraType.NewWorld);
			}
			m_battleCameraTacticsId = m_battleCamera.cameraTacticsId;
			m_battleCamera.ResetAllBehavior(m_changeData.animationCurve.ToMyCurve(), (float)m_changeData.intParam1 * 0.001f, unscaleTime: false);
			OperateParameters(0, isStart: true);
		}
		else if (m_cameraBehaviorType == ECameraBehaviorType.BossParameters)
		{
			if (CameraManager.bossParametersFinalIgnore)
			{
				return;
			}
			if (!m_changeData.boolParam5)
			{
				m_battleCamera = CameraManager.CreateTactics<BossBigCourageCameraTacticsManager>(ECameraType.BossBigCourage);
				m_battleCameraTacticsId = m_battleCamera.cameraTacticsId;
				m_battleCamera.blendDefinitionCustom = new BlendDefinitionCustom
				{
					IsValid = true,
					m_Style = CinemachineBlendDefinition.Style.Custom,
					m_Time = BattleConfigManager.Data.lookAtCameraFadeOutTime * 0.001f,
					m_CustomCurve = BattleConfigManager.Data.lookAtCameraFadeOutCurve.ChangeToAnimationCurve()
				};
				m_battleCamera.blendHintDefinitionCustom = new BlendHintDefinitionCustom
				{
					IsValid = true,
					blendType = CinemachineVirtualCameraBase.BlendHint.ScreenSpaceAimWhenTargetsDiffer,
					inheritPosition = true
				};
				if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
				{
					CameraManager.CopyCameraParam(ECameraType.LookAt, ECameraType.BossBigCourage, onlyPov: false, copyDefaultParam: true, copyPosition: false, useDefaultParamFov: true);
				}
				else
				{
					CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.BossBigCourage, onlyPov: false, copyDefaultParam: true, copyPosition: false, useDefaultParamFov: true);
				}
				TimerMgr.instance.Stop(BossBigCourageCameraTacticsManager.bossBigCourageDisableCallIndex, executeImmediately: true);
				m_battleCamera.SetEnabled(isEnable: true);
			}
			else
			{
				m_battleCamera = CameraManager.CreateTactics<LookAtBossBigCourageTacticsManager>(ECameraType.LookAtBossBigCourage);
				if (CameraManager.IsCurrentCamera(ECameraType.LookAt))
				{
					CameraManager.CopyCameraParam(ECameraType.LookAt, ECameraType.LookAtBossBigCourage, onlyPov: false, copyDefaultParam: true, copyPosition: false, useDefaultParamFov: true);
				}
				else
				{
					CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.LookAtBossBigCourage, onlyPov: false, copyDefaultParam: true, copyPosition: false, useDefaultParamFov: true);
				}
				TimerMgr.instance.Stop(BossBigCourageCameraTacticsManager.bossBigCourageDisableCallIndex, executeImmediately: true);
				(m_battleCamera as LookAtBossBigCourageTacticsManager)?.LockEntityChange(m_aliveEntity.data.entityId, m_changeData.intParam1);
				m_battleCameraTacticsId = m_battleCamera.cameraTacticsId;
			}
			m_start = true;
			m_battleCamera.ResetAllBehavior(m_changeData.animationCurve.ToMyCurve(), (float)m_changeData.intParam1 * 0.001f, unscaleTime: false);
			OperateBossParameters(m_changeData, isStart: true);
		}
		if (m_start && m_data.interruptSkillTimeline)
		{
			ResetTimelineCameraInterruptSchedule(enabled: true, m_data.interruptSkillTimelineFrames);
			ProcessInterruptFrames(startFrame);
		}
	}

	private void ResetTimelineCameraInterruptSchedule(bool enabled = false, IReadOnlyList<int> frames = null)
	{
		m_interruptSkillTimelineFrames.Clear();
		m_interruptSkillTimelineFrameCursor = 0;
		if (!enabled || frames == null)
		{
			return;
		}
		for (int i = 0; i < frames.Count; i++)
		{
			if (frames.get_Item(i) >= 0)
			{
				m_interruptSkillTimelineFrames.Add(frames.get_Item(i));
			}
		}
		m_interruptSkillTimelineFrames.Sort();
		for (int num = m_interruptSkillTimelineFrames.Count - 1; num > 0; num--)
		{
			if (m_interruptSkillTimelineFrames.get_Item(num) == m_interruptSkillTimelineFrames.get_Item(num - 1))
			{
				m_interruptSkillTimelineFrames.RemoveAt(num);
			}
		}
	}

	private void ProcessInterruptFrames(int frame)
	{
		m_currentFrame = frame;
		int num = frame - startFrame;
		while (m_interruptSkillTimelineFrameCursor < m_interruptSkillTimelineFrames.Count && m_interruptSkillTimelineFrames.get_Item(m_interruptSkillTimelineFrameCursor) <= num)
		{
			m_interruptSkillTimelineFrameCursor++;
			RequestTimelineCameraInterrupt();
		}
	}

	private void RequestTimelineCameraInterrupt()
	{
		SkillTimelineData.ESkillTimelineTag interruptSkillTimelineTags = m_data.interruptSkillTimelineTags;
		if (interruptSkillTimelineTags != SkillTimelineData.ESkillTimelineTag.None)
		{
			SkillTimelineBehavior.RaiseCameraInterrupt(interruptSkillTimelineTags, new BlendDefinitionCustom
			{
				IsValid = true,
				m_Style = CinemachineBlendDefinition.Style.Custom,
				m_Time = (float)m_changeData.intParam1 * 0.001f,
				m_CustomCurve = m_changeData.animationCurve.ChangeToAnimationCurve()
			});
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (m_aliveEntity.data.GetBackgroundState() != EEntityBackgroundState.Controlling)
		{
			ResetTimelineCameraInterruptSchedule();
			End();
			return;
		}
		ProcessInterruptFrames(frame);
		if (m_cameraBehaviorType != ECameraBehaviorType.Parameters)
		{
			return;
		}
		int num = frame - ((ISkillBehavior)this).startFrame;
		for (int i = 1; i < m_data.cameraBehaviorChangeDatas.Count; i++)
		{
			if (!m_changeState.get_Item(i) && num >= m_data.cameraBehaviorChangeDatas[i].frame)
			{
				OperateParameters(i - 1, isStart: false);
				OperateParameters(i, isStart: true);
				break;
			}
		}
	}

	public override void End()
	{
		if (m_start && subSkillPlayer != null && subSkillPlayer.GetCurrentFrame() >= endFrame)
		{
			ProcessInterruptFrames(endFrame);
		}
		ResetTimelineCameraInterruptSchedule();
		base.End();
		if (!m_start)
		{
			return;
		}
		bool flag = ((ISkillBehavior)this).endFrame - m_currentFrame > 0;
		if (m_cameraBehaviorType == ECameraBehaviorType.Parameters)
		{
			OperateParameters(m_currentIndex, isStart: false, flag);
			EntityHandle entity = EntityManager.GetEntity(m_lookAtEntityId);
			if (entity != null)
			{
				LookAtCameraTacticsManager.SetForbidLockLook(forbid: false, closeLookAt: false);
				if (CameraManager.GetTactics(ECameraType.LookAt) is LookAtCameraTacticsManager lookAtCameraTacticsManager)
				{
					lookAtCameraTacticsManager.StartLookAtCamera(entity, m_data.cameraBehaviorChangeDatas[m_currentIndex].animationCurve2.ChangeToAnimationCurve(), (float)m_data.cameraBehaviorChangeDatas[m_currentIndex].intParam2 * 0.001f, needTransformForce: true);
					m_lookAtEntityId = -1;
				}
			}
		}
		else if (m_cameraBehaviorType == ECameraBehaviorType.BossParameters && ((m_changeData.intParam3 == -1) | flag))
		{
			OperateBossParameters(m_changeData, isStart: false, flag);
		}
	}

	public override void OnReset()
	{
		ResetTimelineCameraInterruptSchedule();
		m_aliveEntity = null;
		base.OnReset();
		TimerMgr.instance.Stop(BossBigCourageCameraTacticsManager.bossBigCourageDisableCallIndex, executeImmediately: true);
		m_battleCameraTacticsId = -1;
	}

	private void OperateParameters(int i, bool isStart, bool isInterrupt = false)
	{
		if (m_battleCamera == null || m_battleCameraTacticsId != m_battleCamera.cameraTacticsId)
		{
			return;
		}
		if (isStart)
		{
			m_currentIndex = i;
		}
		m_changeState.set_Item(i, isStart);
		ConfigCameraBehaviorChangeData configCameraBehaviorChangeData = m_data.cameraBehaviorChangeDatas[i];
		float num = 0f;
		MyCurve myCurve = null;
		if (!isInterrupt)
		{
			num = (isStart ? ((float)configCameraBehaviorChangeData.intParam1 * 0.001f) : ((float)configCameraBehaviorChangeData.intParam2 * 0.001f));
			myCurve = (isStart ? configCameraBehaviorChangeData.animationCurve.ToMyCurve() : configCameraBehaviorChangeData.animationCurve2.ToMyCurve());
		}
		else
		{
			num = (float)BattleConfigManager.Data.interruptResetTime * 0.001f;
			myCurve = BattleConfigManager.Data.interruptResetCurve;
		}
		CinemachinePOV pOV = m_battleCamera.GetPOV();
		if (pOV != null)
		{
			pOV.m_VerticalAxis.m_InputAxisValue = 0f;
			pOV.m_HorizontalAxis.m_InputAxisValue = 0f;
		}
		float target = (isStart ? (m_battleCamera.DefaultDis + configCameraBehaviorChangeData.floatParam1) : m_battleCamera.DefaultDis);
		m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, target, myCurve, num, unscaleTime: false);
		if (configCameraBehaviorChangeData.boolParam1)
		{
			Vector3 defaultOffset = default;
			if (isStart)
			{
				Vector3 vector = configCameraBehaviorChangeData.vecParam1.ToVector3();
				Vector3 trackedObjectOffset = m_battleCamera.transposer.m_TrackedObjectOffset;
				defaultOffset.x = (configCameraBehaviorChangeData.boolParam10 ? (trackedObjectOffset.x + vector.x) : vector.x);
				defaultOffset.y = (configCameraBehaviorChangeData.boolParam11 ? (trackedObjectOffset.y + vector.y) : vector.y);
				defaultOffset.z = (configCameraBehaviorChangeData.boolParam12 ? (trackedObjectOffset.z + vector.z) : vector.z);
			}
			else
			{
				defaultOffset = m_battleCamera.DefaultOffset;
			}
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: true, defaultOffset, myCurve, num, unscaleTime: false);
		}
		if (configCameraBehaviorChangeData.boolParam2)
		{
			Vector3 target2 = (isStart ? configCameraBehaviorChangeData.vecParam2.ToVector3() : m_battleCamera.DefaultDamping);
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDamping, isAbsolute: true, target2, myCurve, num, unscaleTime: false);
		}
		if (configCameraBehaviorChangeData.boolParam3 & isStart)
		{
			float num2 = configCameraBehaviorChangeData.floatParam2;
			if ((configCameraBehaviorChangeData.rotateXType == ERotateType.RelativeAbsolute || configCameraBehaviorChangeData.rotateXType == ERotateType.RelativeDisAbsolute) && EntityManager.ControllingEntity != null)
			{
				num2 += EntityManager.ControllingEntity.entity.transform.rotation.eulerAngles.y;
			}
			bool isAbsolute = configCameraBehaviorChangeData.rotateXType == ERotateType.Absolute || configCameraBehaviorChangeData.rotateXType == ERotateType.RelativeAbsolute;
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute, num2, myCurve, num, unscaleTime: false);
		}
		if (configCameraBehaviorChangeData.boolParam6 & isStart)
		{
			float floatParam = configCameraBehaviorChangeData.floatParam3;
			bool isAbsolute2 = configCameraBehaviorChangeData.rotateYType == ERotateType.Absolute || configCameraBehaviorChangeData.rotateXType == ERotateType.RelativeAbsolute;
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute2, floatParam, myCurve, num, unscaleTime: false);
		}
		if ((configCameraBehaviorChangeData.boolParam13 & isStart) && m_aliveEntity.data.lockTarget != null)
		{
			RelativeTransform transform = m_aliveEntity.data.lockTarget.entity.transform;
			Vector3 vector2 = ((m_battleCamera.cineMachineCamera != null && m_battleCamera.cineMachineCamera.Follow != null) ? (m_battleCamera.cineMachineCamera.Follow.position + m_battleCamera.transposer.m_TrackedObjectOffset.y * Vector3.up) : m_aliveEntity.data.transform.position);
			Vector3 forward = transform.TransformPoint(configCameraBehaviorChangeData.vecParam3.ToVector3()) + Quaternion.LookRotation(transform.position - vector2, Vector3.up).normalized * configCameraBehaviorChangeData.vecParam4.ToVector3() - vector2;
			if (forward.sqrMagnitude > 0.0001f)
			{
				forward.Normalize();
				Vector3 eulerAngles = Quaternion.LookRotation(forward, Vector3.up).eulerAngles;
				float y = eulerAngles.y;
				m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, y, myCurve, num, unscaleTime: false);
				if (!configCameraBehaviorChangeData.boolParam14)
				{
					float num3 = eulerAngles.x;
					if (num3 > 180f)
					{
						num3 -= 360f;
					}
					CinemachinePOV pOV2 = m_battleCamera.GetPOV();
					if (pOV2 != null)
					{
						float num4 = pOV2.m_VerticalAxis.m_MinValue;
						float num5 = pOV2.m_VerticalAxis.m_MaxValue;
						if (configCameraBehaviorChangeData.boolParam15)
						{
							num4 = Mathf.Max(num4, configCameraBehaviorChangeData.floatParam10);
							num5 = Mathf.Min(num5, configCameraBehaviorChangeData.floatParam11);
						}
						num3 = Mathf.Clamp(num3, num4, num5);
					}
					m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, num3, myCurve, num, unscaleTime: false);
				}
			}
		}
		if (configCameraBehaviorChangeData.boolParam4)
		{
			float target3 = (isStart ? configCameraBehaviorChangeData.floatParam4 : m_battleCamera.DefaultDutch);
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDutch, isAbsolute: true, target3, myCurve, num, unscaleTime: false);
		}
		if (configCameraBehaviorChangeData.boolParam5)
		{
			float target4 = (isStart ? (m_battleCamera.DefaultFOV + configCameraBehaviorChangeData.floatParam5) : m_battleCamera.DefaultFOV);
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, target4, myCurve, num, unscaleTime: false);
		}
		if (configCameraBehaviorChangeData.boolParam8)
		{
			float target5 = (isStart ? configCameraBehaviorChangeData.floatParam8 : m_battleCamera.DefaultScreenX);
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EScreenX, isAbsolute: true, target5, myCurve, num, unscaleTime: false);
			float target6 = (isStart ? configCameraBehaviorChangeData.floatParam9 : m_battleCamera.DefaultScreenY);
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EScreenY, isAbsolute: true, target6, myCurve, num, unscaleTime: false);
		}
	}

	private void OperateBossParameters(ConfigCameraBehaviorChangeData data, bool isStart, bool isInterrupt = false)
	{
		if (m_battleCamera == null || m_battleCameraTacticsId != m_battleCamera.cameraTacticsId)
		{
			return;
		}
		float num = 0f;
		MyCurve myCurve = null;
		num = (isStart ? ((float)data.intParam1 * 0.001f) : ((float)data.intParam2 * 0.001f));
		myCurve = (isStart ? data.animationCurve.ToMyCurve() : data.animationCurve2.ToMyCurve());
		CinemachinePOV pOV = m_battleCamera.GetPOV();
		if (pOV != null)
		{
			pOV.m_VerticalAxis.m_InputAxisValue = 0f;
			pOV.m_HorizontalAxis.m_InputAxisValue = 0f;
		}
		float target = (isStart ? (m_battleCamera.DefaultDis + m_changeData.floatParam1) : m_battleCamera.DefaultDis);
		m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, target, myCurve, num, unscaleTime: false);
		if (data.boolParam2 && m_battleCamera.cameraType != ECameraType.LookAtBossBigCourage)
		{
			Vector3 defaultOffset = default;
			if (isStart)
			{
				Vector3 vector = data.vecParam1.ToVector3();
				Vector3 trackedObjectOffset = m_battleCamera.transposer.m_TrackedObjectOffset;
				defaultOffset.x = (data.boolParam10 ? (trackedObjectOffset.x + vector.x) : vector.x);
				defaultOffset.y = (data.boolParam11 ? (trackedObjectOffset.y + vector.y) : vector.y);
				defaultOffset.z = (data.boolParam12 ? (trackedObjectOffset.z + vector.z) : vector.z);
			}
			else
			{
				defaultOffset = m_battleCamera.DefaultOffset;
			}
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: true, defaultOffset, myCurve, num, unscaleTime: false);
		}
		if (!data.boolParam5)
		{
			if (data.boolParam7)
			{
				float target2 = (isStart ? data.floatParam5 : m_battleCamera.DefaultHorizontalMaxSpeed);
				m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EHorizontalSpeed, isAbsolute: true, target2, myCurve, num, unscaleTime: false);
			}
			if (data.boolParam8)
			{
				float target3 = (isStart ? data.floatParam6 : m_battleCamera.DefaultVerticalMaxSpeed);
				m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EVerticalSpeed, isAbsolute: true, target3, myCurve, num, unscaleTime: false);
			}
		}
		if (data.boolParam3)
		{
			if (m_battleCamera.cameraType != ECameraType.LookAtBossBigCourage)
			{
				float target4 = (isStart ? data.floatParam2 : m_battleCamera.DefaultMaxY);
				m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EVerticalUpperLimit, isAbsolute: true, target4, myCurve, num, unscaleTime: false);
				float target5 = (isStart ? data.floatParam3 : m_battleCamera.DefaultMinY);
				m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EVerticalLowerLimit, isAbsolute: true, target5, myCurve, num, unscaleTime: false);
			}
			else
			{
				LookAtBossBigCourageTacticsManager lookAtBossBigCourageTacticsManager = m_battleCamera as LookAtBossBigCourageTacticsManager;
				lookAtBossBigCourageTacticsManager.lookAtComponent.blendTime = num;
				if (isStart)
				{
					lookAtBossBigCourageTacticsManager.lookAtComponent.m_MinLimitVAngel = data.floatParam3;
					lookAtBossBigCourageTacticsManager.lookAtComponent.m_MaxLimitVAngel = data.floatParam2;
				}
				else
				{
					lookAtBossBigCourageTacticsManager.lookAtComponent.m_MinLimitVAngel = 0f;
					lookAtBossBigCourageTacticsManager.lookAtComponent.m_MaxLimitVAngel = 0f;
				}
			}
		}
		if (data.boolParam4)
		{
			float target6 = (isStart ? (m_battleCamera.DefaultFOV + data.floatParam4) : m_battleCamera.DefaultFOV);
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, target6, myCurve, num, unscaleTime: false);
		}
		int intParam = data.intParam3;
		if (isStart)
		{
			if (intParam != -1)
			{
				TimerMgr.instance.Once((float d) =>
				{
					OperateBossParameters(data, isStart: false);
				}, (float)intParam * 0.001f);
			}
		}
		else if (m_battleCamera is LookAtBossBigCourageTacticsManager lookAtBossBigCourageTacticsManager2)
		{
			CameraManager.CopyCameraParam(m_battleCamera.cameraType, ECameraType.NewWorld, onlyPov: true, copyDefaultParam: false);
			lookAtBossBigCourageTacticsManager2.EndLookAtCamera(num, force: true);
		}
		else
		{
			BossBigCourageCameraTacticsManager.bossBigCourageDisableCallIndex = TimerMgr.instance.Once(BossBigCourageDisable, num);
		}
	}

	private void BossBigCourageDisable(float d)
	{
		BossBigCourageCameraTacticsManager.bossBigCourageDisableCallIndex = -1;
		if (m_battleCamera != null && m_battleCameraTacticsId == m_battleCamera.cameraTacticsId)
		{
			CameraManager.CopyCameraParam(m_battleCamera.cameraType, ECameraType.NewWorld, onlyPov: true, copyDefaultParam: false);
			if (m_battleCamera is LookAtBossBigCourageTacticsManager lookAtBossBigCourageTacticsManager)
			{
				lookAtBossBigCourageTacticsManager.EndLookAtCamera((float)m_changeData.intParam2 * 0.001f);
			}
			else
			{
				m_battleCamera.SetEnabled(isEnable: false);
			}
		}
	}

	private void PlayDisStart()
	{
		if (m_battleCamera != null && m_changeData.boolParam1)
		{
			m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, m_battleCamera.DefaultDis + m_changeData.floatParam1, m_changeData.animationCurve.ToMyCurve(), (float)m_changeData.intParam1 * 0.001f, unscaleTime: false);
		}
	}

	private void PlayRestRotateX()
	{
		if (m_battleCamera == null || !m_changeData.boolParam2)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return;
		}
		float y = controllingEntity.entity.data.transform.rotation.eulerAngles.y;
		float floatParam = m_changeData.floatParam3;
		float floatParam2 = m_changeData.floatParam4;
		float num = m_battleCamera.pov.m_HorizontalAxis.Value - y;
		if (num < -180f)
		{
			num += 360f;
		}
		if (num > 180f)
		{
			num -= 360f;
		}
		float num2 = 0f;
		if (num > floatParam2)
		{
			num2 = floatParam2;
		}
		else
		{
			if (!(num < floatParam))
			{
				return;
			}
			num2 = floatParam;
		}
		num2 += y;
		m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, num2, m_changeData.animationCurve.ToMyCurve(), (float)m_changeData.intParam1 * 0.001f, unscaleTime: false);
	}

	private void PlayRestRotateY()
	{
		if (m_battleCamera == null || !m_changeData.boolParam3)
		{
			return;
		}
		float floatParam = m_changeData.floatParam5;
		float floatParam2 = m_changeData.floatParam6;
		float value = m_battleCamera.pov.m_VerticalAxis.Value;
		float num = 0f;
		if (value > floatParam)
		{
			num = floatParam;
		}
		else
		{
			if (!(value < floatParam2))
			{
				return;
			}
			num = floatParam2;
		}
		m_battleCamera.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, num, m_changeData.animationCurve.ToMyCurve(), (float)m_changeData.intParam1 * 0.001f, unscaleTime: false);
	}
}
