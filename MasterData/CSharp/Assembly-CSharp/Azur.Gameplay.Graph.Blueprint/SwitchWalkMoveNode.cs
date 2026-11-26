using Azur.Gameplay.Core.Play;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("玩家锁定 奔跑or步行 新版", 0)]
[Category("世界/通用/战斗")]
[Description("玩家未在坐骑上时 锁定为奔跑or步行 全局蓝图只应该存在一个 蓝图结束时自动清理")]
public class SwitchWalkMoveNode : WorldFlowNode
{
	[Name("切换时是否飘字", 0)]
	public bool m_ShowToast;

	[Name("是否锁定奔跑or步行", 0)]
	public bool m_IsLock;

	[Name("是否屏蔽待机动作", 0)]
	public bool m_PausePersonalAnim;

	[Name("上一次切换前的状态", 0)]
	public BBParameter<bool> m_SwitchState;

	private bool? m_lastExplicitState;

	private bool m_originalRecorded;

	private const float INPUT_INTERRUPT_DURATION = 0.1f;

	private Timer m_inputInterruptTimerOwner;

	private int m_inputInterruptTimer;

	private bool m_hasInputInterrupt;

	protected override void RegisterPorts()
	{
		AddFlowInput("奔跑", OnRun);
		AddFlowInput("步行", OnWalk);
		AddFlowInput("恢复上一次状态", ResumeLastState);
		AddFlowInput("锁定当前步态", (Flow f) =>
		{
			SetWalkMoveLock(isLocked: true);
		});
		AddFlowInput("解除步态锁定", (Flow f) =>
		{
			SetWalkMoveLock(isLocked: false);
		});
	}

	protected override void OnStart()
	{
		base.OnStart();
		EventManager.AddEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
	}

	protected override void OnStop()
	{
		base.OnStop();
		EventManager.RemoveEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
		ReleaseInputInterrupt();
		m_lastExplicitState = null;
		m_originalRecorded = false;
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.IsValid() && mainPlayer.entity is PlayerEntity playerEntity && playerEntity.IsValid())
		{
			playerEntity.data.SetPlayerWalkMoveLock(isLock: false);
			WalkMoveUtility.ApplyWalkState(playerEntity, m_SwitchState.value);
			playerEntity.Transmit(ETransmitType.CastInput, null);
			if (m_PausePersonalAnim)
			{
				playerEntity.Transmit(ETransmitType.PlayableOperateIdleBehavior, null);
			}
		}
	}

	private void OnSwitchControlEntity(EEventType type, BaseEventArgs args)
	{
		if (m_lastExplicitState.HasValue)
		{
			TriggerSwitchWalkMove(m_lastExplicitState.Value);
		}
	}

	private void OnRun(Flow f)
	{
		TriggerSwitchWalkMove(isWalk: false);
	}

	private void OnWalk(Flow f)
	{
		TriggerSwitchWalkMove(isWalk: true);
	}

	private void ResumeLastState(Flow f)
	{
		if (m_originalRecorded)
		{
			TriggerSwitchWalkMove(m_SwitchState.value, isResumeState: true);
		}
	}

	private void SetWalkMoveLock(bool isLocked)
	{
		if (!isLocked)
		{
			m_lastExplicitState = null;
		}
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity != null && playerEntity.IsValid())
		{
			playerEntity.data.SetPlayerWalkMoveLock(isLocked);
		}
	}

	private void TriggerSwitchWalkMove(bool isWalk, bool isResumeState = false)
	{
		if (!isResumeState)
		{
			m_lastExplicitState = isWalk;
		}
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid() || !(mainPlayer.entity is PlayerEntity playerEntity) || !playerEntity.IsValid())
		{
			return;
		}
		EntityHandle controllingEntity = playerEntity.data.controllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid() && controllingEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.entityType != EEntityType.Mount)
		{
			if (isResumeState)
			{
				playerEntity.data.SetPlayerWalkMoveLock(isLock: false);
			}
			BeginInputInterrupt();
			playerEntity.Transmit(ETransmitType.CastInput, null);
			if (m_ShowToast)
			{
				WalkMoveUtility.ShowSwitchFlyMsg(isWalk);
			}
			if (!isResumeState && !m_originalRecorded)
			{
				m_SwitchState.value = playerEntity.data.onWalk;
				m_originalRecorded = true;
			}
			ApplyWalkState(playerEntity, aliveEntity, isWalk);
			if (isResumeState)
			{
				m_lastExplicitState = null;
				m_originalRecorded = false;
			}
			if (m_PausePersonalAnim)
			{
				playerEntity.Transmit(ETransmitType.PlayableOperateIdleBehavior, null);
			}
			if (!isResumeState && m_IsLock)
			{
				playerEntity.data.SetPlayerWalkMoveLock(isLock: true);
			}
		}
	}

	private void BeginInputInterrupt()
	{
		if (m_inputInterruptTimerOwner != null)
		{
			m_inputInterruptTimerOwner.Stop(m_inputInterruptTimer);
		}
		m_inputInterruptTimerOwner = AzurWorld.Instance.worldTimer;
		if (!m_hasInputInterrupt)
		{
			m_hasInputInterrupt = true;
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.SwitchWalkMove);
		}
		m_inputInterruptTimer = m_inputInterruptTimerOwner.Once(OnInputInterruptEnd, 0.1f);
	}

	private void OnInputInterruptEnd(float deltaTime)
	{
		m_inputInterruptTimer = 0;
		ReleaseInputInterrupt();
	}

	private void ReleaseInputInterrupt()
	{
		if (m_inputInterruptTimer != 0)
		{
			m_inputInterruptTimerOwner.Stop(m_inputInterruptTimer);
			m_inputInterruptTimer = 0;
		}
		m_inputInterruptTimerOwner = null;
		if (m_hasInputInterrupt)
		{
			m_hasInputInterrupt = false;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.SwitchWalkMove);
		}
	}

	private void ApplyWalkState(PlayerEntity mainPlayer, AliveEntity controllingEntity, bool isWalk)
	{
		WalkMoveUtility.ApplyWalkState(mainPlayer, isWalk);
	}
}
