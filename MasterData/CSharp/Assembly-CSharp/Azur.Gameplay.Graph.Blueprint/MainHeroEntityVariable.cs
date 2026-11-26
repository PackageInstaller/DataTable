using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取玩家控制英雄单位", 0)]
[Category("世界/通用/战斗")]
[Description("返回玩家自身控制的单位，可能会因为当前并非是主玩家，而是操控的飞行坐骑，导致出现一些奇奇怪怪的问题,所以在这里获取的一定是那个主控的人形玩家。")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class MainHeroEntityVariable : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("MainPlayer", () => (EntityManager.ControllingHeroEntity == null || EntityManager.ControllingHeroEntity.entity == null) ? null : EntityManager.ControllingEntity);
	}
}
