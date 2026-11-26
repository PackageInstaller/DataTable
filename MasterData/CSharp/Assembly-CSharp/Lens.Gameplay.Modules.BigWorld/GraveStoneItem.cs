using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GraveStoneItem : ItemEntity
{
	private bool m_playBornEffect;

	private int m_loopFXId = -1;

	private bool m_deadByDamage;

	private float m_checkTargetRadius;

	private float m_skillRepeatInterval;

	private float m_skillTimer;

	public bool playDeadEffect;

	private float m_deadDelayTime = 1f;

	private bool m_delayDead;

	private float m_deadPassTime;

	private int m_deadCount;

	private int m_deadCountMax;

	public bool deadByDamage => m_deadByDamage;

	public new bool isAlive
	{
		get
		{
			if (data.aliveState == EEntityAliveState.Alive)
			{
				return !data.summonProperty.summonAgent.dead;
			}
			return false;
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (data.isMainControl)
		{
			handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecord);
			model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(7, ERenderLayer.Default);
			m_deadDelayTime = 3f;
			m_delayDead = false;
			m_deadPassTime = 0f;
		}
	}

	public override void OnReset()
	{
		m_playBornEffect = false;
		m_deadByDamage = false;
		playDeadEffect = false;
		m_checkTargetRadius = 0f;
		m_skillTimer = 0f;
		MediaPackUtility.MediaPackRemove(_bindHandle, m_loopFXId);
		m_loopFXId = -1;
		handler.onCommonDamageRecordHandler.Remove(OnCommonDamageRecord);
		base.OnReset();
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		m_skillRepeatInterval = data.behaviourData.GetValue<float>("SkillRepeatInterval") / 1000f;
		m_checkTargetRadius = data.behaviourData.GetValue<float>("CheckTargetRadius");
		m_deadCountMax = (int)data.behaviourData.GetValue<float>("DeadCount");
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_hasLoadedConfig)
		{
			return;
		}
		if (!m_playBornEffect)
		{
			m_deadCount = m_deadCountMax;
			m_playBornEffect = true;
			m_loopFXId = MediaPackUtility.MediaPackPlay("04_198003_082", _bindHandle, -1f, EEffectBindType.Local);
		}
		if (m_playBornEffect && isAlive)
		{
			if (m_skillTimer <= 0f)
			{
				FindTarget();
				CastSkill(1);
				m_skillTimer = m_skillRepeatInterval;
			}
			else
			{
				m_skillTimer -= data.deltaTime;
			}
		}
		if (m_playBornEffect && (!isAlive || data.aliveProperty.hp <= 0f) && m_loopFXId != -1)
		{
			MediaPackUtility.MediaPackRemove(_bindHandle, m_loopFXId);
			m_loopFXId = -1;
		}
		UpdateDead();
	}

	public override void OnDying()
	{
		base.OnDying();
		if (data.owner != null)
		{
			MediaPackUtility.MediaPackPlay("04_198003_002", data.owner, 3f, EEffectBindType.World, string.Empty, transform.position - data.owner.entity.transform.position + Vector3.up * 0.8f, EEffectBindTarget.Self, isUseWorldEffectScale: false, Vector3.zero, Vector3.one * 0.5f);
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		await AddSystem(ClassManager.Get<AliveSearchSystem>(), _token);
	}

	private void CastSkill(int skillSlot)
	{
		data.behaviourData.SetValue("skillSlot", skillSlot);
		data.behaviourData.SetValue("skillCastPos", data.GetPosition());
		ItemBehaviourUtil.CastSkill(this);
	}

	private void FindTarget()
	{
		data.SetLockTarget(data.owner);
	}

	private void OnCommonDamageRecord(DamageRecord record)
	{
		if (data.aliveProperty.LocalHp <= 0f && isAlive)
		{
			m_deadByDamage = true;
			m_delayDead = true;
			if (data.owner != null)
			{
				MediaPackUtility.MediaPackPlay("04_198003_002", data.owner, 3f, EEffectBindType.World, string.Empty, transform.position - data.owner.entity.transform.position + Vector3.up * 0.8f, EEffectBindTarget.Self, isUseWorldEffectScale: false, Vector3.zero, Vector3.one * 0.5f);
			}
			model.gameObject.SetActive(value: false);
		}
		MediaPackUtility.MediaPackPlay("04_198003_035", _bindHandle, 3f, EEffectBindType.Local);
	}

	private void UpdateDead()
	{
		if (m_delayDead)
		{
			m_deadPassTime += data.deltaTime;
			if (m_deadPassTime > m_deadDelayTime)
			{
				data.summonProperty?.summonAgent.DieWithKilled();
			}
		}
	}
}
