using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.GlobalDefine;
using Gameplay.Modules.BigWorld;
using Gameplay.Modules.BigWorld.Core.Effect;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectBehavior : SkillBehaviorBase
{
	private const string COUNTER_EFFECT_NAME = "pre_boss_attackhint_1";

	private EntityHandle m_entity;

	private EffectPool.EffectHandleRef m_effectHandleRef;

	private int m_duration;

	private ConfigEffectBehaviorData m_data;

	private bool m_freezeRotX;

	private bool m_freezeRotY;

	private bool m_freezeRotZ;

	private bool m_exitEffect;

	private EffectType m_effectType;

	private bool m_start;

	private int m_startFrame;

	private EEffectBindTarget m_effectBindTarget;

	private bool timelineEffect;

	private Vector3 m_scale;

	private ConfigElementEffect m_effectConfig;

	private bool m_onGround;

	private AliveData m_entityData;

	private ISkillBehavior _skillBehaviorImplementation;

	private bool m_isFirstFrame = true;

	private bool manualUpdate = true;

	private float m_onGroundMaxHeight;

	private float m_onGroundMinHeight;

	private int m_createFrame;

	private float m_playSpeedRatio;

	private bool m_verticalFollowTarget;

	private float m_verticalAngleUpLimit;

	private float m_verticalAngleDownLimit;

	private Quaternion m_verticalTargetOffsetRotation;

	private bool m_useRaycast;

	private Vector3 m_raycastLaunchOffset;

	private Quaternion m_raycastLaunchRotation;

	private ELayerBit m_raycastLayerMask;

	private RaycastHit[] m_raycastHitBuffer;

	private float m_raycastMaxDistance;

	private float m_raycastMinDistance;

	private EffectStateSwitcher m_stateSwitcher;

	private float m_cachedKiboScale = 1f;

	private bool m_hasCachedKiboScale;

	private int m_curFrame;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "EffectBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_entity = unit;
		m_entityData = m_entity.GetEntity<AliveEntity>().data;
		m_data = data.ReadAs<ConfigEffectBehaviorData>();
		m_effectType = EffectType.Normal;
		m_start = false;
		string path = m_data.effect.GetPath();
		if (path == null)
		{
			MJLog.LogError("技能{0}的特效路径为空", ((ISkillBehavior)this).skillId);
		}
		m_exitEffect = m_data.exitEffect;
		m_effectType = m_data.effectType;
		m_effectBindTarget = m_data.effectBindTarget;
		m_startFrame = m_data.effectStartFrame;
		m_effectConfig = m_data.effect;
		m_scale = m_data.effectScale;
		if (SkillUtility.IsKiboNestCoopScaleChange(skillId, out var scale, m_entity))
		{
			m_scale *= scale;
			m_cachedKiboScale = scale;
			m_hasCachedKiboScale = true;
		}
		timelineEffect = m_data.timelineEffect;
		m_effectConfig.overridePath = path;
		m_duration = m_data.effect.overrideDuration;
		if (m_duration == 0)
		{
			m_duration = -1;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(m_data.effect.mediaPackName);
		if (mediaPack == null)
		{
			MJLog.LogError("技能{0}|特效包:{1} MediaPack表中不存在", ((ISkillBehavior)this).skillId, m_data.effect.mediaPackName);
		}
		else if (mediaPack.vfxTime > 0)
		{
			m_duration = -1;
			((ISkillBehavior)this).endFrame = ((ISkillBehavior)this).startFrame + Mathf.FloorToInt((float)mediaPack.vfxTime * 60f / 1000f);
		}
		manualUpdate = !Macro.EFFECT_AUTO_PLAY_OPTIMIZATION && !m_data.autoUpdate;
		m_onGround = m_data.onGround;
		m_onGroundMaxHeight = m_data.onGroundMaxHeight;
		m_onGroundMinHeight = m_data.onGroundMinHeight;
		m_playSpeedRatio = ((m_data.playSpeedRatio > 0f) ? m_data.playSpeedRatio : 1f);
		m_useRaycast = m_data.useRaycast;
		m_raycastLaunchOffset = m_data.raycastLaunchOffset;
		m_raycastLaunchRotation = Quaternion.Euler(m_data.raycastLaunchEuler.x, m_data.raycastLaunchEuler.y, m_data.raycastLaunchEuler.z);
		m_raycastLayerMask = m_data.raycastLayerMask;
		m_raycastMaxDistance = m_data.raycastMaxDistance;
		m_raycastMinDistance = m_data.raycastMinDistance;
		m_verticalFollowTarget = m_data.verticalFollowTarget;
		m_verticalAngleUpLimit = m_data.verticalAngleUpLimit;
		m_verticalAngleDownLimit = m_data.verticalAngleDownLimit;
		m_verticalTargetOffsetRotation = Quaternion.identity;
		m_stateSwitcher = null;
	}

	public override void Start()
	{
		base.Start();
		m_isFirstFrame = true;
		if (m_effectHandleRef.IsValid())
		{
			return;
		}
		m_stateSwitcher = null;
		string path = m_effectConfig.GetPath();
		if (string.IsNullOrEmpty(path) || (BattleManager.IsInKiBoBattle() && m_effectConfig.mediaPackName == "pre_common_pet_kinsattack_time"))
		{
			return;
		}
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = EffectManager.GetEffectId();
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill, skillId);
		UpdateVerticalTargetOffsetRotation();
		effectTransmitArgs.offset = GetEffectOffset();
		effectTransmitArgs.euler = GetEffectEuler();
		effectTransmitArgs.bindPoint = m_effectConfig.bindPoint;
		effectTransmitArgs.bindType = (EEffectBindType)m_effectConfig.effectBindType;
		effectTransmitArgs.bindScaleType = (EEffectScaleType)m_effectConfig.effectScaleType;
		effectTransmitArgs.duration = m_duration;
		effectTransmitArgs.path = path;
		effectTransmitArgs.resourceId = path.GetHashCode();
		effectTransmitArgs.freezeRotX = m_effectConfig.freezeRotX;
		effectTransmitArgs.freezeRotY = m_effectConfig.freezeRotY;
		effectTransmitArgs.freezeRotZ = m_effectConfig.freezeRotZ;
		effectTransmitArgs.effectType = m_effectType;
		effectTransmitArgs.scale = m_scale;
		effectTransmitArgs.ignoreEntityFade = m_data.ignoreEntityFade;
		effectTransmitArgs.startFrame = m_startFrame;
		effectTransmitArgs.bindTarget = m_effectBindTarget;
		effectTransmitArgs.mediaPackName = m_effectConfig.mediaPackName;
		if (!string.IsNullOrEmpty(m_effectConfig.audioPackName))
		{
			effectTransmitArgs.overrideAudio = true;
			effectTransmitArgs.audioPackName = m_effectConfig.audioPackName;
		}
		effectTransmitArgs.manualUpdate = manualUpdate;
		effectTransmitArgs.rotateType = m_effectConfig.rotateType;
		try
		{
			effectTransmitArgs.skillId = ((ISkillBehavior)this).skillId;
			effectTransmitArgs.curSkillFrame = m_data.startFrame;
		}
		catch (Exception)
		{
		}
		bool flag = timelineEffect;
		if (EntityManager.ControllingEntity == null || m_entity.GetEntity<AliveEntity>().data.entityId != EntityManager.ControllingEntity.entity.data.entityId)
		{
			flag = false;
		}
		m_createFrame = startFrame;
		m_curFrame = m_createFrame;
		effectTransmitArgs.timelineEffect = flag;
		effectTransmitArgs.onEffectCreated = OnEffectCreated;
		effectTransmitArgs.playSpeedRatio = m_playSpeedRatio;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		m_effectHandleRef = effectTransmitArgs.effectHandleRef;
	}

	private void OnEffectCreated(IEffect effect)
	{
		if (m_effectConfig.effectScaleType != 1 && effect.transform.parent != null)
		{
			Transform parent = effect.transform.parent;
			effect.transform.localScale = parent.localScale.x / parent.lossyScale.x * m_scale;
		}
		if (m_data.setTarget)
		{
			Transform transform = m_entity.GetEntity<AliveEntity>().model.GetTransform(m_effectConfig.bindPoint);
			if ((object)transform != null)
			{
				effect.SetTarget(transform);
			}
		}
		EffectControl effectControl = effect as EffectControl;
		if (m_useRaycast && effectControl != null)
		{
			if (m_stateSwitcher == null)
			{
				m_stateSwitcher = effectControl.gameObject.GetComponent<EffectStateSwitcher>();
			}
			PerformRaycast();
		}
		if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
		{
			int num = m_curFrame - m_createFrame;
			if (num > 0)
			{
				effect.Play(((m_startFrame > 0) ? m_startFrame : 0) + num);
				effect.Agent.ReplayProperties();
				effect.RefreshParticlePlaybackSpeed();
			}
		}
		else if (manualUpdate && effectControl != null)
		{
			int num2 = m_curFrame - m_createFrame;
			int num3 = 0;
			if (m_startFrame > 0)
			{
				num3 = m_startFrame + num2;
			}
			else if (num2 > 0)
			{
				num3 = num2;
			}
			if (num3 > 0)
			{
				PrepareAnimatorCatchUp(effectControl, effect.playSpeed);
				effect.Evaluate((float)num3 * TimeManager.fixedDeltaTime, restart: true, restartAnim: true, !Macro.EFFECT_SIMULATE_OPTIMIZATION);
				effect.Agent.ReplayProperties();
				effect.RefreshParticlePlaybackSpeed();
			}
			for (int i = 0; i < effectControl.subEffectsMono.Count; i++)
			{
				(effectControl.subEffectsMono.get_Item(i) as ISubEffect)?.Play();
			}
			FreezeAnimators(effectControl);
			m_isFirstFrame = false;
		}
	}

	private static void PrepareAnimatorCatchUp(EffectControl control, float playSpeed)
	{
		List<Animator> animator = control.animator;
		if (animator == null)
		{
			return;
		}
		for (int i = 0; i < animator.Count; i++)
		{
			if (!(animator.get_Item(i) == null))
			{
				animator.get_Item(i).speed = playSpeed;
			}
		}
	}

	private static void FreezeAnimators(EffectControl control)
	{
		List<Animator> animator = control.animator;
		if (animator == null)
		{
			return;
		}
		for (int i = 0; i < animator.Count; i++)
		{
			if (!(animator.get_Item(i) == null))
			{
				animator.get_Item(i).speed = 0f;
			}
		}
	}

	public override void End()
	{
		base.End();
		FreeEffect();
		if (m_data.effect.mediaPackName == "pre_boss_attackhint_1")
		{
			SmartTriggerManager.Trigger(ETriggerType.OnCanCounter, null);
		}
	}

	private void FreeEffect()
	{
		if (m_effectHandleRef.IsValid())
		{
			if (m_exitEffect)
			{
				using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs.id = m_effectHandleRef.handleIndex;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ExitEffect, effectTransmitArgs);
			}
			if (m_duration <= 0)
			{
				if (!Macro.EFFECT_AUTO_PLAY_OPTIMIZATION && manualUpdate)
				{
					IEffect effectGo = m_effectHandleRef.effectHandle.effectGo;
					if (effectGo != null)
					{
						effectGo.ResumeManualPlayback();
						goto IL_00b4;
					}
				}
				if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
				{
					m_effectHandleRef.effectHandle.effectGo?.Agent.SetSpeed(m_playSpeedRatio, EffectConst.Sign.RawSpeed);
				}
				goto IL_00b4;
			}
			if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
			{
				IEffect effectGo2 = m_effectHandleRef.effectHandle.effectGo;
				if (effectGo2 != null)
				{
					effectGo2.Agent.SetSpeed(m_playSpeedRatio, EffectConst.Sign.RawSpeed);
					using (EffectTransmitArgs effectTransmitArgs2 = ClassManager.Get<EffectTransmitArgs>())
					{
						effectTransmitArgs2.id = m_effectHandleRef.handleIndex;
						m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ExitEffect, effectTransmitArgs2);
					}
					goto IL_01c1;
				}
			}
			if (!Macro.EFFECT_AUTO_PLAY_OPTIMIZATION && manualUpdate)
			{
				IEffect effectGo3 = m_effectHandleRef.effectHandle.effectGo;
				if (effectGo3 != null)
				{
					effectGo3.ResumeManualPlayback();
					using EffectTransmitArgs effectTransmitArgs3 = ClassManager.Get<EffectTransmitArgs>();
					effectTransmitArgs3.id = m_effectHandleRef.handleIndex;
					m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ExitEffect, effectTransmitArgs3);
				}
			}
		}
		goto IL_01c1;
		IL_00b4:
		using (EffectTransmitArgs effectTransmitArgs4 = ClassManager.Get<EffectTransmitArgs>())
		{
			effectTransmitArgs4.id = m_effectHandleRef.handleIndex;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.RemoveEffect, effectTransmitArgs4);
		}
		goto IL_01c1;
		IL_01c1:
		m_effectHandleRef = default;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entityData = null;
		if (m_effectHandleRef.IsValid() && m_duration <= 0)
		{
			if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION && m_effectHandleRef.effectHandle != null)
			{
				m_effectHandleRef.effectHandle.effectGo?.Agent.SetSpeed(m_playSpeedRatio, EffectConst.Sign.RawSpeed);
			}
			using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = m_effectHandleRef.handleIndex;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		}
		((ISkillBehavior)this).isStart = false;
		m_effectHandleRef = default;
		m_useRaycast = false;
		m_raycastLaunchOffset = Vector3.zero;
		m_raycastLaunchRotation = Quaternion.identity;
		m_raycastLayerMask = ELayerBit.All;
		m_raycastMaxDistance = 0f;
		m_raycastMinDistance = 0f;
		m_verticalFollowTarget = false;
		m_verticalAngleUpLimit = 0f;
		m_verticalAngleDownLimit = 0f;
		m_verticalTargetOffsetRotation = Quaternion.identity;
		m_data = default;
	}

	private void UpdateVerticalTargetOffsetRotation()
	{
		m_verticalTargetOffsetRotation = Quaternion.identity;
		if (!m_verticalFollowTarget)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		EntityHandle lockTarget = entity.data.lockTarget;
		if (lockTarget == null)
		{
			return;
		}
		RelativeTransform transform = entity.transform;
		Vector3 forward = transform.forward;
		Vector3 vector = lockTarget.entity.transform.position - transform.position;
		Vector3 vector2 = new Vector3(forward.x, 0f, forward.z);
		Vector3 vector3 = new Vector3(vector.x, 0f, vector.z);
		if (!(vector2.sqrMagnitude <= Mathf.Epsilon) && !(vector3.sqrMagnitude <= Mathf.Epsilon) && !(Vector3.Dot(vector2.normalized, vector3.normalized) <= 0f))
		{
			float num = Mathf.Clamp(Mathf.Atan2(vector.y, vector3.magnitude) * 57.29578f, 0f - Mathf.Abs(m_verticalAngleDownLimit), Mathf.Abs(m_verticalAngleUpLimit));
			if (!(Mathf.Abs(num) <= Mathf.Epsilon) && !(transform.right.sqrMagnitude <= Mathf.Epsilon))
			{
				m_verticalTargetOffsetRotation = Quaternion.AngleAxis(0f - num, Vector3.right);
			}
		}
	}

	private void PerformRaycast()
	{
		if (m_stateSwitcher == null || !m_useRaycast)
		{
			return;
		}
		if (m_raycastHitBuffer == null)
		{
			m_raycastHitBuffer = new RaycastHit[50];
		}
		RelativeTransform transform = m_entity.GetEntity<AliveEntity>().transform;
		Quaternion quaternion = m_verticalTargetOffsetRotation * (m_raycastLaunchRotation * Quaternion.Euler(m_effectConfig.euler));
		Vector3 origin = transform.position + quaternion * m_raycastLaunchOffset;
		Vector3 direction = quaternion * transform.forward;
		int num = Physics.RaycastNonAlloc(origin, direction, m_raycastHitBuffer, m_raycastMaxDistance, (int)m_raycastLayerMask);
		if (num > 0)
		{
			float num2 = m_raycastMaxDistance;
			for (int i = 0; i < num; i++)
			{
				float distance = m_raycastHitBuffer[i].distance;
				if (distance < num2)
				{
					num2 = distance;
				}
			}
			float t = Mathf.Clamp01((num2 - m_raycastMinDistance) / (m_raycastMaxDistance - m_raycastMinDistance));
			m_stateSwitcher.LerpStates(t);
		}
		else
		{
			m_stateSwitcher.LerpStates(1f);
		}
	}

	public Vector3 GetEffectOffset()
	{
		Quaternion quaternion = Quaternion.identity;
		Vector3 zero = Vector3.zero;
		MyVector3 noTargetOffset = m_data.noTargetOffset;
		MyVector3 myVector = m_effectConfig.offset;
		if (m_hasCachedKiboScale)
		{
			noTargetOffset *= (MyFloat)m_cachedKiboScale;
			myVector *= (MyFloat)m_cachedKiboScale;
		}
		if (m_verticalTargetOffsetRotation != Quaternion.identity)
		{
			myVector = m_verticalTargetOffsetRotation * myVector;
		}
		if (m_effectConfig.effectBindType != 1)
		{
			quaternion = m_entity.GetEntity<AliveEntity>().data.transform.rotation;
		}
		if (m_effectType == EffectType.LineRender)
		{
			return quaternion * myVector + (Vector3)m_entity.GetEntity<AliveEntity>().data.transform.position.ToVector3();
		}
		if (m_effectBindTarget == EEffectBindTarget.Camera || !string.IsNullOrEmpty(m_effectConfig.bindPoint) || m_data.positionType == EffectBehaviorData.EPositionType.Self)
		{
			zero = quaternion * myVector;
		}
		else
		{
			Vector3 vector = m_entity.GetEntity<AliveEntity>().data.transform.position + quaternion * noTargetOffset;
			TransformData value;
			if (m_data.positionType == EffectBehaviorData.EPositionType.SkillLockTarget)
			{
				if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null)
				{
					vector = m_entity.GetEntity<AliveEntity>().data.lockTarget.entity.transform.position + quaternion * myVector;
				}
			}
			else if (m_data.positionType == EffectBehaviorData.EPositionType.CombineBreakTarget)
			{
				HeroData data = m_entity.GetData<HeroData>();
				if (data != null && data.combineBreakTarget != null)
				{
					vector = data.combineBreakTarget.entity.transform.position + quaternion * myVector;
				}
			}
			else if (m_data.positionType == EffectBehaviorData.EPositionType.SkillTargetPosition)
			{
				SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
				if (skill.hasLockTarget)
				{
					quaternion = Quaternion.LookRotation(skill.lockTargetForward);
					vector = (Vector3)skill.lockTargetPosition + quaternion * myVector;
				}
			}
			else if (m_data.positionType == EffectBehaviorData.EPositionType.SkillLockTargetBeHitPoint)
			{
				if (EntityManager.GetPlayer(m_entity.GetEntity<AliveEntity>().data.playerId)?.GetEntity<AliveEntity>().data.lookAtLockTarget != null)
				{
					vector = CameraManager.GetLookAtNode().transform.position + quaternion * myVector;
				}
				else
				{
					EntityHandle lockTarget = m_entity.GetEntity<AliveEntity>().data.lockTarget;
					if (lockTarget != null)
					{
						List<string> beHitPoint = lockTarget.GetEntity<AliveEntity>().data.unitConfig.GetBeHitPoint();
						vector = ((beHitPoint != null && beHitPoint.Count != 0) ? ((lockTarget.GetEntity<AliveEntity>().model.GetTransform(beHitPoint.get_Item(0))?.transform).position + quaternion * myVector) : (lockTarget.GetEntity<AliveEntity>().model.GetTransform("HitPoint").position + quaternion * myVector));
					}
				}
			}
			else if (m_data.positionType == EffectBehaviorData.EPositionType.RecordPosition && m_entity.GetEntity<AliveEntity>().data.positionRecord.TryGetValue(m_data.recordPositionIndex, out value))
			{
				vector = value.localPosition + value.localRotation * myVector;
			}
			zero = vector - m_entity.GetEntity<AliveEntity>().data.transform.position;
		}
		if (string.IsNullOrEmpty(m_effectConfig.bindPoint) && m_onGround)
		{
			Vector3 relativePosition = m_entity.GetEntity<AliveEntity>().data.transform.position + zero;
			relativePosition.y += m_onGroundMaxHeight;
			WorldSceneManager.GetPositionHeight(relativePosition, out var height, out var waterDepth);
			if (height > float.MinValue)
			{
				float num = ((height + waterDepth > float.MinValue) ? waterDepth : (0f - m_entity.GetEntity<AliveEntity>().data.transform.position.y));
				if ((m_onGroundMinHeight != 0f && num < m_onGroundMinHeight) || (m_onGroundMaxHeight != 0f && num > m_onGroundMaxHeight))
				{
					return zero;
				}
				if (waterDepth > 0f)
				{
					zero.y = height + waterDepth + noTargetOffset.y - m_entity.GetEntity<AliveEntity>().transform.position.y;
				}
				else
				{
					zero.y = height + noTargetOffset.y - m_entity.GetEntity<AliveEntity>().transform.position.y;
				}
			}
		}
		return zero;
	}

	public Vector3 GetEffectEuler()
	{
		MyVector3 myVector = m_effectConfig.euler;
		TransformData value;
		if (m_data.positionType == EffectBehaviorData.EPositionType.SkillTargetPosition)
		{
			SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
			if (skill.hasLockTarget)
			{
				myVector = (Quaternion.Euler(m_effectConfig.euler) * Quaternion.LookRotation(skill.lockTargetForward) * Quaternion.Inverse(m_entity.GetEntity<AliveEntity>().transform.rotation)).eulerAngles;
			}
		}
		else if (m_data.positionType == EffectBehaviorData.EPositionType.RecordPosition && m_entity.GetEntity<AliveEntity>().data.positionRecord.TryGetValue(m_data.recordPositionIndex, out value))
		{
			myVector = (Quaternion.Euler(m_effectConfig.euler) * value.localRotation * Quaternion.Inverse(m_entity.GetEntity<AliveEntity>().transform.rotation)).eulerAngles;
		}
		if (m_verticalTargetOffsetRotation != Quaternion.identity)
		{
			myVector = (m_verticalTargetOffsetRotation * Quaternion.Euler(myVector)).eulerAngles;
		}
		return myVector;
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		m_curFrame = frame;
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		m_curFrame = subSkillPlayer.GetCurrentFrame();
		if (m_data.isMainControlBehavior)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.entity.data.entityId != m_entityData.entityId)
			{
				if (m_effectHandleRef.IsValid())
				{
					using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
					effectTransmitArgs.id = m_effectHandleRef.handleIndex;
					m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
				}
				m_effectHandleRef = default;
			}
		}
		if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
		{
			if (m_effectHandleRef.effectHandle != null)
			{
				IEffect effectGo = m_effectHandleRef.effectHandle.effectGo;
				if (effectGo != null)
				{
					float speed = ((TimeManager.globalDeltaTime > 0f) ? Mathf.Max(0f, deltaTime / TimeManager.globalDeltaTime) : 0f) * m_playSpeedRatio;
					EffectAutoPlayProbe.Record(effectGo.EffectName, speed, deltaTime);
					effectGo.Agent.SetSpeed(speed, EffectConst.Sign.RawSpeed);
					m_isFirstFrame = false;
				}
			}
		}
		else if (manualUpdate && m_effectHandleRef.effectHandle != null)
		{
			IEffect effectGo2 = m_effectHandleRef.effectHandle.effectGo;
			if (effectGo2 != null)
			{
				effectGo2.Evaluate(deltaTime, restart: false, restartAnim: false, !Macro.EFFECT_SIMULATE_OPTIMIZATION);
				m_isFirstFrame = false;
			}
		}
		PerformRaycast();
	}
}
