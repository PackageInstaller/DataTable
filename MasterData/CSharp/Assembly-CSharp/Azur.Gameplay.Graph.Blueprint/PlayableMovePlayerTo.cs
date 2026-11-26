using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("通用玩法 移动玩家到目标Entity", 0)]
[Category("世界/玩法")]
[Description("将当前主控角色瞬移到目标Entity位置")]
public class PlayableMovePlayerTo : BasePlayableFlowNode
{
	private EntityInput<EntityHandle> m_TargetEntity;

	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("移动", OnMoveInput);
		m_TargetEntity = AddEntityInput<EntityHandle>("目标Entity");
		m_Success = AddFlowOutput("成功");
		m_Failure = AddFlowOutput("失败");
	}

	private void OnMoveInput(Flow flow)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			MJLog.LogError("[通用玩法] 移动玩家到目标Entity失败：找不到当前主控角色", ELogModule.Playable);
			m_Failure?.Call(flow);
			return;
		}
		Entity entity = m_TargetEntity?.value?.entity;
		if (entity == null || entity.transform == null)
		{
			MJLog.LogError("[通用玩法] 移动玩家到目标Entity失败：目标Entity为空", ELogModule.Playable);
			m_Failure?.Call(flow);
		}
		else
		{
			aliveEntity.SafeSetPosition(entity.transform.position, forceMovement: true);
			aliveEntity.SetRotation(entity.transform.rotation);
			m_Success?.Call(flow);
		}
	}
}
