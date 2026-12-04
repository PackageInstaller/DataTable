#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using FlowCanvas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("全部事件满足的判断节点", 0)]
[Category("服务端/拓展节点")]
[Description("All Event is Execute Finish")]
[ContextDefinedInputs(new Type[] { typeof(bool) })]
public class AllEventPassNode : LinkConnectNode
{
	protected override void RegisterPorts()
	{
		FlowOutput caseTrue = AddFlowOutput("True");
		FlowOutput caseFalse = AddFlowOutput("False");
		FlowOutput caseThen = AddFlowOutput("Then");
		AddFlowInput("In", (Flow f) =>
		{
			bool flag = true;
			using (List<NodeCanvas.Framework.Connection>.Enumerator enumerator = inConnections.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					_ = enumerator.Current;
					Log.Error($"[AllEventPass] {this} Link Node Type is Error,Check!!");
					return;
				}
			}
			Pass = flag;
			f.Call(flag ? caseTrue : caseFalse);
			f.Call(caseThen);
		});
	}
}
