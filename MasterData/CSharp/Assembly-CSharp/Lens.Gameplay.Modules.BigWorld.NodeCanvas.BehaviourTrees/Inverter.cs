using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Invert", 0)]
[Category("Decorators")]
[Description("逆转成功为失败，失败为成功")]
[Icon("Remap", false, "")]
public class Inverter : BTDecorator
{
	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		status = decoratedConnection.Execute(agent, blackboard);
		return status switch
		{
			Status.Success => Status.Failure, 
			Status.Failure => Status.Success, 
			_ => status, 
		};
	}
}
