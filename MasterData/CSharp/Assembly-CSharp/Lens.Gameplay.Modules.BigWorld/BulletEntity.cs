using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Service;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletEntity : AliveEntity
{
	private Transform m_parent;

	private IUpdate m_moveSystem;

	private EffectSystem m_effectSystem;

	private int m_effectUpdatePhase;

	private int m_effectUpdateTickParity;

	protected float m_remainder;

	protected IUpdate m_logicSystem;

	protected float m_curLogicDeltaTime;

	private bool m_isLogicVisualDivide;

	private Vector3 m_initialVisualOffset;

	private Vector3 m_visualOffset;

	private bool m_hasVisualOffset;

	public EventListHandler<float> updateHandler = new EventListHandler<float>();

	public EventListHandler onResetHandler = new EventListHandler();

	public override string className => "BulletEntity";

	public new BulletData data { get; private set; }

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = (BulletData)data;
		base.Ctor(data, handler);
		m_remainder = 0f;
		int entityId = this.data.entityId;
		m_effectUpdatePhase = (entityId ^ (entityId >> 16)) & 1;
		m_effectUpdateTickParity = 0;
	}

	protected override void AddService()
	{
		List<INetwork> aliveNetworks = m_aliveNetworks;
		BulletNetWork item = (base.bulletNetWork = new BulletNetWork());
		aliveNetworks.Add(item);
	}

	public override void OnUpdate()
	{
		List<IUpdate> list = null;
		list = m_updatesEveryFrame;
		if (!data.active || data.isPaused)
		{
			return;
		}
		float bullet_fixed_deltaTime = BattleManager.combatEffectProcessManager.bullet_fixed_deltaTime;
		float num = deltaTime;
		if (data.IsRunning())
		{
			if (data.logicFrame == 0)
			{
				if (data.isMainControl)
				{
					m_logicSystem.OnUpdateDeltaTime(0f);
				}
				else if (data.netTimer > 0f)
				{
					num += data.netTimer;
				}
			}
			SkillUtility.UpdateSkillFrame(num, ref m_remainder, out var _updateCount);
			for (int i = 0; i < _updateCount; i++)
			{
				if (data.owner == null)
				{
					data.StopRunning();
					break;
				}
				AliveEntity entity = data.owner.GetEntity<AliveEntity>();
				if (entity == null || !entity.IsValid() || !entity.data.active)
				{
					data.StopRunning();
					break;
				}
				if (entity.data.isMainControl && !data.isMainControl)
				{
					data.StopRunning();
					break;
				}
				data.SetLifetime(data.lifeTime + TimeManager.fixedDeltaTime);
				m_moveSystem?.OnUpdateDeltaTime(TimeManager.fixedDeltaTime);
				m_curLogicDeltaTime += TimeManager.fixedDeltaTime;
				if (m_curLogicDeltaTime >= bullet_fixed_deltaTime)
				{
					m_logicSystem.OnUpdateDeltaTime(m_curLogicDeltaTime);
					m_curLogicDeltaTime = 0f;
				}
			}
		}
		int effectUpdateTickParity = m_effectUpdateTickParity;
		if (m_effectSystem != null && !data.controlProperty.background)
		{
			m_effectUpdateTickParity ^= 1;
		}
		for (int j = 0; j < list.Count; j++)
		{
			IUpdate update = list.get_Item(j);
			if (!(update is IBulletChasingFrames) && (m_effectSystem == null || update != m_effectSystem || !Macro.BULLET_EFFECT_UPDATE_STAGGER || data.controlProperty.background || m_effectSystem.requiresImmediateUpdate || effectUpdateTickParity == m_effectUpdatePhase) && update != null)
			{
				IUpdate update2 = update;
				update2.OnUpdateDeltaTime(deltaTime);
			}
		}
		updateHandler.Invoke(deltaTime);
	}

	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (m_hasVisualOffset)
		{
			float num = Mathf.Clamp01(data.lifeTime / data.visualLerpTime);
			if (num >= 1f)
			{
				m_visualOffset = Vector3.zero;
				m_hasVisualOffset = false;
			}
			else
			{
				m_visualOffset = m_initialVisualOffset * (1f - num);
			}
			SetPosition(data.curPos + m_visualOffset);
		}
		else
		{
			SetPosition(data.curPos);
		}
		SetRotation(data.curRotation);
		if (data.curBulletState == EBulletState.Dead)
		{
			data.SetBulletState(EBulletState.None);
			OnRemove();
		}
	}

	public override void LateUpdate_TransformLerp()
	{
	}

	protected void OnRemove()
	{
		EntityManager.RemoveEntityWithEntityId(data.entityId);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		m_parent = GetParent().transform;
		m_parent.position = data.bornPosition;
		m_parent.rotation = data.bornRotation;
		data.transform.Initialize(m_parent.gameObject);
		if (data.IsBulletKiBoNestCoopScale())
		{
			data.SetLocalScale(data.GetBulletKiBoNestCoopScale() * Vector3.one);
		}
		else
		{
			data.SetLocalScale(Vector3.one);
		}
		data.SetMediaPackWrap(m_parent, BindHandle);
		if (data.isLogicVisualDivide && data.visualLerpTime > 0f)
		{
			m_initialVisualOffset = data.visualBornPosition - data.bornPosition;
			m_visualOffset = m_initialVisualOffset;
			m_hasVisualOffset = true;
			m_parent.position = data.bornPosition + m_visualOffset;
		}
		data.SetBulletState(EBulletState.BulletRunning);
		data.SetAliveState(EEntityAliveState.Alive);
		AliveEntity aliveEntity = data.owner?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.controlProperty.isForceLowQuality)
		{
			data.controlProperty.SetForceLowQuality(force: true);
		}
	}

	public override void OnReset()
	{
		onResetHandler.Invoke();
		onResetHandler.Clear();
		data.SetLocalScale(Vector3.one);
		EntityManager.FreeBulletParent(m_parent.gameObject);
		base.OnReset();
		m_curLogicDeltaTime = 0f;
		m_moveSystem = null;
		m_logicSystem = null;
		m_effectSystem = null;
		m_effectUpdatePhase = 0;
		m_effectUpdateTickParity = 0;
		m_initialVisualOffset = Vector3.zero;
		m_visualOffset = Vector3.zero;
		m_hasVisualOffset = false;
	}

	private GameObject GetParent()
	{
		return EntityManager.GetBulletParent();
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem((ISystem)(m_moveSystem = ClassManager.Get<BulletMoveSystem>()));
		await AddSystem((ISystem)(m_logicSystem = ClassManager.Get<BulletLogicSystem>()));
		await AddSystem(ClassManager.Get<BulletAliveSystem>());
		m_effectSystem = ClassManager.Get<EffectSystem>();
		await AddSystem(m_effectSystem);
		await AddSystem(ClassManager.Get<EntitySoundSystem>(), _token);
	}
}
