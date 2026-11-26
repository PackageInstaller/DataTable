using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件-设置EnemyGroup的Variable值", 0)]
[Category("世界/随机事件")]
[Description("设置Variable的值")]
public class RandomEvtSetEnemyGroupVariableEvent<T> : WorldFlowNode
{
	public BBParameter<int> worldMapId;

	public BBParameter<T> value;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			if (worldMapId == null)
			{
				o.Call(f);
			}
		});
	}
}
