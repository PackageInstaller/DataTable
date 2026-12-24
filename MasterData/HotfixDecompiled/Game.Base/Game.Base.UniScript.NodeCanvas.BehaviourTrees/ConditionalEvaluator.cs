namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Conditional", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes and returns the child status only if the condition is true. Returns Failure if the condition is false.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Accessor", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class ConditionalEvaluator : BTDecorator, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<ConditionalEvaluator>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ConditionalEvaluatorFormatter : MemoryPackFormatter<ConditionalEvaluator>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionalEvaluator value)
			{
				ConditionalEvaluator.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ConditionalEvaluator value)
			{
				ConditionalEvaluator.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ConditionalEvaluator?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("isDynamic")]
		[MemoryPackOrder(0)]
		public bool isDynamic;

		[fsSerializeAs("conditionFailReturn")]
		[MemoryPackOrder(1)]
		public CompactStatus conditionFailReturn;

		[fsSerializeAs("_condition")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		private ConditionTask _condition;

		private bool accessed;

		public Task task
		{
			get
			{
				return ((ConditionalEvaluator)(this)).condition;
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
					((ConditionalEvaluator)(this)).condition = (ConditionTask)((ConditionTask)value);
					return;
				}
				TraceRt.E0((89668506));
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
					num = 1;
					goto IL_0008;
				}
				goto IL_0068;
				IL_0068:
				num = 2;
				goto IL_0008;
				IL_0008:
				ConditionTask conditionTask = default;
				ConditionalEvaluator conditionalEvaluator = default;
				while (true)
				{
					ConditionalEvaluator conditionalEvaluator2;
					ConditionTask conditionTask2;
					switch (num)
					{
					case 2:
						conditionalEvaluator2 = this;
						conditionTask2 = value;
						if (TraceRt.On)
						{
							conditionTask = conditionTask2;
							conditionalEvaluator = conditionalEvaluator2;
							num = 3;
							continue;
						}
						goto IL_007a;
					case 3:
						conditionalEvaluator2 = conditionalEvaluator;
						conditionTask2 = conditionTask;
						TraceRt.WO((conditionTask2), (50425791));
						goto IL_007a;
					case 0:
						{
							conditionalEvaluator._condition = conditionTask;
							return;
						}
						IL_007a:
						conditionTask = conditionTask2;
						conditionalEvaluator = conditionalEvaluator2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((102887549));
				goto IL_0068;
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_023b;
			IL_023b:
			num = 8;
			goto IL_000b;
			IL_000b:
			ConditionalEvaluator conditionalEvaluator = default;
			int num2 = default;
			while (true)
			{
				ConditionalEvaluator conditionalEvaluator2;
				int num3;
				switch (num)
				{
				case 6:
					if (((Node)(this)).status == (Status)3)
					{
						num = 1;
						continue;
					}
					goto IL_015f;
				case 4:
					conditionalEvaluator2 = conditionalEvaluator;
					num3 = TraceRt.WI((num2), (231952571));
					goto IL_0286;
				case 9:
					conditionalEvaluator2 = this;
					num3 = (((ConditionTask)(((ConditionalEvaluator)(this)).condition)).Check((IUniAgent)(agent), (IBlackboard)(blackboard)) ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						conditionalEvaluator = conditionalEvaluator2;
						num = 4;
						continue;
					}
					goto IL_0286;
				case 7:
					num = (((ConditionTask)(((ConditionalEvaluator)(this)).condition)).Check((IUniAgent)(agent), (IBlackboard)(blackboard)) ? 5 : 2);
					continue;
				case 2:
					((Connection)(((BTDecorator)(this)).decoratedConnection)).Reset((((byte)(1))) != 0);
					return (Status)conditionFailReturn;
				case 0:
					num = ((!isDynamic) ? 3 : 7);
					continue;
				case 10:
					num = ((((ConditionalEvaluator)(this)).condition != null) ? 6 : 15);
					continue;
				case 15:
					return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				case 1:
					((ConditionTask)(((ConditionalEvaluator)(this)).condition)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
					goto IL_015f;
				case 8:
					if (((BTDecorator)(this)).decoratedConnection == null)
					{
						return (Status)5;
					}
					num = 10;
					continue;
				case 3:
					if (((Node)(this)).status != (Status)2)
					{
						num = 9;
						continue;
					}
					goto IL_024d;
				case 13:
					num = (accessed ? 16 : 12);
					continue;
				case 5:
					return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				case 14:
					conditionalEvaluator.accessed = (byte)num2 != 0;
					goto IL_024d;
				case 12:
					return (Status)conditionFailReturn;
				case 16:
					{
						return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
					}
					IL_015f:
					num = 0;
					continue;
					IL_024d:
					num = 13;
					continue;
					IL_0286:
					num2 = num3;
					conditionalEvaluator = conditionalEvaluator2;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((107587067));
			goto IL_023b;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			ConditionalEvaluator conditionalEvaluator = default;
			while (true)
			{
				ConditionalEvaluator conditionalEvaluator2;
				int num3;
				switch (num)
				{
				case 0:
					if (((ConditionalEvaluator)(this)).condition != null)
					{
						num = 5;
						continue;
					}
					goto IL_0077;
				case 3:
					conditionalEvaluator2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						conditionalEvaluator = conditionalEvaluator2;
						num = 2;
						continue;
					}
					goto IL_00c7;
				case 2:
					conditionalEvaluator2 = conditionalEvaluator;
					num3 = TraceRt.WI((num2), (390086944));
					goto IL_00c7;
				case 5:
					((ConditionTask)(((ConditionalEvaluator)(this)).condition)).Disable();
					goto IL_0077;
				case 1:
					{
						conditionalEvaluator.accessed = (byte)num2 != 0;
						return;
					}
					IL_0077:
					num = 3;
					continue;
					IL_00c7:
					num2 = num3;
					conditionalEvaluator = conditionalEvaluator2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((53989128));
			goto IL_0028;
		}

		static ConditionalEvaluator()
		{
			ConditionalEvaluator.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<CompactStatus>())
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompactStatus>)(new UnmanagedFormatter<CompactStatus>()));
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionalEvaluator[]>)(new ArrayFormatter<ConditionalEvaluator>()));
					goto IL_0037;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionalEvaluator>())
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionalEvaluator[]>())
					{
						num = 3;
						continue;
					}
					goto IL_0037;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionalEvaluator>)(new ConditionalEvaluatorFormatter()));
						break;
					}
					IL_0037:
					num = 1;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionalEvaluator? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.isDynamic, in value.conditionFailReturn);
			writer.WriteValue(in value._condition);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ConditionalEvaluator? value)
		{
			int num = 13;
			byte b = default;
			bool flag = default;
			int iD = default;
			ConditionTask conditionTask = default;
			byte b2 = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			CompactStatus compactStatus = default;
			string uID = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					if (value == null)
					{
						goto IL_0281;
					}
					goto IL_0977;
				case 7:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_015f;
				case 22:
					value.isDynamic = flag;
					goto IL_0606;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_015f;
				case 60:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					if (b != 8)
					{
					}
					goto IL_015f;
				case 10:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0812;
				case 18:
					value._tag = text;
					goto IL_081e;
				case 52:
					value._tag = text;
					goto IL_07a0;
				case 21:
					value._grouptag = grouptag;
					goto IL_0a29;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_015f;
				case 53:
					value._name = text2;
					goto IL_0850;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_015f;
				case 58:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					_ = 8;
					goto IL_015f;
				case 0:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0504;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_015f;
				case 6:
					num = ((b > b2) ? 35 : 42);
					break;
				case 26:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					flag = value.isDynamic;
					compactStatus = value.conditionFailReturn;
					conditionTask = value._condition;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					goto IL_0977;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					flag = value.isDynamic;
					compactStatus = value.conditionFailReturn;
					conditionTask = value._condition;
					goto IL_02e5;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					if (b != 7)
					{
						num = 58;
						break;
					}
					goto IL_015f;
				case 31:
					num = ((value != null) ? 26 : 17);
					break;
				case 49:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0606;
				case 17:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, CompactStatus>(out *(int*)((UIntPtr)(&iD)), out *(bool*)((UIntPtr)(&flag)), out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					conditionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					goto IL_0281;
				case 27:
					value = new ConditionalEvaluator();
					num = ((!MemoryPackSerializer.release) ? 56 : 4);
					break;
				case 25:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07a0;
				case 54:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.isDynamic = flag;
					value.conditionFailReturn = compactStatus;
					value._condition = conditionTask;
					return;
				case 48:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_015f;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_015f;
				case 15:
					value.conditionFailReturn = compactStatus;
					goto IL_0a05;
				case 30:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_081e;
				case 47:
					value._UID = uID;
					goto IL_09f9;
				case 50:
					value.isDynamic = flag;
					goto IL_0812;
				case 41:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_015f;
				case 9:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0a29;
				case 61:
					value._condition = conditionTask;
					return;
				case 8:
					value.conditionFailReturn = compactStatus;
					goto IL_025a;
				case 12:
					value._grouptag = grouptag;
					goto IL_07c6;
				case 20:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					flag = (byte)(0) != 0;
					compactStatus = (CompactStatus)(0);
					conditionTask = null;
					goto IL_02e5;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_015f;
				case 43:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_025a;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_015f;
				case 44:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0850;
				case 55:
					value = null;
					return;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ConditionalEvaluator)), ((b2)), ((b)));
					return;
				case 28:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_02a9;
				case 38:
					value._ID = iD;
					goto IL_02a9;
				case 56:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_09f9;
				case 42:
					num = ((value == null) ? 20 : 37);
					break;
				case 39:
					value._condition = conditionTask;
					return;
				case 29:
					b2 = (byte)num2;
					num = ((b != b2) ? 6 : 31);
					break;
				case 14:
					value._ID = iD;
					goto IL_02cd;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_015f;
				case 5:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_015f;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_015f;
				case 57:
					value._UID = uID;
					goto IL_0806;
				case 4:
					if ((1) <= b)
					{
						num = 57;
						break;
					}
					goto IL_0806;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 55;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 29;
					break;
				case 24:
					value._name = text2;
					goto IL_0504;
				case 59:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0a05;
				case 2:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 34:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_07c6;
				case 36:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_02cd;
				case 1:
					{
						if (8 <= b)
						{
							num = 61;
							break;
						}
						return;
					}
					IL_081e:
					num = 36;
					break;
					IL_02e5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 5);
						break;
					}
					goto IL_015f;
					IL_0812:
					num = 43;
					break;
					IL_0806:
					num = 0;
					break;
					IL_02cd:
					num = 49;
					break;
					IL_0977:
					num = 54;
					break;
					IL_0606:
					num = 59;
					break;
					IL_02a9:
					num = 10;
					break;
					IL_0504:
					num = 34;
					break;
					IL_0281:
					num = 27;
					break;
					IL_07c6:
					num = 30;
					break;
					IL_025a:
					num = 1;
					break;
					IL_0850:
					num = 9;
					break;
					IL_09f9:
					num = 44;
					break;
					IL_0a05:
					num = 2;
					break;
					IL_015f:
					num = 45;
					break;
					IL_0a29:
					num = 25;
					break;
					IL_07a0:
					num = 28;
					break;
				}
			}
		}
	}
}
