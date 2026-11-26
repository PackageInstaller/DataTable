using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class BulletTriggerEarlyWarning : BulletTriggerBase
{
	private float m_livingTime;

	private bool m_running;

	private EffectPool.EffectHandleRef m_effect;

	private ConfigEarlyWaringBehaviorData m_data;

	private EarlyWarningController m_earlyWarningController;

	private BulletEntity m_bulletEntity;

	private List<Animator> m_animators = new List<Animator>();

	private List<LineRenderer> m_lineRenderers = new List<LineRenderer>();

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		Start();
	}

	private void Start()
	{
		if (!BulletUtility.CheckGmBlockBulletEffect(bullet))
		{
			m_running = true;
			m_data = m_bulletActionConfig.actionEarlyWarning.EarlyWaringBehaviorData;
			m_earlyWarningController = ClassManager.Get<EarlyWarningController>();
			m_livingTime = (float)m_data.duration / 1000f;
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(m_data._mediaPackName);
			m_bulletEntity = bullet.GetEntity<BulletEntity>();
			if (m_bulletEntity == null)
			{
				MJLog.LogError("BulletTriggerEarlyWarning: missing entity", ELogModule.Entity);
			}
			else
			{
				m_effect = EffectManager.GetEffectHandleRef(mediaPack.GetVfxPrefab(0), Macro.EFFECT_ASYNC_INSTANTIATE, OnEffectLoaded, Macro.EffectIgnoreFlag.IgnoreEffectBlockIndecator);
			}
		}
	}

	private void OnEffectLoaded(IEffect effect, EffectPool.EffectHandleRef effectRef)
	{
		m_bulletEntity.updateHandler.Add(Update);
		m_bulletEntity.onResetHandler.Add(ReleaseEffect);
		var (localPosition, localRotation) = EarlyWarningUpdater.CalculatePositionAndRotation(BuildTransformContext(), m_data._positionTargetType, m_data._offsetVector, m_data._rotationTargetType, m_data._rotationAngle);
		if (IsAlwaysFaceUp())
		{
			localRotation = Quaternion.identity;
		}
		effect.transform.SetParent(null);
		effect.transform.localPosition = localPosition;
		effect.transform.localRotation = localRotation;
		effect.Play();
		EarlyWarningUpdater.InitWarningHelper(m_earlyWarningController, effect);
		if (m_data._curEarlyWaringType == SkillEarlyWaringBehaviorData.EarlyWaringType.Line)
		{
			EarlyWarningUpdater.CacheEffectComponents(effect.gameObject, m_animators, m_lineRenderers);
			EarlyWarningUpdater.DisableLineRendererHelpers(effect.gameObject);
		}
		effect.atomSourceWrap = ((!string.IsNullOrEmpty(m_data.audioPackName)) ? MediaPackUtility.MediaPackPlayAudioByAudioPack(m_bulletEntity.transform.gameObject, m_data.audioPackName, effect.transform, EntityUtility.IsPlayerCampMainControl(m_bulletEntity.data), m_bulletEntity.BindHandle) : MediaPackUtility.MediaPackPlayAudioByMediaPack(m_bulletEntity.transform.gameObject, m_data._mediaPackName, effect.transform, EntityUtility.IsPlayerCampMainControl(m_bulletEntity.data), m_bulletEntity.BindHandle));
	}

	private EarlyWarningTransformContext BuildTransformContext()
	{
		return new EarlyWarningTransformContext
		{
			SelfTransform = m_bulletEntity.transform.GetRawTransform(),
			TargetTransform = m_bulletEntity.data.lockTarget?.GetEntity<AliveEntity>()?.transform?.GetRawTransform()
		};
	}

	private void Update(float deltaTime)
	{
		IEffect effect = m_effect.effect;
		if (effect == null)
		{
			return;
		}
		m_livingTime -= deltaTime;
		if (m_livingTime <= 0f)
		{
			Stop();
			return;
		}
		float num = (float)m_data.duration / 1000f;
		float num2 = num - m_livingTime;
		float timePercent = num2 / num;
		m_earlyWarningController.fadeControl = EarlyWarningUpdater.CalculateFadeControl(num2, m_data.fadeDuration);
		if (m_data._curEarlyWaringType == SkillEarlyWaringBehaviorData.EarlyWaringType.Line)
		{
			EarlyWarningUpdater.UpdateLineEffect(m_animators, num2, m_data._flashFrame);
		}
		else
		{
			EarlyWarningUpdater.UpdateByType(m_earlyWarningController, m_data, timePercent);
		}
		if (ShouldUpdateTransform())
		{
			UpdateEffectTransform(effect);
		}
	}

	private bool ShouldUpdateTransform()
	{
		if (m_data._cutSceneTime == -1f)
		{
			return true;
		}
		if (m_data._cutSceneTime <= 0f)
		{
			return false;
		}
		float num = (float)m_data.duration / 1000f - m_livingTime;
		return m_data._cutSceneTime - num * 1000f > 0f;
	}

	private void UpdateEffectTransform(IEffect effect)
	{
		if (m_data._curEarlyWaringType == SkillEarlyWaringBehaviorData.EarlyWaringType.Line)
		{
			UpdateLineTransform();
			return;
		}
		(Vector3 position, Quaternion rotation) tuple = EarlyWarningUpdater.CalculatePositionAndRotation(BuildTransformContext(), m_data._positionTargetType, m_data._offsetVector, m_data._rotationTargetType, m_data._rotationAngle);
		Vector3 item = tuple.position;
		Quaternion rotation = tuple.rotation;
		item = GroundPosition(item);
		if (IsAlwaysFaceUp())
		{
			rotation = Quaternion.identity;
		}
		effect.transform.position = item;
		effect.transform.rotation = rotation;
	}

	private bool IsAlwaysFaceUp()
	{
		return m_data.ignoreRotate;
	}

	private Vector3 GroundPosition(Vector3 pos)
	{
		if (m_data._curEarlyWaringType != SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle && m_data._curEarlyWaringType != SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange)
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

	private void Stop()
	{
		if (m_running)
		{
			m_running = false;
			m_bulletEntity.updateHandler.Remove(Update);
			m_bulletEntity.onResetHandler.Remove(ReleaseEffect);
			ReleaseEffect();
		}
	}

	public override void Init(ConfigBulletActionObject _bulletActionObject, IBulletLogicAgent bulletLogicAgent)
	{
		base.Init(_bulletActionObject, bulletLogicAgent);
		m_bulletEntity = bullet.GetEntity<BulletEntity>();
		m_bulletEntity?.handler.AddOnShowActiveChangeHandler(OnShowActiveChange);
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
	}

	public override void OnReset()
	{
		m_bulletEntity?.handler.RemoveOnShowActiveChangeHandler(OnShowActiveChange);
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
		m_livingTime = 0f;
		m_running = false;
		ClassManager.Free(m_earlyWarningController);
		m_earlyWarningController = null;
		ReleaseEffect();
		m_animators.Clear();
		m_lineRenderers.Clear();
		m_data = default;
		m_bulletEntity = null;
		base.OnReset();
	}

	private void ReleaseEffect()
	{
		IEffect effect = m_effect.effect;
		if (effect != null && effect.atomSourceWrap.IsValid())
		{
			EntitySoundUtility.Stop(m_bulletEntity?.BindHandle, effect.atomSourceWrap);
			effect.atomSourceWrap = default;
		}
		EarlyWarningUpdater.ReleaseEffect(ref m_effect);
	}

	private void OnShowActiveChange(bool isActive, int entityId)
	{
		if (isActive)
		{
			IEffect effect = m_effect.effect;
			if (effect != null)
			{
				effect.ResetLayer();
			}
			else if (m_effect.IsValid())
			{
				m_effect.effectHandle.ResetLayerOnComplete();
			}
		}
		else
		{
			IEffect effect2 = m_effect.effect;
			if (effect2 != null)
			{
				effect2.SetLayer(Macro.hiddenLayer);
			}
			else
			{
				m_effect.effectHandle?.SetLayerOnComplete(Macro.hiddenLayer);
			}
		}
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		switch (catchEventType)
		{
		case EPetCatchEventType.Catch_EnterCatch:
		{
			IEffect effect2 = m_effect.effect;
			if (effect2 != null)
			{
				effect2.SetLayer(Macro.hiddenLayer);
			}
			else
			{
				m_effect.effectHandle?.SetLayerOnComplete(Macro.hiddenLayer);
			}
			break;
		}
		case EPetCatchEventType.Catch_ExitCatch:
		{
			IEffect effect = m_effect.effect;
			if (effect != null)
			{
				effect.ResetLayer();
			}
			else if (m_effect.IsValid())
			{
				m_effect.effectHandle.ResetLayerOnComplete();
			}
			break;
		}
		}
	}

	private void UpdateLineTransform()
	{
		Transform rawTransform = m_bulletEntity.transform.GetRawTransform();
		if (!(rawTransform == null))
		{
			Vector3 selfPos = rawTransform.position + rawTransform.rotation * m_data._offsetVector;
			Transform targetBindPoint = null;
			if (m_data.lockTarget && m_bulletEntity.data.lockTarget != null)
			{
				AliveEntity entity = m_bulletEntity.data.lockTarget.GetEntity<AliveEntity>();
				targetBindPoint = ((!string.IsNullOrEmpty(m_data._bindPointName2)) ? entity.model?.GetTransform(m_data._bindPointName2) : entity.model?.transform);
			}
			Vector3 targetPos = CalculateLineTargetPos(selfPos, rawTransform, m_bulletEntity.transform.forward, m_data, targetBindPoint, m_bulletEntity.data.campType);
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
			Vector3 vector2 = selfTrans.rotation * data.lineDirection;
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
}
