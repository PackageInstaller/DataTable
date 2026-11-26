using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("矿洞滚地犰单击释放修复", 0)]
[Category("世界/解谜")]
[Description("矿洞滚地犰专用：左键松开后若蓄力技能仍未结束，直接停止蓄力并衔接滚动技能")]
public class PlayableKiboTransClickRepair : WorldFlowNode
{
	private const int DefaultMonsterId = 310056;

	private const int DefaultChargeSkillId = 31005651;

	private const int RollSkillId = 31005650;

	private const float RepairDelay = 0.05f;

	private ValueInput<int> m_MonsterId;

	private ValueInput<int> m_ChargeSkillId;

	private FlowOutput m_OnRepair;

	private Flow m_Flow;

	private bool m_IsListening;

	private bool m_AreEventsRegistered;

	private bool m_IsCharging;

	private bool m_IsRepairPending;

	private int m_ActiveMonsterId;

	private int m_ActiveChargeSkillId;

	private int m_ChargingEntityId;

	private int m_RepairTimer;

	protected override void RegisterPorts()
	{
		AddFlowInput("注册监听", OnListen);
		m_OnRepair = AddFlowOutput("修复技能时");
		m_MonsterId = AddValueInput<int>("怪物ID").SetDefaultAndSerializedValue(310056);
		m_ChargeSkillId = AddValueInput<int>("蓄力技能ID").SetDefaultAndSerializedValue(31005651);
	}

	protected override void OnStop()
	{
		StopListening();
	}

	private void OnListen(Flow flow)
	{
		StopRepairTimer();
		m_Flow = flow;
		m_ActiveMonsterId = m_MonsterId.value;
		m_ActiveChargeSkillId = m_ChargeSkillId.value;
		m_IsListening = true;
		ResetChargeState();
		RegisterEvents();
	}

	private void RegisterEvents()
	{
		if (!m_AreEventsRegistered)
		{
			ExternalManager.AddEvent(EExternalEventType.OnCastSkill, OnCastSkill);
			ExternalManager.AddEvent(EExternalEventType.OnStopSkill, OnStopSkill);
			InputManager.RegisterKeyInputRecord(OnInputKey);
			m_AreEventsRegistered = true;
		}
	}

	private void UnregisterEvents()
	{
		if (m_AreEventsRegistered)
		{
			ExternalManager.RemoveEvent(EExternalEventType.OnCastSkill, OnCastSkill);
			ExternalManager.RemoveEvent(EExternalEventType.OnStopSkill, OnStopSkill);
			InputManager.UnRegisterKeyInputRecord(OnInputKey);
			m_AreEventsRegistered = false;
		}
	}

	private void OnCastSkill(BaseEventArgs baseEventArgs)
	{
		if (m_IsListening && baseEventArgs is CommonIntEventArgs e)
		{
			if (e.intArg == m_ActiveChargeSkillId && IsCurrentTargetKibo(e.entityId))
			{
				ResetChargeState();
				m_ChargingEntityId = e.entityId;
				m_IsCharging = true;
			}
			else if (e.entityId == m_ChargingEntityId)
			{
				ResetChargeState();
			}
		}
	}

	private void OnInputKey(EInputKeyType inputKeyType, bool isPressed)
	{
		if ((!m_IsListening || !m_IsCharging || m_IsRepairPending || inputKeyType != EInputKeyType.EMainAttack) | isPressed)
		{
			return;
		}
		if (!IsCurrentTargetKibo(m_ChargingEntityId))
		{
			ResetChargeState();
			return;
		}
		AzurWorld instance = AzurWorld.Instance;
		if (instance?.worldTimer != null)
		{
			m_IsRepairPending = true;
			m_RepairTimer = instance.worldTimer.Once(OnRepairTimer, 0.05f);
		}
	}

	private void OnRepairTimer(float _)
	{
		StopRepairTimer();
		if (!m_IsListening || !m_IsCharging || !m_IsRepairPending || !IsCurrentTargetKibo(m_ChargingEntityId))
		{
			m_IsRepairPending = false;
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
		if (aliveEntity?.data == null || aliveEntity.data.skillSyncInfo.curSkillId != m_ActiveChargeSkillId)
		{
			ResetChargeState();
			return;
		}
		int chargingEntityId = m_ChargingEntityId;
		m_IsRepairPending = false;
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		skillStopTransmitArgs.nextSkillId = 31005650;
		skillStopTransmitArgs.nextSkillIndex = 0;
		aliveEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		ResetChargeState();
		m_OnRepair.Call(m_Flow);
	}

	private void OnStopSkill(BaseEventArgs baseEventArgs)
	{
		if (m_IsListening && baseEventArgs is CommonTwoIntEventArgs e && e.entityId == m_ChargingEntityId && e.int1Arg == m_ActiveChargeSkillId)
		{
			ResetChargeState();
		}
	}

	private bool IsCurrentTargetKibo(int entityId)
	{
		if (entityId == 0)
		{
			return false;
		}
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
		if (myPlayerData != null && myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform && myPlayerData.mainControlEntityId == entityId && aliveEntity?.data != null)
		{
			return aliveEntity.data.configId == m_ActiveMonsterId;
		}
		return false;
	}

	private void StopListening()
	{
		m_IsListening = false;
		UnregisterEvents();
		ResetChargeState();
		m_ActiveMonsterId = 0;
		m_ActiveChargeSkillId = 0;
		m_Flow = default;
	}

	private void ResetChargeState()
	{
		StopRepairTimer();
		m_IsCharging = false;
		m_IsRepairPending = false;
		m_ChargingEntityId = 0;
	}

	private void StopRepairTimer()
	{
		if (m_RepairTimer != 0)
		{
			AzurWorld.Instance?.worldTimer.Stop(m_RepairTimer);
			m_RepairTimer = 0;
		}
	}
}
