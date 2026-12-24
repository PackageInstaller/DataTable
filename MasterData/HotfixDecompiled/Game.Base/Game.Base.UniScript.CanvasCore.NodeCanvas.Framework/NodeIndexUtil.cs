namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public static class NodeIndexUtil
	{
		[NonSerialized]
		public static bool ShowNodeIndexInInspector;

		public static void AssignOnCreate(INodeIndex node, Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00bb;
			IL_00bb:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (node != null && assignedGraph != null)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					if (((INodeIndex)(node)).NodeIndex < 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((INodeIndex)(node)).NodeIndex = (((Graph)(assignedGraph)).NextNodeIndex());
					return;
				case 4:
					if (!(assignedGraph is IStoryGraph))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					if (!(node is INodeIndexExclude))
					{
						num = 5;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((426140265));
			goto IL_00bb;
		}

		public static void ReassignOnDuplicate(INodeIndex node, Graph targetGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (node == null || targetGraph == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (targetGraph is IStoryGraph)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (node is INodeIndexExclude)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((INodeIndex)(node)).NodeIndex = (((Graph)(targetGraph)).NextNodeIndex());
					return;
				}
				break;
			}
			TraceRt.E0((494922789));
			goto IL_0080;
		}
	}
}
