namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Returns Running until the assigned condition becomes true, after which the decorated child is executed.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Halt", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitUntil : BTDecorator, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<WaitUntil>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitUntilFormatter : MemoryPackFormatter<WaitUntil>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitUntil value)
			{
				WaitUntil.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitUntil value)
			{
				Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_condition")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private ConditionTask _condition;

		private bool accessed;

		public Task task
		{
			get
			{
				return ((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition;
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
					((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition = (ConditionTask)((ConditionTask)value);
					return;
				}
				TraceRt.E0((ExprUtility.Xor((-701886137), (-898115517))));
				goto IL_0021;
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
					num = 2;
					goto IL_0008;
				}
				goto IL_0071;
				IL_0071:
				num = 0;
				goto IL_0008;
				IL_0008:
				WaitUntil waitUntil = default;
				ConditionTask conditionTask = default;
				while (true)
				{
					WaitUntil waitUntil2;
					ConditionTask conditionTask2;
					switch (num)
					{
					case 3:
						waitUntil2 = waitUntil;
						conditionTask2 = conditionTask;
						TraceRt.WO((conditionTask2), (402572582));
						goto IL_0083;
					case 0:
						waitUntil2 = this;
						conditionTask2 = value;
						if (TraceRt.On)
						{
							conditionTask = conditionTask2;
							waitUntil = waitUntil2;
							num = 3;
							continue;
						}
						goto IL_0083;
					case 1:
						{
							waitUntil._condition = conditionTask;
							return;
						}
						IL_0083:
						conditionTask = conditionTask2;
						waitUntil = waitUntil2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((1105322992), (1479578087))));
				goto IL_0071;
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000b;
			}
			goto IL_0207;
			IL_0207:
			num = 9;
			goto IL_000b;
			IL_000b:
			WaitUntil waitUntil = default;
			int num2 = default;
			while (true)
			{
				WaitUntil waitUntil2;
				int num3;
				switch (num)
				{
				case 9:
					num = ((((BTDecorator)(this)).decoratedConnection != null) ? 4 : 16);
					continue;
				case 0:
					return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				case 6:
					waitUntil2 = waitUntil;
					num3 = TraceRt.WI((num2), (172312814));
					goto IL_02c5;
				case 8:
					num = ((!accessed) ? 1 : 0);
					continue;
				case 13:
					waitUntil2 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						waitUntil = waitUntil2;
						num = 6;
						continue;
					}
					goto IL_02c5;
				case 18:
					if (!accessed)
					{
						return (Status)2;
					}
					num = 7;
					continue;
				case 15:
					if (((Node)(this)).status == (Status)3)
					{
						num = 3;
						continue;
					}
					goto IL_0108;
				case 1:
					if (((ConditionTask)(((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition)).Check((IUniAgent)(agent), (IBlackboard)(blackboard)))
					{
						num = 13;
						continue;
					}
					goto IL_0155;
				case 3:
					((ConditionTask)(((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
					goto IL_0108;
				case 5:
					if (((ConditionTask)(((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition)).Check((IUniAgent)(agent), (IBlackboard)(blackboard)))
					{
						num = 11;
						continue;
					}
					return (Status)2;
				case 12:
					((ConditionTask)(((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
					goto IL_02ad;
				case 16:
					if (((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition != null)
					{
						num = 15;
						continue;
					}
					return (Status)5;
				case 4:
					num = ((((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition != null) ? 14 : 2);
					continue;
				case 11:
					return (Status)(1);
				case 14:
					if (((Node)(this)).status == (Status)3)
					{
						num = 12;
						continue;
					}
					goto IL_02ad;
				case 2:
					return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				case 10:
					waitUntil.accessed = (byte)num2 != 0;
					goto IL_0155;
				case 7:
					{
						return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
					}
					IL_0108:
					num = 5;
					continue;
					IL_02ad:
					num = 8;
					continue;
					IL_02c5:
					num2 = num3;
					waitUntil = waitUntil2;
					num = 10;
					continue;
					IL_0155:
					num = 18;
					continue;
				}
				break;
			}
			TraceRt.E0((424218361));
			goto IL_0207;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00b6;
			IL_00b6:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			WaitUntil waitUntil = default;
			while (true)
			{
				WaitUntil waitUntil2;
				int num3;
				switch (num)
				{
				case 3:
					waitUntil2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						waitUntil = waitUntil2;
						num = 2;
						continue;
					}
					goto IL_00d9;
				case 2:
					waitUntil2 = waitUntil;
					num3 = TraceRt.WI((num2), (248554136));
					goto IL_00d9;
				case 1:
					((ConditionTask)(((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition)).Disable();
					goto IL_00c1;
				case 0:
					if (((Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil)(this)).condition != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c1;
				case 4:
					{
						waitUntil.accessed = (byte)num2 != 0;
						return;
					}
					IL_00d9:
					num2 = num3;
					waitUntil = waitUntil2;
					num = 4;
					continue;
					IL_00c1:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((339453510));
			goto IL_00b6;
		}

		static WaitUntil()
		{
			Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_65_default;
			__obf_state_65_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil[]>)(new ArrayFormatter<WaitUntil>()));
				return;
			__obf_state_65_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil>)(new WaitUntilFormatter()));
				goto IL_0074;
			__obf_state_65_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil>())
				{
					goto __obf_state_65_3;
				}
				goto IL_0074;
			__obf_state_65_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.WaitUntil[]>())
					{
						goto __obf_state_65_1;
					}
					return;
				}
			IL_0074:
				goto __obf_state_65_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitUntil? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._condition);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitUntil? value)
		{
			int num = 13;
			byte b = default;
			byte b2 = default;
			ConditionTask conditionTask = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0364;
				case 11:
					value._grouptag = grouptag;
					goto IL_0809;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(WaitUntil)), ((b2)), ((b)));
					return;
				case 49:
					value._name = text;
					goto IL_04fe;
				case 20:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_07fd;
				case 32:
					value._condition = conditionTask;
					return;
				case 38:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0327;
				case 16:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 5);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 26;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 16;
					break;
				case 35:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_07fd;
				case 7:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					conditionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					goto IL_057a;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					_ = 6;
					goto IL_07fd;
				case 17:
					value._tag = text2;
					goto IL_072b;
				case 36:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					conditionTask = value._condition;
					goto IL_0691;
				case 6:
					num = ((value == null) ? 43 : 36);
					break;
				case 47:
					if (value != null)
					{
						goto IL_013f;
					}
					goto IL_057a;
				case 21:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 5:
					num = ((value == null) ? 7 : 48);
					break;
				case 28:
					value._UID = uID;
					goto IL_01a9;
				case 26:
					value = null;
					return;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					conditionTask = value._condition;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					goto IL_013f;
				case 3:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._condition = conditionTask;
					return;
				case 30:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_072b;
				case 18:
					value._ID = iD;
					goto IL_062b;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_07fd;
				case 22:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_04fe;
				case 33:
					value._grouptag = grouptag;
					goto IL_061f;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					if (b != 6)
					{
					}
					goto IL_07fd;
				case 24:
					value = new WaitUntil();
					num = (MemoryPackSerializer.release ? 19 : 37);
					break;
				case 45:
					value._name = text;
					goto IL_0327;
				case 27:
					value._condition = conditionTask;
					return;
				case 2:
					value._ID = iD;
					goto IL_0364;
				case 39:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_07fd;
				case 23:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_062b;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0815;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_07fd;
				case 0:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0809;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_07fd;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_07fd;
				case 46:
					value._UID = uID;
					goto IL_0815;
				case 34:
					value._tag = text2;
					goto IL_05ab;
				case 12:
					num = ((b > b2) ? 40 : 6);
					break;
				case 31:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_07fd;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_07fd;
				case 29:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_061f;
				case 37:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_01a9;
				case 25:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_07fd;
				case 9:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_05ab;
				case 8:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 43:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = 0;
						conditionTask = null;
						goto IL_0691;
					}
					IL_013f:
					num = 3;
					break;
					IL_0809:
					num = 30;
					break;
					IL_0691:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 31);
						break;
					}
					goto IL_07fd;
					IL_0327:
					num = 0;
					break;
					IL_05ab:
					num = 44;
					break;
					IL_072b:
					num = 23;
					break;
					IL_057a:
					num = 24;
					break;
					IL_0815:
					num = 38;
					break;
					IL_0364:
					num = 8;
					break;
					IL_061f:
					num = 9;
					break;
					IL_07fd:
					num = 47;
					break;
					IL_04fe:
					num = 29;
					break;
					IL_062b:
					num = 21;
					break;
					IL_01a9:
					num = 22;
					break;
				}
			}
		}
	}
}
