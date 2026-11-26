using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class SkillEarlyWaringBehavior : SkillBehaviorBase
{
	private const float MAX_INNER_RADIUS_PERCENT = 0.999f;

	private EntityHandle m_entity;

	private AliveEntity m_aliveEntity;

	private AliveData m_entityData;

	private ConfigSkillEarlyWaringBehaviorData m_data;

	private ConfigEarlyWaringBehaviorData m_warningData;

	private EarlyWarningController m_earlyWarningController;

	private EffectPool.EffectHandleRef m_effect;

	private int m_effectId;

	private List<Animator> m_animators = new List<Animator>();

	private List<LineRenderer> m_lineRenderers = new List<LineRenderer>();

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName => "SkillEarlyWaringBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_aliveEntity = m_entity.GetEntity<AliveEntity>();
		m_entityData = m_aliveEntity.data;
		m_data = data.ReadAs<ConfigSkillEarlyWaringBehaviorData>();
		m_warningData = m_data.earlyWaringBehaviorData;
		m_earlyWarningController = ClassManager.Get<EarlyWarningController>();
		if (string.IsNullOrEmpty(m_warningData._effectPath))
		{
			MJLog.LogError("预警技能{0}的特效路径为空", ((ISkillBehavior)this).skillId);
		}
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
		m_aliveEntity.handler.AddEffectDataChangeHandler(OnEffectActiveChange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.MonsterSceneStateChange, OnMonsterSceneStateChange);
	}

	private void OnEffectActiveChange()
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(m_warningData._mediaPackName);
		EEffectHiddenType activeMask = m_entityData.controlProperty.EffectHideData.activeMask;
		bool show = activeMask == EEffectHiddenType.None || ((activeMask & ~EEffectHiddenType.ModelHidden) == 0 && mediaPack != null && !mediaPack.vfxHide);
		SetShow(show, EffectConst.Sign.EntityHide);
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		switch (catchEventType)
		{
		case EPetCatchEventType.Catch_EnterCatch:
			SetShow(show: false, EffectConst.Sign.KiboCatch);
			break;
		case EPetCatchEventType.Catch_ExitCatch:
			SetShow(show: true, EffectConst.Sign.KiboCatch);
			break;
		}
	}

	private void OnMonsterSceneStateChange(EWorldEvent et, VarList ed)
	{
		if (ed != null && m_entity != null && m_entity.IsValid() && m_entity.entity?.data != null && ed.GetInt(0) == m_entity.entity.data.entityId)
		{
			EEntityScene eEntityScene = (EEntityScene)ed.GetInt(1);
			SetShow(eEntityScene != EEntityScene.BattlePerform, EffectConst.Sign.MonsterPerform);
		}
	}

	private void SetShow(bool show, EffectConst.Sign reason)
	{
		m_effect.effectHandle?.Agent.SetShow(show, reason);
	}

	public override void Start()
	{
		base.Start();
		if ((!(m_entity.GetEntity<AliveEntity>() is MonsterEntity monsterEntity) || monsterEntity.GetMonsterScene() != EEntityScene.BattlePerform) && !LockUtility.IsAlly(m_entityData.campType, ECampType.Player))
		{
			if (m_warningData._curEarlyWaringType == SkillEarlyWaringBehaviorData.EarlyWaringType.Custom)
			{
				StartCustomEffect();
			}
			else if ((!m_warningData.lockTarget || m_entityData.lockTarget != null) && !m_effect.IsValid())
			{
				StartStandardEffect();
			}
		}
	}

	private void StartCustomEffect()
	{
		string vfxPrefab = TDMediaPackTable.GetMediaPack(m_warningData._mediaPackName).GetVfxPrefab(0);
		if (string.IsNullOrEmpty(vfxPrefab))
		{
			return;
		}
		m_effectId = EffectManager.GetEffectId();
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = m_effectId;
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Skill);
		Quaternion quaternion = ((m_warningData._effectBindType != EEffectBindType.Local) ? m_aliveEntity.data.transform.rotation : Quaternion.identity);
		effectTransmitArgs.offset = quaternion * m_warningData._offsetVector;
		effectTransmitArgs.euler = m_warningData._eulerVector;
		effectTransmitArgs.bindPoint = m_warningData._bindPointName;
		effectTransmitArgs.bindType = m_warningData._effectBindType;
		effectTransmitArgs.duration = m_warningData._effectDuration;
		effectTransmitArgs.path = vfxPrefab;
		effectTransmitArgs.resourceId = m_warningData._effectPath.GetHashCode();
		effectTransmitArgs.mediaPackName = m_warningData._mediaPackName;
		if (!string.IsNullOrEmpty(m_warningData.audioPackName))
		{
			effectTransmitArgs.overrideAudio = true;
			effectTransmitArgs.audioPackName = m_warningData.audioPackName;
		}
		effectTransmitArgs.manualUpdate = false;
		effectTransmitArgs.scale = m_warningData._effectScale;
		effectTransmitArgs.bindScaleType = m_warningData._effectScaleType;
		m_aliveEntity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
	}

	private void StartStandardEffect()
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(m_warningData._mediaPackName);
		var (pos, rot) = EarlyWarningUpdater.CalculatePositionAndRotation(BuildTransformContext(), m_warningData._positionTargetType, m_warningData._offsetVector, m_warningData._rotationTargetType, m_warningData._rotationAngle);
		if (m_warningData.ignoreRotate)
		{
			rot = Quaternion.identity;
		}
		pos = GroundPosition(pos);
		m_effect = EffectManager.GetEffectHandleRef(mediaPack.GetVfxPrefab(0), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.transform.SetParent(null);
			e.transform.localPosition = pos;
			e.transform.localRotation = rot;
			EarlyWarningUpdater.InitWarningHelper(m_earlyWarningController, e);
			EarlyWarningUpdater.CacheEffectComponents(e.gameObject, m_animators, m_lineRenderers);
			EarlyWarningUpdater.DisableLineRendererHelpers(e.gameObject);
			e.Play();
			e.atomSourceWrap = ((!string.IsNullOrEmpty(m_warningData.audioPackName)) ? MediaPackUtility.MediaPackPlayAudioByAudioPack(m_aliveEntity.model?.gameObject, m_warningData.audioPackName, e.transform, EntityUtility.IsPlayerCampMainControl(m_entityData), m_entity) : MediaPackUtility.MediaPackPlayAudioByMediaPack(m_aliveEntity.model?.gameObject, m_warningData._mediaPackName, e.transform, EntityUtility.IsPlayerCampMainControl(m_entityData), m_entity));
		});
	}

	private EarlyWarningTransformContext BuildTransformContext()
	{
		EarlyWarningTransformContext result = new EarlyWarningTransformContext
		{
			SelfTransform = m_aliveEntity.transform.GetRawTransform(),
			TargetTransform = m_entityData.lockTarget?.GetEntity<AliveEntity>()?.transform?.GetRawTransform()
		};
		SkillProperty.Skill skill = m_entityData.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
		if (skill != null && skill.hasLockTarget)
		{
			result.TargetPointPosition = skill.lockTargetPosition;
			result.TargetPointForward = skill.lockTargetForward;
		}
		return result;
	}

	private Vector3 GroundPosition(Vector3 pos)
	{
		if (m_warningData._curEarlyWaringType != SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle && m_warningData._curEarlyWaringType != SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange)
		{
			return pos;
		}
		float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(pos);
		if (!(positionHeightIgnoreWaterDepth > float.MinValue))
		{
			return pos;
		}
		return new Vector3(pos.x, positionHeightIgnoreWaterDepth, pos.z);
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		IEffect effect = m_effect.effect;
		if (effect != null)
		{
			float num = ((ISkillBehavior)this).startFrame;
			float num2 = ((ISkillBehavior)this).endFrame;
			float timePercent = ((float)frame - num) / (num2 - num);
			float elapsedTime = ((float)frame - num) / 60f;
			m_earlyWarningController.fadeControl = EarlyWarningUpdater.CalculateFadeControl(elapsedTime, m_warningData.fadeDuration);
			UpdateEarlyWarningType(frame, num, timePercent);
			if (ShouldUpdateTransform())
			{
				UpdateEffectTransform(effect, frame);
			}
		}
	}

	private void UpdateEarlyWarningType(int frame, float startFrame, float timePercent)
	{
		switch (m_warningData._curEarlyWaringType)
		{
		case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle:
			EarlyWarningUpdater.UpdateCircle(m_earlyWarningController, m_warningData, timePercent);
			break;
		case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange:
			EarlyWarningUpdater.UpdateRectangle(m_earlyWarningController, m_warningData, timePercent);
			break;
		case SkillEarlyWaringBehaviorData.EarlyWaringType.Line:
			EarlyWarningUpdater.UpdateLineEffect(m_animators, ((float)frame - startFrame) / 60f, m_warningData._flashFrame);
			break;
		}
	}

	private bool ShouldUpdateTransform()
	{
		if (m_warningData._cutSceneTime == -1f)
		{
			return true;
		}
		if (m_warningData._cutSceneTime <= 0f)
		{
			return false;
		}
		return m_warningData._cutSceneTime - updateTime * 1000f > 0f;
	}

	private void UpdateEffectTransform(IEffect effect, int frame)
	{
		switch (m_warningData._curEarlyWaringType)
		{
		case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle:
		case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange:
			UpdateCircleRectangleTransform(effect);
			break;
		case SkillEarlyWaringBehaviorData.EarlyWaringType.Line:
			UpdateLineTransform();
			break;
		}
	}

	private void UpdateCircleRectangleTransform(IEffect effect)
	{
		(Vector3 position, Quaternion rotation) tuple = EarlyWarningUpdater.CalculatePositionAndRotation(BuildTransformContext(), m_warningData._positionTargetType, m_warningData._offsetVector, m_warningData._rotationTargetType, m_warningData._rotationAngle);
		Vector3 item = tuple.position;
		Quaternion rotation = tuple.rotation;
		item = GroundPosition(item);
		if (m_warningData.ignoreRotate)
		{
			rotation = Quaternion.identity;
		}
		effect.transform.position = item;
		effect.transform.rotation = rotation;
	}

	private void UpdateLineTransform()
	{
		using (new ProfilerScopeName("EarlyWaringType.Line"))
		{
			Transform bindTransform = GetBindTransform(m_warningData._bindPointName);
			if (bindTransform == null)
			{
				Debug.LogError($"预警技能{((ISkillBehavior)this).skillId}的绑定点{m_warningData._bindPointName}不存在");
				return;
			}
			Vector3 selfPos = bindTransform.position + bindTransform.rotation * m_warningData._offsetVector;
			Transform targetBindPoint = null;
			if (m_warningData.lockTarget && m_entityData.lockTarget != null)
			{
				AliveEntity entity = m_entityData.lockTarget.GetEntity<AliveEntity>();
				targetBindPoint = ((!string.IsNullOrEmpty(m_warningData._bindPointName2)) ? entity.model?.GetTransform(m_warningData._bindPointName2) : entity.model?.transform);
			}
			Vector3 targetPos = CalculateLineTargetPos(selfPos, bindTransform, m_aliveEntity.model.transform.forward, m_warningData, targetBindPoint, m_entityData.campType);
			EarlyWarningUpdater.UpdateLineRenderers(m_lineRenderers, selfPos, targetPos);
		}
	}

	public Vector3 CalculateLineTargetPos(Vector3 selfPos, Transform selfTrans, Vector3 selfForward, ConfigEarlyWaringBehaviorData data, Transform targetBindPoint, ECampType attackerCamp)
	{
		Vector3 vector;
		if (data.lockTarget && targetBindPoint != null)
		{
			vector = targetBindPoint.position;
		}
		else
		{
			Vector3 vector2 = ((!data.fllowBindPointRot) ? (Quaternion.AngleAxis(data._rotationAngle, Vector3.up) * selfForward) : selfTrans.forward);
			vector = selfPos + vector2 * data.maxDistance;
		}
		if (!data.passObstacle)
		{
			vector = EarlyWarningUpdater.ApplyObstacleCheck(selfPos, vector);
		}
		if (!data.passEnemy)
		{
			vector = EarlyWarningUpdater.ApplyEnemyCheck(selfPos, vector, attackerCamp);
		}
		return vector;
	}

	private Transform GetBindTransform(string bindPointName)
	{
		if (!string.IsNullOrEmpty(bindPointName))
		{
			return m_aliveEntity.model?.GetTransformContainModifyPoint(bindPointName);
		}
		return m_aliveEntity.model?.transform;
	}

	public override void End()
	{
		base.End();
		if (m_warningData._curEarlyWaringType == SkillEarlyWaringBehaviorData.EarlyWaringType.Custom && m_warningData._effectDuration == -1)
		{
			using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = m_effectId;
			m_aliveEntity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		}
		ReleaseEffect();
		m_animators.Clear();
		m_lineRenderers.Clear();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_aliveEntity?.handler.RemoveEffectDataChangeHandler(OnEffectActiveChange);
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.MonsterSceneStateChange, OnMonsterSceneStateChange);
		ClassManager.Free(m_earlyWarningController);
		m_earlyWarningController = null;
		ReleaseEffect();
		m_entity = null;
		m_aliveEntity = null;
		m_entityData = null;
		m_data = default;
	}

	private void ReleaseEffect()
	{
		IEffect effect = m_effect.effect;
		if (effect != null && effect.atomSourceWrap.IsValid())
		{
			EntitySoundUtility.Stop(m_entity, effect.atomSourceWrap);
			effect.atomSourceWrap = default;
		}
		EarlyWarningUpdater.ReleaseEffect(ref m_effect);
	}
}
