using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.RenderPipeline;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletAliveSystem : ISystem, IClass, IDead, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	private BulletData m_bulletData;

	private float m_curDelayTime;

	private BulletModelControl m_modelConbtrol;

	private float m_asyncLoadTime;

	public AudioSourceWrap deathAudioSource { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "BulletAliveSystem";

	public bool isUpdateFrameAble { get; private set; }

	public bool staticLateUpdateCondition { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public void OnReset()
	{
		if (m_modelConbtrol != null)
		{
			ClassManager.Free(m_modelConbtrol);
			m_modelConbtrol = null;
		}
		deathAudioSource = default;
		m_bulletData = null;
		m_entity = null;
		m_curDelayTime = 0f;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		BulletEntity entity2 = m_entity.GetEntity<BulletEntity>();
		m_bulletData = entity2.data;
		AttackAlertArgs attackAlertArgs = ClassManager.Get<AttackAlertArgs>();
		attackAlertArgs.attackAlertType = EAttackAlertType.Start;
		attackAlertArgs.entityId = m_bulletData.entityId;
		attackAlertArgs.entity = m_entity;
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.DispatchUIEvent(EUIEventType.AttackAlertNotice, attackAlertArgs);
		CreateBulletModelEffect();
	}

	private void CreateBulletModelEffect()
	{
		if (BulletUtility.CheckGmBlockBulletEffect(m_entity))
		{
			return;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(m_bulletData.effectMediaPackName);
		if (mediaPack == null || string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)) || !AzurAssets.CheckLocationValid(mediaPack.GetVfxPrefab(0)))
		{
			return;
		}
		EffectManager.StoreEffectByPath(new EffectStoreData
		{
			index = mediaPack.GetVfxPrefab(0).GetHashCode(),
			path = mediaPack.GetVfxPrefab(0),
			streamLoadPriority = EStreamLoadPriority.PriorityMax,
			streamLoadSubPriority = EStreamLoadSubPriority.Priority0,
			ignoreFlag = Macro.EffectIgnoreFlag.IgnoreEffectBlockBullet
		});
		m_asyncLoadTime = 0f;
		EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(mediaPack.GetVfxPrefab(0), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect go, EffectPool.EffectHandleRef effectHandleRef2) =>
		{
			if (go != null)
			{
				go.transform.SetParent(m_bulletData.transform.GetRawTransform());
				go.transform.localPosition = m_bulletData.bulletConfig.effectOffsetOfRoot;
				go.transform.localRotation = Quaternion.Euler(m_bulletData.bulletConfig.effectDirOfRoot);
				go.transform.localScale = m_bulletData.bulletConfig.effectScaleOfRoot;
				go.Agent.SetSpeed((m_bulletData.bulletConfig.effectPlaySpeed > 0f) ? m_bulletData.bulletConfig.effectPlaySpeed : 1f, EffectConst.Sign.RawSpeed);
				m_bulletData.SetBulletModelEffect(go, m_entity.GetEntity<AliveEntity>());
				if (go is EffectControl effectControl)
				{
					if (m_bulletData.controlProperty.isForceLowQuality && effectControl.TryGetComponent<EffectLODTool>(out var component))
					{
						component.SetForceLowQuality(force: true);
					}
					if (m_bulletData?.owner.GetEntity<AliveEntity>() is MonsterEntity monsterEntity && monsterEntity.GetMonsterScene() == EEntityScene.BattlePerform)
					{
						try
						{
							foreach (GameObject item in effectControl.hidenFx)
							{
								if (item != null)
								{
									item.layer = Macro.hiddenLayer;
								}
							}
						}
						catch (UnassignedReferenceException ex)
						{
							MJLog.LogError("effect name = {0}", effectControl.gameObject.name);
							MJLog.LogError(ex.Message);
						}
						foreach (EffectFXPostProcessManagerPs effectFXPostProcessManagerP in effectControl.effectFXPostProcessManagerPs)
						{
							effectFXPostProcessManagerP.enabled = false;
						}
					}
				}
			}
			OnBulletModelInit(effectHandleRef2);
		}, Macro.EffectIgnoreFlag.IgnoreEffectBlockBullet, m_bulletData.controlProperty.isForceLowQuality);
		m_bulletData.SetEffectHandle(effectHandleRef);
	}

	private void OnBulletModelInit(EffectPool.EffectHandleRef effectHandleRef)
	{
		if (effectHandleRef.effectHandle?.effectGo != null)
		{
			m_modelConbtrol = ClassManager.Get<BulletModelControl>();
			if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
			{
				m_modelConbtrol.OnBulletModelInit(m_bulletData, m_asyncLoadTime);
				return;
			}
			m_modelConbtrol.OnBulletModelInit(m_bulletData, 0f);
			m_modelConbtrol.OnUpdate(m_asyncLoadTime);
		}
	}

	public void OnDead()
	{
		if (!m_bulletData.IsDead())
		{
			SwitchBulletToDead();
			AttackAlertArgs attackAlertArgs = ClassManager.Get<AttackAlertArgs>();
			attackAlertArgs.attackAlertType = EAttackAlertType.End;
			attackAlertArgs.entityId = m_bulletData.entityId;
			attackAlertArgs.entity = m_entity;
			EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.DispatchUIEvent(EUIEventType.AttackAlertNotice, attackAlertArgs);
		}
	}

	private void SwitchBulletToDead()
	{
		if (m_bulletData.delayDestroyTime > 0)
		{
			BulletEntity entity = m_entity.GetEntity<BulletEntity>();
			entity?.Transmit(ETransmitType.FreeEffect, null);
			entity?.handler.onDeadHandler?.Invoke(entity.BindHandle);
			m_bulletData.SetBulletState(EBulletState.DelayDead);
			m_bulletData.SetAliveState(EEntityAliveState.Dying);
		}
		else
		{
			BulletEntity entity2 = m_entity.GetEntity<BulletEntity>();
			entity2?.Transmit(ETransmitType.FreeEffect, null);
			entity2?.handler.onDeadHandler?.Invoke(entity2.BindHandle);
			m_bulletData.SetBulletState(EBulletState.Dead);
			m_bulletData.SetAliveState(EEntityAliveState.Dead);
		}
		PlayDeadEffect();
		m_modelConbtrol?.OnBulletModelEnd();
	}

	private void PlayDeadEffect()
	{
		m_bulletData.StopMediaPackWrap();
		if (m_bulletData.disableDeadEffect)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(m_bulletData.deathEffectAudioPackName);
		if (!BulletUtility.CheckGmBlockBulletEffect(m_entity) && !string.IsNullOrEmpty(m_bulletData.deathEffectMediaPackName))
		{
			if (m_bulletData.bulletConfig.deathSyncEffectTransformInfo)
			{
				MediaPackUtility.MediaPackPlay(m_bulletData.deathEffectMediaPackName, m_entity, 2f, m_bulletData.bulletConfig.effectDirOfRoot, EEffectBindType.Local, null, m_bulletData.bulletConfig.effectOffsetOfRoot, EEffectBindTarget.Self, isUseWorldEffectScale: false, EffectSourceInfo.Create(EffectSourceType.Bullet), m_bulletData.bulletConfig.deathEffectPlaySpeed, !flag);
			}
			else
			{
				if (string.IsNullOrEmpty(m_bulletData.deathEffectMediaPackName))
				{
					return;
				}
				TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(m_bulletData.deathEffectMediaPackName);
				if (mediaPack == null)
				{
					return;
				}
				MediaPackUtility.MediaPackPlay(mediaPack, m_entity, 2f, m_bulletData.bulletConfig.deathEffectDir, m_bulletData.bulletConfig.deathEffectScale, EEffectBindType.Local, null, m_bulletData.bulletConfig.deathOffset, EEffectBindTarget.Self, null, EffectSourceInfo.Create(EffectSourceType.Bullet), m_bulletData.bulletConfig.deathEffectPlaySpeed, !flag);
			}
		}
		if (flag)
		{
			deathAudioSource = MediaPackUtility.MediaPackPlayAudioByAudioPack(m_bulletData.transform.gameObject, m_bulletData.deathEffectAudioPackName, m_bulletData.transform.GetRawTransform(), EntityUtility.IsPlayerCampMainControl(m_bulletData), m_entity, 5000);
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("skillUpdate.BulletUpdate.ModelUpdate"))
		{
			if (m_bulletData.curBulletState != EBulletState.None)
			{
				if (m_modelConbtrol == null)
				{
					m_asyncLoadTime += deltaTime;
				}
				else
				{
					m_modelConbtrol.OnUpdate(deltaTime);
				}
			}
			if (m_bulletData.curBulletState == EBulletState.DelayDead)
			{
				m_curDelayTime += deltaTime * 1000f;
				if (m_curDelayTime >= (float)m_bulletData.delayDestroyTime)
				{
					m_bulletData.SetBulletState(EBulletState.Dead);
					m_bulletData.SetAliveState(EEntityAliveState.Dead);
				}
			}
		}
	}

	public void OnLateUpdate()
	{
		m_modelConbtrol?.OnLateUpdate();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}
}
