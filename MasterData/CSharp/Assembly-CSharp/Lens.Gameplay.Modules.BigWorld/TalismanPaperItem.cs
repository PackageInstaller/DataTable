using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;

namespace Lens.Gameplay.Modules.BigWorld;

public class TalismanPaperItem : ItemEntity
{
	private bool m_playBornEffect;

	private int m_loopFXId = -1;

	private bool m_deadByDamage;

	private float m_checkTargetRadius;

	private float m_skillRepeatInterval;

	private float m_skillTimer;

	private bool m_delayDead = true;

	private float m_deadDelayTime = 0.1f;

	private int m_deadCount;

	private int m_deadCountMax;

	public bool playDeadEffect;

	public bool deadByDamage => m_deadByDamage;

	public override void OnBorn()
	{
		base.OnBorn();
		if (data.isMainControl)
		{
			handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecord);
			EntityManager.AddOnEntityDyingHandler(OnDying);
			model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(7, ERenderLayer.Default);
			m_delayDead = false;
			m_deadDelayTime = 0.1f;
		}
	}

	public override void OnReset()
	{
		m_playBornEffect = false;
		m_deadByDamage = false;
		playDeadEffect = false;
		m_checkTargetRadius = 0f;
		m_skillTimer = 0f;
		m_delayDead = false;
		m_deadDelayTime = 0.1f;
		MediaPackUtility.MediaPackRemove(_bindHandle, m_loopFXId);
		m_loopFXId = -1;
		handler.onCommonDamageRecordHandler.Remove(OnCommonDamageRecord);
		EntityManager.RemoveOnEntityDyingHandler(OnDying);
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
			m_playBornEffect = true;
			m_loopFXId = MediaPackUtility.MediaPackPlay("04_198003_039", _bindHandle, -1f, EEffectBindType.Local);
			m_deadCount = m_deadCountMax;
		}
		if (!data.isMainControl)
		{
			return;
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
		if (m_delayDead && m_deadDelayTime > 0f)
		{
			m_deadDelayTime -= data.deltaTime;
			if (m_deadDelayTime <= 0f)
			{
				OnDead();
			}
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
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		EntityHandle entityHandle = null;
		float num = m_checkTargetRadius * m_checkTargetRadius;
		foreach (EntityHandle item in allEntities)
		{
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && LockUtility.IsTargetVaild(item) && ((uint)LockUtility.GetTargetCampType(data.campType, ETargetType.Enemy) & (uint)(1 << (int)entity.data.campType)) != 0)
			{
				float sqrMagnitude = (entity.data.transform.position - data.transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					entityHandle = item;
				}
			}
		}
		data.SetLockTarget(entityHandle ?? data.owner?.entity.data.lockTarget);
	}

	private void OnCommonDamageRecord(DamageRecord record)
	{
		MediaPackUtility.MediaPackPlay("04_198003_040", _bindHandle, 3f, EEffectBindType.Local);
		if (data.aliveProperty.LocalHp <= 0f && isAlive && !m_delayDead)
		{
			m_deadByDamage = true;
			MediaPackUtility.MediaPackPlayOnPosition("04_198003_041", 3f, data.transform.position, data.transform.rotation);
			CastSkill(2);
			m_delayDead = true;
			m_deadDelayTime = 0.1f;
		}
	}

	private void OnDying(EntityHandle handle)
	{
		if (handle.entity is TalismanPaperItem { playDeadEffect: false } talismanPaperItem)
		{
			talismanPaperItem.playDeadEffect = true;
			if (!talismanPaperItem.deadByDamage)
			{
				MediaPackUtility.MediaPackPlayOnPosition("04_198003_042", 3f, talismanPaperItem.data.transform.position, talismanPaperItem.data.transform.rotation);
			}
		}
	}
}
