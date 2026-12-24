namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class ParameterVariableNode : FlowNode, INodeIndex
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
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 1;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				ParameterVariableNode parameterVariableNode = default;
				while (true)
				{
					ParameterVariableNode parameterVariableNode2;
					int num3;
					switch (num)
					{
					case 1:
						parameterVariableNode2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							parameterVariableNode = parameterVariableNode2;
							num = 2;
							continue;
						}
						goto IL_0095;
					case 2:
						parameterVariableNode2 = parameterVariableNode;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((-1655965432), (1854642311))));
						goto IL_0095;
					case 3:
						{
							parameterVariableNode.nodeIndex = num2;
							return;
						}
						IL_0095:
						num2 = num3;
						parameterVariableNode = parameterVariableNode2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Add((2022551368), (-1748605305))), (value));
				goto IL_0020;
			}
		}

		public bool NodeIndexVisible => NodeIndexUtil.ShowNodeIndexInInspector;

		public abstract BBParameter parameter { get; }

		public override void OnCreate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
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
			TraceRt.E0((519774667));
			goto IL_0020;
		}

		public override void OnValidate(Graph flowGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BBParameter)(((ParameterVariableNode)(this)).parameter)).bb == null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					((FlowNode)(this)).OnValidate((Graph)(flowGraph));
					if (((ParameterVariableNode)(this)).parameter != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					((BBParameter)(((ParameterVariableNode)(this)).parameter)).bb = (IBlackboard)(((Graph)(flowGraph)).localBlackboard);
					return;
				}
				break;
			}
			TraceRt.E0((62151793));
			goto IL_0051;
		}
	}
}
