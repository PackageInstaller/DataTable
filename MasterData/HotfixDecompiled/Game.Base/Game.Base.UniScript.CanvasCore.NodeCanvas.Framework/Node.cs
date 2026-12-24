namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[SpoofAOT]
	[GraphType(EGraphType.Graph)]
	[fsSerializeAsReference]
	[fsDeserializeOverwrite]
	public abstract class Node : IGraphElement, ISerializationCollectable, IHasHandler
	{
		[AttributeUsage(AttributeTargets.Field)]
		protected class AutoSortWithChildrenConnections : Attribute
		{
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Connection, Node> <>9__106_0;

			public static Func<Connection, Node> <>9__107_0;

			internal Node <GetParentNodes>b__106_0(Connection c)
			{
				return ((Connection)(c)).sourceNode;
			}

			internal Node <GetChildNodes>b__107_0(Connection c)
			{
				return ((Connection)(c)).targetNode;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass105_0
		{
			public Node b;

			public Node a;

			internal bool <AreNodesConnected>b__0(Connection c)
			{
				return ((Connection)(c)).targetNode == b;
			}

			internal bool <AreNodesConnected>b__1(Connection c)
			{
				return ((Connection)(c)).targetNode == a;
			}
		}

		[fsSerializeAs("_UID")]
		[MemoryPackOrder(-100)]
		[fsHideInInspector]
		public string _UID;

		[fsSerializeAs("_name")]
		[MemoryPackOrder(-99)]
		[fsHideInInspector]
		public string _name;

		[fsSerializeAs("_grouptag")]
		[MemoryPackOrder(-98)]
		[fsHideInInspector]
		public string _grouptag = "";

		[fsSerializeAs("_tag")]
		[MemoryPackOrder(-97)]
		[fsHideInInspector]
		public string _tag;

		[NonSerialized]
		private bool _isBreakpoint;

		private Graph _graph;

		[fsSerializeAs("_ID")]
		[MemoryPackOrder(-93)]
		[fsHideInInspector]
		public int _ID;

		private List<Connection> _inConnections = new List<Connection>();

		private List<Connection> _outConnections = new List<Connection>();

		[NonSerialized]
		private Status _status = (Status)3;

		[NonSerialized]
		private string _descriptionCache;

		[NonSerialized]
		private int _priorityCache = -2147483648;

		[NonSerialized]
		private int _cmdNodeCountCache;

		protected AHandler _handlerCache;

		protected bool bFindHandler;

		public Graph graph
		{
			get
			{
				return _graph;
			}
			internal set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0048;
				IL_0048:
				num = 2;
				goto IL_0008;
				IL_0008:
				Graph graph = default;
				Node node = default;
				while (true)
				{
					Node node2;
					Graph graph2;
					switch (num)
					{
					case 2:
						node2 = this;
						graph2 = value;
						if (TraceRt.On)
						{
							graph = graph2;
							node = node2;
							num = 0;
							continue;
						}
						goto IL_0080;
					case 0:
						node2 = node;
						graph2 = graph;
						TraceRt.WO((graph2), (12319401));
						goto IL_0080;
					case 1:
						{
							node._graph = graph;
							return;
						}
						IL_0080:
						graph = graph2;
						node = node2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((40353786));
				goto IL_0048;
			}
		}

		public Graph rootGraph
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Graph)(_graph)).rootGraph;
					}
					if (_graph != null)
					{
						num = 0;
						continue;
					}
					return null;
				}
			}
		}

		public int ID
		{
			get
			{
				return _ID;
			}
			internal set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				Node node = default;
				int num2 = default;
				while (true)
				{
					Node node2;
					int num3;
					switch (num)
					{
					case 1:
						node2 = node;
						num3 = TraceRt.WI((num2), (467115317));
						goto IL_008c;
					case 3:
						node2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							node = node2;
							num = 1;
							continue;
						}
						goto IL_008c;
					case 2:
						{
							node._ID = num2;
							return;
						}
						IL_008c:
						num2 = num3;
						node = node2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Xor((1601187436), (1098214975))), (value));
				goto IL_0020;
			}
		}

		public string UID
		{
			get
			{
				int num = 1;
				Node node = default;
				object obj = default;
				string result = default;
				while (true)
				{
					Node node2;
					object obj2;
					switch (num)
					{
					case 4:
						node2 = node;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Xor((1632398228), (1656620175))));
						goto IL_00a4;
					case 3:
						node2 = this;
						obj2 = (result = Guid.NewGuid().ToString());
						if (TraceRt.On)
						{
							obj = obj2;
							node = node2;
							num = 4;
							break;
						}
						goto IL_00a4;
					default:
						num = (string.IsNullOrEmpty(_UID) ? 3 : 0);
						break;
					case 0:
						return _UID;
					case 2:
						{
							node._UID = (string)obj;
							return result;
						}
						IL_00a4:
						obj = obj2;
						node = node2;
						num = 2;
						break;
					}
				}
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
				num = 2;
				goto IL_0008;
				IL_0008:
				object obj = default;
				Node node = default;
				while (true)
				{
					Node node2;
					object obj2;
					switch (num)
					{
					case 2:
						node2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							node = node2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 1:
						node2 = node;
						obj2 = obj;
						TraceRt.WO((obj2), (504332539));
						goto IL_007a;
					case 3:
						{
							node._UID = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						node = node2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((257701697));
				goto IL_0020;
			}
		}

		public List<Connection> inConnections
		{
			get
			{
				return _inConnections;
			}
			protected set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_003d;
				IL_003d:
				num = 2;
				goto IL_0008;
				IL_0008:
				List<Connection> list = default;
				Node node = default;
				while (true)
				{
					Node node2;
					List<Connection> list2;
					switch (num)
					{
					case 2:
						node2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							node = node2;
							num = 0;
							continue;
						}
						goto IL_008c;
					case 0:
						node2 = node;
						list2 = list;
						TraceRt.WO((list2), (ExprUtility.Add((-1980203697), (2111126653))));
						goto IL_008c;
					case 1:
						{
							node._inConnections = list;
							return;
						}
						IL_008c:
						list = list2;
						node = node2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((0x6C5DBDD1 ^ 1869837455));
				goto IL_003d;
			}
		}

		public List<Connection> outConnections
		{
			get
			{
				return _outConnections;
			}
			protected set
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
				Node node = default;
				List<Connection> list = default;
				while (true)
				{
					Node node2;
					List<Connection> list2;
					switch (num)
					{
					case 2:
						node2 = node;
						list2 = list;
						TraceRt.WO((list2), (267113160));
						goto IL_0083;
					case 1:
						node2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							node = node2;
							num = 2;
							continue;
						}
						goto IL_0083;
					case 3:
						{
							node._outConnections = list;
							return;
						}
						IL_0083:
						list = list2;
						node = node2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((1523633814), (1580326363))));
				goto IL_0020;
			}
		}

		private string customName
		{
			get
			{
				return _name;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0034;
				IL_0034:
				num = 1;
				goto IL_0008;
				IL_0008:
				object obj = default;
				Node node = default;
				while (true)
				{
					Node node2;
					object obj2;
					switch (num)
					{
					case 1:
						node2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							node = node2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 2:
						node2 = node;
						obj2 = obj;
						TraceRt.WO((obj2), (223616849));
						goto IL_007a;
					case 3:
						{
							node._name = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						node = node2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((146346567));
				goto IL_0034;
			}
		}

		public string groupTag
		{
			get
			{
				return _grouptag;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0060;
				IL_0060:
				num = 2;
				goto IL_0008;
				IL_0008:
				Node node = default;
				object obj = default;
				while (true)
				{
					Node node2;
					object obj2;
					switch (num)
					{
					case 0:
						node2 = node;
						obj2 = obj;
						TraceRt.WO((obj2), (16151899));
						goto IL_007a;
					case 2:
						node2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							node = node2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							node._grouptag = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						node = node2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((62176136));
				goto IL_0060;
			}
		}

		public string tag
		{
			get
			{
				return _tag;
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
				num = 3;
				goto IL_0008;
				IL_0008:
				object obj = default;
				Node node = default;
				while (true)
				{
					Node node2;
					object obj2;
					switch (num)
					{
					case 3:
						node2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							node = node2;
							num = 2;
							continue;
						}
						goto IL_008c;
					case 2:
						node2 = node;
						obj2 = obj;
						TraceRt.WO((obj2), (204824807));
						goto IL_008c;
					case 1:
						{
							node._tag = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						node = node2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((-1673677471), (-909005689))));
				goto IL_0020;
			}
		}

		public bool isBreakpoint
		{
			get
			{
				return _isBreakpoint;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_004d;
				IL_004d:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Node node = default;
				while (true)
				{
					Node node2;
					int num3;
					switch (num)
					{
					case 0:
						node2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							node = node2;
							num = 2;
							continue;
						}
						goto IL_0080;
					case 2:
						node2 = node;
						num3 = TraceRt.WI((num2), (492543702));
						goto IL_0080;
					case 1:
						{
							node._isBreakpoint = (byte)num2 != 0;
							return;
						}
						IL_0080:
						num2 = num3;
						node = node2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((0x259749E2 ^ 895691067), (value ? 1 : 0));
				goto IL_004d;
			}
		}

		public bool isDraft => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public virtual string name
		{
			[LogTrackIgnore]
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Node)(this)).customName;
					case 1:
						return GraphNodeDisplayName.Get((Type)(GetType()));
					}
					num = (string.IsNullOrEmpty(((Node)(this)).customName) ? 1 : 2);
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((Node)(this)).customName = (string)(value);
					return;
				}
				TraceRt.E0((303433778));
				goto IL_0021;
			}
		}

		public virtual string description
		{
			get
			{
				int num = 1;
				Node node3 = default;
				object obj2 = default;
				Node node = default;
				Game.Base.UniScript.CanvasCore.Design.DescriptionAttribute descriptionAttribute = default;
				Node node4 = default;
				object obj3 = default;
				while (true)
				{
					Node node5;
					string text;
					Node node2;
					object obj;
					switch (num)
					{
					case 7:
						node3._descriptionCache = (string)obj2;
						goto IL_0075;
					default:
						if (string.IsNullOrEmpty(_descriptionCache))
						{
							num = 5;
							break;
						}
						goto IL_0075;
					case 4:
						node5 = node;
						text = descriptionAttribute.description;
						goto IL_00cd;
					case 3:
						node5 = node;
						text = "No Description";
						goto IL_00cd;
					case 6:
						node2 = node4;
						obj = obj3;
						if (TraceRt.On)
						{
							obj2 = obj;
							node3 = node2;
							num = 2;
							break;
						}
						goto IL_00ea;
					case 2:
						node2 = node3;
						obj = obj2;
						TraceRt.WO((obj), (173029203));
						goto IL_00ea;
					case 5:
						descriptionAttribute = ((Type)(GetType())).RTGetAttribute<Game.Base.UniScript.CanvasCore.Design.DescriptionAttribute>((((byte)(1))) != 0);
						if (descriptionAttribute == null)
						{
							node = this;
							num = 3;
						}
						else
						{
							node = this;
							num = 4;
						}
						break;
					case 0:
						{
							return _descriptionCache;
						}
						IL_0075:
						num = 0;
						break;
						IL_00ea:
						obj2 = obj;
						node3 = node2;
						num = 7;
						break;
						IL_00cd:
						obj3 = text;
						node4 = node5;
						num = 6;
						break;
					}
				}
			}
		}

		public virtual int priority
		{
			get
			{
				int num = 0;
				Node node = default;
				ExecutionPriorityAttribute executionPriorityAttribute = default;
				Node node2 = default;
				int num2 = default;
				int num4 = default;
				Node node4 = default;
				while (true)
				{
					Node node3;
					int num3;
					Node node5;
					int num5;
					switch (num)
					{
					case 7:
						node3 = node;
						num3 = executionPriorityAttribute.priority;
						goto IL_00ed;
					case 1:
						node5 = node2;
						num5 = num2;
						if (TraceRt.On)
						{
							num4 = num5;
							node4 = node5;
							num = 4;
							break;
						}
						goto IL_010a;
					default:
						if (_priorityCache == -2147483648)
						{
							num = 2;
							break;
						}
						goto IL_0042;
					case 5:
						node4._priorityCache = num4;
						goto IL_0042;
					case 4:
						node5 = node4;
						num5 = TraceRt.WI((num4), (209633683));
						goto IL_010a;
					case 6:
						node3 = node;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00ed;
					case 2:
						executionPriorityAttribute = ((Type)(GetType())).RTGetAttribute<ExecutionPriorityAttribute>((((byte)(1))) != 0);
						if (executionPriorityAttribute == null)
						{
							node = this;
							num = 6;
						}
						else
						{
							node = this;
							num = 7;
						}
						break;
					case 3:
						{
							return _priorityCache;
						}
						IL_00ed:
						num2 = num3;
						node2 = node3;
						num = 1;
						break;
						IL_010a:
						num4 = num5;
						node4 = node5;
						num = 5;
						break;
						IL_0042:
						num = 3;
						break;
					}
				}
			}
		}

		public abstract int maxInConnections { get; }

		public abstract int maxOutConnections { get; }

		public abstract Type outConnectionType { get; }

		public abstract bool allowAsPrime { get; }

		public abstract bool canSelfConnect { get; }

		public abstract Alignment2x2 commentsAlignment { get; }

		public abstract Alignment2x2 iconAlignment { get; }

		public Status status
		{
			get
			{
				return _status;
			}
			protected set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_004f;
				IL_004f:
				num = 4;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Node node = default;
				while (true)
				{
					Node node2;
					int num3;
					switch (num)
					{
					case 5:
						if (value == (Status)2)
						{
							num = 1;
							continue;
						}
						goto IL_002c;
					case 4:
						if (_status == (Status)3)
						{
							num = 5;
							continue;
						}
						goto IL_002c;
					case 6:
						node2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							node = node2;
							num = 2;
							continue;
						}
						goto IL_00e7;
					case 1:
						((Node)(this)).timeStarted = (((Graph)(((Node)(this)).graph)).elapsedTime);
						goto IL_002c;
					case 2:
						node2 = node;
						num3 = TraceRt.WI((num2), (58626741));
						goto IL_00e7;
					case 0:
						{
							node._status = (Status)num2;
							return;
						}
						IL_00e7:
						num2 = num3;
						node = node2;
						num = 0;
						continue;
						IL_002c:
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((451106904));
				goto IL_004f;
			}
		}

		public IUniAgent graphAgent
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Node)(this)).graph == null)
						{
							return null;
						}
						break;
					case 0:
						return ((Graph)(((Node)(this)).graph)).agent;
					}
					num = 0;
				}
			}
		}

		public IBlackboard graphBlackboard
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Node)(this)).graph == null)
						{
							return null;
						}
						break;
					case 1:
						return ((Graph)(((Node)(this)).graph)).blackboard;
					}
					num = 1;
				}
			}
		}

		public FP elapsedTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (FP)(0);
					case 2:
						return (((Graph)(((Node)(this)).graph)).elapsedTime) - (((Node)(this)).timeStarted);
					}
					num = ((((Node)(this)).status != (Status)2) ? 0 : 2);
				}
			}
		}

		private FP timeStarted
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				FP fP = default;
				Node node = default;
				while (true)
				{
					Node node2;
					FP fP2;
					switch (num)
					{
					default:
						node2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							node = node2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						node2 = node;
						fP2 = __TraceHelpers.W_FP((fP), (192390143));
						goto IL_0050;
					case 0:
						{
							node.<timeStarted>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						node = node2;
						num = 0;
						break;
					}
				}
			}
		}

		private bool isChecked
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Node node = default;
				int num2 = default;
				while (true)
				{
					Node node2;
					int num3;
					switch (num)
					{
					case 2:
						node2 = node;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((1883659424), (-1468746809))));
						goto IL_0059;
					default:
						node2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							node = node2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 1:
						{
							node.<isChecked>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						node = node2;
						num = 1;
						break;
					}
				}
			}
		}

		public int CmdNodeCountCache
		{
			get
			{
				return _cmdNodeCountCache;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003e;
				IL_003e:
				num = 3;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Node node = default;
				while (true)
				{
					Node node2;
					int num3;
					switch (num)
					{
					case 3:
						node2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							node = node2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 1:
						node2 = node;
						num3 = TraceRt.WI((num2), (370274218));
						goto IL_007a;
					case 2:
						{
							node._cmdNodeCountCache = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						node = node2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((516421765), (value));
				goto IL_003e;
			}
		}

		public T GetHandler<T>() where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-1719049336), (-2100204665))));
			}
			if (!bFindHandler)
			{
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (355773640));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler);
				T val = handler;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (355624926));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				return null;
			}
			return _handlerCache as T;
		}

		public bool TryGetHandler<T>(out T handler) where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((374968437));
			}
			if (!bFindHandler)
			{
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (100829486));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler2);
				T val = handler2;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (432199120));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				handler = null;
				return (byte)(0) != 0;
			}
			handler = _handlerCache as T;
			return handler != null;
		}

		public ulong GetUID64()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((118926782));
			}
			try
			{
				return 0 switch
				{
					_ => BitConverter.ToUInt64(Guid.Parse(_UID).ToByteArray(), ExprUtility.Multiply((-1691519837), (0))), 
				};
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.LogError((string)("_UID={0} Error={1}"), (string)(_UID), (string)(ex2.ToString()));
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				}
				}
			}
		}

		public T GraphAgent<T>() where T : class
		{
			return ((Node)(this)).graphAgent as T;
		}

		public Node()
		{
		}

		public void Validate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_008a;
			IL_008a:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((IGraphAssignable)(this as IGraphAssignable)).ValidateSubGraphAndParameters();
					return;
				case 2:
					((Node)(this)).OnValidate((Graph)(assignedGraph));
					((Node)(this)).GetHardError();
					if (this is IGraphAssignable)
					{
						goto IL_0056;
					}
					return;
				}
				break;
				IL_0056:
				num = 1;
			}
			TraceRt.E0((ExprUtility.Add((-1601660772), (1946978887))));
			goto IL_008a;
		}

		public Status Execute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00d8;
			IL_00d8:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((Graph)(((Node)(this)).graph)).isRunning) ? 5 : 6);
					continue;
				case 2:
					Graph.HitBreakpoint((this));
					goto IL_00c2;
				case 1:
					if (((Node)(this)).status == (Status)3)
					{
						num = 2;
						continue;
					}
					goto IL_00c2;
				case 5:
					return ((Node)(this)).status;
				case 6:
					if (((Node)(this)).isBreakpoint)
					{
						num = 1;
						continue;
					}
					goto IL_00c2;
				case 0:
					{
						Status result;
						((Node)(this)).status = (Status)((int)(result = ((Node)(this)).OnExecute((IUniAgent)(agent), (IBlackboard)(blackboard))));
						return result;
					}
					IL_00c2:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((489939690));
			goto IL_00d8;
		}

		public void Reset(bool recursively = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00b2;
			IL_00b2:
			num = 8;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Node)(this)).status != (Status)3) ? 7 : 3);
					continue;
				case 2:
					((Connection)(((Node)(this)).outConnections[num2])).Reset(((recursively ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0113;
				case 7:
					((Node)(this)).OnReset();
					((Node)(this)).status = (Status)(3);
					((Node)(this)).isChecked = (((byte)(1))) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0113;
				case 3:
					num3 = 0;
					goto IL_009b;
				case 1:
					if (num3 >= ((Node)(this)).outConnections.Count)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					((Connection)(((Node)(this)).outConnections[num3])).Reset((((byte)(0))) != 0);
					num3 += 1;
					goto IL_009b;
				case 8:
					if (((Node)(this)).isChecked)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					num = ((num2 >= ((Node)(this)).outConnections.Count) ? 9 : 2);
					continue;
				case 9:
					{
						((Node)(this)).isChecked = (((byte)(0))) != 0;
						return;
					}
					IL_0113:
					num = 4;
					continue;
					IL_009b:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((108461450), (recursively ? 1 : 0));
			goto IL_00b2;
		}

		public Status Error(object msg)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)((Exception)msg), (string)("Execution"), (this));
					goto IL_0040;
				case 3:
					if (msg is Exception)
					{
						num = 0;
						continue;
					}
					goto IL_0040;
				case 1:
					{
						((Node)(this)).status = (Status)(4);
						return (Status)ExprUtility.Add((2018297415), (-2018297411));
					}
					IL_0040:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1348244901), (-1132590584))));
			goto IL_0068;
		}

		public Status Fail(string msg)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Node)(this)).status = (Status)(ExprUtility.Multiply((-1691519837), (0)));
				return (Status)(0);
			}
			TraceRt.E0((180594498));
			goto IL_002f;
		}

		public void Warn(string msg)
		{
		}

		public void SetStatus(Status status)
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
				((Node)(this)).status = (Status)((int)status);
				return;
			}
			TraceRt.E0((346136719));
			goto IL_0029;
		}

		protected void SendEvent(string eventName)
		{
			((Graph)(((Node)(this)).graph)).SendEvent((string)(eventName), (null), (this));
		}

		protected void SendEvent<T>(string eventName, T value)
		{
			((Node)(this)).graph.SendEvent(eventName, value, this);
		}

		public static bool IsNewConnectionAllowed(Node sourceNode, Node targetNode, Connection refConnection = null)
		{
			int num = ((sourceNode != null && targetNode != null) ? 8 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 11:
					if (((Node)(targetNode)).maxInConnections != -1)
					{
						num = 4;
						break;
					}
					goto IL_00bf;
				case 3:
					return (byte)(0) != 0;
				case 1:
					if (!((Node)(sourceNode)).canSelfConnect)
					{
						num = 9;
						break;
					}
					goto IL_006e;
				case 8:
					if (sourceNode == targetNode)
					{
						num = 1;
						break;
					}
					goto IL_006e;
				case 5:
					if (((Connection)(refConnection)).sourceNode != sourceNode)
					{
						goto IL_00a9;
					}
					goto IL_00e0;
				case 10:
					if (((Connection)(refConnection)).targetNode == targetNode)
					{
						goto IL_00bf;
					}
					goto IL_00ca;
				case 6:
					if (((Node)(sourceNode)).outConnections.Count >= ((Node)(sourceNode)).maxOutConnections)
					{
						num = 7;
						break;
					}
					goto IL_00e0;
				case 7:
					if (((Node)(sourceNode)).maxOutConnections != -1)
					{
						num = 3;
						break;
					}
					goto IL_00e0;
				default:
					return (byte)(0) != 0;
				case 12:
					if (((Node)(targetNode)).maxInConnections <= ((Node)(targetNode)).inConnections.Count)
					{
						num = 11;
						break;
					}
					goto IL_00bf;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					{
						return (byte)((uint)(1) & (((Node)(sourceNode)).CanConnectToTarget((Node)(targetNode)) ? 1u : 0u) & (((Node)(targetNode)).CanConnectFromSource((Node)(sourceNode)) ? 1u : 0u)) != 0;
					}
					IL_006e:
					if (refConnection != null)
					{
						num = 5;
						break;
					}
					goto IL_00a9;
					IL_00bf:
					num = 2;
					break;
					IL_00a9:
					num = 6;
					break;
					IL_00e0:
					if (refConnection != null)
					{
						num = 10;
						break;
					}
					goto IL_00ca;
					IL_00ca:
					num = 12;
					break;
				}
			}
		}

		protected virtual bool CanConnectToTarget(Node targetNode)
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected virtual bool CanConnectFromSource(Node sourceNode)
		{
			return (byte)(1) != 0;
		}

		public static bool AreNodesConnected(Node a, Node b)
		{
			int num = 0;
			<>c__DisplayClass105_0 obj = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = ((obj.b != null) ? 1 : 0);
					goto IL_006c;
				default:
					obj = new <>c__DisplayClass105_0();
					obj.b = b;
					obj.a = a;
					num = ((obj.a != null) ? 1 : 2);
					break;
				case 2:
					num3 = 0;
					goto IL_006c;
				case 3:
					{
						Log.Assert((((byte)num2)) != 0, (string)("Null nodes"));
						bool flag = ((IEnumerable<Connection>)(((Node)(obj.a)).outConnections)).FirstOrDefault((Func<Connection, bool>)(new Func<Connection, bool>(obj.<AreNodesConnected>b__0))) != null;
						bool flag2 = ((IEnumerable<Connection>)(((Node)(obj.b)).outConnections)).FirstOrDefault((Func<Connection, bool>)(new Func<Connection, bool>(obj.<AreNodesConnected>b__1))) != null;
						return flag | flag2;
					}
					IL_006c:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}

		public IEnumerable<Node> GetParentNodes()
		{
			int num = 3;
			List<Connection> list = default;
			Func<Connection, Node> func = default;
			while (true)
			{
				List<Connection> list2;
				Func<Connection, Node> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__106_0 = (Connection c) => ((Connection)(c)).sourceNode);
					goto IL_009b;
				case 0:
					list2 = ((Node)(this)).inConnections;
					func2 = <>c.<>9__106_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_009b;
				default:
					num = ((((Node)(this)).inConnections.Count != 0) ? 0 : 4);
					break;
				case 2:
					return ((IEnumerable<Connection>)(list)).Select((Func<Connection, Node>)(func));
				case 4:
					{
						return new Node[ExprUtility.Multiply((-1691519837), (0))];
					}
					IL_009b:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public IEnumerable<Node> GetChildNodes()
		{
			int num = 2;
			Func<Connection, Node> func = default;
			List<Connection> list = default;
			while (true)
			{
				List<Connection> list2;
				Func<Connection, Node> func2;
				switch (num)
				{
				case 0:
					list2 = ((Node)(this)).outConnections;
					func2 = <>c.<>9__107_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 3;
						break;
					}
					goto IL_0098;
				case 3:
					list2 = list;
					func2 = (<>c.<>9__107_0 = (Connection c) => ((Connection)(c)).targetNode);
					goto IL_0098;
				default:
					num = ((((Node)(this)).outConnections.Count == 0) ? 1 : 0);
					break;
				case 4:
					return ((IEnumerable<Connection>)(list)).Select((Func<Connection, Node>)(func));
				case 1:
					{
						return new Node[0];
					}
					IL_0098:
					func = func2;
					list = list2;
					num = 4;
					break;
				}
			}
		}

		public bool IsChildOf(Node parentNode)
		{
			return ((IEnumerable<Connection>)(((Node)(this)).inConnections)).Any((Func<Connection, bool>)((Func<Connection, bool>)((Connection c) => ((Connection)(c)).sourceNode == parentNode)));
		}

		public bool IsParentOf(Node childNode)
		{
			return ((IEnumerable<Connection>)(((Node)(this)).outConnections)).Any((Func<Connection, bool>)((Func<Connection, bool>)((Connection c) => ((Connection)(c)).targetNode == childNode)));
		}

		internal virtual string GetWarningOrError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 0;
			goto IL_0008;
			IL_0008:
			ITaskAssignable taskAssignable = default;
			string text = default;
			string result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((ITaskAssignable)(taskAssignable)).task != null)
					{
						num = 3;
						continue;
					}
					goto IL_00e5;
				case 5:
					return ZString.Concat((string)("* "), (string)(text));
				case 2:
					result = null;
					taskAssignable = this as ITaskAssignable;
					if (taskAssignable != null)
					{
						num = 4;
						continue;
					}
					goto IL_00e5;
				case 3:
					result = ((Task)(((ITaskAssignable)(taskAssignable)).task)).GetWarningOrError();
					goto IL_00e5;
				case 0:
					{
						text = ((Node)(this)).GetHardError();
						num = ((text == null) ? 2 : 5);
						continue;
					}
					IL_00e5:
					return result;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1816299151), (-1971169905))));
			goto IL_0053;
		}

		private string GetHardError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_003b;
			IL_003b:
			num = 9;
			goto IL_000b;
			IL_000b:
			object obj2 = default;
			ISerializedReflectedInfo serializedReflectedInfo = default;
			IMissingRecoverable missingRecoverable = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 1:
					obj = obj2;
					obj3 = null;
					goto IL_0163;
				case 5:
					serializedReflectedInfo = ((IReflectedWrapper)(this as IReflectedWrapper)).GetSerializedInfo();
					if (serializedReflectedInfo != null)
					{
						num = 0;
						continue;
					}
					goto IL_0172;
				case 6:
					return ZString.Format((string)("Missing Reflected Info '{0}'"), (string)(((ISerializedReflectedInfo)(serializedReflectedInfo)).AsString()));
				case 0:
					if (((ISerializedReflectedInfo)(serializedReflectedInfo)).AsMemberInfo() == null)
					{
						num = 6;
						continue;
					}
					goto IL_0172;
				case 2:
					obj = obj2;
					obj3 = ((IMissingRecoverable)(missingRecoverable)).missingTypeName;
					goto IL_0163;
				case 4:
				{
					IMissingRecoverable obj6 = this as IMissingRecoverable;
					if (obj6 == null)
					{
						missingRecoverable = obj6;
						obj2 = "Missing Node '{0}({1})'";
						num = 1;
					}
					else
					{
						missingRecoverable = obj6;
						obj2 = "Missing Node '{0}({1})'";
						num = 2;
					}
					continue;
				}
				case 9:
					num = ((!(this is IMissingRecoverable)) ? 3 : 4);
					continue;
				case 8:
					return ZString.Format((string)(obj4), (string)(obj5), (((IMissingRecoverable)(this as IMissingRecoverable)).missingType));
				case 3:
					{
						if (this is IReflectedWrapper)
						{
							num = 5;
							continue;
						}
						goto IL_0172;
					}
					IL_0163:
					obj5 = obj3;
					obj4 = obj;
					num = 8;
					continue;
					IL_0172:
					return null;
				}
				break;
			}
			TraceRt.E0((219723338));
			goto IL_003b;
		}

		protected virtual Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			return ((Node)(this)).status;
		}

		protected virtual void OnReset()
		{
		}

		public virtual void OnCreate(Graph assignedGraph)
		{
		}

		public virtual void OnValidate(Graph assignedGraph)
		{
		}

		public virtual void OnDestroy()
		{
		}

		public virtual void OnParentConnected(int connectionIndex)
		{
		}

		public virtual void OnParentDisconnected(int connectionIndex)
		{
		}

		public virtual void OnChildConnected(int connectionIndex)
		{
		}

		public virtual void OnChildDisconnected(int connectionIndex)
		{
		}

		public virtual void OnChildrenConnectionsSorted(int[] oldIndeces)
		{
		}

		public virtual void OnGraphStarted()
		{
		}

		public virtual void OnPostGraphStarted()
		{
		}

		public virtual void OnPreGraphStoped()
		{
		}

		public virtual void OnGraphStoped()
		{
		}

		public virtual void OnPostGraphStoped()
		{
		}

		public virtual void OnGraphPaused()
		{
		}

		public virtual void OnGraphUnpaused()
		{
		}

		public override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_015b;
			IL_015b:
			num = 8;
			goto IL_000b;
			IL_000b:
			ISerializedReflectedInfo serializedReflectedInfo2 = default;
			Graph graph = default;
			string text = default;
			MemberInfo memberInfo = default;
			object obj6 = default;
			object obj8 = default;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj5;
				object obj7;
				string text2;
				object obj9;
				switch (num)
				{
				case 6:
				{
					ISerializedReflectedInfo serializedReflectedInfo = ((IReflectedWrapper)(this as IReflectedWrapper)).GetSerializedInfo();
					if (serializedReflectedInfo == null)
					{
						serializedReflectedInfo2 = serializedReflectedInfo;
						num = 13;
					}
					else
					{
						serializedReflectedInfo2 = serializedReflectedInfo;
						num = 4;
					}
					continue;
				}
				case 11:
					graph = ((IGraphAssignable)(this as IGraphAssignable)).subGraph;
					if (graph != null)
					{
						num = 12;
						continue;
					}
					goto IL_013f;
				case 3:
					text = ((MemberInfo)(memberInfo)).FriendlyName();
					goto IL_0134;
				case 0:
					obj5 = obj6;
					obj7 = obj8;
					text2 = ZString.Concat((string)(" ("), (string)(((Node)(this)).tag), (string)(")"));
					goto IL_01f5;
				case 4:
					obj9 = ((ISerializedReflectedInfo)(serializedReflectedInfo2)).AsMemberInfo();
					goto IL_01ca;
				case 1:
				{
					string text3 = text;
					if (string.IsNullOrEmpty(((Node)(this)).tag))
					{
						obj8 = text3;
						obj6 = "{0}{1}";
						num = 7;
					}
					else
					{
						obj8 = text3;
						obj6 = "{0}{1}";
						num = 0;
					}
					continue;
				}
				case 2:
					if (this is IGraphAssignable)
					{
						num = 11;
						continue;
					}
					goto IL_013f;
				case 12:
					text = graph.name;
					goto IL_013f;
				case 13:
					obj9 = null;
					goto IL_01ca;
				case 7:
					obj5 = obj6;
					obj7 = obj8;
					text2 = "";
					goto IL_01f5;
				case 5:
					memberInfo = (MemberInfo)obj4;
					if (memberInfo != null)
					{
						num = 3;
						continue;
					}
					goto IL_0134;
				case 8:
					text = ((Node)(this)).name;
					if (this is IReflectedWrapper)
					{
						num = 6;
						continue;
					}
					goto IL_0134;
				case 10:
					{
						return ZString.Format((string)(obj), (string)(obj2), (string)(obj3));
					}
					IL_0134:
					num = 2;
					continue;
					IL_013f:
					num = 1;
					continue;
					IL_01ca:
					obj4 = obj9;
					num = 5;
					continue;
					IL_01f5:
					obj3 = text2;
					obj2 = obj7;
					obj = obj5;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((490854743));
			goto IL_015b;
		}
	}
}
