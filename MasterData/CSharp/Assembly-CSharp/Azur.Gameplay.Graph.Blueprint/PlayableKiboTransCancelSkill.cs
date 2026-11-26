using Azur.Gameplay.PlayerModule;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("矿洞滚专用监听取消蓄力", 0)]
[Category("世界/解谜")]
[Description("矿洞滚地犰专用：监听玩家开始蓄力后通过技能取消输入中止蓄力")]
public class PlayableKiboTransCancelSkill : WorldFlowNode
{
	private const int DefaultMonsterId = 310056;

	private const int DefaultChargeSkillId = 31005651;

	private const float CancelConfirmTimeout = 0.5f;

	private ValueInput<int> m_MonsterId;

	private ValueInput<int> m_ChargeSkillId;

	private FlowOutput m_OnCancelSkill;

	private Flow m_Flow;

	private bool m_IsListening;

	private bool m_AreEventsRegistered;

	private bool m_IsCharging;

	private bool m_IsCancelRequested;

	private bool m_HasTriggeredThisCharge;

	private int m_ActiveMonsterId;

	private int m_ActiveChargeSkillId;

	private int m_ChargingEntityId;

	private float m_CancelRequestTime;

	protected override void RegisterPorts()
	{
		AddFlowInput("注册监听", OnListen);
		m_OnCancelSkill = AddFlowOutput("取消技能时");
		m_MonsterId = AddValueInput<int>("怪物ID").SetDefaultAndSerializedValue(310056);
		m_ChargeSkillId = AddValueInput<int>("蓄力技能ID").SetDefaultAndSerializedValue(31005651);
	}

	protected override void OnStop()
	{
		StopListening();
	}

	private void OnListen(Flow flow)
	{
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
				m_ChargingEntityId = e.entityId;
				m_IsCharging = true;
				m_IsCancelRequested = false;
				m_HasTriggeredThisCharge = false;
			}
			else if (e.entityId == m_ChargingEntityId)
			{
				ResetChargeState();
			}
		}
	}

	private void OnInputKey(EInputKeyType inputKeyType, bool isPressed)
	{
		if (m_IsListening && m_IsCharging && !m_HasTriggeredThisCharge && inputKeyType == EInputKeyType.ESkillCancel && isPressed)
		{
			if (!IsCurrentTargetKibo(m_ChargingEntityId))
			{
				ResetChargeState();
				return;
			}
			m_IsCancelRequested = true;
			m_CancelRequestTime = Time.realtimeSinceStartup;
		}
	}

	private void OnStopSkill(BaseEventArgs baseEventArgs)
	{
		if (m_IsListening && baseEventArgs is CommonTwoIntEventArgs e && e.entityId == m_ChargingEntityId && e.int1Arg == m_ActiveChargeSkillId)
		{
			bool num = m_IsCancelRequested && !m_HasTriggeredThisCharge && Time.realtimeSinceStartup - m_CancelRequestTime <= 0.5f;
			m_IsCharging = false;
			m_IsCancelRequested = false;
			if (!num)
			{
				m_ChargingEntityId = 0;
				return;
			}
			_ = m_ChargingEntityId;
			m_ChargingEntityId = 0;
			m_HasTriggeredThisCharge = true;
			m_OnCancelSkill.Call(m_Flow);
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
	}

	private void ResetChargeState()
	{
		m_IsCharging = false;
		m_IsCancelRequested = false;
		m_HasTriggeredThisCharge = false;
		m_ChargingEntityId = 0;
		m_CancelRequestTime = 0f;
	}
}
