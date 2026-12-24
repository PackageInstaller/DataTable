namespace VGame.UniScript.Impl
{
	[Name("Sub FlowScript Node", -1)]
	[Game.Base.UniScript.CanvasCore.Design.Description("并行逻辑", "")]
	[Color("ff64cb", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class FlowScriptNode : FSMNodeNested<SkillGraph>, IfsSerializationCallbackReceiver, IUpdatable, IGraphElement, IMemoryPackable<FlowScriptNode>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FlowScriptNodeFormatter : MemoryPackFormatter<FlowScriptNode>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlowScriptNode value)
			{
				FlowScriptNode.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FlowScriptNode value)
			{
				FlowScriptNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Name")]
		[MemoryPackOrder(-30)]
		public string Name;

		private FP _enterTime;

		private ETTask _waitFinishCancelTask;

		private bool _exiting;

		[fsSerializeAs("_subGraph")]
		[MemoryPackOrder(-29)]
		[MemoryPackInclude]
		internal SkillGraph _flowScript;

		[DimIfDefault]
		public string successEvent;

		[DimIfDefault]
		public string failureEvent;

		public override string name
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Name;
					case 0:
						return ((Node)(this)).name;
					}
					num = ((!string.IsNullOrEmpty(Name)) ? 2 : 0);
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
				goto IL_002c;
				IL_002c:
				num = 1;
				goto IL_0008;
				IL_0008:
				object obj = default;
				FlowScriptNode flowScriptNode = default;
				while (true)
				{
					FlowScriptNode flowScriptNode2;
					object obj2;
					switch (num)
					{
					case 1:
						flowScriptNode2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							flowScriptNode = flowScriptNode2;
							num = 2;
							continue;
						}
						goto IL_0080;
					case 2:
						flowScriptNode2 = flowScriptNode;
						obj2 = obj;
						TraceRt.WO((obj2), (0x84FAF5D ^ 110238807));
						goto IL_0080;
					case 3:
						{
							flowScriptNode.Name = (string)obj;
							((Node)(this)).name = (string)(value);
							return;
						}
						IL_0080:
						obj = obj2;
						flowScriptNode = flowScriptNode2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((365048528 ^ 0x11A17527));
				goto IL_002c;
			}
		}

		public override int maxInConnections => 0;

		public override int maxOutConnections => 0;

		public override bool allowAsPrime => (byte)(0) != 0;

		public override SkillGraph subGraph
		{
			get
			{
				return _flowScript;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0042;
				IL_0042:
				num = 3;
				goto IL_0008;
				IL_0008:
				FlowScriptNode flowScriptNode = default;
				SkillGraph skillGraph = default;
				while (true)
				{
					FlowScriptNode flowScriptNode2;
					SkillGraph skillGraph2;
					switch (num)
					{
					case 1:
						flowScriptNode2 = flowScriptNode;
						skillGraph2 = skillGraph;
						TraceRt.WO((skillGraph2), (3722207));
						goto IL_0080;
					case 3:
						flowScriptNode2 = this;
						skillGraph2 = value;
						if (TraceRt.On)
						{
							skillGraph = skillGraph2;
							flowScriptNode = flowScriptNode2;
							num = 1;
							continue;
						}
						goto IL_0080;
					case 2:
						{
							flowScriptNode._flowScript = skillGraph;
							return;
						}
						IL_0080:
						skillGraph = skillGraph2;
						flowScriptNode = flowScriptNode2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((1128087815 ^ 0x540D73C3));
				goto IL_0042;
			}
		}

		public override BBParameter subGraphParameter => null;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00e3;
			IL_00e3:
			num = 6;
			goto IL_0008;
			IL_0008:
			FlowScriptNode flowScriptNode4 = default;
			int num3 = default;
			FlowScriptNode flowScriptNode = default;
			FP fP = default;
			while (true)
			{
				FlowScriptNode flowScriptNode2;
				FP fP2;
				FlowScriptNode flowScriptNode3;
				int num2;
				switch (num)
				{
				case 2:
					flowScriptNode4._exiting = (byte)num3 != 0;
					if (((FSMNodeNested<SkillGraph>)(this)).subGraph == null)
					{
						return;
					}
					num = 5;
					continue;
				case 0:
					flowScriptNode2 = flowScriptNode;
					fP2 = __TraceHelpers.W_FP((fP), (415995829));
					goto IL_0165;
				case 3:
					flowScriptNode2 = this;
					fP2 = ((Graph)(((Node)(this)).graph)).elapsedTime;
					if (TraceRt.On)
					{
						fP = fP2;
						flowScriptNode = flowScriptNode2;
						num = 0;
						continue;
					}
					goto IL_0165;
				case 1:
					flowScriptNode3 = flowScriptNode4;
					num2 = TraceRt.WI((num3), (127440626));
					goto IL_014a;
				case 6:
					((Node)(this)).OnGraphStarted();
					flowScriptNode3 = this;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						flowScriptNode4 = flowScriptNode3;
						num = 1;
						continue;
					}
					goto IL_014a;
				case 5:
					if (_waitFinishCancelTask != null)
					{
						num = 8;
						continue;
					}
					goto IL_00b7;
				case 8:
					((ETTask)(_waitFinishCancelTask)).SetResult();
					goto IL_00b7;
				case 7:
					{
						flowScriptNode._enterTime = fP;
						((IGraphAssignable)(this)).TryStartSubGraph((IUniAgent)(((Node)(this)).graphAgent), (Action<bool>)(null));
						((Node)(this)).status = (Status)(2);
						return;
					}
					IL_00b7:
					num = 3;
					continue;
					IL_0165:
					fP = fP2;
					flowScriptNode = flowScriptNode2;
					num = 7;
					continue;
					IL_014a:
					num3 = num2;
					flowScriptNode4 = flowScriptNode3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((263955533));
			goto IL_00e3;
		}

		public void Update()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0085;
			IL_0085:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Node)(this)).status == (Status)2)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (((FSMNodeNested<SkillGraph>)(this)).currentInstance != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((Graph)(((FSMNodeNested<SkillGraph>)(this)).currentInstance)).UpdateGraph((((Graph)(((Node)(this)).graph)).deltaTime));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1347399731), (1512687299))));
			goto IL_0085;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_010f;
			IL_010f:
			num = 1;
			goto IL_000b;
			IL_000b:
			FlowScriptNode flowScriptNode2 = default;
			int num3 = default;
			while (true)
			{
				FlowScriptNode flowScriptNode;
				int num2;
				switch (num)
				{
				case 7:
					flowScriptNode = flowScriptNode2;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((354217307), (-221100931))));
					goto IL_013c;
				case 6:
					((Graph)(((FSMNodeNested<SkillGraph>)(this)).currentInstance)).Stop((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_00df;
				case 1:
					if (((FSMNodeNested<SkillGraph>)(this)).currentInstance != null)
					{
						num = 4;
						continue;
					}
					goto IL_00df;
				case 5:
					((IGraphAssignable)(this)).TryReadAndUnbindMappedVariables();
					goto IL_0036;
				case 3:
					flowScriptNode2._exiting = (byte)num3 != 0;
					if (((Node)(this)).status == (Status)2)
					{
						num = 5;
						continue;
					}
					goto IL_0036;
				case 4:
					flowScriptNode = this;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						flowScriptNode2 = flowScriptNode;
						num = 7;
						continue;
					}
					goto IL_013c;
				case 2:
					{
						((Node)(this)).status = (Status)(3);
						((Node)(this)).OnGraphStoped();
						return;
					}
					IL_00df:
					num = 2;
					continue;
					IL_0036:
					num = 6;
					continue;
					IL_013c:
					num3 = num2;
					flowScriptNode2 = flowScriptNode;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((82719331));
			goto IL_010f;
		}

		private void BindNested(SkillGraph graph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00a8;
			IL_00a8:
			num = 1;
			goto IL_0008;
			IL_0008:
			SkillGraph skillGraph = default;
			FlowScriptNode flowScriptNode = default;
			while (true)
			{
				SkillGraph skillGraph2;
				FlowScriptNode flowScriptNode2;
				switch (num)
				{
				case 1:
					if (graph == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					skillGraph2 = skillGraph;
					flowScriptNode2 = flowScriptNode;
					TraceRt.WO((flowScriptNode2), (ExprUtility.Multiply((341034601), (941077143))));
					goto IL_00c0;
				case 2:
					((Graph)(graph)).graphId = (((Node)(this)).ID);
					skillGraph2 = graph;
					flowScriptNode2 = this;
					if (TraceRt.On)
					{
						flowScriptNode = flowScriptNode2;
						skillGraph = skillGraph2;
						num = 0;
						continue;
					}
					goto IL_00c0;
				case 4:
					{
						skillGraph.ParentAssignable = flowScriptNode;
						((Graph)(graph)).parentGraph = (Graph)(((Node)(this)).graph);
						return;
					}
					IL_00c0:
					flowScriptNode = flowScriptNode2;
					skillGraph = skillGraph2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1224353511), (-1129426629))));
			goto IL_00a8;
		}

		public override void OnValidate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((FlowScriptNode)(this)).BindNested((SkillGraph)(((FSMNodeNested<SkillGraph>)(this)).subGraph));
					((Graph)(((FSMNodeNested<SkillGraph>)(this)).subGraph)).Validate();
					return;
				case 1:
					if (((FSMNodeNested<SkillGraph>)(this)).subGraph != null)
					{
						goto IL_001c;
					}
					return;
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E0((1562511082 ^ 0x521F0A4B));
			goto IL_002c;
		}

		public void OnBeforeSerialize()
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
			SkillGraph skillGraph = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					SkillGraph flowScript = _flowScript;
					if (flowScript == null)
					{
						skillGraph = flowScript;
						num = 1;
					}
					else
					{
						skillGraph = flowScript;
						num = 3;
					}
					continue;
				}
				case 1:
					return;
				case 3:
					((Graph)(skillGraph)).Serialize((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((503312173));
			goto IL_0040;
		}

		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_flowScript != null)
					{
						goto IL_001c;
					}
					return;
				case 2:
					((FlowScriptNode)(this)).BindNested((SkillGraph)(_flowScript));
					return;
				}
				break;
				IL_001c:
				num = 2;
			}
			TraceRt.E0((152552025));
			goto IL_002c;
		}

		static FlowScriptNode()
		{
			FlowScriptNode.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2061_default;
			__obf_state_2061_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlowScriptNode[]>)(new ArrayFormatter<FlowScriptNode>()));
				goto IL_008a;
			__obf_state_2061_2:
				if (!MemoryPackFormatterProvider.IsRegistered<FlowScriptNode[]>())
				{
					goto __obf_state_2061_4;
				}
				goto IL_008a;
			__obf_state_2061_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlowScriptNode>)(new FlowScriptNodeFormatter()));
				goto IL_007f;
			__obf_state_2061_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<BBMappingParameter>>())
				{
					goto __obf_state_2061_5;
				}
				return;
			__obf_state_2061_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BBMappingParameter>>)(new ListFormatter<BBMappingParameter>()));
				return;
			__obf_state_2061_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FlowScriptNode>())
					{
						goto __obf_state_2061_0;
					}
					goto IL_007f;
				}
			IL_008a:
				goto __obf_state_2061_1;
			IL_007f:
				goto __obf_state_2061_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlowScriptNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.tag);
			ListFormatter.SerializePackable(ref writer, value._variablesMap);
			writer.WriteString(value.Name);
			writer.WritePackable(in value._flowScript);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FlowScriptNode? value)
		{
			int num = 11;
			byte b = default;
			byte b2 = default;
			List<BBMappingParameter> list = default;
			SkillGraph flowScript = default;
			int num3 = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_07ad;
				case 39:
					if (9 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 64:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FlowScriptNode)), ((b2)), ((b)));
					return;
				case 58:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0924;
				case 10:
					num = ((value == null) ? 46 : 67);
					break;
				case 2:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_0900;
				case 27:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0ac8;
				case 29:
					value._grouptag = grouptag;
					goto IL_066e;
				case 55:
					if (value == null)
					{
						goto IL_0317;
					}
					goto IL_08e7;
				case 56:
					value._name = text;
					goto IL_03dd;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_030b;
				case 36:
					value.Name = text3;
					goto IL_03c3;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flowScript);
					_ = 9;
					goto IL_0900;
				case 52:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 10);
					break;
				case 24:
					value.Name = text3;
					goto IL_0a8d;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out iD, out num2);
					list = ListFormatter.DeserializePackable<BBMappingParameter>(ref reader);
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					flowScript = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<SkillGraph>();
					goto IL_0317;
				case 19:
					value._tag = text2;
					goto IL_0854;
				case 43:
					value.tag = num2;
					goto IL_09ce;
				case 62:
					num = ((value != null) ? 37 : 28);
					break;
				case 6:
					value._variablesMap = list;
					goto IL_0924;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					text3 = value.Name;
					flowScript = value._flowScript;
					goto IL_051c;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0900;
				case 40:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 48;
						break;
					}
					goto IL_0900;
				case 50:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_09ce;
				case 41:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0401;
				case 23:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					goto IL_03c3;
				case 61:
					value._flowScript = flowScript;
					return;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.tag = num2;
					value._variablesMap = list;
					value.Name = text3;
					value._flowScript = flowScript;
					return;
				case 31:
					value._ID = iD;
					goto IL_05fd;
				case 51:
					value._name = text;
					goto IL_0401;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 60;
						break;
					}
					goto IL_0900;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0900;
				case 60:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_0900;
				case 54:
					value._flowScript = flowScript;
					return;
				case 21:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0ab0;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 18;
						break;
					}
					goto IL_0900;
				case 0:
					value.tag = num2;
					goto IL_0ab0;
				case 17:
					if (9 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 67:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					text3 = value.Name;
					flowScript = value._flowScript;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					ListFormatter.DeserializePackable(ref reader, ref list);
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flowScript);
					goto IL_08e7;
				case 59:
					value._variablesMap = list;
					goto IL_0ac8;
				case 15:
					value._UID = uID;
					goto IL_030b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_0900;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 66;
						break;
					}
					goto IL_0900;
				case 7:
					value = null;
					return;
				case 63:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_041e;
				case 38:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0854;
				case 28:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					list = null;
					text3 = null;
					flowScript = null;
					goto IL_051c;
				case 12:
					if (8 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0a8d;
				case 42:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_09c2;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref flowScript);
					if (b != 9)
					{
					}
					goto IL_0900;
				case 8:
					value._UID = uID;
					goto IL_07ad;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_0900;
				case 3:
					value._grouptag = grouptag;
					goto IL_09c2;
				case 53:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 26;
						break;
					}
					goto IL_0900;
				case 49:
					value._ID = iD;
					goto IL_041e;
				case 16:
					value = new FlowScriptNode();
					num = ((!MemoryPackSerializer.release) ? 34 : 9);
					break;
				case 35:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_05fd;
				case 57:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0918;
				case 14:
					num = ((b > b2) ? 64 : 62);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0900;
				case 65:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_03dd;
				case 33:
					value._tag = text2;
					goto IL_0918;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 52;
					}
					else
					{
						num = 7;
					}
					break;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0900;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_0900;
				case 66:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0900;
				case 32:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_066e;
				case 45:
					{
						ListFormatter.DeserializePackable(ref reader, ref list);
						if (b != 7)
						{
							num = 53;
							break;
						}
						goto IL_0900;
					}
					IL_0ac8:
					num = 12;
					break;
					IL_051c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 30);
						break;
					}
					goto IL_0900;
					IL_0900:
					num = 55;
					break;
					IL_09ce:
					num = 27;
					break;
					IL_0854:
					num = 63;
					break;
					IL_0918:
					num = 35;
					break;
					IL_0a8d:
					num = 17;
					break;
					IL_07ad:
					num = 65;
					break;
					IL_09c2:
					num = 38;
					break;
					IL_03c3:
					num = 39;
					break;
					IL_041e:
					num = 50;
					break;
					IL_030b:
					num = 41;
					break;
					IL_03dd:
					num = 42;
					break;
					IL_0ab0:
					num = 58;
					break;
					IL_08e7:
					num = 44;
					break;
					IL_0317:
					num = 16;
					break;
					IL_05fd:
					num = 21;
					break;
					IL_066e:
					num = 57;
					break;
					IL_0401:
					num = 32;
					break;
					IL_0924:
					num = 23;
					break;
				}
			}
		}
	}
}
