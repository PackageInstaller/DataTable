using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[DoNotList]
[Description("Routes the Flow to the target GOTO label.")]
[ContextDefinedInputs(new Type[] { typeof(Flow) })]
public class GoToStatement : FlowControlNode, IHaveNodeReference, IGraphElement
{
	[fsSerializeAs("_targetLabelUID")]
	public NodeReference<GoToLabel> _targetLabel;

	INodeReference IHaveNodeReference.targetReference => _targetLabel;

	private GoToLabel target => _targetLabel?.Get(graph);

	public override string name => string.Format("GOTO {0}", (target != null) ? target.ToString() : "NONE");

	public void SetTarget(GoToLabel newTarget)
	{
		if (_targetLabel != null)
		{
			_targetLabel.Get(graph)?.UnregisterStatement(this);
		}
		_targetLabel = new NodeReference<GoToLabel>(newTarget);
		newTarget?.RegisterStatement(this);
	}

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", (Flow f) =>
		{
			if (target != null)
			{
				target.port.Call(f);
			}
		});
	}
}
