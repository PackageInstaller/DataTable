using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩家操控单位", 0)]
[Category("世界/通用/entity")]
[Description("返回玩家正在操控的单位")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class PlayerControllingVariable : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("Control Entity", () => (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity == null) ? null : EntityManager.ControllingEntity);
	}
}
