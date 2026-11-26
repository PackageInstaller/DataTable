using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Description("按照顺序进行执行，每次经过会执行下一条执行策略，如果勾选循环策略，超出后，会从0 开始执行")]
[Name("Queue", 92)]
public class Queue : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	private int _portCount = 4;

	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[DelayedField]
	[Name("采取循环策略", 0)]
	private bool _isLoop;

	private int _nowIndex;

	protected override void RegisterPorts()
	{
		List<FlowOutput> outs = new List<FlowOutput>();
		for (int i = 0; i < _portCount; i++)
		{
			outs.Add(AddFlowOutput(i.ToString()));
		}
		AddFlowInput("In", (Flow f) =>
		{
			if (outs.IndexOutOfList(_nowIndex))
			{
				if (!_isLoop)
				{
					return;
				}
				_nowIndex = 0;
			}
			outs.SafeGetData(_nowIndex).Call(f);
			_nowIndex++;
		});
	}
}
