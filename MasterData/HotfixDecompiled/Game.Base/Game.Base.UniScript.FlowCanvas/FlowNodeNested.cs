namespace Game.Base.UniScript.FlowCanvas
{
	[Game.Base.UniScript.CanvasCore.Design.Category("SubGraphs")]
	[Color("ffe4e1", "eed9a7")]
	public abstract class FlowNodeNested<T> : FlowNode, IGraphAssignable<T>, IGraphAssignable, IGraphElement where T : Graph
	{
		[fsSerializeAs("_variablesMap")]
		[MemoryPackOrder(-100)]
		protected List<BBMappingParameter> _variablesMap;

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
					TraceRt.WS((374734614));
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
					TraceRt.WO((value), (ExprUtility.Xor((20351147), (6848611))));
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
					TraceRt.E0((291539386));
				}
				if (TraceRt.On)
				{
					TraceRt.WO((value), (184616210));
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
				if (TraceRt.On)
				{
					TraceRt.E0((44571934));
				}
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
					TraceRt.E0((113144282));
				}
				currentInstance = (T)value;
			}
		}
	}
}
