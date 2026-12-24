namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Iterate", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Iterates a list and executes its child once for each element in that list. Keeps iterating until the Termination Policy is met or until the whole list is iterated, in which case the last iteration child status is returned.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("List", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Iterator : BTDecorator, IMemoryPackable<Iterator>, IMemoryPackFormatterRegister
	{
		public enum TerminationConditions
		{
			None,
			FirstSuccess,
			FirstFailure
		}

		[Preserve]
		private sealed class IteratorFormatter : MemoryPackFormatter<Iterator>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Iterator value)
			{
				Iterator.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Iterator value)
			{
				Iterator.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Iterator?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		[fsSerializeAs("targetList")]
		[MemoryPackOrder(0)]
		public BBParameter<IList> targetList;

		[BlackboardOnly]
		[Name("Current Element", 0)]
		[fsSerializeAs("current")]
		[MemoryPackOrder(1)]
		public BBObjectParameter current;

		[BlackboardOnly]
		[Name("Current Index", 0)]
		[fsSerializeAs("storeIndex")]
		[MemoryPackOrder(2)]
		public BBParameter<int> storeIndex;

		[fsSerializeAs("terminationCondition")]
		[MemoryPackOrder(3)]
		public TerminationConditions terminationCondition;

		[fsSerializeAs("maxIteration")]
		[MemoryPackOrder(4)]
		public BBParameter<int> maxIteration = (BBParameter<int>)(-1);

		[fsSerializeAs("resetIndex")]
		[MemoryPackOrder(5)]
		public bool resetIndex = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private int currentIndex;

		private IList list
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (targetList == null)
						{
							return null;
						}
						break;
					case 1:
						return ((BBParameter<IList>)(targetList)).value;
					}
					num = 1;
				}
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_0361;
			IL_0361:
			num = 2;
			goto IL_000b;
			IL_000b:
			Iterator iterator5 = default;
			int num7 = default;
			int num5 = default;
			Iterator iterator3 = default;
			int num4 = default;
			Iterator iterator2 = default;
			int num3 = default;
			while (true)
			{
				Iterator iterator6;
				int num8;
				Iterator iterator4;
				int num6;
				Iterator iterator;
				int num2;
				switch (num)
				{
				case 11:
					iterator6 = iterator5;
					num8 = TraceRt.WI((num7), (387929176));
					goto IL_048b;
				case 1:
					if (resetIndex)
					{
						num = 14;
						continue;
					}
					goto IL_0229;
				case 16:
					if (currentIndex == ((BBParameter<int>)(maxIteration)).value - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_03a3;
					}
					num = 24;
					continue;
				case 12:
					if (((Node)(this)).status == Status.Failure)
					{
						num = 9;
						continue;
					}
					goto IL_011b;
				case 14:
					iterator4 = this;
					num6 = 0;
					if (TraceRt.On)
					{
						num5 = num6;
						iterator3 = iterator4;
						num = 21;
						continue;
					}
					goto IL_04a7;
				case 0:
					iterator3.currentIndex = num5;
					goto IL_0229;
				case 17:
					num4 = currentIndex;
					goto IL_03e8;
				case 19:
					iterator = iterator2;
					num2 = TraceRt.WI((num3), (348940946));
					goto IL_04c5;
				case 6:
					return (Status)(0);
				case 7:
					((BBObjectParameter)(current)).value = (((Iterator)(this)).list[num4]);
					((BBParameter<int>)(storeIndex)).value = (num4);
					((Node)(this)).status = (Status)((int)((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					if (((Node)(this)).status == (Status)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 22;
						continue;
					}
					goto IL_0377;
				case 2:
					if (((BTDecorator)(this)).decoratedConnection != null)
					{
						num = 26;
						continue;
					}
					return (Status)5;
				case 21:
					iterator4 = iterator3;
					num6 = TraceRt.WI((num5), (534284002));
					goto IL_04a7;
				case 5:
					iterator6 = this;
					num8 = num4;
					if (TraceRt.On)
					{
						num7 = num8;
						iterator5 = iterator6;
						num = 11;
						continue;
					}
					goto IL_048b;
				case 20:
					return (Status)ExprUtility.Xor((-2097817526), (-2097817525));
				case 22:
					if (terminationCondition == (TerminationConditions)(1))
					{
						num = 20;
						continue;
					}
					goto IL_0377;
				case 26:
					if (((Iterator)(this)).list != null)
					{
						num = 18;
						continue;
					}
					goto IL_038d;
				case 23:
					iterator2.currentIndex = num3;
					num4 += 1;
					goto IL_03e8;
				case 13:
					if (currentIndex != ((Iterator)(this)).list.Count - (1))
					{
						num = 16;
						continue;
					}
					goto IL_03a3;
				case 9:
					if (terminationCondition == (TerminationConditions)2)
					{
						num = 15;
						continue;
					}
					goto IL_011b;
				case 4:
					iterator5.currentIndex = num7;
					return (Status)2;
				case 25:
					num = ((((Node)(this)).status == (Status)2) ? 5 : 13);
					continue;
				case 8:
					if (num4 < ((Iterator)(this)).list.Count)
					{
						num = 7;
						continue;
					}
					return (Status)2;
				case 18:
					if (((Iterator)(this)).list.Count != 0)
					{
						num = 17;
						continue;
					}
					goto IL_038d;
				case 15:
					return (Status)(0);
				case 24:
					((Connection)(((BTDecorator)(this)).decoratedConnection)).Reset((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					iterator = this;
					num2 = ExprUtility.Add((currentIndex), (1));
					if (TraceRt.On)
					{
						num3 = num2;
						iterator2 = iterator;
						num = 19;
						continue;
					}
					goto IL_04c5;
				case 3:
					{
						return ((Node)(this)).status;
					}
					IL_04c5:
					num3 = num2;
					iterator2 = iterator;
					num = 23;
					continue;
					IL_03e8:
					num = 8;
					continue;
					IL_048b:
					num7 = num8;
					iterator5 = iterator6;
					num = 4;
					continue;
					IL_04a7:
					num5 = num6;
					iterator3 = iterator4;
					num = 0;
					continue;
					IL_0229:
					num = 3;
					continue;
					IL_038d:
					num = 6;
					continue;
					IL_011b:
					num = 25;
					continue;
					IL_03a3:
					num = 1;
					continue;
					IL_0377:
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((296000472));
			goto IL_0361;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_005e;
			IL_005e:
			num = 0;
			goto IL_000b;
			IL_000b:
			Iterator iterator2 = default;
			int num3 = default;
			while (true)
			{
				Iterator iterator;
				int num2;
				switch (num)
				{
				case 0:
					if (resetIndex)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					iterator = iterator2;
					num2 = TraceRt.WI((num3), (361203616));
					goto IL_00b1;
				case 2:
					iterator2.currentIndex = num3;
					return;
				case 4:
					{
						iterator = this;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							iterator2 = iterator;
							num = 3;
							continue;
						}
						goto IL_00b1;
					}
					IL_00b1:
					num3 = num2;
					iterator2 = iterator;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((195306857));
			goto IL_005e;
		}

		static Iterator()
		{
			Iterator.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_57_default;
			__obf_state_57_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Iterator.TerminationConditions>)(new UnmanagedFormatter<TerminationConditions>()));
				return;
			__obf_state_57_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Iterator[]>)(new ArrayFormatter<Iterator>()));
				goto IL_0050;
			__obf_state_57_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Iterator[]>())
				{
					goto __obf_state_57_4;
				}
				goto IL_0050;
			__obf_state_57_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Iterator>())
				{
					goto __obf_state_57_5;
				}
				goto IL_0058;
			__obf_state_57_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Iterator.TerminationConditions>())
				{
					goto __obf_state_57_0;
				}
				return;
			__obf_state_57_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Iterator>)(new IteratorFormatter()));
					goto IL_0058;
				}
			IL_0050:
				goto __obf_state_57_1;
			IL_0058:
				goto __obf_state_57_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Iterator? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WritePackable(in value.targetList);
			writer.WritePackable(in value.current);
			writer.WritePackable(in value.storeIndex);
			writer.WriteUnmanaged(in value.terminationCondition);
			writer.WritePackable(in value.maxIteration);
			writer.WriteUnmanaged(in value.resetIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Iterator? value)
		{
			int num = 79;
			byte b = default;
			int iD = default;
			TerminationConditions terminationConditions = default;
			BBParameter<IList> bBParameter3 = default;
			BBParameter<int> bBParameter = default;
			BBObjectParameter bBObjectParameter = default;
			BBParameter<int> bBParameter2 = default;
			bool flag = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 47:
					num = ((value != null) ? 23 : 54);
					break;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_05b4;
				case 80:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_071e;
				case 35:
					value._tag = text2;
					goto IL_0bc9;
				case 60:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0a78;
				case 37:
					value._ID = iD;
					goto IL_084e;
				case 64:
					num = ((value == null) ? 33 : 40);
					break;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_071e;
				case 66:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 68;
						break;
					}
					goto IL_071e;
				case 34:
					if (8 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0a53;
				case 32:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0a92;
				case 3:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_071e;
				case 25:
					value.terminationCondition = terminationConditions;
					goto IL_028c;
				case 63:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 56;
						break;
					}
					goto IL_071e;
				case 68:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IList>?*)((UIntPtr)(&bBParameter3)));
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_071e;
				case 16:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_035e;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 8)
					{
						num = 77;
						break;
					}
					goto IL_071e;
				case 14:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 62;
						break;
					}
					goto IL_071e;
				case 52:
					value._grouptag = grouptag;
					goto IL_05a8;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					bBParameter3 = null;
					bBObjectParameter = null;
					bBParameter = null;
					terminationConditions = (TerminationConditions)ExprUtility.Multiply((-1691519837), (0));
					bBParameter2 = null;
					flag = (byte)(0) != 0;
					goto IL_0584;
				case 76:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_06b5;
				case 17:
					value = new Iterator();
					num = ((!MemoryPackSerializer.release) ? 50 : 9);
					break;
				case 12:
					value._UID = uID;
					goto IL_03a7;
				case 11:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_09a6;
				case 67:
					value.maxIteration = bBParameter2;
					goto IL_0665;
				case 65:
					value.resetIndex = flag;
					return;
				case 56:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 69;
						break;
					}
					goto IL_071e;
				case 74:
					b2 = (byte)num3;
					num = ((b != b2) ? 70 : 47);
					break;
				case 8:
					value.maxIteration = bBParameter2;
					goto IL_0a78;
				case 10:
					value._name = text;
					goto IL_04a2;
				case 19:
					if (7 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0d8a;
				case 38:
					if (value != null)
					{
						goto IL_0578;
					}
					goto IL_0626;
				case 46:
					value._ID = iD;
					goto IL_035e;
				case 61:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_04a2;
				case 18:
					if (9 <= b)
					{
						num = 25;
						break;
					}
					goto IL_028c;
				case 71:
					value.storeIndex = bBParameter;
					goto IL_0a53;
				case 78:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Iterator.TerminationConditions>(out *(Iterator.TerminationConditions*)((UIntPtr)(&terminationConditions)));
					if (b != 9)
					{
						num = 0;
						break;
					}
					goto IL_071e;
				case 29:
					value.resetIndex = flag;
					return;
				case 27:
					if (9 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0382;
				case 73:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0b93;
				case 49:
					value.targetList = bBParameter3;
					goto IL_04bb;
				case 5:
					if (11 <= b)
					{
						num = 65;
						break;
					}
					return;
				case 9:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_03a7;
				case 42:
					value.targetList = bBParameter3;
					goto IL_09a6;
				case 59:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 11;
					goto IL_071e;
				case 81:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_084e;
				case 26:
					value._UID = uID;
					goto IL_05b4;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 58 : 22);
					}
					else
					{
						num = 48;
					}
					break;
				case 28:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_04bb;
				case 54:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					bBParameter3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<IList>>();
					bBObjectParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Iterator.TerminationConditions>(out *(Iterator.TerminationConditions*)((UIntPtr)(&terminationConditions)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0626;
				case 20:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 66;
						break;
					}
					goto IL_071e;
				case 21:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_02b4;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					if (b != 7)
					{
						num = 43;
						break;
					}
					goto IL_071e;
				case 2:
					value.current = bBObjectParameter;
					goto IL_0a92;
				case 24:
					value._grouptag = grouptag;
					goto IL_06b5;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IList>?*)((UIntPtr)(&bBParameter3)));
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_071e;
				case 75:
					value.current = bBObjectParameter;
					goto IL_0d8a;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					if (b != 7)
					{
						num = 30;
						break;
					}
					goto IL_071e;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 8)
					{
						num = 78;
						break;
					}
					goto IL_071e;
				case 72:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 59;
						break;
					}
					goto IL_071e;
				case 62:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_071e;
				case 51:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.targetList = bBParameter3;
					value.current = bBObjectParameter;
					value.storeIndex = bBParameter;
					value.terminationCondition = terminationConditions;
					value.maxIteration = bBParameter2;
					value.resetIndex = flag;
					return;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Iterator)), ((b2)), ((b)));
					return;
				case 22:
					num2 = 11;
					goto IL_0e0a;
				case 70:
					num = ((b > b2) ? 41 : 64);
					break;
				case 4:
					value.terminationCondition = terminationConditions;
					goto IL_0382;
				case 48:
					value = null;
					return;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					bBParameter3 = value.targetList;
					bBObjectParameter = value.current;
					bBParameter = value.storeIndex;
					terminationConditions = value.terminationCondition;
					bBParameter2 = value.maxIteration;
					flag = value.resetIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IList>?*)((UIntPtr)(&bBParameter3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Iterator.TerminationConditions>(out *(Iterator.TerminationConditions*)((UIntPtr)(&terminationConditions)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0578;
				case 58:
					num2 = 11;
					goto IL_0e0a;
				case 7:
					value._tag = text2;
					goto IL_02b4;
				case 55:
					if (10 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0665;
				case 36:
					if (11 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 31:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_05a8;
				case 45:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_088c;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					bBParameter3 = value.targetList;
					bBObjectParameter = value.current;
					bBParameter = value.storeIndex;
					terminationConditions = value.terminationCondition;
					bBParameter2 = value.maxIteration;
					flag = value.resetIndex;
					goto IL_0584;
				case 13:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0bc9;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b != 10)
					{
						num = 57;
						break;
					}
					goto IL_071e;
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					}
					goto IL_071e;
				case 44:
					value.storeIndex = bBParameter;
					goto IL_0b93;
				case 15:
					value._name = text;
					goto IL_088c;
				case 69:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_071e;
				case 77:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Iterator.TerminationConditions>(out *(Iterator.TerminationConditions*)((UIntPtr)(&terminationConditions)));
						if (b != 9)
						{
							num = 72;
							break;
						}
						goto IL_071e;
					}
					IL_03a7:
					num = 61;
					break;
					IL_088c:
					num = 31;
					break;
					IL_06b5:
					num = 13;
					break;
					IL_0584:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 63 : 80);
						break;
					}
					goto IL_071e;
					IL_0e0a:
					num3 = num2;
					num = 74;
					break;
					IL_05b4:
					num = 45;
					break;
					IL_071e:
					num = 38;
					break;
					IL_05a8:
					num = 21;
					break;
					IL_02b4:
					num = 81;
					break;
					IL_084e:
					num = 28;
					break;
					IL_035e:
					num = 11;
					break;
					IL_04bb:
					num = 19;
					break;
					IL_0b93:
					num = 27;
					break;
					IL_028c:
					num = 60;
					break;
					IL_0382:
					num = 55;
					break;
					IL_0a78:
					num = 36;
					break;
					IL_0578:
					num = 51;
					break;
					IL_0626:
					num = 17;
					break;
					IL_0d8a:
					num = 34;
					break;
					IL_04a2:
					num = 76;
					break;
					IL_0a92:
					num = 73;
					break;
					IL_0bc9:
					num = 16;
					break;
					IL_0665:
					num = 5;
					break;
					IL_0a53:
					num = 18;
					break;
					IL_09a6:
					num = 32;
					break;
				}
			}
		}
	}
}
