using System;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldWaitColliderLoadSystem : BaseManualUpdateSystem
{
	private bool m_pauseInited;

	private const int CanOpenStateCount = 2;

	private int m_CanOpenStateIndex;

	private bool m_HaveOpenState;

	private float m_LastLogTime;

	private EntityHandle m_EntityHandle;

	public override bool staticBeforeUpdateCondition => true;

	public override bool staticLateUpdateCondition => false;

	public override int UpdateInterval
	{
		get
		{
			if (!m_HaveOpenState)
			{
				return 1;
			}
			return 5;
		}
	}

	private AliveEntity m_Entity => m_EntityHandle?.GetEntity<AliveEntity>();

	public override string className { get; set; } = "WorldWaitColliderLoadSystem";

	public override bool isUpdateFrameAble { get; }

	public override void OnReset()
	{
		m_Entity.state?.SetPause(pause: false, EFsmPauseSourceType.WaitLoadCollider);
		m_EntityHandle = null;
		m_CanOpenStateIndex = 0;
		m_LastLogTime = 0f;
		m_pauseInited = false;
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		m_HaveOpenState = false;
		m_pauseInited = false;
	}

	public override void OnBeforeUpdate()
	{
		if (!m_pauseInited)
		{
			m_Entity.state.SetPause(pause: true, EFsmPauseSourceType.WaitLoadCollider);
			m_pauseInited = true;
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		CheckOpenState();
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		if (m_Entity == null || !m_Entity.data.active)
		{
			return false;
		}
		if (m_HaveOpenState)
		{
			return NeedFallThroughCheck();
		}
		return true;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void CheckOpenState()
	{
		if (m_Entity == null || !m_Entity.data.active)
		{
			return;
		}
		if (!m_HaveOpenState)
		{
			bool flag = m_Entity.IsInCollisionArea();
			if (flag)
			{
				m_CanOpenStateIndex = Math.Min(m_CanOpenStateIndex + 1, 2);
			}
			if (m_CanOpenStateIndex >= 2)
			{
				m_Entity.state.SetPause(pause: false, EFsmPauseSourceType.WaitLoadCollider);
				m_HaveOpenState = true;
				PrintDebugInfo(flag, isForce: true);
			}
			else
			{
				PrintDebugInfo(flag);
			}
		}
		if (m_Entity.state.Paused || (BattleManager.IsInBattle(m_EntityHandle) && m_Entity.data.entityType == EEntityType.Monster))
		{
			return;
		}
		Vector3 position = m_Entity.data.GetPosition();
		if (m_Entity.data is WorldEntityData worldEntityData && worldEntityData.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			float num = Mathf.Min(0f, worldEntityData.bornPos.y - 200f);
			if (m_Entity.characterMovement.velocity.y < 0f && position.y < num)
			{
				MJLog.LogError("Entity掉地底了：worldId-{0} worldMapId-{1} objectType-{2} Entity-{3} Pos-{4}", worldEntityData.worldId, worldEntityData.worldMapId, worldEntityData.worldType, m_Entity, position, ELogModule.World);
				m_Entity.SafeSetPosition(worldEntityData.bornPos);
				m_HaveOpenState = false;
				m_CanOpenStateIndex = 0;
			}
		}
	}

	private bool NeedFallThroughCheck()
	{
		if (BattleManager.IsInBattle(m_EntityHandle) && m_Entity.data.entityType == EEntityType.Monster)
		{
			return false;
		}
		if (m_Entity.data is WorldEntityData worldEntityData)
		{
			return worldEntityData.controlProperty.currentMoveType != ControlProperty.EMoveType.Air;
		}
		return false;
	}

	private void PrintDebugInfo(bool haveCollider, bool isForce = false)
	{
		float time = Time.time;
		if ((time - m_LastLogTime > 1f) | isForce)
		{
			m_LastLogTime = time;
		}
	}
}
