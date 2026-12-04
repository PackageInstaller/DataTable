using System;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using ParadoxNotion.Serialization.FullSerializer;

namespace FlowCanvas.Nodes;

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
		_targetLabel = new NodeReference<GoToLabel>(newTarget);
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
