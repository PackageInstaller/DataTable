using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveCounterActionSystem : ISystem, IClass, IUpdate, ITransmit
{
	public enum EState
	{
		NULL,
		Increase,
		IncreaseFinish,
		IncreaseOnce,
		Keep,
		WaiteDecrease,
		Decrease
	}

	public float m_stateDuration;

	private EntityHandle m_aliveEntity;

	private AIProperty m_aiProperty;

	private EState m_state;

	public EState State
	{
		get
		{
			return m_state;
		}
		set
		{
			EState state = m_state;
			m_state = value;
			OnStateEnter(state, m_state);
		}
	}

	public string className { get; set; } = "AliveCounterActionSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	private void OnStateEnter(EState oldState, EState state)
	{
		if (oldState != state || (oldState == EState.Increase && state == EState.Increase))
		{
			if (state == EState.Increase)
			{
				StartCACounter();
			}
			m_stateDuration = 0f;
		}
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_aliveEntity = entity;
		m_aiProperty = m_aliveEntity.GetEntity<AliveEntity>().data.aiProperty;
		m_aliveEntity.GetEntity<AliveEntity>().handler.onFsmStateChange.Add(OnFsmStateSwitch);
	}

	void IClass.OnReset()
	{
		m_stateDuration = 0f;
		m_aliveEntity = null;
		m_aiProperty = null;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("AliveCounterActionSystem::OnUpdate"))
		{
			EFsmStateType currentFsmStateType = m_aliveEntity.GetEntity<AliveEntity>().state.currentFsmStateType;
			AliveProperty aliveProperty = m_aliveEntity.GetEntity<AliveEntity>().data.aliveProperty;
			OnFsmStateUpdate(currentFsmStateType);
			if (!(m_aiProperty.counterActionThreshold > 0f) || State == EState.NULL)
			{
				return;
			}
			m_stateDuration += TimeManager.localTimeScale * deltaTime;
			switch (State)
			{
			case EState.Increase:
			{
				float battlePropertyCurrentValue2 = aliveProperty.GetBattlePropertyCurrentValue(401);
				if (m_stateDuration >= battlePropertyCurrentValue2)
				{
					State = EState.IncreaseFinish;
					break;
				}
				float num4 = TimeManager.localTimeScale * deltaTime;
				float counterActionValue3 = Mathf.Min(m_aiProperty.counterActionThreshold, m_aiProperty.counterActionValue + num4);
				m_aiProperty.SetCounterActionValue(counterActionValue3);
				break;
			}
			case EState.IncreaseOnce:
			{
				float battlePropertyCurrentValue = aliveProperty.GetBattlePropertyCurrentValue(401);
				if (m_stateDuration >= battlePropertyCurrentValue)
				{
					State = EState.IncreaseFinish;
				}
				else
				{
					float num2 = TimeManager.localTimeScale * deltaTime;
					float counterActionValue2 = Mathf.Min(m_aiProperty.counterActionThreshold, m_aiProperty.counterActionValue + num2);
					m_aiProperty.SetCounterActionValue(counterActionValue2);
				}
				State = EState.NULL;
				break;
			}
			case EState.WaiteDecrease:
			{
				float num3 = m_aiProperty.aiCAValueKeepDuration;
				if (m_stateDuration >= num3)
				{
					State = EState.Decrease;
				}
				break;
			}
			case EState.Decrease:
			{
				float num = -1f * aliveProperty.GetBattlePropertyCurrentValue(403) * TimeManager.localTimeScale * deltaTime;
				float counterActionValue = Mathf.Max(0f, m_aiProperty.counterActionValue + num);
				m_aiProperty.SetCounterActionValue(counterActionValue);
				if (m_aiProperty.counterActionValue <= 0f)
				{
					ClearCACounter();
				}
				break;
			}
			case EState.IncreaseFinish:
			case EState.Keep:
				break;
			}
		}
	}

	void IUpdate.OnLateUpdate()
	{
	}

	private bool IsInAbnormalControlState()
	{
		ControlProperty controlProperty = m_aliveEntity.GetEntity<AliveEntity>().data.controlProperty;
		if (!controlProperty.underFrozen && !controlProperty.HasControlElement(EControlElementType.Stun) && !controlProperty.HasControlElement(EControlElementType.Silence) && !controlProperty.HasControlElement(EControlElementType.Bond) && !controlProperty.HasControlElement(EControlElementType.Sleep))
		{
			return controlProperty.HasControlElement(EControlElementType.MindControl);
		}
		return true;
	}

	private void OnFsmStateSwitch(EFsmStateType source, EFsmStateType dest)
	{
		if (m_aliveEntity.GetEntity<AliveEntity>().data.controlProperty.inWeakState || m_aliveEntity.GetEntity<AliveEntity>().data.controlProperty.inLittleWeakState)
		{
			if (State != EState.IncreaseOnce)
			{
				State = EState.Keep;
			}
			return;
		}
		if (IsInAbnormalControlState())
		{
			if (State != EState.IncreaseOnce)
			{
				State = EState.Keep;
			}
			return;
		}
		if (dest == EFsmStateType.Hit || dest == EFsmStateType.KnockUp || dest == EFsmStateType.HeavyHit)
		{
			State = EState.Increase;
		}
		if (dest == EFsmStateType.Hit || dest == EFsmStateType.KnockUp)
		{
			StartCACounter();
		}
	}

	private void OnFsmStateUpdate(EFsmStateType _fsmState)
	{
		if (m_aliveEntity.GetEntity<AliveEntity>().data.controlProperty.inWeakState || m_aliveEntity.GetEntity<AliveEntity>().data.controlProperty.inLittleWeakState)
		{
			if (State != EState.IncreaseOnce)
			{
				State = EState.Keep;
			}
		}
		else if (IsInAbnormalControlState())
		{
			if (State != EState.IncreaseOnce)
			{
				State = EState.Keep;
			}
		}
		else if ((uint)(_fsmState - 9) <= 1u)
		{
			if (State == EState.IncreaseFinish)
			{
				State = EState.Keep;
			}
		}
		else if (State == EState.IncreaseFinish || State == EState.Keep)
		{
			State = EState.WaiteDecrease;
		}
	}

	private void StartCACounter()
	{
		AliveProperty aliveProperty = m_aliveEntity.GetEntity<AliveEntity>().data.aliveProperty;
		if (m_aiProperty.counterActionThreshold <= 0f)
		{
			m_stateDuration = 0f;
			m_aiProperty.SetCounterActionValue(0f);
			float battlePropertyCurrentValue = aliveProperty.GetBattlePropertyCurrentValue(121);
			float num = RandomUtility.Range(-MyFloat.One, MyFloat.One) * (aliveProperty.GetBattlePropertyCurrentValue(404) / 100f);
			m_aiProperty.SetCounterActionThreshold(battlePropertyCurrentValue * (1f + num));
			float battlePropertyCurrentValue2 = aliveProperty.GetBattlePropertyCurrentValue(402);
			m_aiProperty.SetAiCAValueKeepDuration(Mathf.FloorToInt(battlePropertyCurrentValue2));
		}
	}

	private void ClearCACounter()
	{
		m_stateDuration = 0f;
		m_aiProperty.SetCounterActionThreshold(0f);
		m_aiProperty.SetCounterActionValue(0f);
		m_aiProperty.SetAiCAValueKeepDuration(0);
		State = EState.NULL;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.ClearCACounter:
			ClearCACounter();
			break;
		case ETransmitType.EnterWeakState:
			StartCACounter();
			State = EState.IncreaseOnce;
			break;
		}
	}
}
