using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity播放完整动画", 0)]
[Category("世界/通用/表现")]
[Description("Entity播放完整动画并在播放完成后回调，支持一次播放和循环播放模式")]
public class EntityPlayAnimatorNode : WorldUpdatableFlowNode
{
	private EntityInput<EntityHandle> m_EntityInput;

	private ValueInput<string> m_AnimStateName;

	private ValueInput<bool> m_IsLoop;

	private ValueInput<bool> m_DisableIK;

	private FlowOutput m_FinishOutput;

	private AliveEntity m_TargetAliveEntity;

	private string m_PlayingStateName;

	private bool m_HasReachedNearEnd;

	protected override void RegisterPorts()
	{
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_AnimStateName = AddValueInput<string>("动画状态名");
		m_IsLoop = AddValueInput<bool>("是否循环播放");
		m_DisableIK = AddValueInput<bool>("是否禁用LookAt");
		AddFlowInput("播放", OnPlayInput);
		AddFlowInput("恢复", OnStopInput);
		m_FinishOutput = AddFlowOutput("播放完成");
	}

	private void OnPlayInput(Flow f)
	{
		if (TryGetTargetEntity(out var targetEntity))
		{
			string value = m_AnimStateName.value;
			targetEntity.data.animator.lockState = true;
			targetEntity.data.animator.Play(value);
			if (m_DisableIK.value && targetEntity is NpcEntity npcEntity)
			{
				npcEntity.Transmit(ETransmitType.DisableNPCLookAtPlayer, null);
			}
			m_TargetAliveEntity = targetEntity;
			m_PlayingStateName = value;
			m_HasReachedNearEnd = false;
			StartUpdateRunning();
		}
	}

	private void OnStopInput(Flow f)
	{
		StopUpdateRunning();
		if (m_TargetAliveEntity != null)
		{
			m_TargetAliveEntity.data.animator.lockState = false;
			if (m_DisableIK.value && m_TargetAliveEntity is NpcEntity npcEntity)
			{
				npcEntity.Transmit(ETransmitType.EnableNPCLookAtPlayer, null);
			}
			m_TargetAliveEntity = null;
			m_PlayingStateName = null;
			m_HasReachedNearEnd = false;
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_TargetAliveEntity == null || string.IsNullOrEmpty(m_PlayingStateName))
		{
			StopUpdateRunning();
		}
		else
		{
			if (m_TargetAliveEntity.data.animator.GetCurrentStateName(0) != m_PlayingStateName)
			{
				return;
			}
			double currentStateNormalizedTime = m_TargetAliveEntity.data.animator.GetCurrentStateNormalizedTime(0);
			if (!m_HasReachedNearEnd)
			{
				if (currentStateNormalizedTime >= 0.9)
				{
					m_HasReachedNearEnd = true;
				}
			}
			else
			{
				if (!(currentStateNormalizedTime >= 1.0) && !(currentStateNormalizedTime < 0.9))
				{
					return;
				}
				if (m_IsLoop.value)
				{
					m_HasReachedNearEnd = false;
					m_FinishOutput.Call(default);
					return;
				}
				m_TargetAliveEntity.data.animator.lockState = false;
				m_TargetAliveEntity.data.animator.SetStateSpeed(m_PlayingStateName, 0f);
				StopUpdateRunning();
				m_FinishOutput.Call(default);
				if (m_DisableIK.value && m_TargetAliveEntity is NpcEntity npcEntity)
				{
					npcEntity.Transmit(ETransmitType.EnableNPCLookAtPlayer, null);
				}
				m_TargetAliveEntity = null;
				m_PlayingStateName = null;
				m_HasReachedNearEnd = false;
			}
		}
	}

	private bool TryGetTargetEntity(out AliveEntity targetEntity)
	{
		targetEntity = null;
		if (m_EntityInput == null || m_EntityInput.value == null)
		{
			targetEntity = entity.GetEntity<AliveEntity>();
		}
		else
		{
			targetEntity = m_EntityInput.value.GetEntity<AliveEntity>();
		}
		if (targetEntity == null)
		{
			MJLog.LogError("Entity播放完整动画 Failed, 目标Entity找不到或者不是AliveEntity", ELogModule.Graph);
			return false;
		}
		return true;
	}
}
