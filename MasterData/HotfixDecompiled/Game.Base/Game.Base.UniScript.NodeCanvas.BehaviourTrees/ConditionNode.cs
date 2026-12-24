namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Condition", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Checks a condition and returns Success or Failure.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Condition", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class ConditionNode : BTNode, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<ConditionNode>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ConditionNodeFormatter : MemoryPackFormatter<ConditionNode>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionNode value)
			{
				ConditionNode.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ConditionNode value)
			{
				ConditionNode.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ConditionNode?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_condition")]
		[MemoryPackOrder(0)]
		private ConditionTask _condition;

		public Task task
		{
			get
			{
				return ((ConditionNode)(this)).condition;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((ConditionNode)(this)).condition = (ConditionTask)((ConditionTask)value);
					return;
				}
				TraceRt.E0((284744822));
				goto IL_0040;
			}
		}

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
					num = 3;
					goto IL_0008;
				}
				goto IL_0042;
				IL_0042:
				num = 0;
				goto IL_0008;
				IL_0008:
				ConditionTask conditionTask = default;
				ConditionNode conditionNode = default;
				while (true)
				{
					ConditionNode conditionNode2;
					ConditionTask conditionTask2;
					switch (num)
					{
					case 0:
						conditionNode2 = this;
						conditionTask2 = value;
						if (TraceRt.On)
						{
							conditionTask = conditionTask2;
							conditionNode = conditionNode2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 1:
						conditionNode2 = conditionNode;
						conditionTask2 = conditionTask;
						TraceRt.WO((conditionTask2), (338673414));
						goto IL_007a;
					case 2:
						{
							conditionNode._condition = conditionTask;
							return;
						}
						IL_007a:
						conditionTask = conditionTask2;
						conditionNode = conditionNode2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((417512625));
				goto IL_0042;
			}
		}

		public override string name => ((Node)(this)).name.ToUpper();

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 5;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (Status)(0);
				case 6:
					if (((Node)(this)).status == (Status)3)
					{
						num = 2;
						continue;
					}
					goto IL_00a4;
				case 4:
					num = (((ConditionTask)(((ConditionNode)(this)).condition)).Check((IUniAgent)(agent), (IBlackboard)(blackboard)) ? 3 : 1);
					continue;
				case 2:
					((ConditionTask)(((ConditionNode)(this)).condition)).Enable((IUniAgent)(agent), (IBlackboard)(blackboard));
					goto IL_00a4;
				case 5:
					if (((ConditionNode)(this)).condition == null)
					{
						return (Status)5;
					}
					num = 6;
					continue;
				case 3:
					{
						return (Status)(1);
					}
					IL_00a4:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1011847752), (1114733799))));
			goto IL_002f;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0044;
			IL_0044:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((ConditionTask)(((ConditionNode)(this)).condition)).Disable();
					return;
				case 0:
					if (((ConditionNode)(this)).condition != null)
					{
						goto IL_001c;
					}
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((204885628));
			goto IL_0044;
		}

		static ConditionNode()
		{
			ConditionNode.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_67_default;
			__obf_state_67_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ConditionNode>())
				{
					goto __obf_state_67_2;
				}
				goto IL_0042;
			__obf_state_67_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ConditionNode[]>())
				{
					goto __obf_state_67_3;
				}
				return;
			__obf_state_67_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionNode>)(new ConditionNodeFormatter()));
				goto IL_0042;
			__obf_state_67_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionNode[]>)(new ArrayFormatter<ConditionNode>()));
					return;
				}
			IL_0042:
				goto __obf_state_67_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ConditionNode? value)
		{
			int num = 28;
			int iD = default;
			byte b = default;
			ConditionTask conditionTask = default;
			string text2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_00f5;
				case 18:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_00f5;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					_ = 6;
					goto IL_00f5;
				case 36:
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
					goto IL_044f;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					conditionTask = value._condition;
					goto IL_07ab;
				case 33:
					value = null;
					return;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ConditionTask?*)((UIntPtr)(&conditionTask)));
					if (b != 6)
					{
					}
					goto IL_00f5;
				case 22:
					value._ID = iD;
					goto IL_07da;
				case 5:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0641;
				case 16:
					value._name = text;
					goto IL_015c;
				case 26:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._condition = conditionTask;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 20;
					}
					else
					{
						num = 33;
					}
					break;
				case 13:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0342;
				case 30:
					value._UID = uID;
					goto IL_07ff;
				case 7:
					num = ((value != null) ? 32 : 10);
					break;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_00f5;
				case 12:
					value._ID = iD;
					goto IL_0342;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_00f5;
				case 46:
					value._condition = conditionTask;
					return;
				case 35:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0473;
				case 23:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 49:
					value._tag = text2;
					goto IL_0443;
				case 6:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_07b6;
				case 41:
					num = ((value != null) ? 36 : 39);
					break;
				case 42:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_00f5;
				case 47:
					if (value == null)
					{
						goto IL_034e;
					}
					goto IL_044f;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ConditionNode)), ((b2)), ((b)));
					return;
				case 27:
					value._grouptag = grouptag;
					goto IL_0473;
				case 29:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 48;
						break;
					}
					goto IL_00f5;
				case 8:
					value._UID = uID;
					goto IL_07b6;
				case 43:
					value._condition = conditionTask;
					return;
				case 44:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_015c;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_00f5;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0443;
				case 40:
					value._tag = text2;
					goto IL_0641;
				case 21:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0663;
				case 17:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 9:
					value = new ConditionNode();
					num = (MemoryPackSerializer.release ? 6 : 15);
					break;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					conditionTask = null;
					goto IL_07ab;
				case 25:
					value._name = text;
					goto IL_028c;
				case 1:
					num = ((b > b2) ? 14 : 7);
					break;
				case 2:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_028c;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_00f5;
				case 37:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07da;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					conditionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					goto IL_034e;
				case 45:
					value._grouptag = grouptag;
					goto IL_0663;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_00f5;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 41 : 1);
					break;
				case 48:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_00f5;
				case 15:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 30;
							break;
						}
						goto IL_07ff;
					}
					IL_07ff:
					num = 2;
					break;
					IL_07ab:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 42 : 29);
						break;
					}
					goto IL_00f5;
					IL_028c:
					num = 35;
					break;
					IL_0342:
					num = 23;
					break;
					IL_00f5:
					num = 47;
					break;
					IL_0663:
					num = 31;
					break;
					IL_044f:
					num = 26;
					break;
					IL_034e:
					num = 9;
					break;
					IL_015c:
					num = 21;
					break;
					IL_07b6:
					num = 44;
					break;
					IL_0443:
					num = 13;
					break;
					IL_0641:
					num = 37;
					break;
					IL_0473:
					num = 5;
					break;
					IL_07da:
					num = 17;
					break;
				}
			}
		}
	}
}
