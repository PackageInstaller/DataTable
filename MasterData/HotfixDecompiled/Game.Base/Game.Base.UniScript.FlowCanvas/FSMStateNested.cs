namespace Game.Base.UniScript.FlowCanvas
{
	[Game.Base.UniScript.CanvasCore.Design.Category("SubGraphs")]
	[Color("ffe4e1", "eed9a7")]
	public abstract class FSMStateNested<T> : FSMState, IGraphAssignable<T>, IGraphAssignable, IGraphElement where T : Graph
	{
		[fsSerializeAs("_variablesMap")]
		[MemoryPackOrder(-30)]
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
					TraceRt.WS((ExprUtility.Add((-12903145), (303833117))));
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
					TraceRt.WO((value), (385715464));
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
					TraceRt.E0((246170593));
				}
				if (TraceRt.On)
				{
					TraceRt.WO((value), (433822732));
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
					TraceRt.E0((433913983));
				}
				currentInstance = (T)value;
			}
		}
	}
}
