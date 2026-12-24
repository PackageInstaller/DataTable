namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Interrupt", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes and returns the child status. If the condition is or becomes true, the child is interrupted and returns Failure.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Interruptor", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Interruptor : BTDecorator, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<Interruptor>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class InterruptorFormatter : MemoryPackFormatter<Interruptor>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Interruptor value)
			{
				Interruptor.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Interruptor value)
			{
				Interruptor.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Interruptor?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_condition")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private ConditionTask _condition;

		public ConditionTask condition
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
				goto IL_0057;
				IL_0057:
				num = 3;
				goto IL_0008;
				IL_0008:
				ConditionTask conditionTask = default;
				Interruptor interruptor = default;
				while (true)
				{
					Interruptor interruptor2;
					ConditionTask conditionTask2;
					switch (num)
					{
					case 3:
						interruptor2 = this;
						conditionTask2 = value;
						if (TraceRt.On)
						{
							conditionTask = conditionTask2;
							interruptor = interruptor2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 2:
						interruptor2 = interruptor;
						conditionTask2 = conditionTask;
						TraceRt.WO((conditionTask2), (27293023));
						goto IL_007a;
					case 1:
						{
							interruptor._condition = conditionTask;
							return;
						}
						IL_007a:
						conditionTask = conditionTask2;
						interruptor = interruptor2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((297789122));
				goto IL_0057;
			}
		}

		public Task task
		{
			get
			{
				return ((Interruptor)(this)).condition;
			}
			set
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
					((Interruptor)(this)).condition = (ConditionTask)((ConditionTask)value);
					return;
				}
				TraceRt.E0((12562601));
				goto IL_0020;
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0113;
			IL_0113:
			num = 10;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 9:
					((ConditionTask)(((Interruptor)(this)).condition)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
					goto IL_0147;
				case 10:
					if (((BTDecorator)(this)).decoratedConnection != null)
					{
						num = 5;
						continue;
					}
					return (Status)5;
				case 8:
					if (((Node)(this)).status == (Status)3)
					{
						num = 9;
						continue;
					}
					goto IL_0147;
				case 6:
					if (((Connection)(((BTDecorator)(this)).decoratedConnection)).status == (Status)2)
					{
						num = 4;
						continue;
					}
					goto IL_0158;
				case 0:
					return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				case 5:
					num = ((((Interruptor)(this)).condition == null) ? 7 : 8);
					continue;
				case 3:
					num = ((!((ConditionTask)(((Interruptor)(this)).condition)).Check((IUniAgent)(agent), (IBlackboard)(blackboard))) ? 0 : 6);
					continue;
				case 4:
					((Connection)(((BTDecorator)(this)).decoratedConnection)).Reset((((byte)(1))) != 0);
					goto IL_0158;
				case 7:
					return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				case 1:
					{
						return (Status)(0);
					}
					IL_0158:
					num = 1;
					continue;
					IL_0147:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((367623540));
			goto IL_0113;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Interruptor)(this)).condition != null)
					{
						goto IL_0034;
					}
					return;
				case 0:
					((ConditionTask)(((Interruptor)(this)).condition)).Disable();
					return;
				}
				break;
				IL_0034:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Add((-1940309366), (-2030492489))));
			goto IL_0053;
		}

		static Interruptor()
		{
			Interruptor.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_55_default;
			__obf_state_55_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Interruptor>())
				{
					goto __obf_state_55_2;
				}
				goto IL_0034;
			__obf_state_55_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Interruptor[]>())
				{
					goto __obf_state_55_1;
				}
				return;
			__obf_state_55_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Interruptor[]>)(new ArrayFormatter<Interruptor>()));
				return;
			__obf_state_55_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Interruptor>)(new InterruptorFormatter()));
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_55_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Interruptor? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Interruptor? value)
		{
			int num = 36;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			ConditionTask conditionTask = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					value._grouptag = grouptag;
					goto IL_0216;
				case 34:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0731;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_01ad;
				case 7:
					value._UID = uID;
					goto IL_0731;
				case 0:
					num = ((value != null) ? 22 : 43);
					break;
				case 31:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_01ad;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_01ad;
				case 13:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0324;
				case 44:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_01ad;
				case 19:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_01ad;
				case 42:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0572;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_01ad;
				case 15:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_01ad;
				case 39:
					value = null;
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Interruptor)), ((b2)), ((b)));
					return;
				case 35:
					value._UID = uID;
					goto IL_073d;
				case 48:
					num = ((value == null) ? 23 : 47);
					break;
				case 9:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0452;
				case 46:
					b2 = (byte)num2;
					num = ((b != b2) ? 26 : 0);
					break;
				case 40:
					value._name = text;
					goto IL_0231;
				case 27:
					value._name = text;
					goto IL_0324;
				case 37:
					value._ID = iD;
					goto IL_0452;
				case 22:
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
					goto IL_025f;
				case 17:
					value._condition = conditionTask;
					return;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					_ = 6;
					goto IL_01ad;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_01ad;
				case 16:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 43:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					conditionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					goto IL_0287;
				case 4:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_073d;
				case 38:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0749;
				case 30:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_01ad;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_01ad;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._condition = conditionTask;
					return;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_059a;
				case 2:
					value._tag = text2;
					goto IL_059a;
				case 47:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					conditionTask = value._condition;
					goto IL_06c0;
				case 20:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 24:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0231;
				case 11:
					value._tag = text2;
					goto IL_0572;
				case 14:
					value._ID = iD;
					goto IL_04b6;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 46;
					}
					else
					{
						num = 39;
					}
					break;
				case 25:
					value._grouptag = grouptag;
					goto IL_0749;
				case 5:
					value = new Interruptor();
					num = ((!MemoryPackSerializer.release) ? 4 : 34);
					break;
				case 49:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_04b6;
				case 21:
					value._condition = conditionTask;
					return;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					conditionTask = null;
					goto IL_06c0;
				case 26:
					num = ((b <= b2) ? 48 : 10);
					break;
				case 1:
					if (value != null)
					{
						goto IL_025f;
					}
					goto IL_0287;
				case 12:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0216;
				case 45:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
						if (b != 6)
						{
						}
						goto IL_01ad;
					}
					IL_01ad:
					num = 1;
					break;
					IL_0452:
					num = 20;
					break;
					IL_073d:
					num = 24;
					break;
					IL_04b6:
					num = 16;
					break;
					IL_06c0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 30);
						break;
					}
					goto IL_01ad;
					IL_0216:
					num = 42;
					break;
					IL_0731:
					num = 13;
					break;
					IL_0572:
					num = 49;
					break;
					IL_059a:
					num = 9;
					break;
					IL_0749:
					num = 28;
					break;
					IL_0287:
					num = 5;
					break;
					IL_025f:
					num = 6;
					break;
					IL_0231:
					num = 38;
					break;
					IL_0324:
					num = 12;
					break;
				}
			}
		}
	}
}
