namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Quick way to execute the left or the right child, based on a Condition Task.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Condition", false, "")]
	[Color("b3ff7f", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class BinarySelector : BTNode, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<BinarySelector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BinarySelectorFormatter : MemoryPackFormatter<BinarySelector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BinarySelector value)
			{
				BinarySelector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BinarySelector value)
			{
				BinarySelector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BinarySelector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("dynamic")]
		[MemoryPackOrder(0)]
		public bool dynamic;

		[fsSerializeAs("_condition")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		private ConditionTask _condition;

		private int succeedIndex;

		public override int maxOutConnections => 2;

		public override Alignment2x2 commentsAlignment => (Alignment2x2)2;

		public override string name => ((Node)(this)).name.ToUpper();

		public Task task
		{
			get
			{
				return ((BinarySelector)(this)).condition;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((BinarySelector)(this)).condition = (ConditionTask)((ConditionTask)value);
					return;
				}
				TraceRt.E0((93089667));
				goto IL_0018;
			}
		}

		private ConditionTask condition
		{
			get
			{
				return _condition;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 2;
				goto IL_0008;
				IL_0008:
				BinarySelector binarySelector = default;
				ConditionTask conditionTask = default;
				while (true)
				{
					BinarySelector binarySelector2;
					ConditionTask conditionTask2;
					switch (num)
					{
					case 1:
						binarySelector2 = binarySelector;
						conditionTask2 = conditionTask;
						TraceRt.WO((conditionTask2), (179990160));
						goto IL_0080;
					case 2:
						binarySelector2 = this;
						conditionTask2 = value;
						if (TraceRt.On)
						{
							conditionTask = conditionTask2;
							binarySelector = binarySelector2;
							num = 1;
							continue;
						}
						goto IL_0080;
					case 3:
						{
							binarySelector._condition = conditionTask;
							return;
						}
						IL_0080:
						conditionTask = conditionTask2;
						binarySelector = binarySelector2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((178429724));
				goto IL_0031;
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_01f6;
			IL_01f6:
			num = 14;
			goto IL_000b;
			IL_000b:
			BinarySelector binarySelector5 = default;
			int num6 = default;
			BinarySelector binarySelector3 = default;
			int num4 = default;
			BinarySelector binarySelector2 = default;
			int num3 = default;
			while (true)
			{
				BinarySelector binarySelector4;
				int num5;
				BinarySelector binarySelector;
				int num2;
				switch (num)
				{
				case 4:
					((ConditionTask)(((BinarySelector)(this)).condition)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
					goto IL_00b4;
				case 8:
					binarySelector4 = binarySelector5;
					num5 = 0;
					goto IL_023b;
				case 14:
					if (((BinarySelector)(this)).condition != null)
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				case 13:
					((Connection)(((Node)(this)).outConnections[num6])).Reset((((byte)(1))) != 0);
					goto IL_0201;
				case 5:
					if (!dynamic)
					{
						num = 12;
						continue;
					}
					goto IL_008a;
				case 3:
					num6 = succeedIndex;
					if (!((ConditionTask)(((BinarySelector)(this)).condition)).Check((IUniAgent)(agent), (IBlackboard)(blackboard)))
					{
						binarySelector5 = this;
						num = 0;
					}
					else
					{
						binarySelector5 = this;
						num = 8;
					}
					continue;
				case 11:
					binarySelector3.succeedIndex = num4;
					if (succeedIndex != num6)
					{
						num = 13;
						continue;
					}
					goto IL_0201;
				case 0:
					binarySelector4 = binarySelector5;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_023b;
				case 6:
					binarySelector = binarySelector3;
					num2 = TraceRt.WI((num4), (262760578));
					goto IL_0258;
				case 10:
					if (((Node)(this)).status == (Status)3)
					{
						num = 4;
						continue;
					}
					goto IL_00b4;
				case 2:
					binarySelector = binarySelector2;
					num2 = num3;
					if (TraceRt.On)
					{
						num4 = num2;
						binarySelector3 = binarySelector;
						num = 6;
						continue;
					}
					goto IL_0258;
				case 1:
					if (((Node)(this)).outConnections.Count >= 2)
					{
						num = 10;
						continue;
					}
					goto IL_0052;
				case 12:
					if (((Node)(this)).status == (Status)3)
					{
						goto IL_008a;
					}
					goto IL_0201;
				case 7:
					{
						return ((Connection)(((Node)(this)).outConnections[succeedIndex])).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
					}
					IL_0201:
					num = 7;
					continue;
					IL_00b4:
					num = 5;
					continue;
					IL_0258:
					num4 = num2;
					binarySelector3 = binarySelector;
					num = 11;
					continue;
					IL_0052:
					return (Status)5;
					IL_023b:
					num3 = num5;
					binarySelector2 = binarySelector4;
					num = 2;
					continue;
					IL_008a:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((368102850));
			goto IL_01f6;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((ConditionTask)(((BinarySelector)(this)).condition)).Disable();
					return;
				case 2:
					if (((BinarySelector)(this)).condition != null)
					{
						goto IL_0043;
					}
					return;
				}
				break;
				IL_0043:
				num = 1;
			}
			TraceRt.E0((305241343));
			goto IL_0073;
		}

		static BinarySelector()
		{
			BinarySelector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_48_default;
			__obf_state_48_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BinarySelector>)(new BinarySelectorFormatter()));
				goto IL_001e;
			__obf_state_48_3:
				if (!MemoryPackFormatterProvider.IsRegistered<BinarySelector[]>())
				{
					goto __obf_state_48_2;
				}
				return;
			__obf_state_48_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BinarySelector[]>)(new ArrayFormatter<BinarySelector>()));
				return;
			__obf_state_48_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<BinarySelector>())
					{
						goto __obf_state_48_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_48_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BinarySelector? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.dynamic);
			writer.WriteValue(in value._condition);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BinarySelector? value)
		{
			int num = 32;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			ConditionTask conditionTask = default;
			int iD = default;
			bool flag = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 54;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 11;
					break;
				case 38:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BinarySelector)), ((b2)), ((b)));
					return;
				case 49:
					value._name = text;
					goto IL_0282;
				case 16:
					value._condition = conditionTask;
					return;
				case 2:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0637;
				case 42:
					value._ID = iD;
					goto IL_0439;
				case 55:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_032d;
				case 33:
					value._UID = uID;
					goto IL_049a;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0913;
				case 43:
					value = new BinarySelector();
					num = ((!MemoryPackSerializer.release) ? 1 : 28);
					break;
				case 51:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_0913;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					if (b != 7)
					{
					}
					goto IL_0913;
				case 45:
					value._grouptag = grouptag;
					goto IL_0637;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0913;
				case 11:
					b2 = (byte)num2;
					num = ((b == b2) ? 24 : 30);
					break;
				case 44:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					conditionTask = null;
					goto IL_0883;
				case 36:
					value.dynamic = flag;
					goto IL_079c;
				case 41:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0913;
				case 1:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_049a;
				case 9:
					num = ((value == null) ? 44 : 20);
					break;
				case 37:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0913;
				case 29:
					if (value != null)
					{
						goto IL_0451;
					}
					goto IL_0939;
				case 10:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out *(int*)((UIntPtr)(&iD)), out *(bool*)((UIntPtr)(&flag)));
					conditionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					goto IL_0939;
				case 4:
					value._name = text;
					goto IL_0601;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_03f6;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0643;
				case 30:
					num = ((b <= b2) ? 9 : 3);
					break;
				case 15:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0913;
				case 12:
					value._tag = text2;
					goto IL_0643;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					conditionTask = value._condition;
					goto IL_0883;
				case 47:
					value._ID = iD;
					goto IL_019d;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_0913;
				case 22:
					value._UID = uID;
					goto IL_0140;
				case 54:
					value = null;
					return;
				case 21:
					value._grouptag = grouptag;
					goto IL_042d;
				case 48:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0439;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_0913;
				case 18:
					value._condition = conditionTask;
					return;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					conditionTask = value._condition;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					goto IL_0451;
				case 7:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0601;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0913;
				case 50:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_042d;
				case 14:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_0913;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.dynamic = flag;
					value._condition = conditionTask;
					return;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0913;
				case 40:
					value.dynamic = flag;
					goto IL_032d;
				case 34:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_079c;
				case 53:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_019d;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					_ = 7;
					goto IL_0913;
				case 19:
					value._tag = text2;
					goto IL_03f6;
				case 26:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 28:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0140;
				case 24:
					num = ((value == null) ? 10 : 23);
					break;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0913;
				case 46:
					{
						if (2 <= b)
						{
							num = 49;
							break;
						}
						goto IL_0282;
					}
					IL_079c:
					num = 26;
					break;
					IL_0883:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 39);
						break;
					}
					goto IL_0913;
					IL_032d:
					num = 38;
					break;
					IL_0439:
					num = 34;
					break;
					IL_0637:
					num = 27;
					break;
					IL_042d:
					num = 17;
					break;
					IL_0140:
					num = 46;
					break;
					IL_019d:
					num = 55;
					break;
					IL_0282:
					num = 50;
					break;
					IL_0643:
					num = 48;
					break;
					IL_03f6:
					num = 53;
					break;
					IL_0601:
					num = 2;
					break;
					IL_0451:
					num = 8;
					break;
					IL_0939:
					num = 43;
					break;
					IL_0913:
					num = 29;
					break;
					IL_049a:
					num = 7;
					break;
				}
			}
		}
	}
}
