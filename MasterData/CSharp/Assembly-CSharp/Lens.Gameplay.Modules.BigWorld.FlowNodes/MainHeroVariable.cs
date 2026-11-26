using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("MainHero", 100)]
[Category("Variables")]
[Description("返回当前主控英雄")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class MainHeroVariable : FlowNode
{
	public override string name => "<size=20>主控目标</size>";

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () => EntityManager.ControllingEntity);
	}
}
