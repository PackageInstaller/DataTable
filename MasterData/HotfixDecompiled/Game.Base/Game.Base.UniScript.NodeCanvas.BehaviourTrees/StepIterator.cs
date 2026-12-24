namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Step Sequencer", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("In comparison to a normal Sequencer which executes all its children until one fails, Step Sequencer executes its children one-by-one per Step Sequencer execution. The executed child status is returned regardless of Success or Failure.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("StepIterator", false, "")]
	[Color("bf7fff", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class StepIterator : BTComposite, IMemoryPackable<StepIterator>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StepIteratorFormatter : MemoryPackFormatter<StepIterator>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StepIterator value)
			{
				StepIterator.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StepIterator value)
			{
				StepIterator.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(StepIterator?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private int current;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			StepIterator stepIterator = default;
			int num2 = default;
			while (true)
			{
				StepIterator stepIterator2;
				int num3;
				switch (num)
				{
				case 0:
					stepIterator2 = stepIterator;
					num3 = TraceRt.WI((num2), (55716257));
					goto IL_0083;
				case 1:
					stepIterator2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						stepIterator = stepIterator2;
						num = 0;
						continue;
					}
					goto IL_0083;
				case 3:
					{
						stepIterator.current = num2;
						return;
					}
					IL_0083:
					num2 = num3;
					stepIterator = stepIterator2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((467682815));
			goto IL_0020;
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007c;
			IL_007c:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			StepIterator stepIterator = default;
			while (true)
			{
				StepIterator stepIterator2;
				int num3;
				switch (num)
				{
				case 0:
					stepIterator2 = this;
					num3 = ExprUtility.Rem((current), (((Node)(this)).outConnections.Count));
					if (TraceRt.On)
					{
						num2 = num3;
						stepIterator = stepIterator2;
						num = 2;
						continue;
					}
					goto IL_00b3;
				case 2:
					stepIterator2 = stepIterator;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((1386063309), (-1259843507))));
					goto IL_00b3;
				case 1:
					{
						stepIterator.current = num2;
						return ((Connection)(((Node)(this)).outConnections[current])).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
					}
					IL_00b3:
					num2 = num3;
					stepIterator = stepIterator2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-350208451), (-1688947406))));
			goto IL_007c;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			StepIterator stepIterator = default;
			while (true)
			{
				StepIterator stepIterator2;
				int num3;
				switch (num)
				{
				case 1:
					stepIterator2 = this;
					num3 = current + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						stepIterator = stepIterator2;
						num = 0;
						continue;
					}
					goto IL_008d;
				case 0:
					stepIterator2 = stepIterator;
					num3 = TraceRt.WI((num2), (384225159));
					goto IL_008d;
				case 3:
					{
						stepIterator.current = num2;
						return;
					}
					IL_008d:
					num2 = num3;
					stepIterator = stepIterator2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x7D4A12F4 ^ 1812147087));
			goto IL_0020;
		}

		static StepIterator()
		{
			StepIterator.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_53_default;
			__obf_state_53_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StepIterator>())
				{
					goto __obf_state_53_0;
				}
				goto IL_0045;
			__obf_state_53_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StepIterator[]>)(new ArrayFormatter<StepIterator>()));
				return;
			__obf_state_53_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StepIterator>)(new StepIteratorFormatter()));
				goto IL_0045;
			__obf_state_53_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<StepIterator[]>())
					{
						goto __obf_state_53_1;
					}
					return;
				}
			IL_0045:
				goto __obf_state_53_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StepIterator? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StepIterator? value)
		{
			int num = 42;
			byte b2 = default;
			byte b = default;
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
				case 16:
					if (5 <= b2)
					{
						num = 31;
						break;
					}
					return;
				case 27:
					value = new StepIterator();
					num = ((!MemoryPackSerializer.release) ? 35 : 22);
					break;
				case 14:
					value._grouptag = grouptag;
					goto IL_0466;
				case 3:
					if (3 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0466;
				case 26:
					b = (byte)num2;
					num = ((b2 == b) ? 4 : 1);
					break;
				case 29:
					if (4 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_06b1;
				case 23:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 36;
						break;
					}
					goto IL_071c;
				case 10:
					value._UID = uID;
					goto IL_02e2;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 34;
						break;
					}
					goto IL_071c;
				case 31:
					value._ID = iD;
					return;
				case 17:
					if (5 <= b2)
					{
						num = 13;
						break;
					}
					return;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
					}
					goto IL_071c;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 8;
						break;
					}
					goto IL_071c;
				case 8:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_071c;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					_ = 5;
					goto IL_071c;
				case 43:
					value._name = text;
					goto IL_03e8;
				case 20:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					return;
				case 40:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					goto IL_04f2;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_0689;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					goto IL_04f2;
				case 21:
					num = ((value == null) ? 40 : 12);
					break;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 15;
						break;
					}
					goto IL_071c;
				case 38:
					if (2 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_010d;
				case 24:
					value._tag = text2;
					goto IL_06b1;
				case 6:
					value._grouptag = grouptag;
					goto IL_0126;
				case 18:
					if (value == null)
					{
						goto IL_067d;
					}
					goto IL_0689;
				case 32:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 2;
						break;
					}
					goto IL_071c;
				case 19:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 9;
						break;
					}
					goto IL_06c7;
				case 9:
					value._tag = text2;
					goto IL_06c7;
				case 28:
					if (3 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0126;
				case 37:
					value._UID = uID;
					goto IL_01f0;
				case 4:
					num = ((value == null) ? 39 : 7);
					break;
				case 25:
					value = null;
					return;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_067d;
				case 36:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 41;
						break;
					}
					goto IL_071c;
				case 22:
					if ((1) <= b2)
					{
						num = 10;
						break;
					}
					goto IL_02e2;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 25;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 26;
					break;
				case 2:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 0;
						break;
					}
					goto IL_071c;
				case 33:
					value._name = text;
					goto IL_010d;
				case 35:
					if ((1) <= b2)
					{
						num = 37;
						break;
					}
					goto IL_01f0;
				case 30:
					if (2 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_03e8;
				case 13:
					value._ID = iD;
					return;
				case 1:
					num = ((b2 > b) ? 11 : 21);
					break;
				case 11:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(StepIterator)), ((b)), ((b2)));
						return;
					}
					IL_06b1:
					num = 16;
					break;
					IL_03e8:
					num = 28;
					break;
					IL_0466:
					num = 29;
					break;
					IL_01f0:
					num = 30;
					break;
					IL_06c7:
					num = 17;
					break;
					IL_067d:
					num = 27;
					break;
					IL_0126:
					num = 19;
					break;
					IL_02e2:
					num = 38;
					break;
					IL_010d:
					num = 3;
					break;
					IL_071c:
					num = 18;
					break;
					IL_0689:
					num = 20;
					break;
					IL_04f2:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 32);
						break;
					}
					goto IL_071c;
				}
			}
		}
	}
}
