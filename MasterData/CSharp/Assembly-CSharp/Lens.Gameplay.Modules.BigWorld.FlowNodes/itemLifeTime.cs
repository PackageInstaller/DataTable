using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("itemLifeTime", 100)]
[Category("Variables")]
[Description("item剩余生存时间")]
[ContextDefinedOutputs(new Type[] { typeof(float) })]
public class itemLifeTime : FlowNode
{
	public override string name => "<size=20>道具剩余生存时间</size>";

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () => (graph.entity.entity is ItemEntity itemEntity) ? itemEntity.data.summonProperty.summonTime : 0f);
	}
}
