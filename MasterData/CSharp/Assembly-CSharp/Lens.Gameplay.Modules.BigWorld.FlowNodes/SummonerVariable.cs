using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("Summoner", 100)]
[Category("Variables")]
[Description("返回自身的召唤者")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class SummonerVariable : FlowNode
{
	public override string name => "<size=20>召唤者</size>";

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () =>
		{
			EntityHandle entityHandle = graph.entity;
			return (entityHandle.entity is ItemEntity itemEntity && entityHandle.GetEntity<AliveEntity>().data.owner.IsValid() && entityHandle.GetEntity<AliveEntity>().data.owner.entity.data.active) ? itemEntity.data.owner : null;
		});
	}
}
