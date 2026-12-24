namespace Game.Base.UniScript.FlowCanvas
{
	[MemoryPackable(GenerateType.Object)]
	public class BinderConnection : Connection, IMemoryPackable<BinderConnection>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BinderConnectionFormatter : MemoryPackFormatter<BinderConnection>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BinderConnection value)
			{
				BinderConnection.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BinderConnection value)
			{
				BinderConnection.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BinderConnection?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static ValueHandlerObject <>9__23_0;

			public static FlowHandler <>9__24_0;

			internal object <GatherAndValidateSourcePort>b__23_0()
			{
				throw new Exception("Port is missing");
			}

			internal void <GatherAndValidateTargetPort>b__24_0(Flow f)
			{
				throw new Exception("Port is missing");
			}
		}

		[fsSerializeAs("_sourcePortName")]
		[MemoryPackOrder(-40)]
		[MemoryPackInclude]
		protected string _sourcePortID;

		[fsSerializeAs("_targetPortName")]
		[MemoryPackOrder(-39)]
		[MemoryPackInclude]
		protected string _targetPortID;

		[NonSerialized]
		private Port _sourcePort;

		[NonSerialized]
		private Port _targetPort;

		public string sourcePortID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _sourcePortID;
					case 2:
						return ((Port)(((BinderConnection)(this)).sourcePort)).ID;
					}
					num = ((((BinderConnection)(this)).sourcePort != null) ? 2 : 0);
				}
			}
			private set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0056;
				IL_0056:
				num = 3;
				goto IL_0008;
				IL_0008:
				BinderConnection binderConnection = default;
				object obj = default;
				while (true)
				{
					BinderConnection binderConnection2;
					object obj2;
					switch (num)
					{
					case 1:
						binderConnection2 = binderConnection;
						obj2 = obj;
						TraceRt.WO((obj2), (491626411));
						goto IL_0074;
					case 3:
						binderConnection2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							binderConnection = binderConnection2;
							num = 1;
							continue;
						}
						goto IL_0074;
					case 2:
						{
							binderConnection._sourcePortID = (string)obj;
							return;
						}
						IL_0074:
						obj = obj2;
						binderConnection = binderConnection2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((108034951));
				goto IL_0056;
			}
		}

		public string targetPortID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _targetPortID;
					case 2:
						return ((Port)(((BinderConnection)(this)).targetPort)).ID;
					}
					num = ((((BinderConnection)(this)).targetPort != null) ? 2 : 0);
				}
			}
			private set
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
				object obj = default;
				BinderConnection binderConnection = default;
				while (true)
				{
					BinderConnection binderConnection2;
					object obj2;
					switch (num)
					{
					case 3:
						binderConnection2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							binderConnection = binderConnection2;
							num = 0;
							continue;
						}
						goto IL_0083;
					case 0:
						binderConnection2 = binderConnection;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Xor((1166086085), (1536527511))));
						goto IL_0083;
					case 1:
						{
							binderConnection._targetPortID = (string)obj;
							return;
						}
						IL_0083:
						obj = obj2;
						binderConnection = binderConnection2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((104306743));
				goto IL_0068;
			}
		}

		internal (string Source, string Target) SerializedPortIds => (Source: _sourcePortID, Target: _targetPortID);

		public Port sourcePort
		{
			get
			{
				int num = 3;
				BinderConnection binderConnection2 = default;
				Port port2 = default;
				while (true)
				{
					BinderConnection binderConnection;
					Port port;
					switch (num)
					{
					case 1:
						binderConnection2._sourcePort = port2;
						goto IL_0049;
					default:
						if (_sourcePort == null)
						{
							num = 0;
							break;
						}
						goto IL_0049;
					case 2:
						binderConnection = this;
						port = ((FlowNode)(((Connection)(this)).sourceNode as FlowNode)).GetOutputPort((string)(_sourcePortID));
						if (TraceRt.On)
						{
							port2 = port;
							binderConnection2 = binderConnection;
							num = 4;
							break;
						}
						goto IL_00cd;
					case 4:
						binderConnection = binderConnection2;
						port = port2;
						TraceRt.WO((port), (ExprUtility.Multiply((-1946080397), (-23683824))));
						goto IL_00cd;
					case 0:
						if (((Connection)(this)).sourceNode is FlowNode)
						{
							num = 2;
							break;
						}
						goto IL_0049;
					case 5:
						{
							return _sourcePort;
						}
						IL_0049:
						num = 5;
						break;
						IL_00cd:
						port2 = port;
						binderConnection2 = binderConnection;
						num = 1;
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
				num = 1;
				goto IL_0008;
				IL_0008:
				BinderConnection binderConnection = default;
				Port port = default;
				while (true)
				{
					BinderConnection binderConnection2;
					Port port2;
					switch (num)
					{
					case 2:
						binderConnection2 = binderConnection;
						port2 = port;
						TraceRt.WO((port2), (476950879));
						goto IL_0074;
					case 1:
						binderConnection2 = this;
						port2 = value;
						if (TraceRt.On)
						{
							port = port2;
							binderConnection = binderConnection2;
							num = 2;
							continue;
						}
						goto IL_0074;
					case 3:
						{
							binderConnection._sourcePort = port;
							return;
						}
						IL_0074:
						port = port2;
						binderConnection = binderConnection2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((455435383));
				goto IL_0020;
			}
		}

		public Port targetPort
		{
			get
			{
				int num = 3;
				BinderConnection binderConnection2 = default;
				Port port2 = default;
				while (true)
				{
					BinderConnection binderConnection;
					Port port;
					switch (num)
					{
					default:
						if (_targetPort == null)
						{
							num = 0;
							break;
						}
						goto IL_0030;
					case 1:
						binderConnection2._targetPort = port2;
						goto IL_0030;
					case 4:
						binderConnection = this;
						port = ((FlowNode)(((Connection)(this)).targetNode as FlowNode)).GetInputPort((string)(_targetPortID));
						if (TraceRt.On)
						{
							port2 = port;
							binderConnection2 = binderConnection;
							num = 2;
							break;
						}
						goto IL_00c7;
					case 0:
						if (((Connection)(this)).targetNode is FlowNode)
						{
							num = 4;
							break;
						}
						goto IL_0030;
					case 2:
						binderConnection = binderConnection2;
						port = port2;
						TraceRt.WO((port), (ExprUtility.Xor((-679520780), (-905994353))));
						goto IL_00c7;
					case 5:
						{
							return _targetPort;
						}
						IL_0030:
						num = 5;
						break;
						IL_00c7:
						port2 = port;
						binderConnection2 = binderConnection;
						num = 1;
						break;
					}
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_005c;
				IL_005c:
				num = 1;
				goto IL_0008;
				IL_0008:
				BinderConnection binderConnection = default;
				Port port = default;
				while (true)
				{
					BinderConnection binderConnection2;
					Port port2;
					switch (num)
					{
					case 0:
						binderConnection2 = binderConnection;
						port2 = port;
						TraceRt.WO((port2), (151585210));
						goto IL_007a;
					case 1:
						binderConnection2 = this;
						port2 = value;
						if (TraceRt.On)
						{
							port = port2;
							binderConnection = binderConnection2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							binderConnection._targetPort = port;
							return;
						}
						IL_007a:
						port = port2;
						binderConnection = binderConnection2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((0x392EB700 ^ 992910791));
				goto IL_005c;
			}
		}

		public Type bindingType
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return typeof(Flow);
					case 0:
						return ((Type)(GetType())).RTGetGenericArguments()[0];
					}
					num = ((!((Type)(GetType())).RTIsGenericType()) ? 1 : 0);
				}
			}
		}

		public unsafe static BinderConnection Create(Port source, Port target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0287;
			IL_0287:
			num = 2;
			goto IL_000b;
			IL_000b:
			string text = default;
			BinderConnection binderConnection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!BinderConnection.CanBeBoundVerbosed((Port)(source), (Port)(target), (BinderConnection)(null), out *(string*)((UIntPtr)(&text))))
					{
						return null;
					}
					num = 8;
					continue;
				case 6:
					if (target is ValueInput)
					{
						num = 1;
						continue;
					}
					goto IL_003a;
				case 1:
				{
					Type typeFromHandle = typeof(BinderConnection<>);
					Type[] array = new Type[1];
					array[0] = ((Port)(target)).type;
					binderConnection = (BinderConnection)Activator.CreateInstance(((Type)(typeFromHandle)).RTMakeGenericType((array)));
					goto IL_003a;
				}
				case 5:
				{
					((BinderConnection)(binderConnection)).sourcePortID = (string)(((Port)(source)).ID);
					((BinderConnection)(binderConnection)).targetPortID = (string)(((Port)(target)).ID);
					((Connection)(binderConnection)).SetSourceNode((Node)(((Port)(source)).parent), (-1));
					((Connection)(binderConnection)).SetTargetNode((Node)(((Port)(target)).parent), (-1));
					Port port = ((BinderConnection)(binderConnection)).sourcePort;
					int num2 = ((Port)(port)).connections;
					((Port)(port)).connections = (num2 + (1));
					Port port2 = ((BinderConnection)(binderConnection)).targetPort;
					num2 = ((Port)(port2)).connections;
					((Port)(port2)).connections = (ExprUtility.Add((num2), (1)));
					((FlowNode)(((Port)(((BinderConnection)(binderConnection)).sourcePort)).parent)).OnPortConnected((Port)(((BinderConnection)(binderConnection)).sourcePort), (Port)(((BinderConnection)(binderConnection)).targetPort));
					((FlowNode)(((Port)(((BinderConnection)(binderConnection)).targetPort)).parent)).OnPortConnected((Port)(((BinderConnection)(binderConnection)).targetPort), (Port)(((BinderConnection)(binderConnection)).sourcePort));
					if (Threader.applicationIsPlaying)
					{
						num = 7;
						continue;
					}
					goto IL_02c2;
				}
				case 0:
					if (target is FlowInput)
					{
						binderConnection = new BinderConnection();
					}
					goto IL_0271;
				case 8:
					binderConnection = null;
					if (source is FlowOutput)
					{
						num = 0;
						continue;
					}
					goto IL_0271;
				case 7:
					((BinderConnection)(binderConnection)).Bind();
					goto IL_02c2;
				case 3:
					{
						if (source is ValueOutput)
						{
							num = 6;
							continue;
						}
						goto IL_003a;
					}
					IL_02c2:
					return binderConnection;
					IL_003a:
					if (binderConnection != null)
					{
						num = 5;
						continue;
					}
					goto IL_02c2;
					IL_0271:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1110531673), (1126097919))));
			goto IL_0287;
		}

		public void SetSourcePort(Port newSourcePort)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_02a8;
			IL_02a8:
			num = 5;
			goto IL_000b;
			IL_000b:
			BinderConnection binderConnection2 = default;
			object obj2 = default;
			while (true)
			{
				BinderConnection binderConnection;
				object obj;
				switch (num)
				{
				case 6:
					((BinderConnection)(this)).Bind();
					return;
				case 10:
					if (!((Port)(newSourcePort)).IsOutputPort())
					{
						return;
					}
					num = 4;
					continue;
				case 11:
					if (!((Node)(((Connection)(this)).targetNode)).inConnections.Contains(this))
					{
						return;
					}
					num = 2;
					continue;
				case 1:
				{
					Port port = ((BinderConnection)(this)).sourcePort;
					int num2 = ((Port)(port)).connections;
					((Port)(port)).connections = (num2 - (1));
					((FlowNode)(((Port)(((BinderConnection)(this)).sourcePort)).parent)).OnPortDisconnected((Port)(((BinderConnection)(this)).sourcePort), (Port)(((BinderConnection)(this)).targetPort));
					if (Threader.applicationIsPlaying)
					{
						num = 12;
						continue;
					}
					goto IL_004e;
				}
				case 9:
					binderConnection = binderConnection2;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Multiply((422022037), (1573979119))));
					goto IL_031b;
				case 2:
					if (Threader.applicationIsPlaying)
					{
						num = 6;
						continue;
					}
					return;
				case 12:
					((BinderConnection)(this)).UnBind();
					goto IL_004e;
				case 4:
					if (((BinderConnection)(this)).sourcePort != null)
					{
						num = 1;
						continue;
					}
					goto IL_004e;
				case 5:
					if (newSourcePort != ((BinderConnection)(this)).sourcePort && newSourcePort != null)
					{
						num = 10;
						continue;
					}
					return;
				case 13:
					binderConnection2._sourcePort = (Port)obj2;
					((BinderConnection)(this)).sourcePortID = (string)(((Port)(newSourcePort)).ID);
					((Connection)(this)).SetSourceNode((Node)(((Port)(newSourcePort)).parent), (-1));
					((BinderConnection)(this)).GatherAndValidateSourcePort();
					((FlowNode)(((Port)(newSourcePort)).parent)).OnPortConnected((Port)(newSourcePort), (Port)(((BinderConnection)(this)).targetPort));
					if (((BinderConnection)(this)).targetPort != null)
					{
						num = 7;
						continue;
					}
					goto IL_0292;
				case 8:
					if (((Node)(((Connection)(this)).sourceNode)).outConnections.Contains(this))
					{
						num = 11;
						continue;
					}
					return;
				case 0:
					binderConnection = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						binderConnection2 = binderConnection;
						num = 9;
						continue;
					}
					goto IL_031b;
				case 7:
					{
						((FlowNode)(((Port)(((BinderConnection)(this)).targetPort)).parent)).OnPortConnected((Port)(((BinderConnection)(this)).targetPort), (Port)(newSourcePort));
						goto IL_0292;
					}
					IL_031b:
					obj2 = obj;
					binderConnection2 = binderConnection;
					num = 13;
					continue;
					IL_0292:
					num = 8;
					continue;
					IL_004e:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1450309031), (-1895578628))));
			goto IL_02a8;
		}

		public void SetTargetPort(Port newTargetPort)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_02fa;
			IL_02fa:
			num = 12;
			goto IL_000b;
			IL_000b:
			BinderConnection binderConnection2 = default;
			object obj2 = default;
			while (true)
			{
				BinderConnection binderConnection;
				object obj;
				switch (num)
				{
				case 12:
					if (newTargetPort == ((BinderConnection)(this)).targetPort || newTargetPort == null)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					((BinderConnection)(this)).Bind();
					return;
				case 13:
				{
					Port port = ((BinderConnection)(this)).targetPort;
					int num2 = ((Port)(port)).connections;
					((Port)(port)).connections = (ExprUtility.Subtract((num2), (1)));
					((FlowNode)(((Port)(((BinderConnection)(this)).targetPort)).parent)).OnPortDisconnected((Port)(((BinderConnection)(this)).targetPort), (Port)(((BinderConnection)(this)).sourcePort));
					if (Threader.applicationIsPlaying)
					{
						num = 0;
						continue;
					}
					goto IL_0232;
				}
				case 10:
					if (((BinderConnection)(this)).targetPort != null)
					{
						num = 13;
						continue;
					}
					goto IL_0232;
				case 1:
					binderConnection2._targetPort = (Port)obj2;
					((BinderConnection)(this)).targetPortID = (string)(((Port)(newTargetPort)).ID);
					((Connection)(this)).SetTargetNode((Node)(((Port)(newTargetPort)).parent), (-1));
					((BinderConnection)(this)).GatherAndValidateTargetPort();
					((FlowNode)(((Port)(newTargetPort)).parent)).OnPortConnected((Port)(newTargetPort), (Port)(((BinderConnection)(this)).sourcePort));
					if (((BinderConnection)(this)).sourcePort != null)
					{
						num = 6;
						continue;
					}
					goto IL_0279;
				case 6:
					((FlowNode)(((Port)(((BinderConnection)(this)).sourcePort)).parent)).OnPortConnected((Port)(((BinderConnection)(this)).sourcePort), (Port)(newTargetPort));
					goto IL_0279;
				case 7:
					if (!((Node)(((Connection)(this)).sourceNode)).outConnections.Contains(this))
					{
						return;
					}
					num = 8;
					continue;
				case 5:
					binderConnection = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						binderConnection2 = binderConnection;
						num = 11;
						continue;
					}
					goto IL_0312;
				case 2:
					if (((Port)(newTargetPort)).IsInputPort())
					{
						num = 10;
						continue;
					}
					return;
				case 11:
					binderConnection = binderConnection2;
					obj = obj2;
					TraceRt.WO((obj), (1453687323 ^ 0x56D4E083));
					goto IL_0312;
				case 9:
					if (Threader.applicationIsPlaying)
					{
						num = 4;
						continue;
					}
					return;
				case 8:
					if (!((Node)(((Connection)(this)).targetNode)).inConnections.Contains(this))
					{
						return;
					}
					num = 9;
					continue;
				case 0:
					{
						((BinderConnection)(this)).UnBind();
						goto IL_0232;
					}
					IL_0279:
					num = 7;
					continue;
					IL_0312:
					obj2 = obj;
					binderConnection2 = binderConnection;
					num = 1;
					continue;
					IL_0232:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((430704208));
			goto IL_02fa;
		}

		public void GatherAndValidateSourcePort()
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_0234;
			IL_0234:
			num = 12;
			goto IL_000b;
			IL_000b:
			Port port = default;
			FlowNode flowNode2 = default;
			FlowNode flowNode3 = default;
			object obj4 = default;
			object obj3 = default;
			Type type2 = default;
			ValueHandlerObject valueHandlerObject2 = default;
			object obj6 = default;
			BinderConnection binderConnection2 = default;
			while (true)
			{
				FlowNode flowNode;
				object obj;
				object obj2;
				Type type;
				ValueHandlerObject valueHandlerObject;
				BinderConnection binderConnection;
				object obj5;
				switch (num)
				{
				case 2:
					port = ((FlowNode)(flowNode2)).AddFlowOutput((string)(((BinderConnection)(this)).sourcePortID), (string)(((BinderConnection)(this)).sourcePortID));
					goto IL_0076;
				case 8:
					flowNode = flowNode3;
					obj = obj4;
					obj2 = obj3;
					type = type2;
					valueHandlerObject = (<>c.<>9__23_0 = () =>
					{
						throw new Exception("Port is missing");
					});
					goto IL_039c;
				case 10:
					flowNode2 = ((Connection)(this)).sourceNode as FlowNode;
					port = null;
					num = ((((BinderConnection)(this)).bindingType == typeof(Flow)) ? 2 : 3);
					continue;
				case 3:
					flowNode = flowNode2;
					obj = ((BinderConnection)(this)).sourcePortID;
					obj2 = ((BinderConnection)(this)).sourcePortID;
					type = typeof(object);
					valueHandlerObject = <>c.<>9__23_0;
					if (valueHandlerObject == null)
					{
						valueHandlerObject2 = valueHandlerObject;
						type2 = type;
						obj3 = obj2;
						obj4 = obj;
						flowNode3 = flowNode;
						num = 8;
						continue;
					}
					goto IL_039c;
				case 0:
				{
					((Port)(((BinderConnection)(this)).sourcePort)).FlagInvalidCast();
					((BinderConnection)(this)).sourcePortID = (string)(((Port)(((BinderConnection)(this)).sourcePort)).ID);
					Port port3 = ((BinderConnection)(this)).sourcePort;
					int num2 = ((Port)(port3)).connections;
					((Port)(port3)).connections = (num2 + (1));
					return;
				}
				case 12:
					binderConnection = this;
					obj5 = null;
					if (TraceRt.On)
					{
						obj6 = obj5;
						binderConnection2 = binderConnection;
						num = 5;
						continue;
					}
					goto IL_0378;
				case 7:
					num = (Game.Base.UniScript.FlowCanvas.TypeConverter.HasConvertion((Type)(((Port)(((BinderConnection)(this)).sourcePort)).type), (Type)(((BinderConnection)(this)).bindingType)) ? 6 : 0);
					continue;
				case 6:
				{
					((BinderConnection)(this)).sourcePortID = (string)(((Port)(((BinderConnection)(this)).sourcePort)).ID);
					Port port5 = ((BinderConnection)(this)).sourcePort;
					int num2 = ((Port)(port5)).connections;
					((Port)(port5)).connections = (num2 + (1));
					return;
				}
				case 9:
					binderConnection2._sourcePort = (Port)obj6;
					num = ((((BinderConnection)(this)).sourcePort == null) ? 10 : 4);
					continue;
				case 11:
				{
					((BinderConnection)(this)).sourcePortID = (string)(((Port)(((BinderConnection)(this)).sourcePort)).ID);
					Port port4 = ((BinderConnection)(this)).sourcePort;
					int num2 = ((Port)(port4)).connections;
					((Port)(port4)).connections = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					return;
				}
				case 14:
					port = ((FlowNode)(flowNode3)).AddValueOutput((string)(obj4), (string)(obj3), (Type)(type2), (ValueHandlerObject)(valueHandlerObject2));
					goto IL_0076;
				case 5:
					binderConnection = binderConnection2;
					obj5 = obj6;
					TraceRt.WO((obj5), (6682810));
					goto IL_0378;
				case 4:
					num = ((!(((Port)(((BinderConnection)(this)).sourcePort)).type == ((BinderConnection)(this)).bindingType)) ? 7 : 11);
					continue;
				case 1:
					{
						((Port)(port)).FlagMissing();
						Port port2 = port;
						int num2 = ((Port)(port2)).connections;
						((Port)(port2)).connections = (num2 + (1));
						return;
					}
					IL_039c:
					valueHandlerObject2 = valueHandlerObject;
					type2 = type;
					obj3 = obj2;
					obj4 = obj;
					flowNode3 = flowNode;
					num = 14;
					continue;
					IL_0076:
					num = 1;
					continue;
					IL_0378:
					obj6 = obj5;
					binderConnection2 = binderConnection;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((241365913));
			goto IL_0234;
		}

		public void GatherAndValidateTargetPort()
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_0333;
			IL_0333:
			num = 5;
			goto IL_000b;
			IL_000b:
			BinderConnection binderConnection = default;
			object obj5 = default;
			FlowNode flowNode = default;
			FlowHandler flowHandler = default;
			object obj = default;
			object obj3 = default;
			FlowNode flowNode2 = default;
			Port port = default;
			while (true)
			{
				FlowNode flowNode3;
				object obj4;
				object obj2;
				FlowHandler flowHandler2;
				BinderConnection binderConnection2;
				object obj6;
				switch (num)
				{
				case 8:
					binderConnection._targetPort = (Port)obj5;
					if (((BinderConnection)(this)).targetPort != null)
					{
						num = 6;
						continue;
					}
					goto IL_0368;
				case 2:
					flowNode3 = flowNode;
					obj4 = ((BinderConnection)(this)).targetPortID;
					obj2 = ((BinderConnection)(this)).targetPortID;
					flowHandler2 = <>c.<>9__24_0;
					if (flowHandler2 == null)
					{
						flowHandler = flowHandler2;
						obj = obj2;
						obj3 = obj4;
						flowNode2 = flowNode3;
						num = 9;
						continue;
					}
					goto IL_0443;
				case 12:
					if (((BinderConnection)(this)).targetPort is ValueInput)
					{
						num = 1;
						continue;
					}
					goto IL_0368;
				case 7:
				{
					((Port)(((BinderConnection)(this)).targetPort)).FlagInvalidCast();
					((BinderConnection)(this)).targetPortID = (string)(((Port)(((BinderConnection)(this)).targetPort)).ID);
					Port port3 = ((BinderConnection)(this)).targetPort;
					int num2 = ((Port)(port3)).connections;
					((Port)(port3)).connections = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					return;
				}
				case 5:
					binderConnection2 = this;
					obj6 = null;
					if (TraceRt.On)
					{
						obj5 = obj6;
						binderConnection = binderConnection2;
						num = 14;
						continue;
					}
					goto IL_0421;
				case 11:
					port = ((FlowNode)(flowNode2)).AddFlowInput((string)(obj3), (string)(obj), (FlowHandler)(flowHandler));
					goto IL_013e;
				case 10:
				{
					((Graph)(((Connection)(this)).graph)).RemoveConnection((Connection)(this), (((byte)(1))) != 0);
					BinderConnection.Create((Port)(((BinderConnection)(this)).sourcePort), (Port)(((BinderConnection)(this)).targetPort));
					((BinderConnection)(this)).targetPortID = (string)(((Port)(((BinderConnection)(this)).targetPort)).ID);
					Port port5 = ((BinderConnection)(this)).targetPort;
					int num2 = ((Port)(port5)).connections;
					((Port)(port5)).connections = (ExprUtility.Add((num2), (1)));
					return;
				}
				case 16:
					num = (Game.Base.UniScript.FlowCanvas.TypeConverter.HasConvertion((Type)(((Port)(((BinderConnection)(this)).sourcePort)).type), (Type)(((Port)(((BinderConnection)(this)).targetPort)).type)) ? 10 : 7);
					continue;
				case 9:
					flowNode3 = flowNode2;
					obj4 = obj3;
					obj2 = obj;
					flowHandler2 = (<>c.<>9__24_0 = (Flow f) =>
					{
						throw new Exception("Port is missing");
					});
					goto IL_0443;
				case 15:
				{
					((BinderConnection)(this)).targetPortID = (string)(((Port)(((BinderConnection)(this)).targetPort)).ID);
					Port port4 = ((BinderConnection)(this)).targetPort;
					int num2 = ((Port)(port4)).connections;
					((Port)(port4)).connections = (num2 + (1));
					return;
				}
				case 1:
					if (((BinderConnection)(this)).sourcePort is ValueOutput)
					{
						num = 16;
						continue;
					}
					goto IL_0368;
				case 14:
					binderConnection2 = binderConnection;
					obj6 = obj5;
					TraceRt.WO((obj6), (258623744));
					goto IL_0421;
				case 6:
					num = ((!(((Port)(((BinderConnection)(this)).targetPort)).type == ((BinderConnection)(this)).bindingType)) ? 12 : 15);
					continue;
				case 0:
					flowNode = ((Connection)(this)).targetNode as FlowNode;
					port = null;
					num = ((((BinderConnection)(this)).bindingType == typeof(Flow)) ? 2 : 3);
					continue;
				case 3:
					port = ((FlowNode)(flowNode)).AddValueInput((string)(((BinderConnection)(this)).targetPortID), (string)(((BinderConnection)(this)).targetPortID), (Type)(typeof(object)));
					goto IL_013e;
				case 4:
					{
						((Port)(port)).FlagMissing();
						Port port2 = port;
						int num2 = ((Port)(port2)).connections;
						((Port)(port2)).connections = (num2 + (1));
						return;
					}
					IL_0443:
					flowHandler = flowHandler2;
					obj = obj2;
					obj3 = obj4;
					flowNode2 = flowNode3;
					num = 11;
					continue;
					IL_0421:
					obj5 = obj6;
					binderConnection = binderConnection2;
					num = 8;
					continue;
					IL_0368:
					num = 0;
					continue;
					IL_013e:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((251468621));
			goto IL_0333;
		}

		public unsafe static bool CanBeBound(Port source, Port target, BinderConnection refConnection)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				string text = default;
				return BinderConnection.CanBeBoundVerbosed((Port)(source), (Port)(target), (BinderConnection)(refConnection), out *(string*)((UIntPtr)(&text)));
			}
			}
			TraceRt.E0((ExprUtility.Multiply((1014223605), (2078658842))));
			goto IL_0040;
		}

		public static bool CanBeBoundVerbosed(Port source, Port target, BinderConnection refConnection, out string verbose)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				verbose = BinderConnection.CanBeBoundVerbosed_Internal((Port)(source), (Port)(target), (BinderConnection)(refConnection));
				return verbose == null;
			}
			TraceRt.E0((ExprUtility.Multiply((1215153963), (-495414568))));
			goto IL_0040;
		}

		private static string CanBeBoundVerbosed_Internal(Port source, Port target, BinderConnection refConnection)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_0140;
			IL_0140:
			num = 13;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Port)(source)).parent == ((Port)(target)).parent)
					{
						return "Can't connect ports on the same node.";
					}
					num = 4;
					continue;
				case 0:
					if (((Port)(source)).IsOutputPort())
					{
						num = 19;
						continue;
					}
					goto IL_033f;
				case 10:
					return ZString.Format((string)("禁止跨类型隐式连线: '{0}' → '{1}'。请使用显式转换节点(Convert 分类)。"), (string)(((Type)(((Port)(source)).type)).FriendlyName((((byte)(0))) != 0)), (string)(((Type)(((Port)(target)).type)).FriendlyName((((byte)(0))) != 0)));
				case 13:
					if (source != null && target != null)
					{
						num = 7;
						continue;
					}
					return "A port is null.";
				case 14:
					if (!((Type)(((Port)(target)).type)).RTIsAssignableFrom((Type)(((Port)(source)).type)))
					{
						num = 2;
						continue;
					}
					goto IL_0420;
				case 17:
					if (!((Port)(target)).CanAcceptConnections())
					{
						return "Target port can accept no more in connections.";
					}
					goto IL_0334;
				case 8:
					if (Game.Base.UniScript.FlowCanvas.TypeConverter.HasConvertion((Type)(((Port)(source)).type), (Type)(((Port)(target)).type)))
					{
						if (refConnection == null)
						{
							num = 14;
							continue;
						}
						goto IL_0420;
					}
					num = 15;
					continue;
				case 12:
					if (!((Port)(source)).CanAcceptConnections())
					{
						return "Source port can accept no more out connections.";
					}
					goto IL_023a;
				case 19:
					if (((Port)(target)).IsOutputPort())
					{
						return "Can't connect output to output.";
					}
					goto IL_033f;
				case 15:
					return ZString.Format((string)("Can't connect ports. Type '{0}' is not assignable from Type '{1}' and there exists no automatic conversion for those types."), (string)(((Type)(((Port)(target)).type)).FriendlyName((((byte)(0))) != 0)), (string)(((Type)(((Port)(source)).type)).FriendlyName((((byte)(0))) != 0)));
				case 20:
					if (((BinderConnection)(refConnection)).sourcePort == source)
					{
						goto IL_023a;
					}
					goto IL_03b4;
				case 16:
					if (((Port)(target)).IsInputPort())
					{
						return "Can't connect input to input.";
					}
					goto IL_02be;
				case 4:
					if (((Port)(source)).parent != ((Port)(target)).parent)
					{
						num = 11;
						continue;
					}
					return "Can't connect ports on the same parent node.";
				case 18:
					if (((BinderConnection)(refConnection)).targetPort != target)
					{
						goto IL_030d;
					}
					goto IL_0334;
				case 3:
					if (((Port)(source)).IsFlowPort() == ((Port)(target)).IsFlowPort())
					{
						if (refConnection != null)
						{
							num = 20;
							continue;
						}
						goto IL_03b4;
					}
					return "Flow ports can only be connected to other Flow ports.";
				case 11:
					if (((Port)(source)).IsInputPort())
					{
						num = 16;
						continue;
					}
					goto IL_02be;
				case 5:
					if (((Port)(target)).type != typeof(Wild))
					{
						num = 6;
						continue;
					}
					goto IL_0420;
				case 2:
					if (((Port)(source)).type != typeof(Wild))
					{
						num = 5;
						continue;
					}
					goto IL_0420;
				case 7:
					if (source != target)
					{
						num = 1;
						continue;
					}
					return string.Empty;
				case 6:
					{
						if (!SimplexNodeWrapper.IsEnumTypeInferenceConnection((Port)(source), (Port)(target)))
						{
							num = 10;
							continue;
						}
						goto IL_0420;
					}
					IL_023a:
					if (refConnection != null)
					{
						num = 18;
						continue;
					}
					goto IL_030d;
					IL_0420:
					return null;
					IL_030d:
					num = 17;
					continue;
					IL_033f:
					num = 3;
					continue;
					IL_0334:
					num = 8;
					continue;
					IL_02be:
					num = 0;
					continue;
					IL_03b4:
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((488589903));
			goto IL_0140;
		}

		public override void OnDestroy()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_004e;
			IL_004e:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BinderConnection)(this)).targetPort != null)
					{
						num = 5;
						continue;
					}
					goto IL_007e;
				case 0:
				{
					Port port2 = ((BinderConnection)(this)).sourcePort;
					int num2 = ((Port)(port2)).connections;
					((Port)(port2)).connections = (ExprUtility.Subtract((num2), (1)));
					((FlowNode)(((Port)(((BinderConnection)(this)).sourcePort)).parent)).OnPortDisconnected((Port)(((BinderConnection)(this)).sourcePort), (Port)(((BinderConnection)(this)).targetPort));
					goto IL_002f;
				}
				case 5:
				{
					Port port = ((BinderConnection)(this)).targetPort;
					int num2 = ((Port)(port)).connections;
					((Port)(port)).connections = (ExprUtility.Subtract((num2), (1)));
					((FlowNode)(((Port)(((BinderConnection)(this)).targetPort)).parent)).OnPortDisconnected((Port)(((BinderConnection)(this)).targetPort), (Port)(((BinderConnection)(this)).sourcePort));
					goto IL_007e;
				}
				case 3:
					if (Threader.applicationIsPlaying)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					if (((BinderConnection)(this)).sourcePort != null)
					{
						num = 0;
						continue;
					}
					goto IL_002f;
				case 1:
					{
						((BinderConnection)(this)).UnBind();
						return;
					}
					IL_007e:
					num = 3;
					continue;
					IL_002f:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((191538423), (290600477))));
			goto IL_004e;
		}

		public virtual void Bind()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00cf;
			IL_00cf:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					((FlowOutput)(((BinderConnection)(this)).sourcePort as FlowOutput)).BindTo((FlowInput)((FlowInput)((BinderConnection)(this)).targetPort));
					return;
				case 2:
					if (((BinderConnection)(this)).targetPort is FlowInput)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					if (!((Connection)(this)).isActive)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					if (((BinderConnection)(this)).sourcePort is FlowOutput)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((383066986));
			goto IL_00cf;
		}

		public virtual void UnBind()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((FlowOutput)(((BinderConnection)(this)).sourcePort as FlowOutput)).UnBind();
					return;
				case 2:
					if (((BinderConnection)(this)).sourcePort is FlowOutput)
					{
						goto IL_0038;
					}
					return;
				}
				break;
				IL_0038:
				num = 1;
			}
			TraceRt.E0((513642737));
			goto IL_0040;
		}

		static BinderConnection()
		{
			BinderConnection.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_69_default;
			__obf_state_69_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BinderConnection>)(new BinderConnectionFormatter()));
				goto IL_001e;
			__obf_state_69_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BinderConnection>())
				{
					goto __obf_state_69_2;
				}
				goto IL_001e;
			__obf_state_69_0:
				if (!MemoryPackFormatterProvider.IsRegistered<BinderConnection[]>())
				{
					goto __obf_state_69_1;
				}
				return;
			__obf_state_69_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BinderConnection[]>)(new ArrayFormatter<BinderConnection>()));
					return;
				}
			IL_001e:
				goto __obf_state_69_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BinderConnection? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BinderConnection? obj = value;
			if (obj != null)
			{
				((Connection)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.sourceNodeID);
			writer.WriteString(value._sourcePortID);
			writer.WriteString(value._targetPortID);
			writer.WriteUnmanaged(in value.targetNodeID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BinderConnection? value)
		{
			int num = 7;
			byte b = default;
			byte b2 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 39:
					value = null;
					return;
				case 2:
					b2 = (byte)num5;
					num = ((b != b2) ? 10 : 16);
					break;
				case 28:
					value.targetNodeID = num3;
					return;
				case 25:
					num = ((value != null) ? 22 : 24);
					break;
				case 12:
					value._targetPortID = text;
					goto IL_0126;
				case 32:
					value._sourcePortID = text2;
					goto IL_04c3;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BinderConnection)), ((b2)), ((b)));
					return;
				case 30:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0276;
				case 23:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_00c9;
				case 17:
					value.sourceNodeID = num2;
					goto IL_00c9;
				case 4:
					value.sourceNodeID = num2;
					goto IL_0232;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 4)
					{
					}
					goto IL_02a1;
				case 20:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_034d;
				case 27:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0126;
				case 5:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04c3;
				case 36:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 29);
					}
					else
					{
						num = 39;
					}
					break;
				case 22:
					num2 = value.sourceNodeID;
					text2 = value._sourcePortID;
					text = value._targetPortID;
					num3 = value.targetNodeID;
					goto IL_0111;
				case 0:
					value.targetNodeID = num3;
					return;
				case 33:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_02a1;
				case 1:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_02a1;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 4;
					goto IL_02a1;
				case 9:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0232;
				case 14:
					num4 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0651;
				case 29:
					num4 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0651;
				case 34:
					num2 = value.sourceNodeID;
					text2 = value._sourcePortID;
					text = value._targetPortID;
					num3 = value.targetNodeID;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_060c;
				case 24:
					num2 = 0;
					text2 = null;
					text = null;
					num3 = 0;
					goto IL_0111;
				case 37:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_02a1;
				case 35:
					value._sourcePortID = text2;
					goto IL_034d;
				case 18:
					value = new BinderConnection();
					num = ((!MemoryPackSerializer.release) ? 9 : 23);
					break;
				case 26:
					value._targetPortID = text;
					goto IL_0276;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_02a1;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0359;
				case 38:
					value.sourceNodeID = num2;
					value._sourcePortID = text2;
					value._targetPortID = text;
					value.targetNodeID = num3;
					return;
				case 19:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_02a1;
				case 31:
					if (value == null)
					{
						goto IL_0359;
					}
					goto IL_060c;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_02a1;
				case 16:
					num = ((value == null) ? 8 : 34);
					break;
				case 10:
					{
						num = ((b <= b2) ? 25 : 11);
						break;
					}
					IL_034d:
					num = 30;
					break;
					IL_0359:
					num = 18;
					break;
					IL_02a1:
					num = 31;
					break;
					IL_0232:
					num = 20;
					break;
					IL_060c:
					num = 38;
					break;
					IL_0651:
					num5 = num4;
					num = 2;
					break;
					IL_00c9:
					num = 5;
					break;
					IL_0111:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 6);
						break;
					}
					goto IL_02a1;
					IL_0276:
					num = 36;
					break;
					IL_04c3:
					num = 27;
					break;
					IL_0126:
					num = 3;
					break;
				}
			}
		}
	}
}
