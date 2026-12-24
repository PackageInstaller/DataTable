namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("SubGraphs")]
	[Color("ffe4e1", "eed9a7")]
	public abstract class BTNodeNested<T> : BTNode, IGraphAssignable<T>, IGraphAssignable, IGraphElement where T : Graph
	{
		[fsSerializeAs("_variablesMap")]
		[MemoryPackOrder(0)]
		public List<BBMappingParameter> _variablesMap;

		public abstract T subGraph { get; set; }

		public abstract BBParameter subGraphParameter { get; }

		public T currentInstance
		{
			get;
			[CompilerGenerated]
			set
			{
				if (TraceRt.On)
				{
					TraceRt.WS((459215639));
				}
				field = value;
			}
		}

		public Dictionary<Graph, Graph> instances
		{
			get;
			[CompilerGenerated]
			set
			{
				if (TraceRt.On)
				{
					TraceRt.WO((value), (404879919));
				}
				field = value;
			}
		}

		public List<BBMappingParameter> variablesMap
		{
			get
			{
				return _variablesMap;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((529784702));
				}
				if (TraceRt.On)
				{
					TraceRt.WO((value), (ExprUtility.Multiply((327082897), (-1324350521))));
				}
				_variablesMap = value;
			}
		}

		Graph IGraphAssignable.subGraph
		{
			get
			{
				return subGraph;
			}
			set
			{
				subGraph = (T)value;
			}
		}

		Graph IGraphAssignable.currentInstance
		{
			get
			{
				return currentInstance;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((120471822));
				}
				currentInstance = (T)value;
			}
		}
	}
}
