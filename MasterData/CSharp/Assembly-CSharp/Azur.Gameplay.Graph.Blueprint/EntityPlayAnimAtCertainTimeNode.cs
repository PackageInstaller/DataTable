using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity播放动画到指定帧", 0)]
[Category("世界/通用/表现")]
[Description("Entity播放动画到指定帧")]
public class EntityPlayAnimAtCertainTimeNode : WorldFlowNode
{
	private EntityInput<EntityHandle> m_EntityInput;

	private ValueInput<string> m_AnimStateName;

	private ValueInput<int> m_AtFrame;

	private ValueInput<bool> m_DisableIK;

	protected override void RegisterPorts()
	{
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_AnimStateName = AddValueInput<string>("动画状态名");
		m_AtFrame = AddValueInput<int>("停在第N帧");
		m_DisableIK = AddValueInput<bool>("是否禁用LookAt");
		AddFlowInput("播放", OnPlayInput);
		AddFlowInput("恢复", OnStopInput);
	}

	private void OnPlayInput(Flow f)
	{
		if (!TryGetTargetEntity(out var targetEntity))
		{
			return;
		}
		string value = m_AnimStateName.value;
		int value2 = m_AtFrame.value;
		float? animatorStateLength = aliveEntity.data.animator.GetAnimatorStateLength(value, 0);
		if (!animatorStateLength.HasValue)
		{
			MJLog.LogError("Entity播放动画到指定帧: Entity: {0}, 无法获取动画长度, {1}", aliveEntity, value, ELogModule.Graph);
			return;
		}
		float num = animatorStateLength.Value * 60f;
		float normalizedTime = (float)value2 / num;
		targetEntity.data.animator.Play(value, -1, normalizedTime);
		targetEntity.data.animator.SetStateSpeed(value, 0f);
		if (m_DisableIK.value && targetEntity is NpcEntity npcEntity)
		{
			npcEntity.Transmit(ETransmitType.DisableNPCLookAtPlayer, null);
		}
	}

	private void OnStopInput(Flow f)
	{
		if (TryGetTargetEntity(out var targetEntity))
		{
			string value = m_AnimStateName.value;
			targetEntity.data.animator.SetStateSpeed(value, 1f);
			if (m_DisableIK.value && targetEntity is NpcEntity npcEntity)
			{
				npcEntity.Transmit(ETransmitType.EnableNPCLookAtPlayer, null);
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
			MJLog.LogError("Entity播放动画到特定进度 Failed, 目标Entity找不到或者不是AliveEntity", ELogModule.Graph);
			return false;
		}
		return true;
	}
}
