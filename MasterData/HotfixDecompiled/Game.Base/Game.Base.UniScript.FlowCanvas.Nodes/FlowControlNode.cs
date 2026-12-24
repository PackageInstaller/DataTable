namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers")]
	[Color("bf7fff", "eed9a7")]
	[ContextDefinedInputs(new Type[] { typeof(Flow) })]
	[ContextDefinedOutputs(new Type[] { typeof(Flow) })]
	public abstract class FlowControlNode : FlowNode, INodeIndex
	{
		[fsSerializeAs("NodeIndex")]
		[Name("节点编号", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("NodeIndexVisible", 1)]
		[MemoryPackOrder(98)]
		public int nodeIndex = -1;

		[MemoryPackIgnore]
		[fsHideInInspector]
		public int NodeIndex
		{
			get
			{
				return nodeIndex;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0044;
				IL_0044:
				num = 3;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				FlowControlNode flowControlNode = default;
				while (true)
				{
					FlowControlNode flowControlNode2;
					int num3;
					switch (num)
					{
					case 3:
						flowControlNode2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							flowControlNode = flowControlNode2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 0:
						flowControlNode2 = flowControlNode;
						num3 = TraceRt.WI((num2), (138519752));
						goto IL_007a;
					case 1:
						{
							flowControlNode.nodeIndex = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						flowControlNode = flowControlNode2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((445104217), (value));
				goto IL_0044;
			}
		}

		public virtual bool NodeIndexVisible => NodeIndexUtil.ShowNodeIndexInInspector;

		public override void OnCreate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Node)(this)).OnCreate((Graph)(assignedGraph));
				NodeIndexUtil.AssignOnCreate((INodeIndex)(this), (Graph)(assignedGraph));
				return;
			}
			TraceRt.E0((494117577));
			goto IL_0029;
		}
	}
}
