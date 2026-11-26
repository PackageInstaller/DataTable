using Azur.Gameplay.Log;
using Azur.Gameplay.WorldScreenHud;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class NpcAlertSystem : AlertSystem
{
	public const float DEFAULT_STRONG_ALERT_VALUE_EDGE = 100f;

	public const float WEAK_ALERT_VALUE_EDGE = 5f;

	private bool m_IsRunning;

	private float m_StrongAlertRadius;

	private float m_WeakAlertRadius;

	private float m_WeakAlertAngle;

	private float m_AlertHeight;

	private float m_AlertValueKeepTime;

	private float m_WeakAlertValueAdd;

	private float m_StrongAlertValueAdd;

	private float m_CommonAlertValueDel;

	private float m_StrongAlertValueEdge;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_EntityType = EAlertEntityType.Npc;
		m_TickRandomFrame = Random.Range(1, 6);
		m_CurTick = m_TickRandomFrame;
		m_PassTime = 0f;
		InitConfigData(entity);
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_IsRunning && !m_IsBlockBattle)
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

	protected override void UpdateAlertState()
	{
		UpdateAlertValue();
	}

	protected override void RefreshAlertType(EAlertRefreshType alertRefreshType, float passTime)
	{
		float num = 0f;
		float num2 = 0f;
		switch (alertRefreshType)
		{
		case EAlertRefreshType.StrongAlert:
			num = m_StrongAlertValueAdd * passTime;
			break;
		case EAlertRefreshType.WeakAlert:
			num = m_WeakAlertValueAdd * passTime;
			break;
		default:
			num2 = m_CommonAlertValueDel * passTime;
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
		value = Mathf.Clamp(value, 0f, m_EntityData.alertData.alertMaxValue);
		m_EntityData.alertData.alertValue = value;
		EAlertType eAlertType = EAlertType.None;
		if (value >= m_EntityData.alertData.alertStrongEdge)
		{
			eAlertType = EAlertType.Strong;
		}
		else if (value >= m_EntityData.alertData.alertWeakEdge)
		{
			eAlertType = EAlertType.Weak;
		}
		if (eAlertType != m_EntityData.alertData.alertType)
		{
			OnAlertTypeChanged(eAlertType);
		}
	}

	protected override void InitConfigData(EntityHandle entity)
	{
		if (entity != null)
		{
			m_Entity = entity;
			m_EntityData = m_Entity?.entity.data as NpcData;
			if (m_EntityData != null)
			{
				m_EntityData.alertData.alertType = EAlertType.None;
				m_EntityData.alertData.alertValue = 0f;
				m_EntityData.alertData.alertMaxValue = 100f;
				m_EntityData.alertData.alertStrongEdge = 100f;
				m_EntityData.alertData.alertWeakEdge = 5f;
				m_EntityData.alertData.isNpcAlert = true;
			}
			else
			{
				MJLog.LogError("NpcAlertSystem必须在NPCEntity上运行！");
			}
		}
	}

	protected override void InitChecker()
	{
		if (!m_IsRunning)
		{
			return;
		}
		SectorRangeChecker sectorRangeChecker;
		if (m_Checkers.TryGetValue(EAlertCheckerType.WeakAlertChecker, out var value))
		{
			sectorRangeChecker = value as SectorRangeChecker;
			if (sectorRangeChecker != null)
			{
				goto IL_0036;
			}
		}
		sectorRangeChecker = ClassManager.Get<SectorRangeChecker>();
		m_Checkers.Add(EAlertCheckerType.WeakAlertChecker, sectorRangeChecker);
		goto IL_0036;
		IL_0036:
		sectorRangeChecker.Init(m_WeakAlertRadius, m_WeakAlertAngle, m_AlertHeight);
		SectorRangeChecker sectorRangeChecker2;
		if (m_Checkers.TryGetValue(EAlertCheckerType.StrongAlertChecker, out var value2))
		{
			sectorRangeChecker2 = value2 as SectorRangeChecker;
			if (sectorRangeChecker2 != null)
			{
				goto IL_007b;
			}
		}
		sectorRangeChecker2 = ClassManager.Get<SectorRangeChecker>();
		m_Checkers.Add(EAlertCheckerType.StrongAlertChecker, sectorRangeChecker2);
		goto IL_007b;
		IL_007b:
		sectorRangeChecker2.Init(m_StrongAlertRadius, 360f, m_AlertHeight);
		VisibleRangeChecker visibleRangeChecker;
		if (m_Checkers.TryGetValue(EAlertCheckerType.VisibleChecker, out var value3))
		{
			visibleRangeChecker = value3 as VisibleRangeChecker;
			if (visibleRangeChecker != null)
			{
				goto IL_00c4;
			}
		}
		visibleRangeChecker = ClassManager.Get<VisibleRangeChecker>();
		m_Checkers.Add(EAlertCheckerType.VisibleChecker, visibleRangeChecker);
		goto IL_00c4;
		IL_00c4:
		visibleRangeChecker.Init(m_WeakAlertRadius, m_Entity);
	}

	protected override void OnAlertTypeChanged(EAlertType curAlertType)
	{
		m_Entity.entity.data.gameplayTagContainer.RemoveTag("LogicState.Alert");
		switch (curAlertType)
		{
		case EAlertType.Weak:
			m_EntityData.alertData.forbidDelLeftTime = m_AlertValueKeepTime;
			m_Entity.entity.data.gameplayTagContainer.AddTag("LogicState.Alert.Weak");
			break;
		case EAlertType.Strong:
			m_EntityData.alertData.forbidDelLeftTime = m_AlertValueKeepTime;
			m_Entity.entity.data.gameplayTagContainer.AddTag("LogicState.Alert.Strong");
			break;
		}
		if (m_Entity.entity is NpcEntity npcEntity)
		{
			AlertTypeChangeInfo value = new AlertTypeChangeInfo
			{
				prevAlertType = m_EntityData.alertData.alertType,
				curAlertType = curAlertType
			};
			npcEntity.handler.onAlertStateChanged.Invoke(value);
		}
		m_EntityData.alertData.alertType = curAlertType;
	}

	public override void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.HandleNpcAlertSystem || !(args is NpcAlertSystemHandleArgs npcAlertSystemHandleArgs) || m_IsRunning == npcAlertSystemHandleArgs.isActivate)
		{
			return;
		}
		m_IsRunning = npcAlertSystemHandleArgs.isActivate;
		OverrideAlertData(npcAlertSystemHandleArgs);
		ResetAlertData();
		m_EntityData.alertData.hudShowMode = npcAlertSystemHandleArgs.showMode;
		if (m_IsRunning)
		{
			m_Entity.entity.data.gameplayTagContainer.AddTag("LogicState");
			OverrideConfigData();
			InitChecker();
		}
		if (npcAlertSystemHandleArgs.showMode != EAlertHudShowMode.ScreenHud)
		{
			return;
		}
		ScreenHudEntityBase hudEntity2;
		if (m_IsRunning)
		{
			if (!AzurWorld.screenHudMgr.TryGetHudEntity(m_Entity, EScreenHudType.Alert, out var _))
			{
				AzurWorld.screenHudMgr.RegisterHud(EScreenHudType.Alert, m_Entity);
			}
		}
		else if (AzurWorld.screenHudMgr.TryGetHudEntity(m_Entity, EScreenHudType.Alert, out hudEntity2))
		{
			AzurWorld.screenHudMgr.UnregisterHud(EScreenHudType.Alert, m_Entity);
		}
	}

	private void OverrideAlertData(NpcAlertSystemHandleArgs args)
	{
		m_StrongAlertRadius = args.strongAlertRadius;
		m_WeakAlertRadius = args.weakAlertRadius;
		m_WeakAlertAngle = args.weakAlertAngle;
		m_AlertHeight = args.alertHeight;
		m_AlertValueKeepTime = args.alertValueKeepTime;
		m_WeakAlertValueAdd = args.weakAlertValueAdd;
		m_StrongAlertValueAdd = args.strongAlertValueAdd;
		m_CommonAlertValueDel = args.commonAlertValueDel;
		m_StrongAlertValueEdge = args.strongAlertValueEdge;
	}

	private void OverrideConfigData()
	{
		if (m_EntityData != null)
		{
			m_EntityData.alertData.alertStrongEdge = m_StrongAlertValueEdge;
		}
	}

	private void UpdateAlertValue()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			Vector3 position = controllingEntity.entity.transform.position;
			EAlertRefreshType alertRefreshType = EAlertRefreshType.None;
			if (IsInRange(EAlertCheckerType.StrongAlertChecker, position))
			{
				alertRefreshType = EAlertRefreshType.StrongAlert;
			}
			else if (IsInRange(EAlertCheckerType.WeakAlertChecker, position) && IsInRange(EAlertCheckerType.VisibleChecker, position))
			{
				alertRefreshType = EAlertRefreshType.WeakAlert;
			}
			RefreshAlertType(alertRefreshType, m_PassTime);
		}
	}
}
