using System;
using Azur.Gameplay.Core.Misc;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeakBreakStateMachine
{
	public enum EStateChangeSource
	{
		Local,
		Server
	}

	private EntityHandle m_entityHandle;

	private MyFloat m_lastDamageTime = 0;

	private AliveEntity m_entity => m_entityHandle?.GetEntity<AliveEntity>();

	public EWeakBreakState State => m_entity.data.controlProperty.GetWeakState();

	public float WeakTime { get; private set; }

	public float CurWeakTime { get; private set; }

	public float WeakEndTime { get; private set; }

	public float CurWeakEndTime { get; private set; }

	public event Action<EWeakBreakState, EWeakBreakState, EStateChangeSource> OnStateChanged;

	public void Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_lastDamageTime = 0;
	}

	public void ChangeState(EWeakBreakState newState)
	{
		if (WeakBreakSystem.UseLocalBreakLogic)
		{
			EWeakBreakState state = State;
			m_entity.data.controlProperty.SetWeakState(newState);
			ApplyTimingForState(newState);
			OnStateChanged?.Invoke(state, newState, EStateChangeSource.Local);
		}
	}

	public void ApplyFromServer(EWeakBreakState serverState, EStateChangeSource source = EStateChangeSource.Server)
	{
		EWeakBreakState state = State;
		if (state != serverState)
		{
			m_entity.data.controlProperty.SetWeakState(serverState);
			OnStateChanged?.Invoke(state, serverState, source);
		}
		RecoverByBreakData();
	}

	private void ApplyTimingForState(EWeakBreakState newState)
	{
		switch (newState)
		{
		case EWeakBreakState.None:
			WeakTime = 0f;
			CurWeakTime = 0f;
			WeakEndTime = 0f;
			CurWeakEndTime = 0f;
			break;
		case EWeakBreakState.WeakBreaking:
			WeakTime = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(219, isRatio: true);
			CurWeakTime = 0f;
			WeakEndTime = 0f;
			CurWeakEndTime = 0f;
			break;
		case EWeakBreakState.LittleWeakBreaking:
			WeakTime = ((m_entity.data is MonsterData { config: var config }) ? (config.kinsHitTime / 1000f) : 0f);
			CurWeakTime = 0f;
			WeakEndTime = 0f;
			CurWeakEndTime = 0f;
			break;
		case EWeakBreakState.WeakBreakEnding:
		case EWeakBreakState.LittleWeakBreakEnding:
			WeakEndTime = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(220, isRatio: true);
			CurWeakEndTime = 0f;
			WeakTime = 0f;
			CurWeakTime = 0f;
			break;
		}
	}

	public void Tick(float deltaTime)
	{
		if (WeakBreakSystem.UseLocalBreakLogic && m_entity != null)
		{
			if (!m_entity.data.controlProperty.isRage)
			{
				m_lastDamageTime += (MyFloat)deltaTime;
			}
			EWeakBreakState state = State;
			switch (state)
			{
			case EWeakBreakState.None:
				TickNone(deltaTime);
				break;
			case EWeakBreakState.WeakBreaking:
			case EWeakBreakState.LittleWeakBreaking:
				TickBreaking(state, deltaTime);
				break;
			case EWeakBreakState.WeakBreakEnding:
			case EWeakBreakState.LittleWeakBreakEnding:
				TickEnding(deltaTime);
				break;
			}
		}
	}

	private void TickNone(float deltaTime)
	{
		float weaknessPoint = m_entity.data.aliveProperty.weaknessPoint;
		float battlePropertyCurrentValue = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(217, isRatio: true);
		if (battlePropertyCurrentValue > 0f && m_lastDamageTime > battlePropertyCurrentValue)
		{
			float battlePropertyCurrentValue2 = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(218, isRatio: true);
			float battlePropertyCurrentValue3 = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(201);
			m_entity.data.aliveProperty.SetWeaknessPoint(m_entity.data.aliveProperty.weaknessPoint + battlePropertyCurrentValue2 * deltaTime * battlePropertyCurrentValue3);
			if (Mathf.FloorToInt(weaknessPoint) != Mathf.FloorToInt(m_entity.data.aliveProperty.weaknessPoint))
			{
				DamageService.SyncBreakData(m_entityHandle);
			}
		}
	}

	private void TickBreaking(EWeakBreakState state, float deltaTime)
	{
		if ((!(m_entity is MonsterEntity monsterEntity) || !monsterEntity.data.IsInBreakCombineState) && (m_entity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air || m_entity.data.characterControlProperty.IsGrounded() || m_entity.data.characterControlProperty.swim) && WeakTime > 0f)
		{
			CurWeakTime += deltaTime;
			float battlePropertyCurrentValue = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(201);
			float num = CurWeakTime / WeakTime;
			num = ((num >= 1f) ? 1f : num);
			if (state == EWeakBreakState.WeakBreaking)
			{
				float v = Mathf.Lerp(0f, battlePropertyCurrentValue, num);
				m_entity.data.aliveProperty.SetWeaknessPoint(v);
				DamageService.SyncBreakData(m_entityHandle);
			}
			if (num >= 1f)
			{
				ChangeState((state == EWeakBreakState.WeakBreaking) ? EWeakBreakState.WeakBreakEnding : EWeakBreakState.LittleWeakBreakEnding);
			}
		}
	}

	private void TickEnding(float deltaTime)
	{
		if (WeakEndTime > 0f)
		{
			CurWeakEndTime += deltaTime;
			if (CurWeakEndTime >= WeakEndTime)
			{
				ChangeState(EWeakBreakState.None);
			}
		}
	}

	public void ForceFinishBreaking()
	{
		if (WeakBreakSystem.UseLocalBreakLogic)
		{
			CurWeakTime = WeakTime;
		}
	}

	public void OnDamageTaken()
	{
		m_lastDamageTime = 0;
	}

	public void SyncLittleWeakStateBySTime()
	{
		if (!WeakBreakSystem.UseLocalBreakLogic || !(m_entity is MonsterEntity monsterEntity))
		{
			return;
		}
		ulong enterBreakStateStartTime = monsterEntity.data.EnterBreakStateStartTime;
		float num = monsterEntity.data.config.kinsHitTime / 1000f;
		float battlePropertyCurrentValue = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(220, isRatio: true);
		float num2 = num + battlePropertyCurrentValue;
		double num3 = (TimeUtility.NowMillisecond - (double)enterBreakStateStartTime) / 1000.0;
		if (num3 < (double)num2)
		{
			if (num3 < (double)num)
			{
				monsterEntity.data.controlProperty.SetWeakState(EWeakBreakState.LittleWeakBreaking);
				WeakTime = num;
				WeakEndTime = 0f;
				CurWeakTime = (float)num3;
				CurWeakEndTime = 0f;
			}
			else
			{
				monsterEntity.data.controlProperty.SetWeakState(EWeakBreakState.LittleWeakBreakEnding);
				WeakTime = 0f;
				WeakEndTime = battlePropertyCurrentValue;
				CurWeakTime = 0f;
				CurWeakEndTime = (float)(num3 - (double)num);
			}
		}
		else if (State == EWeakBreakState.LittleWeakBreaking || State == EWeakBreakState.LittleWeakBreakEnding)
		{
			WeakTime = num;
			WeakEndTime = battlePropertyCurrentValue;
			CurWeakTime = num;
			CurWeakEndTime = battlePropertyCurrentValue;
		}
	}

	public void RecoverByBreakData()
	{
		CurWeakTime = 0f;
		CurWeakEndTime = 0f;
		WeakEndTime = 0f;
		WeakTime = 0f;
		float weaknessPointMax = m_entity.data.aliveProperty.weaknessPointMax;
		switch (State)
		{
		case EWeakBreakState.WeakBreaking:
		{
			WeakTime = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(219, isRatio: true);
			float weaknessPoint = m_entity.data.aliveProperty.weaknessPoint;
			CurWeakTime = ((weaknessPointMax > 0f) ? (weaknessPoint / weaknessPointMax * WeakTime) : 0f);
			break;
		}
		case EWeakBreakState.LittleWeakBreaking:
		case EWeakBreakState.LittleWeakBreakEnding:
			if (WeakBreakSystem.UseLocalBreakLogic)
			{
				SyncLittleWeakStateBySTime();
			}
			else
			{
				ApplyTimingForState(State);
			}
			break;
		case EWeakBreakState.WeakBreakEnding:
			CurWeakEndTime = 0f;
			WeakEndTime = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(220, isRatio: true);
			break;
		case EWeakBreakState.None:
			break;
		}
	}

	public void Reset()
	{
		Clear();
		m_entityHandle = null;
	}

	public void Clear()
	{
		WeakTime = 0f;
		CurWeakTime = 0f;
		WeakEndTime = 0f;
		CurWeakEndTime = 0f;
		m_lastDamageTime = 0;
	}
}
