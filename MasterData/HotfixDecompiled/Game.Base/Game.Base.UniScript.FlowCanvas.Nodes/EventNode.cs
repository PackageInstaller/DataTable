namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Events")]
	[Color("ff5c5c", "eed9a7")]
	[ContextDefinedOutputs(new Type[] { typeof(Flow) })]
	[ExecutionPriority(1)]
	public abstract class EventNode : FlowNode, INodeIndex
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
				goto IL_0077;
				IL_0077:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				EventNode eventNode = default;
				while (true)
				{
					EventNode eventNode2;
					int num3;
					switch (num)
					{
					case 0:
						eventNode2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							eventNode = eventNode2;
							num = 3;
							continue;
						}
						goto IL_008c;
					case 3:
						eventNode2 = eventNode;
						num3 = TraceRt.WI((num2), (34336488));
						goto IL_008c;
					case 1:
						{
							eventNode.nodeIndex = num2;
							return;
						}
						IL_008c:
						num2 = num3;
						eventNode = eventNode2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Xor((2097938953), (1670008575))), (value));
				goto IL_0077;
			}
		}

		public bool NodeIndexVisible => NodeIndexUtil.ShowNodeIndexInInspector;

		public override string name => ZString.Format((string)("➥ {0}"), (string)(((Node)(this)).name));

		public override void OnCreate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Node)(this)).OnCreate((Graph)(assignedGraph));
				NodeIndexUtil.AssignOnCreate((INodeIndex)(this), (Graph)(assignedGraph));
				return;
			}
			TraceRt.E0((255036454));
			goto IL_0040;
		}
	}
}
