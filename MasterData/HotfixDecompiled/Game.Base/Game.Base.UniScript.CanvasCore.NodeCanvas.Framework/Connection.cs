namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[SpoofAOT]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class Connection : IGraphElement, ISerializationCollectable, IfsSerializationCallbackReceiver
	{
		internal Node _sourceNode;

		internal Node _targetNode;

		[fsSerializeAs("sid")]
		[MemoryPackOrder(-50)]
		public int sourceNodeID = -1;

		[fsSerializeAs("tid")]
		[MemoryPackOrder(49)]
		public int targetNodeID = -1;

		private string _UID;

		private bool _isDisabled;

		[NonSerialized]
		private Status _status = (Status)3;

		public string UID
		{
			get
			{
				int num = 1;
				Connection connection = default;
				object obj = default;
				string result = default;
				while (true)
				{
					Connection connection2;
					object obj2;
					switch (num)
					{
					case 0:
						return _UID;
					default:
						num = (string.IsNullOrEmpty(_UID) ? 3 : 0);
						break;
					case 2:
						connection2 = connection;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Add((1734727789), (-1355603379))));
						goto IL_00a1;
					case 3:
						connection2 = this;
						obj2 = (result = Guid.NewGuid().ToString());
						if (TraceRt.On)
						{
							obj = obj2;
							connection = connection2;
							num = 2;
							break;
						}
						goto IL_00a1;
					case 4:
						{
							connection._UID = (string)obj;
							return result;
						}
						IL_00a1:
						obj = obj2;
						connection = connection2;
						num = 4;
						break;
					}
				}
			}
		}

		public Node sourceNode
		{
			get
			{
				return _sourceNode;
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
				num = 0;
				goto IL_0008;
				IL_0008:
				Connection connection = default;
				Node node = default;
				while (true)
				{
					Connection connection2;
					Node node2;
					switch (num)
					{
					case 1:
						connection2 = connection;
						node2 = node;
						TraceRt.WO((node2), (ExprUtility.Multiply((-2117628333), (-1280943469))));
						goto IL_0083;
					case 0:
						connection2 = this;
						node2 = value;
						if (TraceRt.On)
						{
							node = node2;
							connection = connection2;
							num = 1;
							continue;
						}
						goto IL_0083;
					case 2:
						{
							connection._sourceNode = node;
							return;
						}
						IL_0083:
						node = node2;
						connection = connection2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((329060997));
				goto IL_0060;
			}
		}

		public Node targetNode
		{
			get
			{
				return _targetNode;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0068;
				IL_0068:
				num = 2;
				goto IL_0008;
				IL_0008:
				Connection connection = default;
				Node node = default;
				while (true)
				{
					Connection connection2;
					Node node2;
					switch (num)
					{
					case 0:
						connection2 = connection;
						node2 = node;
						TraceRt.WO((node2), (94923768));
						goto IL_007a;
					case 2:
						connection2 = this;
						node2 = value;
						if (TraceRt.On)
						{
							node = node2;
							connection = connection2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							connection._targetNode = node;
							return;
						}
						IL_007a:
						node = node2;
						connection = connection2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((90076425));
				goto IL_0068;
			}
		}

		string IGraphElement.name => "Connection";

		public bool isActive
		{
			get
			{
				return (_isDisabled ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_006c;
				IL_006c:
				num = 5;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				Connection connection = default;
				while (true)
				{
					Connection connection2;
					int num3;
					switch (num)
					{
					case 1:
						connection2 = this;
						num3 = (((value ? 1 : 0) == 0) ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							connection = connection2;
							num = 0;
							continue;
						}
						goto IL_00db;
					case 4:
						((Connection)(this)).Reset((((byte)(1))) != 0);
						goto IL_002b;
					case 0:
						connection2 = connection;
						num3 = TraceRt.WI((num2), (168758886));
						goto IL_00db;
					case 5:
						if (!_isDisabled && !value)
						{
							num = 4;
							continue;
						}
						goto IL_002b;
					case 3:
						{
							connection._isDisabled = (byte)num2 != 0;
							return;
						}
						IL_00db:
						num2 = num3;
						connection = connection2;
						num = 3;
						continue;
						IL_002b:
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Add((1774654411), (-1343407843))), (value ? 1 : 0));
				goto IL_006c;
			}
		}

		public Status status
		{
			get
			{
				return _status;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0076;
				IL_0076:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Connection connection = default;
				while (true)
				{
					Connection connection2;
					int num3;
					switch (num)
					{
					case 0:
						connection2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							connection = connection2;
							num = 2;
							continue;
						}
						goto IL_0088;
					case 2:
						connection2 = connection;
						num3 = TraceRt.WI((num2), (ExprUtility.Xor((1400972559), (1225150083))));
						goto IL_0088;
					case 1:
						{
							connection._status = (Status)num2;
							return;
						}
						IL_0088:
						num2 = num3;
						connection = connection2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((378707420));
				goto IL_0076;
			}
		}

		public Graph graph
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Connection)(this)).sourceNode == null)
						{
							return null;
						}
						break;
					case 0:
						return ((Node)(((Connection)(this)).sourceNode)).graph;
					}
					num = 0;
				}
			}
		}

		[MemoryPackOnSerializing]
		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_011b;
			IL_011b:
			num = 6;
			goto IL_000b;
			IL_000b:
			Connection connection = default;
			int num2 = default;
			Connection connection3 = default;
			int num4 = default;
			while (true)
			{
				Connection connection4;
				int num5;
				Connection connection2;
				int num3;
				switch (num)
				{
				case 4:
					if (_targetNode != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					connection4 = connection;
					num5 = TraceRt.WI((num2), (130459972));
					goto IL_014e;
				case 2:
					connection4 = this;
					num5 = ((Node)(_targetNode)).ID;
					if (TraceRt.On)
					{
						num2 = num5;
						connection = connection4;
						num = 1;
						continue;
					}
					goto IL_014e;
				case 7:
					connection3.sourceNodeID = num4;
					goto IL_0037;
				case 6:
					if (_sourceNode != null)
					{
						num = 0;
						continue;
					}
					goto IL_0037;
				case 0:
					connection2 = this;
					num3 = ((Node)(_sourceNode)).ID;
					if (TraceRt.On)
					{
						num4 = num3;
						connection3 = connection2;
						num = 5;
						continue;
					}
					goto IL_0133;
				case 5:
					connection2 = connection3;
					num3 = TraceRt.WI((num4), (33527456));
					goto IL_0133;
				case 8:
					{
						connection.targetNodeID = num2;
						return;
					}
					IL_0133:
					num4 = num3;
					connection3 = connection2;
					num = 7;
					continue;
					IL_014e:
					num2 = num5;
					connection = connection4;
					num = 8;
					continue;
					IL_0037:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((465209360));
			goto IL_011b;
		}

		public void OnAfterDeserialize()
		{
		}

		public Connection()
		{
		}

		public static Connection Create(Node source, Node target, int sourceIndex = -1, int targetIndex = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_007c;
			IL_007c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(source is MissingNode))
					{
						num = 3;
						continue;
					}
					return null;
				case 1:
					if (source != null && target != null)
					{
						num = 0;
						continue;
					}
					return null;
				case 3:
				{
					Connection connection = (Connection)Activator.CreateInstance(((Node)(source)).outConnectionType);
					int num2 = ((Connection)(connection)).SetSourceNode((Node)(source), (sourceIndex));
					int num3 = ((Connection)(connection)).SetTargetNode((Node)(target), (targetIndex));
					((Connection)(connection)).OnValidate((num2), (num3));
					((Connection)(connection)).OnCreate((num2), (num3));
					return connection;
				}
				}
				break;
			}
			TraceRt.E2((ExprUtility.Multiply((-691262281), (-770486836))), (sourceIndex), (targetIndex));
			goto IL_007c;
		}

		public Connection Duplicate(Node newSource, Node newTarget)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0133;
			IL_0133:
			num = 6;
			goto IL_0008;
			IL_0008:
			Connection connection = default;
			object obj = default;
			Connection connection6 = default;
			List<Connection> list4 = default;
			Connection connection5 = default;
			List<Connection> list2 = default;
			Connection connection3 = default;
			while (true)
			{
				Connection connection7;
				object obj2;
				List<Connection> list3;
				Connection connection4;
				List<Connection> list;
				Connection connection2;
				switch (num)
				{
				case 0:
					connection = JSONSerializer.Clone((Connection)(this));
					connection7 = connection;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						connection6 = connection7;
						num = 8;
						continue;
					}
					goto IL_0196;
				case 8:
					connection7 = connection6;
					obj2 = obj;
					TraceRt.WO((obj2), (51426045));
					goto IL_0196;
				case 6:
					if (newSource != null && newTarget != null)
					{
						num = 0;
						continue;
					}
					return null;
				case 9:
					list4.Add(connection5);
					if (((Node)(newSource)).graph != null)
					{
						num = 7;
						continue;
					}
					goto IL_0264;
				case 1:
					list2.Add(connection3);
					list3 = ((Node)(newTarget)).inConnections;
					connection4 = connection;
					if (TraceRt.On)
					{
						connection5 = connection4;
						list4 = list3;
						num = 4;
						continue;
					}
					goto IL_01d1;
				case 5:
					connection6._UID = (string)obj;
					((Connection)(connection)).sourceNode = (Node)(newSource);
					((Connection)(connection)).targetNode = (Node)(newTarget);
					list = ((Node)(newSource)).outConnections;
					connection2 = connection;
					if (TraceRt.On)
					{
						connection3 = connection2;
						list2 = list;
						num = 2;
						continue;
					}
					goto IL_01b3;
				case 4:
					list3 = list4;
					connection4 = connection5;
					TraceRt.WS((49873167));
					goto IL_01d1;
				case 2:
					list = list2;
					connection2 = connection3;
					TraceRt.WS((ExprUtility.Add((-830149817), (936392637))));
					goto IL_01b3;
				case 7:
					{
						using (IEnumerator<Task> enumerator = Graph.GetTasksInElement((IGraphElement)(connection)).GetEnumerator())
						{
							while (true)
							{
								IL_0228:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01f9;
										}
										num = 1;
										continue;
									}
									((Task)(enumerator.Current)).Validate((ITaskSystem)(((Node)(newSource)).graph));
									goto IL_0228;
									continue;
									end_IL_01f9:
									break;
								}
								break;
							}
						}
						goto IL_0264;
					}
					IL_01b3:
					connection3 = connection2;
					list2 = list;
					num = 1;
					continue;
					IL_0196:
					obj = obj2;
					connection6 = connection7;
					num = 5;
					continue;
					IL_01d1:
					connection5 = connection4;
					list4 = list3;
					num = 9;
					continue;
					IL_0264:
					switch (0)
					{
					default:
						((Connection)(connection)).OnValidate((((Node)(newSource)).outConnections.Count - (1)), (ExprUtility.Subtract((((Node)(newTarget)).inConnections.Count), (1))));
						return connection;
					}
				}
				break;
			}
			TraceRt.E0((277392471));
			goto IL_0133;
		}

		public int SetSourceNode(Node newSource, int index = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_01fa;
			IL_01fa:
			num = 2;
			goto IL_000b;
			IL_000b:
			Connection connection5 = default;
			List<Connection> list2 = default;
			List<Connection> list4 = default;
			int num9 = default;
			Connection connection7 = default;
			Connection connection3 = default;
			int num5 = default;
			int num7 = default;
			Connection connection = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				List<Connection> list;
				Connection connection4;
				List<Connection> list3;
				int num8;
				Connection connection6;
				Connection connection2;
				int num4;
				int num6;
				int num10;
				switch (num)
				{
				case 2:
					if (((Connection)(this)).sourceNode == newSource)
					{
						return -1;
					}
					num = 8;
					continue;
				case 13:
				{
					int num12 = ((Node)(((Connection)(this)).sourceNode)).outConnections.IndexOf(this);
					((Node)(((Connection)(this)).sourceNode)).OnChildDisconnected((num12));
					list = ((Node)(((Connection)(this)).sourceNode)).outConnections;
					connection4 = this;
					if (TraceRt.On)
					{
						connection5 = connection4;
						list2 = list;
						num = 0;
						continue;
					}
					goto IL_0266;
				}
				case 9:
					list3 = list4;
					num8 = num9;
					connection6 = connection7;
					TraceRt.WS((62204933));
					goto IL_0291;
				case 11:
					connection2 = connection3;
					num4 = num5;
					num6 = ((Node)(((Connection)(this)).targetNode)).inConnections.IndexOf(this);
					goto IL_02c0;
				case 7:
					if (index == -1)
					{
						num = 5;
						continue;
					}
					num10 = index;
					goto IL_0273;
				case 14:
					if (((Node)(((Connection)(this)).sourceNode)).outConnections.Contains(this))
					{
						num = 13;
						continue;
					}
					goto IL_00da;
				case 6:
				{
					list4.Insert(num9, connection7);
					((Node)(newSource)).OnChildConnected((index));
					((Connection)(this)).sourceNode = (Node)(newSource);
					int num11 = index;
					if (((Connection)(this)).targetNode == null)
					{
						num5 = num11;
						connection3 = this;
						num = 4;
					}
					else
					{
						num5 = num11;
						connection3 = this;
						num = 11;
					}
					continue;
				}
				case 3:
					list2.Remove(connection5);
					goto IL_00da;
				case 5:
					num10 = ((Node)(newSource)).outConnections.Count;
					goto IL_0273;
				case 8:
					if (((Connection)(this)).sourceNode != null)
					{
						num = 14;
						continue;
					}
					goto IL_00da;
				case 1:
					index = num7;
					list3 = ((Node)(newSource)).outConnections;
					num8 = index;
					connection6 = this;
					if (TraceRt.On)
					{
						connection7 = connection6;
						num9 = num8;
						list4 = list3;
						num = 9;
						continue;
					}
					goto IL_0291;
				case 0:
					list = list2;
					connection4 = connection5;
					TraceRt.WS((168566544));
					goto IL_0266;
				case 4:
					connection2 = connection3;
					num4 = num5;
					num6 = -1;
					goto IL_02c0;
				case 10:
					{
						((Connection)(connection)).OnValidate((num2), (num3));
						return index;
					}
					IL_02c0:
					num3 = num6;
					num2 = num4;
					connection = connection2;
					num = 10;
					continue;
					IL_0291:
					connection7 = connection6;
					num9 = num8;
					list4 = list3;
					num = 6;
					continue;
					IL_00da:
					num = 7;
					continue;
					IL_0273:
					num7 = num10;
					num = 1;
					continue;
					IL_0266:
					connection5 = connection4;
					list2 = list;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((358549083), (index));
			goto IL_01fa;
		}

		public int SetTargetNode(Node newTarget, int index = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0214;
			IL_0214:
			num = 9;
			goto IL_0008;
			IL_0008:
			List<Connection> list = default;
			Connection connection2 = default;
			List<Connection> list4 = default;
			int num6 = default;
			Connection connection5 = default;
			Connection connection7 = default;
			int num4 = default;
			Connection connection = default;
			int num2 = default;
			while (true)
			{
				List<Connection> list3;
				int num5;
				Connection connection4;
				Connection connection6;
				int num7;
				List<Connection> list2;
				Connection connection3;
				int num3;
				switch (num)
				{
				case 2:
					list.Remove(connection2);
					goto IL_0229;
				case 14:
					list3 = list4;
					num5 = num6;
					connection4 = connection5;
					TraceRt.WS((535083915));
					goto IL_0289;
				case 8:
					connection6 = connection7;
					num7 = ((Node)(((Connection)(this)).sourceNode)).outConnections.IndexOf(this);
					goto IL_02b4;
				case 12:
					index = num4;
					list3 = ((Node)(newTarget)).inConnections;
					num5 = index;
					connection4 = this;
					if (TraceRt.On)
					{
						connection5 = connection4;
						num6 = num5;
						list4 = list3;
						num = 14;
						continue;
					}
					goto IL_0289;
				case 11:
				{
					int num8 = ((Node)(((Connection)(this)).targetNode)).inConnections.IndexOf(this);
					((Node)(((Connection)(this)).targetNode)).OnParentDisconnected((num8));
					list2 = ((Node)(((Connection)(this)).targetNode)).inConnections;
					connection3 = this;
					if (TraceRt.On)
					{
						connection2 = connection3;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_025e;
				}
				case 6:
					connection6 = connection7;
					num7 = -1;
					goto IL_02b4;
				case 1:
					list4.Insert(num6, connection5);
					((Node)(newTarget)).OnParentConnected((index));
					((Connection)(this)).targetNode = (Node)(newTarget);
					if (((Connection)(this)).sourceNode == null)
					{
						connection7 = this;
						num = 6;
					}
					else
					{
						connection7 = this;
						num = 8;
					}
					continue;
				case 13:
					if (((Connection)(this)).targetNode != null)
					{
						num = 7;
						continue;
					}
					goto IL_0229;
				case 9:
					if (((Connection)(this)).targetNode == newTarget)
					{
						return -1;
					}
					num = 13;
					continue;
				case 3:
					list2 = list;
					connection3 = connection2;
					TraceRt.WS((250215110));
					goto IL_025e;
				case 7:
					if (((Node)(((Connection)(this)).targetNode)).inConnections.Contains(this))
					{
						num = 11;
						continue;
					}
					goto IL_0229;
				case 4:
					if (index == -1)
					{
						num = 10;
						continue;
					}
					num3 = index;
					goto IL_026b;
				case 10:
					num3 = ((Node)(newTarget)).inConnections.Count;
					goto IL_026b;
				case 0:
					{
						((Connection)(connection)).OnValidate((num2), (index));
						return index;
					}
					IL_026b:
					num4 = num3;
					num = 12;
					continue;
					IL_025e:
					connection2 = connection3;
					list = list2;
					num = 2;
					continue;
					IL_0229:
					num = 4;
					continue;
					IL_02b4:
					num2 = num7;
					connection = connection6;
					num = 0;
					continue;
					IL_0289:
					connection5 = connection4;
					num6 = num5;
					list4 = list3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((438786803), (index));
			goto IL_0214;
		}

		public Status Execute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0045;
			IL_0045:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Connection)(this)).isActive)
					{
						goto IL_005c;
					}
					return (Status)5;
				case 1:
					((Connection)(this)).status = (Status)((int)((Node)(((Connection)(this)).targetNode)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					return ((Connection)(this)).status;
				}
				break;
				IL_005c:
				num = 1;
			}
			TraceRt.E0((216263562));
			goto IL_0045;
		}

		public void Reset(bool recursively = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_005e;
			IL_005e:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					((Node)(((Connection)(this)).targetNode)).Reset(((recursively ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					((Connection)(this)).status = (Status)(3);
					if (recursively)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					if (((Connection)(this)).status != (Status)3)
					{
						num = 1;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E1((533919902), (recursively ? 1 : 0));
			goto IL_005e;
		}

		public virtual void OnCreate(int sourceIndex, int targetIndex)
		{
		}

		public virtual void OnValidate(int sourceIndex, int targetIndex)
		{
		}

		public virtual void OnDestroy()
		{
		}

		public override string ToString()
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
				return ((Type)(GetType())).FriendlyName((((byte)(0))) != 0);
			}
			TraceRt.E0((400533883));
			goto IL_0020;
		}
	}
}
