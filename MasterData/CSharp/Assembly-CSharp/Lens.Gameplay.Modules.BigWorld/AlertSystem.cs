using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AlertSystem : ISystem, IClass, IUpdate, ITransmit
{
	protected EAlertEntityType m_EntityType;

	protected EntityHandle m_Entity;

	protected WorldProperty m_WorldProperty;

	protected WorldEntityData m_EntityData;

	protected Dictionary<EAlertCheckerType, BaseRangeChecker> m_Checkers = new Dictionary<EAlertCheckerType, BaseRangeChecker>();

	protected int m_TickRandomFrame;

	protected int m_CurTick;

	protected float m_PassTime;

	protected bool m_IsBlockBattle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AlertSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticLateUpdateCondition => false;

	public bool staticBeforeUpdateCondition => false;

	public virtual async UniTask Initialize(EntityHandle entity)
	{
		m_TickRandomFrame = Random.Range(1, 6);
		m_CurTick = m_TickRandomFrame;
		m_PassTime = 0f;
		InitConfigData(entity);
		InitChecker();
	}

	public void OnLateUpdate()
	{
	}

	public void OnBeforeUpdate()
	{
	}

	public virtual void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_WorldProperty != null && !m_IsBlockBattle)
		{
			m_CurTick--;
			m_PassTime += deltaTime * m_Entity.entity.timeScale;
			if (m_CurTick <= 0)
			{
				m_CurTick = m_TickRandomFrame;
				UpdateRangeChecker();
				UpdateAlertState();
				m_PassTime = 0f;
			}
		}
	}

	protected virtual void UpdateAlertState()
	{
	}

	protected virtual void OnAlertTypeChanged(EAlertType curAlertType)
	{
	}

	protected virtual void RefreshAlertType(EAlertRefreshType alertRefreshType, float passTime)
	{
		float num = 0f;
		float num2 = 0f;
		switch (alertRefreshType)
		{
		case EAlertRefreshType.StrongAlert:
			num = m_WorldProperty.GetFloatProperty("strongAlertValueAdd") * passTime;
			break;
		case EAlertRefreshType.WeakAlert:
			num = m_WorldProperty.GetFloatProperty("weakAlertValueAdd") * passTime;
			break;
		case EAlertRefreshType.BackStart:
			num2 = m_WorldProperty.GetFloatProperty("backStartAlertValueDel") * passTime;
			break;
		default:
			num2 = m_WorldProperty.GetFloatProperty("commonAlertValueDel") * passTime;
			break;
		}
		if (m_EntityData.alertData.forbidDelLeftTime > 0f)
		{
			num2 = 0f;
			m_EntityData.alertData.forbidDelLeftTime -= passTime;
		}
		if (m_EntityData.alertData.forbidAddLeftTime > 0f)
		{
			num = 0f;
			m_EntityData.alertData.forbidAddLeftTime -= passTime;
		}
		float value = m_EntityData.alertData.alertValue + num - num2;
		m_EntityData.alertData.alertValue = Mathf.Clamp(value, 0f, m_EntityData.alertData.alertMaxValue);
		UpdateAlertType();
	}

	protected virtual void SetToMaxAlert()
	{
		m_EntityData.alertData.alertValue = m_EntityData.alertData.alertMaxValue;
		UpdateAlertType();
	}

	protected virtual void UpdateAlertType()
	{
		float alertValue = m_EntityData.alertData.alertValue;
		EAlertType eAlertType = EAlertType.None;
		if (alertValue >= m_EntityData.alertData.alertStrongEdge)
		{
			eAlertType = EAlertType.Strong;
		}
		else if (alertValue >= m_EntityData.alertData.alertWeakEdge)
		{
			eAlertType = EAlertType.Weak;
		}
		if (eAlertType != m_EntityData.alertData.alertType)
		{
			OnAlertTypeChanged(eAlertType);
		}
	}

	public virtual void OnReset()
	{
		m_WorldProperty = null;
		m_IsBlockBattle = false;
		ResetAlertData();
		RecycleChecker();
	}

	public virtual void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.SetToMaxAlert)
		{
			SetToMaxAlert();
		}
	}

	protected virtual void InitConfigData(EntityHandle entity)
	{
		if (entity != null)
		{
			switch (m_EntityType)
			{
			case EAlertEntityType.Npc:
				m_Entity = entity;
				m_EntityData = m_Entity?.GetEntity<NpcEntity>().data;
				m_WorldProperty = (m_Entity?.entity.data as NpcData)?.worldProperty;
				break;
			case EAlertEntityType.Monster:
				m_Entity = entity;
				m_EntityData = m_Entity?.GetEntity<MonsterEntity>().data;
				m_WorldProperty = (m_Entity?.entity.data as MonsterData)?.worldProperty;
				break;
			}
			m_EntityData.alertData.alertType = EAlertType.None;
			m_EntityData.alertData.alertValue = 0f;
			m_EntityData.alertData.alertMaxValue = 100f;
			if (m_WorldProperty != null)
			{
				m_EntityData.alertData.alertStrongEdge = m_WorldProperty.GetFloatProperty("strongAlertValueEdge");
				m_EntityData.alertData.alertWeakEdge = m_WorldProperty.GetFloatProperty("weakAlertValueEdge");
			}
		}
	}

	protected virtual void InitChecker()
	{
	}

	protected virtual void ResetAlertData()
	{
		BaseData data = m_Entity.entity.data;
		if (data.gameplayTagContainer.HasTag("LogicState"))
		{
			data.gameplayTagContainer.RemoveTag("LogicState");
		}
		if (m_EntityData.alertData.alertValue != 0f)
		{
			data.gameplayTagContainer.RemoveTag("LogicState.Alert");
			m_EntityData.alertData.alertType = EAlertType.None;
			m_EntityData.alertData.alertValue = 0f;
		}
	}

	private void RecycleChecker()
	{
		foreach (KeyValuePair<EAlertCheckerType, BaseRangeChecker> checker in m_Checkers)
		{
			if (checker.Value != null)
			{
				ClassManager.Free(checker.Value);
			}
		}
		m_Checkers.Clear();
	}

	protected void UpdateRangeChecker()
	{
		RelativeTransform transform = m_Entity.entity.transform;
		Vector3 position = transform.position;
		Vector3 forward = transform.forward;
		bool flag = false;
		foreach (KeyValuePair<EAlertCheckerType, BaseRangeChecker> checker in m_Checkers)
		{
			if (checker.Value is SectorRangeChecker sectorRangeChecker)
			{
				if (!flag)
				{
					forward.y = 0f;
					forward.Normalize();
					flag = true;
				}
				sectorRangeChecker.RefreshWithNormalizedForward(position, forward);
			}
			else if (checker.Value is CircleRangeChecker circleRangeChecker)
			{
				circleRangeChecker.Refresh(position);
			}
		}
	}

	protected bool IsInRange(EAlertCheckerType type, Vector3 position)
	{
		if (m_Checkers.TryGetValue(type, out var value))
		{
			return value.IsInRange(position);
		}
		return false;
	}

	protected bool IsEnterBattleAlertStateType()
	{
		if (m_WorldProperty == null)
		{
			return false;
		}
		return m_WorldProperty.GetIntProperty("alertStateType") == 1;
	}

	protected bool IsBattleEscape()
	{
		if (m_WorldProperty == null)
		{
			return false;
		}
		return m_WorldProperty.GetIntProperty("alertStateType") == 2;
	}
}
