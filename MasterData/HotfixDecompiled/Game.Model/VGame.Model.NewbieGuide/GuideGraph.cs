namespace VGame.Model.NewbieGuide
{
	public abstract class GuideGraph : FlowGraph
	{
		[fsIgnore]
		[MemoryPackIgnore]
		public int GuideId;

		public override string NodeGroup => "NewbieGuide";

		public override bool IsNodeVisibleInMenu(Type nodeType)
		{
			int num = 3;
			NodeGroupAttribute customAttribute = default;
			Type type2 = default;
			while (true)
			{
				Type typeFromHandle;
				switch (num)
				{
				case 4:
					if (string.IsNullOrEmpty(customAttribute.group))
					{
						goto IL_00cb;
					}
					num = 5;
					break;
				case 2:
					return (Graph.NodeMenuTypeFilterOn ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 5:
					if (!(this is GuideFlowGraph))
					{
						num = 0;
						break;
					}
					typeFromHandle = typeof(GuideFlowNodeBase);
					goto IL_00f8;
				case 0:
					typeFromHandle = typeof(GuideConditionNodeBase);
					goto IL_00f8;
				case 7:
					return (byte)(0) != 0;
				default:
					num = (((Graph)(this)).IsNodeVisibleInMenu((Type)(nodeType)) ? 6 : 7);
					break;
				case 6:
					customAttribute = nodeType.GetCustomAttribute<NodeGroupAttribute>((byte)(1) != 0);
					if (customAttribute != null)
					{
						num = 4;
						break;
					}
					goto IL_00cb;
				case 1:
					{
						return type2.IsAssignableFrom(nodeType);
					}
					IL_00cb:
					num = 2;
					break;
					IL_00f8:
					type2 = typeFromHandle;
					num = 1;
					break;
				}
			}
		}

		protected GuideGraph()
		{
			TraceRt.ViewEnter((ExprUtility.Xor((-2037188836), (-2035860609))));
			base..ctor();
			TraceRt.ViewExit();
		}
	}
}
