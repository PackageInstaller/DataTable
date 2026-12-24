namespace Game.Base.UniScript.FlowCanvas
{
	[Game.Base.UniScript.CanvasCore.Design.Category("SubGraphs")]
	[Color("ffe4e1", "eed9a7")]
	public abstract class FSMNodeNested<T> : FSMNode, IGraphAssignable<T>, IGraphAssignable, IGraphElement where T : Graph
	{
		[fsSerializeAs("_variablesMap")]
		[MemoryPackOrder(-40)]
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
					TraceRt.WS((ExprUtility.Multiply((1985569655), (-284533492))));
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
					TraceRt.WO((value), (69268262));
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
					TraceRt.E0((155594720));
				}
				if (TraceRt.On)
				{
					TraceRt.WO((value), (109993844));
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
					TraceRt.E0((164852928));
				}
				currentInstance = (T)value;
			}
		}
	}
}
