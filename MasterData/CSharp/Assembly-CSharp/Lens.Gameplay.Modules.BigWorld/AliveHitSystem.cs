using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveHitSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle m_entity;

	private AliveData m_data;

	private int m_entityId;

	private Vector3 m_dir;

	private Vector3 m_entityDir;

	private int m_knockBackId;

	private float m_currentTime;

	private float m_duration;

	private bool m_hitIgnoreTimeScale;

	private EKnockBackType m_currentKnockBackType;

	private AnimationCurve m_heightCurve;

	private AnimationCurve m_distanceCurve;

	private TKnockBack m_knockBackConfig;

	private float m_lastDistance;

	private float m_lastHeight;

	private float m_startHeight;

	private bool m_inHit;

	private bool m_hasPendingHit;

	private int m_pendingHitType;

	private ulong m_pendingElementUniqueId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AliveHitSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; } = true;

	void IClass.OnReset()
	{
		m_entity = null;
		m_data = null;
		m_hasPendingHit = false;
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_entityId = m_entity.GetEntity<AliveEntity>().data.entityId;
		m_data = m_entity.GetEntity<AliveEntity>().data;
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.SkillDash && type == ETransmitType.EnterKnockBack)
		{
			HitTransmitArgs hitTransmitArgs = args as HitTransmitArgs;
			m_knockBackConfig = hitTransmitArgs.knockBackConfig;
			m_dir = hitTransmitArgs.direction * -1f;
			m_entityDir = hitTransmitArgs.entityDirection;
			m_knockBackId = hitTransmitArgs.id;
			m_hitIgnoreTimeScale = hitTransmitArgs.hitIgnoreTimeScale;
			m_pendingHitType = hitTransmitArgs.hitType;
			m_pendingElementUniqueId = hitTransmitArgs.elementUniqueId;
			m_hasPendingHit = true;
			ProcessPendingHit();
		}
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}

	private void ProcessPendingHit()
	{
		ulong pendingElementUniqueId = m_pendingElementUniqueId;
		Quaternion rotation = Quaternion.LookRotation(m_entityDir, Vector3.up);
		m_entity.GetEntity<AliveEntity>().SetRotation(rotation);
		if (m_knockBackConfig.knockBackType == EKnockBackType.Hit)
		{
			if (AzurWorld.popperPartyMgr.IsInPopperPary())
			{
				EnterPartyHit(m_pendingHitType, pendingElementUniqueId);
			}
			else
			{
				EnterHit(m_pendingHitType, pendingElementUniqueId);
			}
		}
		else if (m_knockBackConfig.knockBackType == EKnockBackType.HeavyHit)
		{
			EnterHeavyHit(pendingElementUniqueId);
		}
		else if (m_knockBackConfig.knockBackType == EKnockBackType.KnockBack)
		{
			EnterKnockBack(pendingElementUniqueId);
		}
		else if (m_knockBackConfig.knockBackType == EKnockBackType.KnockUp)
		{
			if (AzurWorld.popperPartyMgr.IsInPopperPary())
			{
				EnterPartyKnockUp(pendingElementUniqueId);
			}
			else
			{
				EnterKnockUp(pendingElementUniqueId);
			}
		}
		else if (m_knockBackConfig.knockBackType == EKnockBackType.KnockDownOnGround)
		{
			EnterKnockDownOnGround();
		}
		else if (m_knockBackConfig.knockBackType == EKnockBackType.KnockDownOnAir)
		{
			EnterKnockDownOnAir();
		}
		if (m_entity == EntityManager.ControllingEntity && (m_knockBackConfig.knockBackType == EKnockBackType.Hit || m_knockBackConfig.knockBackType == EKnockBackType.HeavyHit || m_knockBackConfig.knockBackType == EKnockBackType.KnockBack || m_knockBackConfig.knockBackType == EKnockBackType.KnockUp))
		{
			EntityManager.MainPlayer.GetEntity<AliveEntity>().Transmit(ETransmitType.ControllingEntityHited, null);
		}
	}

	private void EnterHit(int hitType, ulong elementUniqueId)
	{
		using HitStateArgs hitStateArgs = ClassManager.Get<HitStateArgs>();
		hitStateArgs.hitProtectedTime = BattleConfigManager.Data.hitProtectedTime;
		hitStateArgs.hitType = hitType;
		hitStateArgs.dir = m_dir;
		hitStateArgs.knockBackConfig = m_knockBackConfig;
		hitStateArgs.hitIgnoreTimeScale = m_hitIgnoreTimeScale;
		hitStateArgs.elementUniqueId = elementUniqueId;
		hitStateArgs.isPreRemote = true;
		m_entity.GetEntity<AliveEntity>().state?.globalData.SetHitStateArgs(hitStateArgs);
		m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Hit);
	}

	private void EnterHeavyHit(ulong elementUniqueId)
	{
		using HeavyHitStateArgs heavyHitStateArgs = ClassManager.Get<HeavyHitStateArgs>();
		heavyHitStateArgs.duration = m_knockBackConfig.duration;
		heavyHitStateArgs.dir = m_dir;
		heavyHitStateArgs.knockBackConfig = m_knockBackConfig;
		heavyHitStateArgs.hitIgnoreTimeScale = m_hitIgnoreTimeScale;
		heavyHitStateArgs.elementUniqueId = elementUniqueId;
		heavyHitStateArgs.isPreRemote = true;
		m_entity.GetEntity<AliveEntity>().state?.globalData.SetHeavyHitStateArgs(heavyHitStateArgs);
		m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.HeavyHit);
	}

	private void EnterKnockBack(ulong elementUniqueId)
	{
		HeavyHitStateArgs heavyHitStateArgs = ClassManager.Get<HeavyHitStateArgs>();
		heavyHitStateArgs.duration = m_knockBackConfig.duration;
		heavyHitStateArgs.dir = m_dir;
		heavyHitStateArgs.knockBackConfig = m_knockBackConfig;
		heavyHitStateArgs.hitIgnoreTimeScale = m_hitIgnoreTimeScale;
		heavyHitStateArgs.elementUniqueId = elementUniqueId;
		heavyHitStateArgs.isPreRemote = true;
		m_entity.GetEntity<AliveEntity>().state?.globalData.SetHeavyHitStateArgs(heavyHitStateArgs);
		m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.HeavyHit);
	}

	private void EnterKnockUp(ulong elementUniqueId)
	{
		m_inHit = true;
		m_duration = m_knockBackConfig.duration;
		m_currentTime = 0f;
		m_distanceCurve = m_knockBackConfig.distanceCurve;
		m_lastDistance = m_distanceCurve.Evaluate(0f);
		m_heightCurve = m_knockBackConfig.heightCurve;
		m_lastHeight = m_heightCurve.Evaluate(0f);
		m_startHeight = m_entity.GetEntity<AliveEntity>().transform.position.y;
		m_entity.GetEntity<AliveEntity>().transform.rigidbody.useGravity = false;
		if (m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() != EFsmStateType.KnockUp)
		{
			if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded())
			{
				m_entity.GetEntity<AliveEntity>().data.controlProperty.SetKnockUpStartHeight(m_entity.GetEntity<AliveEntity>().characterMovement.groundPoint.y);
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().data.controlProperty.SetKnockUpStartHeight(m_entity.GetEntity<AliveEntity>().transform.position.y);
			}
		}
		using KnockUpStateArgs knockUpStateArgs = ClassManager.Get<KnockUpStateArgs>();
		knockUpStateArgs.dir = m_dir;
		knockUpStateArgs.knockBackConfig = m_knockBackConfig;
		knockUpStateArgs.useGravity = true;
		knockUpStateArgs.id = m_knockBackId;
		knockUpStateArgs.hitIgnoreTimeScale = m_hitIgnoreTimeScale;
		knockUpStateArgs.elementUniqueId = elementUniqueId;
		knockUpStateArgs.isPreRemote = true;
		m_entity.GetEntity<AliveEntity>().state?.globalData.SetKnockUpStateArgs(knockUpStateArgs);
		m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.KnockUp);
	}

	private void EnterKnockDownOnGround()
	{
	}

	private void EnterKnockDownOnAir()
	{
	}

	private void EnterPartyHit(int hitType, ulong elementUniqueId)
	{
		using HitStateArgs hitStateArgs = ClassManager.Get<HitStateArgs>();
		hitStateArgs.hitProtectedTime = 5f;
		hitStateArgs.hitType = hitType;
		hitStateArgs.dir = m_dir;
		hitStateArgs.knockBackConfig = m_knockBackConfig;
		hitStateArgs.hitIgnoreTimeScale = m_hitIgnoreTimeScale;
		hitStateArgs.elementUniqueId = elementUniqueId;
		hitStateArgs.isPreRemote = true;
		m_entity.GetEntity<AliveEntity>().state?.globalData.SetHitStateArgs(hitStateArgs);
		m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.PartyHit);
	}

	private void EnterPartyKnockUp(ulong elementUniqueId)
	{
		m_inHit = true;
		m_duration = m_knockBackConfig.duration;
		m_currentTime = 0f;
		m_distanceCurve = m_knockBackConfig.distanceCurve;
		m_lastDistance = m_distanceCurve.Evaluate(0f);
		m_heightCurve = m_knockBackConfig.heightCurve;
		m_lastHeight = m_heightCurve.Evaluate(0f);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_startHeight = entity.transform.position.y;
		entity.transform.rigidbody.useGravity = false;
		if (entity.state.GetCurrentStateType() != EFsmStateType.KnockUp)
		{
			if (entity.data.characterControlProperty.IsGrounded())
			{
				entity.data.controlProperty.SetKnockUpStartHeight(entity.characterMovement.groundPoint.y);
			}
			else
			{
				entity.data.controlProperty.SetKnockUpStartHeight(entity.transform.position.y);
			}
		}
		using KnockUpStateArgs knockUpStateArgs = ClassManager.Get<KnockUpStateArgs>();
		knockUpStateArgs.dir = m_dir;
		knockUpStateArgs.knockBackConfig = m_knockBackConfig;
		knockUpStateArgs.useGravity = true;
		knockUpStateArgs.id = m_knockBackId;
		knockUpStateArgs.hitIgnoreTimeScale = m_hitIgnoreTimeScale;
		knockUpStateArgs.elementUniqueId = elementUniqueId;
		knockUpStateArgs.isPreRemote = true;
		entity.state.globalData.SetKnockUpStateArgs(knockUpStateArgs);
		entity.state.SetTrigger(entity.state.globalData.KnockUp);
	}
}
