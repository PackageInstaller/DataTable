namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[Serializable]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.Object)]
	public class GraphSource : ISerializationCollector, ISerializationCollectable, IMemoryPackable<GraphSource>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GraphSourceFormatter : MemoryPackFormatter<GraphSource>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GraphSource value)
			{
				GraphSource.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GraphSource value)
			{
				GraphSource.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GraphSource?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private string _type;

		[fsSerializeAs("nodes")]
		[MemoryPackOrder(5)]
		[MemoryPackInclude]
		internal List<Node> _nodes;

		[fsSerializeAs("connections")]
		[MemoryPackOrder(6)]
		[MemoryPackInclude]
		internal List<Connection> _connections;

		[fsSerializeAs("localBlackboard")]
		[MemoryPackOrder(8)]
		[MemoryPackInclude]
		internal BlackboardSource _localBlackboard;

		[fsSerializeAs("derivedData")]
		[MemoryPackOrder(9)]
		[MemoryPackInclude]
		private object _derivedData;

		public List<Task> allTasks
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				List<Task> list = default;
				GraphSource graphSource = default;
				while (true)
				{
					GraphSource graphSource2;
					List<Task> list2;
					switch (num)
					{
					default:
						graphSource2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							graphSource = graphSource2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						graphSource2 = graphSource;
						list2 = list;
						TraceRt.WO((list2), (455916714));
						goto IL_004b;
					case 1:
						{
							graphSource.<allTasks>k__BackingField = list;
							return;
						}
						IL_004b:
						list = list2;
						graphSource = graphSource2;
						num = 1;
						break;
					}
				}
			}
		}

		public List<BBParameter> allParameters
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				List<BBParameter> list = default;
				GraphSource graphSource = default;
				while (true)
				{
					GraphSource graphSource2;
					List<BBParameter> list2;
					switch (num)
					{
					default:
						graphSource2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							graphSource = graphSource2;
							num = 2;
							break;
						}
						goto IL_005a;
					case 2:
						graphSource2 = graphSource;
						list2 = list;
						TraceRt.WO((list2), (ExprUtility.Add((1488553628), (-1069956537))));
						goto IL_005a;
					case 1:
						{
							graphSource.<allParameters>k__BackingField = list;
							return;
						}
						IL_005a:
						list = list2;
						graphSource = graphSource2;
						num = 1;
						break;
					}
				}
			}
		}

		public string type
		{
			get
			{
				return _type;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				object obj = default;
				GraphSource graphSource = default;
				while (true)
				{
					GraphSource graphSource2;
					object obj2;
					switch (num)
					{
					case 3:
						graphSource2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							graphSource = graphSource2;
							num = 0;
							continue;
						}
						goto IL_008c;
					case 0:
						graphSource2 = graphSource;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Xor((-2083682738), (-1973943765))));
						goto IL_008c;
					case 1:
						{
							graphSource._type = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						graphSource = graphSource2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((62977897));
				goto IL_0020;
			}
		}

		public List<Node> nodes
		{
			get
			{
				return _nodes;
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
				List<Node> list = default;
				GraphSource graphSource = default;
				while (true)
				{
					GraphSource graphSource2;
					List<Node> list2;
					switch (num)
					{
					case 3:
						graphSource2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							graphSource = graphSource2;
							num = 1;
							continue;
						}
						goto IL_008c;
					case 1:
						graphSource2 = graphSource;
						list2 = list;
						TraceRt.WO((list2), (442238973));
						goto IL_008c;
					case 2:
						{
							graphSource._nodes = list;
							return;
						}
						IL_008c:
						list = list2;
						graphSource = graphSource2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((399071100), (-9654713))));
				goto IL_0020;
			}
		}

		public List<Connection> connections
		{
			get
			{
				return _connections;
			}
			private set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0042;
				IL_0042:
				num = 2;
				goto IL_0008;
				IL_0008:
				GraphSource graphSource = default;
				List<Connection> list = default;
				while (true)
				{
					GraphSource graphSource2;
					List<Connection> list2;
					switch (num)
					{
					case 1:
						graphSource2 = graphSource;
						list2 = list;
						TraceRt.WO((list2), (623846571 ^ 0x2AFD2863));
						goto IL_007a;
					case 2:
						graphSource2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							graphSource = graphSource2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							graphSource._connections = list;
							return;
						}
						IL_007a:
						list = list2;
						graphSource = graphSource2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((340240283));
				goto IL_0042;
			}
		}

		public BlackboardSource localBlackboard
		{
			get
			{
				return _localBlackboard;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_004c;
				IL_004c:
				num = 0;
				goto IL_0008;
				IL_0008:
				BlackboardSource blackboardSource = default;
				GraphSource graphSource = default;
				while (true)
				{
					GraphSource graphSource2;
					BlackboardSource blackboardSource2;
					switch (num)
					{
					case 0:
						graphSource2 = this;
						blackboardSource2 = value;
						if (TraceRt.On)
						{
							blackboardSource = blackboardSource2;
							graphSource = graphSource2;
							num = 1;
							continue;
						}
						goto IL_008c;
					case 1:
						graphSource2 = graphSource;
						blackboardSource2 = blackboardSource;
						TraceRt.WO((blackboardSource2), (ExprUtility.Add((-2099462485), (-1789810659))));
						goto IL_008c;
					case 2:
						{
							graphSource._localBlackboard = blackboardSource;
							return;
						}
						IL_008c:
						blackboardSource = blackboardSource2;
						graphSource = graphSource2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((365993817));
				goto IL_004c;
			}
		}

		public object derivedData
		{
			get
			{
				return _derivedData;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0060;
				IL_0060:
				num = 3;
				goto IL_0008;
				IL_0008:
				GraphSource graphSource = default;
				object obj = default;
				while (true)
				{
					GraphSource graphSource2;
					object obj2;
					switch (num)
					{
					case 2:
						graphSource2 = graphSource;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Xor((346551436), (532288767))));
						goto IL_0095;
					case 3:
						graphSource2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							graphSource = graphSource2;
							num = 2;
							continue;
						}
						goto IL_0095;
					case 1:
						{
							graphSource._derivedData = obj;
							return;
						}
						IL_0095:
						obj = obj2;
						graphSource = graphSource2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((1064522371), (-1299874912))));
				goto IL_0060;
			}
		}

		void ISerializationCollector.OnPush(ISerializationCollector parent)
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
				((GraphSource)(this)).allTasks = (List<Task>)(new List<Task>());
				((GraphSource)(this)).allParameters = (List<BBParameter>)(new List<BBParameter>());
				return;
			}
			TraceRt.E0((112852899));
			goto IL_0021;
		}

		void ISerializationCollector.OnCollect(ISerializationCollectable child, int depth)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0034:
			num = 5;
			goto IL_0008;
			IL_0008:
			List<Task> list2 = default;
			Task task2 = default;
			List<BBParameter> list4 = default;
			BBParameter bBParameter2 = default;
			while (true)
			{
				List<Task> list;
				Task task;
				List<BBParameter> list3;
				BBParameter bBParameter;
				switch (num)
				{
				case 2:
					list2.Add(task2);
					goto IL_0124;
				case 7:
					list = ((GraphSource)(this)).allTasks;
					task = (Task)child;
					if (TraceRt.On)
					{
						task2 = task;
						list2 = list;
						num = 0;
						continue;
					}
					goto IL_0146;
				case 8:
					list4.Add(bBParameter2);
					return;
				case 1:
					list3 = ((GraphSource)(this)).allParameters;
					bBParameter = (BBParameter)child;
					if (TraceRt.On)
					{
						bBParameter2 = bBParameter;
						list4 = list3;
						num = 3;
						continue;
					}
					goto IL_0161;
				case 3:
					list3 = list4;
					bBParameter = bBParameter2;
					TraceRt.WS((195164994));
					goto IL_0161;
				case 5:
					if (child is Task)
					{
						num = 7;
						continue;
					}
					goto IL_0124;
				case 0:
					list = list2;
					task = task2;
					TraceRt.WS((460184288));
					goto IL_0146;
				case 4:
					{
						if (child is BBParameter)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_0124:
					num = 4;
					continue;
					IL_0146:
					task2 = task;
					list2 = list;
					num = 2;
					continue;
					IL_0161:
					bBParameter2 = bBParameter;
					list4 = list3;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-1284622433), (1618595019))), (depth));
			goto IL_0034;
		}

		void ISerializationCollector.OnPop(ISerializationCollector parent)
		{
		}

		[MemoryPackOnDeserializing]
		private static void OnMemoryPackDeserializing()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 0;
			goto IL_000b;
			IL_000b:
			SerializationContext.SerializationFrame serializationFrame = default;
			(int, int) tuple = default;
			Stack<(int, int)> stack = default;
			while (true)
			{
				Stack<(int, int)> stack2;
				(int, int) tuple2;
				switch (num)
				{
				case 1:
					stack2 = serializationFrame.collectStarts;
					tuple2 = (serializationFrame.allTasks.Count, serializationFrame.allParameters.Count);
					if (TraceRt.On)
					{
						tuple = tuple2;
						stack = stack2;
						num = 3;
						continue;
					}
					goto IL_00cc;
				case 3:
					stack2 = stack;
					tuple2 = tuple;
					TraceRt.WS((33114436));
					goto IL_00cc;
				case 4:
					stack.Push(tuple);
					return;
				case 0:
					{
						serializationFrame = SerializationContext.Current;
						if (serializationFrame != null)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_00cc:
					tuple = tuple2;
					stack = stack2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((171904019));
			goto IL_003e;
		}

		[MemoryPackOnDeserialized]
		private static void OnMemoryPackDeserialized(ref MemoryPackReader reader, ref GraphSource value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			Stack<(int, int)> stack2 = default;
			SerializationContext.SerializationFrame serializationFrame = default;
			while (true)
			{
				Stack<(int, int)> stack;
				switch (num)
				{
				case 5:
					(num2, num3) = stack2.Pop();
					if (value != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					serializationFrame = SerializationContext.Current;
					if (serializationFrame != null)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					stack = serializationFrame.collectStarts;
					if (TraceRt.On)
					{
						stack2 = stack;
						num = 1;
						continue;
					}
					goto IL_00f1;
				case 1:
					stack = stack2;
					TraceRt.WS((0x240CBF9F ^ 907657443));
					goto IL_00f1;
				case 0:
					if (serializationFrame.collectStarts.Count != 0)
					{
						num = 6;
						continue;
					}
					return;
				case 3:
					{
						GraphSource.TakeCollected<Task>((List<object>)(serializationFrame.allTasks), (num2), (List<Task>)(((GraphSource)(value)).allTasks));
						GraphSource.TakeCollected<BBParameter>((List<object>)(serializationFrame.allParameters), (num3), (List<BBParameter>)(((GraphSource)(value)).allParameters));
						return;
					}
					IL_00f1:
					stack2 = stack;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((0x31B89953 ^ 967995459));
			goto IL_0037;
		}

		private static void TakeCollected<T>(List<object> collected, int start, List<T> target) where T : class
		{
			if (TraceRt.On)
			{
				TraceRt.E1((269519957), (start));
			}
			int num = collected.Count - start;
			if (TraceRt.On)
			{
				TraceRt.WS((297361706));
			}
			target.Clear();
			if (target.Capacity < num)
			{
				target.Capacity = num;
			}
			for (int i = start; i < collected.Count; i += 1)
			{
				T item = collected[i] as T;
				if (TraceRt.On)
				{
					TraceRt.WS((148641281));
				}
				target.Add(item);
			}
			if (TraceRt.On)
			{
				TraceRt.WS((157148338));
			}
			collected.RemoveRange(start, num);
		}

		public GraphSource()
		{
			allTasks = new List<Task>();
			allParameters = new List<BBParameter>();
			base..ctor();
			((GraphSource)(this)).nodes = (List<Node>)(new List<Node>());
			((GraphSource)(this)).localBlackboard = (BlackboardSource)(new BlackboardSource());
		}

		public GraphSource Pack(Graph graph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00ea;
			IL_00ea:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			List<Connection> list = default;
			List<Connection> list3 = default;
			Connection connection2 = default;
			int num3 = default;
			while (true)
			{
				List<Connection> list2;
				Connection connection;
				switch (num)
				{
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0087;
				case 1:
					((GraphSource)(this)).type = (string)(graph.GetType().FullName);
					list = new List<Connection>();
					num2 = 0;
					goto IL_0087;
				case 5:
					list2 = list3;
					connection = connection2;
					TraceRt.WS((253564472));
					goto IL_01b0;
				case 4:
					num = ((num2 >= ((GraphSource)(this)).nodes.Count) ? 8 : 0);
					continue;
				case 7:
					num = ((num3 >= ((Node)(((GraphSource)(this)).nodes[num2])).outConnections.Count) ? 9 : 3);
					continue;
				case 0:
					num3 = 0;
					goto IL_018b;
				case 2:
					list3.Add(connection2);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_018b;
				case 3:
					list2 = list;
					connection = ((Node)(((GraphSource)(this)).nodes[num2])).outConnections[num3];
					if (TraceRt.On)
					{
						connection2 = connection;
						list3 = list2;
						num = 5;
						continue;
					}
					goto IL_01b0;
				case 8:
					{
						((GraphSource)(this)).connections = (List<Connection>)(list);
						((GraphSource)(this)).derivedData = (((Graph)(graph)).OnDerivedDataSerialization());
						return this;
					}
					IL_018b:
					num = 7;
					continue;
					IL_01b0:
					connection2 = connection;
					list3 = list2;
					num = 2;
					continue;
					IL_0087:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((115002018));
			goto IL_00ea;
		}

		public static void RestorePendingDraftStrips()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((202822073));
			}
		}

		public GraphSource Unpack(Graph graph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000c;
			}
			goto IL_0290;
			IL_0290:
			num = 11;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			List<Connection> list4 = default;
			Connection connection2 = default;
			Connection connection5 = default;
			List<Connection> list2 = default;
			List<Connection> list = default;
			int num2 = default;
			int num5 = default;
			List<Connection> list8 = default;
			int num4 = default;
			IGraphAssignable graphAssignable = default;
			List<Connection> list6 = default;
			Connection connection4 = default;
			while (true)
			{
				List<Connection> list10;
				List<Connection> list9;
				int num6;
				List<Connection> list3;
				Connection connection;
				List<Connection> list7;
				List<Connection> list5;
				Connection connection3;
				switch (num)
				{
				case 11:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0268;
				case 6:
					list4.Add(connection2);
					goto IL_00ee;
				case 13:
					if (((Connection)(connection5)).targetNode != null)
					{
						goto IL_0250;
					}
					goto IL_039f;
				case 27:
					list10 = list2;
					TraceRt.WS((ExprUtility.Xor((335312390), (50284379))));
					goto IL_05c3;
				case 26:
					list9 = list;
					num6 = num2;
					TraceRt.WS((250903138));
					goto IL_05e1;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0268;
				case 14:
					num5 = ((GraphSource)(this)).connections.Count - (1);
					goto IL_03b6;
				case 10:
					list3 = list4;
					connection = connection2;
					TraceRt.WS((240262045));
					goto IL_0621;
				case 23:
					list8.Clear();
					list10 = ((Node)(((GraphSource)(this)).nodes[num3])).inConnections;
					if (TraceRt.On)
					{
						list2 = list10;
						num = 27;
						continue;
					}
					goto IL_05c3;
				case 16:
					list9 = ((GraphSource)(this)).connections;
					num6 = num5;
					if (TraceRt.On)
					{
						num2 = num6;
						list = list9;
						num = 26;
						continue;
					}
					goto IL_05e1;
				case 7:
					if (num4 >= ((GraphSource)(this)).connections.Count)
					{
						goto IL_00ca;
					}
					num = 29;
					continue;
				case 9:
					num4 = 0;
					goto IL_0355;
				case 2:
					if (((Connection)(connection5)).sourceNode != null)
					{
						num = 13;
						continue;
					}
					goto IL_039f;
				case 25:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0355;
				case 15:
					num5 = ExprUtility.Subtract((num5), (1));
					goto IL_03b6;
				case 24:
					list7 = ((Node)(((GraphSource)(this)).nodes[num3])).outConnections;
					if (TraceRt.On)
					{
						list8 = list7;
						num = 17;
						continue;
					}
					goto IL_05a7;
				case 3:
					num = ((num5 < 0) ? 9 : 31);
					continue;
				case 21:
					num = ((num3 >= ((GraphSource)(this)).nodes.Count) ? 22 : 24);
					continue;
				case 31:
					connection5 = ((GraphSource)(this)).connections[num5];
					if (connection5 != null)
					{
						num = 2;
						continue;
					}
					goto IL_039f;
				case 28:
					((Graph)(((IGraphAssignable)(graphAssignable)).subGraph)).parentGraph = (Graph)(graph);
					goto IL_03e8;
				case 12:
					list6.Add(connection4);
					goto IL_041b;
				case 1:
					if (((Connection)(((GraphSource)(this)).connections[num4])).targetNode != null)
					{
						num = 20;
						continue;
					}
					goto IL_00ee;
				case 5:
					list5 = list6;
					connection3 = connection4;
					TraceRt.WS((ExprUtility.Xor((-482687624), (-165871577))));
					goto IL_0601;
				case 20:
					list3 = ((Node)(((Connection)(((GraphSource)(this)).connections[num4])).targetNode)).inConnections;
					connection = ((GraphSource)(this)).connections[num4];
					if (TraceRt.On)
					{
						connection2 = connection;
						list4 = list3;
						num = 10;
						continue;
					}
					goto IL_0621;
				case 22:
					if (((GraphSource)(this)).connections != null)
					{
						num = 14;
						continue;
					}
					goto IL_00ca;
				case 17:
					list7 = list8;
					TraceRt.WS((80418404));
					goto IL_05a7;
				case 19:
					list5 = ((Node)(((Connection)(((GraphSource)(this)).connections[num4])).sourceNode)).outConnections;
					connection3 = ((GraphSource)(this)).connections[num4];
					if (TraceRt.On)
					{
						connection4 = connection3;
						list6 = list5;
						num = 5;
						continue;
					}
					goto IL_0601;
				case 29:
					if (((Connection)(((GraphSource)(this)).connections[num4])).sourceNode != null)
					{
						num = 19;
						continue;
					}
					goto IL_041b;
				case 30:
					list2.Clear();
					((Node)(((GraphSource)(this)).nodes[num3])).graph = (Graph)(graph);
					((Node)(((GraphSource)(this)).nodes[num3])).ID = (num3);
					graphAssignable = ((GraphSource)(this)).nodes[num3] as IGraphAssignable;
					if (graphAssignable != null)
					{
						num = 28;
						continue;
					}
					goto IL_03e8;
				case 8:
					list.RemoveAt(num2);
					goto IL_0250;
				case 4:
					{
						((Graph)(graph)).OnDerivedDataDeserialization((((GraphSource)(this)).derivedData));
						return this;
					}
					IL_0621:
					connection2 = connection;
					list4 = list3;
					num = 6;
					continue;
					IL_03b6:
					num = 3;
					continue;
					IL_0601:
					connection4 = connection3;
					list6 = list5;
					num = 12;
					continue;
					IL_041b:
					num = 1;
					continue;
					IL_03e8:
					num = 0;
					continue;
					IL_05e1:
					num2 = num6;
					list = list9;
					num = 8;
					continue;
					IL_05c3:
					list2 = list10;
					num = 30;
					continue;
					IL_039f:
					num = 16;
					continue;
					IL_0250:
					num = 15;
					continue;
					IL_05a7:
					list8 = list7;
					num = 23;
					continue;
					IL_0355:
					num = 7;
					continue;
					IL_00ca:
					num = 4;
					continue;
					IL_00ee:
					num = 25;
					continue;
					IL_0268:
					num = 21;
					continue;
				}
				break;
			}
			TraceRt.E0((182292923));
			goto IL_0290;
		}

		public GraphSource SetMetaData(GraphSource source)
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
				return this;
			}
			TraceRt.E0((0x3445C81B ^ 685432963));
			goto IL_0020;
		}

		public void PurgeRedundantReferences()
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
			List<Connection> list = default;
			while (true)
			{
				List<Connection> list2;
				switch (num)
				{
				case 0:
					list2 = ((GraphSource)(this)).connections;
					if (TraceRt.On)
					{
						list = list2;
						num = 3;
						continue;
					}
					goto IL_008c;
				case 3:
					list2 = list;
					TraceRt.WS((493552258));
					goto IL_008c;
				case 2:
					{
						list.Clear();
						return;
					}
					IL_008c:
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1577180717), (-1387658163))));
			goto IL_0020;
		}

		static GraphSource()
		{
			GraphSource.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_247_default;
			__obf_state_247_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GraphSource[]>())
				{
					goto __obf_state_247_2;
				}
				goto IL_009e;
			__obf_state_247_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Node>>())
				{
					goto __obf_state_247_4;
				}
				goto IL_00e4;
			__obf_state_247_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Connection>>)(new ListFormatter<Connection>()));
				return;
			__obf_state_247_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Node>>)(new ListFormatter<Node>()));
				goto IL_00e4;
			__obf_state_247_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Connection>>())
				{
					goto __obf_state_247_6;
				}
				return;
			__obf_state_247_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GraphSource>())
				{
					goto __obf_state_247_7;
				}
				goto IL_0093;
			__obf_state_247_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GraphSource>)(new GraphSourceFormatter()));
				goto IL_0093;
			__obf_state_247_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GraphSource[]>)(new ArrayFormatter<GraphSource>()));
					goto IL_009e;
				}
			IL_00e4:
				goto __obf_state_247_3;
			IL_0093:
				goto __obf_state_247_1;
			IL_009e:
				goto __obf_state_247_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GraphSource? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value._nodes);
			writer.WriteValue(in value._connections);
			writer.WritePackable(in value._localBlackboard);
			writer.WriteValue(in value._derivedData);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GraphSource? value)
		{
			int num = 27;
			List<Node> list = default;
			List<Connection> list2 = default;
			BlackboardSource blackboardSource = default;
			object obj = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 30:
					list = null;
					list2 = null;
					blackboardSource = null;
					obj = null;
					goto IL_060d;
				case 1:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0557;
				case 24:
					value._localBlackboard = blackboardSource;
					goto IL_01f4;
				case 19:
					value._derivedData = obj;
					goto IL_0590;
				case 11:
					list = value._nodes;
					list2 = value._connections;
					blackboardSource = value._localBlackboard;
					obj = value._derivedData;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Node>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Connection>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BlackboardSource?*)((UIntPtr)(&blackboardSource)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					goto IL_00e0;
				case 40:
					list = value._nodes;
					list2 = value._connections;
					blackboardSource = value._localBlackboard;
					obj = value._derivedData;
					goto IL_060d;
				case 10:
					value = null;
					goto IL_0590;
				case 38:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_065d;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					_ = 4;
					goto IL_036d;
				case 29:
					value._connections = list2;
					goto IL_04f4;
				case 3:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0590;
				case 32:
					value._nodes = list;
					goto IL_0287;
				case 2:
					num = ((value == null) ? 30 : 40);
					break;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GraphSource)), ((b2)), ((b)));
					goto IL_0590;
				case 25:
					if (value != null)
					{
						goto IL_00e0;
					}
					goto IL_05c1;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BlackboardSource?*)((UIntPtr)(&blackboardSource)));
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_036d;
				case 12:
					value = new GraphSource();
					num = ((!MemoryPackSerializer.release) ? 14 : 39);
					break;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Connection>?*)((UIntPtr)(&list2)));
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_036d;
				case 34:
					value._derivedData = obj;
					goto IL_0590;
				case 16:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_04f4;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Node>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_036d;
				case 23:
					num = ((b <= b2) ? 2 : 37);
					break;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Node>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_036d;
				case 33:
					value._connections = list2;
					goto IL_0557;
				case 9:
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<Node>>();
					list2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<Connection>>();
					blackboardSource = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BlackboardSource>();
					obj = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<object>();
					goto IL_05c1;
				case 5:
					num3 = 4;
					goto IL_065d;
				case 31:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_01f4;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 21 : 23);
					break;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					if (b != 4)
					{
					}
					goto IL_036d;
				case 8:
					value._localBlackboard = blackboardSource;
					goto IL_045c;
				case 28:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0590;
				case 14:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_01cf;
				case 15:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_045c;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BlackboardSource?*)((UIntPtr)(&blackboardSource)));
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_036d;
				case 21:
					num = ((value == null) ? 9 : 11);
					break;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0287;
				case 35:
					value._nodes = list;
					goto IL_01cf;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Connection>?*)((UIntPtr)(&list2)));
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_036d;
				case 13:
					value._nodes = list;
					value._connections = list2;
					value._localBlackboard = blackboardSource;
					value._derivedData = obj;
					goto IL_0590;
				default:
					GraphSource.OnMemoryPackDeserializing();
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 38 : 5);
					}
					else
					{
						num = 10;
					}
					break;
				case 18:
					{
						GraphSource.OnMemoryPackDeserialized(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GraphSource*)((UIntPtr)Unsafe.AsPointer(ref value)));
						return;
					}
					IL_05c1:
					num = 12;
					break;
					IL_0557:
					num = 31;
					break;
					IL_0287:
					num = 1;
					break;
					IL_060d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 17);
						break;
					}
					goto IL_036d;
					IL_04f4:
					num = 15;
					break;
					IL_01cf:
					num = 16;
					break;
					IL_045c:
					num = 28;
					break;
					IL_065d:
					num2 = num3;
					num = 20;
					break;
					IL_00e0:
					num = 13;
					break;
					IL_0590:
					num = 18;
					break;
					IL_01f4:
					num = 3;
					break;
					IL_036d:
					num = 25;
					break;
				}
			}
		}
	}
}
